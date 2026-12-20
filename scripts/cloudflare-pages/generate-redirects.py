#!/usr/bin/env python3

"""Generate Cloudflare Pages rewrites for prerendered directory index pages."""

from pathlib import Path
from urllib.parse import quote
import sys


def encode_path(path: str) -> str:
    return "/".join(quote(part, safe="!$&'()*+,;=:@-._~") for part in path.split("/"))


def main() -> int:
    if len(sys.argv) != 2:
        print(f"Usage: {Path(sys.argv[0]).name} <pages-output-directory>", file=sys.stderr)
        return 2

    output = Path(sys.argv[1]).resolve()
    if not output.is_dir():
        print(f"Pages output directory does not exist: {output}", file=sys.stderr)
        return 2

    redirects: list[str] = []
    for index_file in sorted(output.rglob("index.html")):
        relative = index_file.relative_to(output).as_posix()
        if relative == "index.html":
            continue

        route = relative[: -len("/index.html")]
        encoded_route = encode_path(route)
        # Rewrite to the canonical directory URL instead of index.html. Pages
        # redirects direct index.html requests back to the directory URL.
        redirects.append(f"/{encoded_route} /{encoded_route}/ 200")

    # Cloudflare Pages allows at most 2,000 static redirects per _redirects file.
    if len(redirects) > 2000:
        print(
            f"Generated {len(redirects)} rewrites, exceeding Cloudflare Pages' 2,000 static-rule limit.",
            file=sys.stderr,
        )
        return 1

    redirects_file = output / "_redirects"
    redirects_file.write_text("\n".join(redirects) + ("\n" if redirects else ""), encoding="utf-8")
    print(f"Generated {len(redirects)} Cloudflare Pages rewrites in {redirects_file}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
