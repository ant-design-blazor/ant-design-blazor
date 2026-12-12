(function () {
    let newWorker;

    // Show the server-prerendered page while the WASM runtime and AOT assets
    // download. Keep non-landing content inert until Blazor hydrates it.
    document.querySelector('[b-prerendering-loader]')?.remove();
    const prerenderedContent = document.querySelector('[b-prerendering-container]');
    if (prerenderedContent) {
        prerenderedContent.removeAttribute('style');
    }

    // The static landing page never starts WASM, so its prerendered content
    // must also be interactive without hydration.
    if (/^\/(?:en-US|zh-CN)?\/?$/i.test(window.location.pathname)) {
        prerenderedContent?.removeAttribute('inert');
    }

    function showUpdateBar() {
        const language = (navigator.language || navigator.userLanguage || '').substr(0, 2);
        const toast = document.getElementById(language === 'zh' ? 'toast-zh' : 'toast-en');
        toast?.classList.add('show');
    }

    function hideUpdateBar() {
        document.querySelectorAll('.toast.show').forEach(toast => toast.classList.remove('show'));
    }

    window.reload = function () {
        if (newWorker) {
            newWorker.postMessage({ action: 'skipWaiting' });
        } else {
            navigator.serviceWorker?.getRegistration().then(registration => {
                registration?.waiting?.postMessage({ action: 'skipWaiting' });
            });
        }
        hideUpdateBar();
    };

    if ('serviceWorker' in navigator) {
        navigator.serviceWorker.register('/service-worker.js').then(registration => {
            if (registration.waiting) {
                newWorker = registration.waiting;
                showUpdateBar();
                return;
            }

            registration.onupdatefound = function () {
                newWorker = registration.installing;
                newWorker?.addEventListener('statechange', function () {
                    if (newWorker.state === 'installed' && navigator.serviceWorker.controller) {
                        showUpdateBar();
                    }
                });
            };
        }).catch(error => console.error('Failed to register the service worker.', error));

        let refreshing = false;
        navigator.serviceWorker.addEventListener('controllerchange', function () {
            if (refreshing) return;
            refreshing = true;
            window.location.reload();
        });
    }

    function stillShowingLoading() {
        const root = document.getElementById('root');
        if (!root) return false;
        if (root.querySelector('.page-loading-warp, .loading-progress-text')) return true;
        const text = (root.innerText || '').trim();
        return text.length === 0 || /loading|加载/i.test(text);
    }

    function showGiteePrompt() {
        if (document.getElementById('gitee-redirect-prompt')) return;

        const box = document.createElement('div');
        box.id = 'gitee-redirect-prompt';
        box.setAttribute('role', 'dialog');
        box.setAttribute('aria-modal', 'true');
        box.style.cssText = 'position:fixed;left:50%;top:20%;transform:translateX(-50%);z-index:99999;background:#fff;border:1px solid #ddd;padding:16px;border-radius:6px;box-shadow:0 6px 18px rgba(0,0,0,.12);max-width:420px;width:90%;font-family:inherit;color:#333;';
        box.innerHTML = '<div style="font-size:16px;margin-bottom:8px;">页面加载较慢，是否跳转至国内镜像？</div>' +
            '<div style="display:flex;justify-content:flex-end;gap:8px;">' +
            '<a href="https://ant-design-blazor.gitee.io" style="background:#1890ff;color:#fff;padding:8px 12px;border-radius:4px;text-decoration:none;" target="_blank" rel="noopener">前往国内站点</a>' +
            '<button id="gitee-close" style="background:#f5f5f5;border:1px solid #ddd;padding:8px 12px;border-radius:4px;cursor:pointer;">取消</button></div>';
        document.body.appendChild(box);
        document.getElementById('gitee-close').addEventListener('click', () => box.remove());
    }

    window.addEventListener('load', function () {
        const language = (navigator.language || navigator.userLanguage || '').toLowerCase();
        if (!language.startsWith('zh')) return;
        window.setTimeout(() => {
            if (stillShowingLoading()) showGiteePrompt();
        }, 10000);
    });
})();
