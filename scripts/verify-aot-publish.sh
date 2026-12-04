#!/usr/bin/env bash

set -euo pipefail

REPO_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
OUTPUT_DIR="${1:-${REPO_ROOT}/artifacts/docs-aot}"
LOG_FILE="${TMPDIR:-/tmp}/ant-design-blazor-aot-publish.log"

if [[ "${OUTPUT_DIR}" != /* ]]; then
  OUTPUT_DIR="${REPO_ROOT}/${OUTPUT_DIR}"
fi
UNTRIMMED_DIR="${OUTPUT_DIR}-untrimmed"
TRIMMED_DIR="${OUTPUT_DIR}-trimmed-il"
AOT_KEEP_IL_DIR="${OUTPUT_DIR}-keep-il"

rm -rf "${OUTPUT_DIR}"
rm -rf "${UNTRIMMED_DIR}"
rm -rf "${TRIMMED_DIR}"
rm -rf "${AOT_KEEP_IL_DIR}"
mkdir -p "$(dirname "${OUTPUT_DIR}")"
cd "${REPO_ROOT}"
mkdir -p "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/docs" "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/meta"

dotnet workload install wasm-tools

# Generate Docs assets once. The Docs CLI rewrites the component metadata during Build;
# doing so once per publish variant can leave multiple compressed static-web-asset
# fingerprints for the same target path in the shared intermediate directory.
dotnet run -f net11.0 --project "${REPO_ROOT}/site/AntDesign.Docs.Build.CLI/AntDesign.Docs.Build.CLI.csproj" -- demo2json \
  "${REPO_ROOT}/site/AntDesign.Docs/Demos" "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/meta"
dotnet run -f net11.0 --project "${REPO_ROOT}/site/AntDesign.Docs.Build.CLI/AntDesign.Docs.Build.CLI.csproj" -- menu2json \
  "${REPO_ROOT}/site/AntDesign.Docs/Demos" "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/docs" "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/meta"
dotnet run -f net11.0 --project "${REPO_ROOT}/site/AntDesign.Docs.Build.CLI/AntDesign.Docs.Build.CLI.csproj" -- docs2html \
  "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/docs" "${REPO_ROOT}/site/AntDesign.Docs/wwwroot/docs"

clean_publish_intermediates() {
  dotnet clean "${REPO_ROOT}/site/AntDesign.Docs" --configuration Release --verbosity quiet
  python3 - "${REPO_ROOT}/site/AntDesign.Docs/obj/Release/net11.0/compressed" \
    "${REPO_ROOT}/site/AntDesign.Docs.Wasm/obj/Release/net11.0/compressed" <<'PY'
import shutil
import sys

for path in sys.argv[1:]:
    shutil.rmtree(path, ignore_errors=True)
PY
}

clean_publish_intermediates
dotnet publish "${REPO_ROOT}/site/AntDesign.Docs.Wasm" \
  --configuration Release \
  -p:BlazorWasmPrerendering=disable \
  -p:EnableAOT=false \
  -p:PublishTrimmed=false \
  -p:SkipRunDocsCli=true \
  --output "${UNTRIMMED_DIR}"

clean_publish_intermediates
dotnet publish "${REPO_ROOT}/site/AntDesign.Docs.Wasm" \
  --configuration Release \
  -p:BlazorWasmPrerendering=disable \
  -p:EnableAOT=false \
  -p:SkipRunDocsCli=true \
  --output "${TRIMMED_DIR}"

clean_publish_intermediates
dotnet publish "${REPO_ROOT}/site/AntDesign.Docs.Wasm" \
  --configuration Release \
  -p:BlazorWasmPrerendering=disable \
  -p:EnableAOT=true \
  -p:SkipRunDocsCli=true \
  --output "${OUTPUT_DIR}" 2>&1 | tee "${LOG_FILE}"

if ! grep -q "AOT'ing" "${LOG_FILE}"; then
  echo "The publish completed without reporting WebAssembly AOT compilation." >&2
  exit 1
fi

NATIVE_WASM="$(find "${OUTPUT_DIR}/wwwroot/_framework" -maxdepth 1 -type f -name 'dotnet.native.*.wasm' -print -quit)"
if [[ -z "${NATIVE_WASM}" || ! -s "${NATIVE_WASM}" ]]; then
  echo "The AOT publish did not produce a hashed dotnet.native.*.wasm artifact." >&2
  exit 1
fi

echo "Docs WebAssembly AOT publish verified: ${NATIVE_WASM}"

clean_publish_intermediates
dotnet publish "${REPO_ROOT}/site/AntDesign.Docs.Wasm" \
  --configuration Release \
  -p:BlazorWasmPrerendering=disable \
  -p:EnableAOT=true \
  -p:WasmStripILAfterAOT=false \
  -p:SkipRunDocsCli=true \
  --output "${AOT_KEEP_IL_DIR}" 2>&1 | tee "${LOG_FILE}.keep-il"

if ! grep -q "AOT'ing" "${LOG_FILE}.keep-il"; then
  echo "The keep-IL publish completed without reporting WebAssembly AOT compilation." >&2
  exit 1
fi

NATIVE_WASM_KEEP_IL="$(find "${AOT_KEEP_IL_DIR}/wwwroot/_framework" -maxdepth 1 -type f -name 'dotnet.native.*.wasm' -print -quit)"
if [[ -z "${NATIVE_WASM_KEEP_IL}" || ! -s "${NATIVE_WASM_KEEP_IL}" ]]; then
  echo "The keep-IL publish did not produce a hashed dotnet.native.*.wasm artifact." >&2
  exit 1
fi

python3 - "${UNTRIMMED_DIR}/wwwroot" "${TRIMMED_DIR}/wwwroot" "${OUTPUT_DIR}/wwwroot" "${AOT_KEEP_IL_DIR}/wwwroot" "${REPO_ROOT}/artifacts/aot-size-report.md" <<'PY'
import glob
import json
import os
import sys

def size(path):
    return sum(os.path.getsize(os.path.join(root, name))
               for root, _, files in os.walk(path)
               for name in files)

def brotli_size(path):
    return sum(os.path.getsize(os.path.join(root, name))
               for root, _, files in os.walk(path)
               for name in files if name.endswith(".br"))

def resource_sizes(path):
    framework = os.path.join(path, "_framework")
    config_files = [name for name in glob.glob(os.path.join(framework, "dotnet.*.js"))
                    if ".native." not in name and ".runtime." not in name]
    if not config_files:
        return None

    config_path = config_files[0]
    with open(config_path, encoding="utf-8") as source:
        script = source.read()
    start_marker = "/*json-start*/"
    end_marker = "/*json-end*/"
    start = script.index(start_marker) + len(start_marker)
    end = script.index(end_marker, start)
    resources = json.loads(script[start:end])["resources"]

    def totals(items, asset_directory=framework):
        raw = compressed = 0
        for item in items:
            name = item.get("name")
            if not name:
                continue
            raw_path = os.path.normpath(os.path.join(asset_directory, name))
            br_path = raw_path + ".br"
            raw += item.get("payloadSize", 0)
            if not item.get("payloadSize") and os.path.isfile(raw_path):
                raw += os.path.getsize(raw_path)
            if os.path.isfile(br_path):
                compressed += os.path.getsize(br_path)
            elif os.path.isfile(raw_path):
                compressed += os.path.getsize(raw_path)
        return raw, compressed

    lazy_raw, lazy_br = totals(resources.get("lazyAssembly", []))
    locale_sizes = {
        culture: totals(items, os.path.join(framework, culture))
        for culture, items in resources.get("satelliteResources", {}).items()
    }
    eager_items = [item for key, value in resources.items()
                   if key not in ("hash", "lazyAssembly", "satelliteResources")
                   and isinstance(value, list)
                   for item in value]
    eager_raw, eager_br = totals(eager_items)
    return eager_raw, eager_br, lazy_raw, lazy_br, locale_sizes

def deferred_chart_sizes(path):
    names = (
        "_content/AntDesign.Charts/g2plot.min.js",
        "_content/AntDesign.Charts/ant-design-charts-blazor.js",
    )
    raw = compressed = 0
    for name in names:
        asset = os.path.join(path, name)
        br_asset = asset + ".br"
        if os.path.isfile(asset):
            raw += os.path.getsize(asset)
        if os.path.isfile(br_asset):
            compressed += os.path.getsize(br_asset)
        elif os.path.isfile(asset):
            compressed += os.path.getsize(asset)
    return raw, compressed

untrimmed_path, trimmed_path, aot_path, aot_keep_il_path, report_path = sys.argv[1:]
untrimmed = size(untrimmed_path)
trimmed = size(trimmed_path)
aot = size(aot_path)
aot_keep_il = size(aot_keep_il_path)
eager_raw, eager_br, lazy_raw, lazy_br, locale_sizes = resource_sizes(aot_path)
chart_raw, chart_br = deferred_chart_sizes(aot_path)
reduction = (1 - trimmed / untrimmed) * 100 if untrimmed else 0
aot_change = (aot / trimmed - 1) * 100 if trimmed else 0
aot_il_reduction = (1 - aot / aot_keep_il) * 100 if aot_keep_il else 0
report = (
    "# Docs WebAssembly publish size\n\n"
    "| Publish | Total `wwwroot` bytes |\n| --- | ---: |\n"
    f"| IL, trimming disabled | {untrimmed:,} |\n"
    f"| IL, trimming enabled | {trimmed:,} |\n"
    f"| WebAssembly AOT, IL retained | {aot_keep_il:,} |\n"
    f"| WebAssembly AOT, IL stripped | {aot:,} |\n\n"
    f"Trimming size reduction (untrimmed IL to trimmed IL): {reduction:.2f}%.\n\n"
    f"AOT size change versus trimmed IL: {aot_change:+.2f}%.\n\n"
    f"AOT IL stripping size reduction (IL retained to stripped): {aot_il_reduction:.2f}%.\n"
    "\n## Compressed artifact files\n\n"
    "| Publish | Brotli `.br` files |\n| --- | ---: |\n"
    f"| IL, trimming enabled | {brotli_size(trimmed_path):,} |\n"
    f"| WebAssembly AOT, IL stripped | {brotli_size(aot_path):,} |\n"
)
if eager_raw is not None:
    report += (
        "\n## AOT first-load assets\n\n"
        "Estimated eager .NET resources exclude lazy assemblies and culture-specific satellite resources. "
        "Brotli bytes use the published `.br` file when available.\n\n"
        "| Asset group | Raw bytes | Brotli bytes |\n| --- | ---: | ---: |\n"
        f"| Eager runtime and application assets | {eager_raw:,} | {eager_br:,} |\n"
        f"| Deferred Roslyn assemblies | {lazy_raw:,} | {lazy_br:,} |\n"
        f"| Deferred chart JavaScript | {chart_raw:,} | {chart_br:,} |\n"
    )
    if locale_sizes:
        report += "\nCulture-specific resources by culture:\n\n| Culture | Raw bytes | Brotli bytes |\n| --- | ---: | ---: |\n"
        for culture, (raw, compressed) in sorted(locale_sizes.items()):
            report += f"| {culture} | {raw:,} | {compressed:,} |\n"
os.makedirs(os.path.dirname(report_path), exist_ok=True)
with open(report_path, "w", encoding="utf-8") as output:
    output.write(report)
print(report, end="")
PY

if [[ -n "${GITHUB_STEP_SUMMARY:-}" ]]; then
  cat "${REPO_ROOT}/artifacts/aot-size-report.md" >> "${GITHUB_STEP_SUMMARY}"
fi
