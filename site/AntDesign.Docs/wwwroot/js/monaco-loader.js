(() => {
    const monacoBaseUrl = 'https://cdnjs.cloudflare.com/ajax/libs/monaco-editor/0.34.1/min/vs';
    let monacoReady;

    function loadScript(src) {
        return new Promise((resolve, reject) => {
            const script = document.createElement('script');
            script.src = src;
            script.onload = resolve;
            script.onerror = () => reject(new Error(`Failed to load Monaco loader: ${src}`));
            document.head.appendChild(script);
        });
    }

    function ensureMonaco() {
        if (window.monaco?.editor) {
            return Promise.resolve();
        }

        if (!monacoReady) {
            monacoReady = loadScript(`${monacoBaseUrl}/loader.min.js`).then(() => new Promise((resolve, reject) => {
                const amdRequire = window.require;
                if (!amdRequire?.config) {
                    reject(new Error('Monaco AMD loader did not initialize.'));
                    return;
                }

                amdRequire.config({ paths: { vs: monacoBaseUrl } });
                amdRequire(['vs/editor/editor.main'], resolve, reject);
            })).catch(error => {
                monacoReady = undefined;
                throw error;
            });
        }

        return monacoReady;
    }

    const instances = new Map();

    window.createEditor = async (element, id, dotNetRef, options) => {
        await ensureMonaco();
        const instance = window.monaco.editor.create(element, options);
        instance.onDidChangeModelContent(() => {
            dotNetRef.invokeMethodAsync('OnChangeAsync', instance.getValue());
        });
        instances.set(id, instance);
        return instance;
    };

    window.copy = id => {
        const instance = instances.get(id);
        if (instance) {
            return navigator.clipboard.writeText(instance.getValue());
        }
        return Promise.resolve();
    };
})();
