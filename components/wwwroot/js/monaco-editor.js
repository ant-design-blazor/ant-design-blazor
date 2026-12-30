const editors = new WeakMap();
let monacoReady;
const baseUrl = "https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.34.1/min/vs";

function loadScript(src) {
    return new Promise((resolve, reject) => {
        const existing = [...document.scripts].find(script => script.src === src);
        if (existing) {
            // The docs host can preload Monaco's AMD loader before a demo opens.
            // In that case its load event has already fired and this module would
            // otherwise wait forever for an event that will never fire again.
            if (existing.dataset.ready === "true"
                || (src.endsWith("/loader.min.js") && typeof window.require?.config === "function")) resolve();
            else {
                existing.addEventListener("load", resolve, { once: true });
                existing.addEventListener("error", reject, { once: true });
            }
            return;
        }
        const script = document.createElement("script");
        script.src = src;
        script.async = true;
        script.addEventListener("load", () => { script.dataset.ready = "true"; resolve(); }, { once: true });
        script.addEventListener("error", reject, { once: true });
        document.head.append(script);
    });
}

async function loadMonaco() {
    if (window.monaco) return;
    if (!monacoReady) {
        monacoReady = (async () => {
            if (!document.querySelector('link[data-ant-monaco="true"]')) {
                const link = document.createElement("link");
                link.rel = "stylesheet";
                link.href = `${baseUrl}/editor/editor.main.min.css`;
                link.dataset.antMonaco = "true";
                document.head.append(link);
            }
            window.require = window.require || { paths: { vs: baseUrl } };
            await loadScript(`${baseUrl}/loader.min.js`);
            await new Promise((resolve, reject) => {
                window.require.config({ paths: { vs: baseUrl } });
                window.require(["vs/editor/editor.main"], resolve, reject);
            });
        })();
    }
    await monacoReady;
}

export async function createEditor(element, dotnet, options) {
    await loadMonaco();
    const editor = window.monaco.editor.create(element, {
        value: options.value ?? "",
        language: options.language ?? "razor",
        theme: options.theme ?? "vs",
        readOnly: options.readOnly ?? false,
        automaticLayout: true,
        minimap: { enabled: false },
        codeLens: false,
        scrollBeyondLastLine: false
    });
    editor.onDidChangeModelContent(() => dotnet.invokeMethodAsync("OnEditorValueChanged", editor.getValue()));
    editors.set(element, editor);
}

export function setValue(element, value) {
    const editor = editors.get(element);
    if (editor && editor.getValue() !== value) editor.setValue(value);
}

export function setReadOnly(element, readOnly) {
    editors.get(element)?.updateOptions({ readOnly });
}

export function disposeEditor(element) {
    const editor = editors.get(element);
    if (!editor) return;
    editor.dispose();
    editors.delete(element);
}
