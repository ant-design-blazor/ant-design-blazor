export function focusField(form, path) {
    const root = path == null ? form : Array.from(form.querySelectorAll('[data-field]'))
        .find(node => node.dataset.field === path);
    const input = root?.querySelector('input:not([disabled],[type=hidden]),select:not([disabled]),textarea:not([disabled]),[tabindex="0"]');
    (input ?? root)?.focus();
}

export function setPanel(dialog, open, trigger, maskClosable) {
    if (!open) {
        dialog?.close();
        trigger?.focus();
        return;
    }
    if (!dialog?.isConnected || dialog.open) return;
    const controller = new AbortController();
    dialog.addEventListener('close', () => controller.abort(), { once: true });
    // Keep the browser's Escape handling in sync with controlled Open and submit locks.
    dialog.addEventListener('cancel', e => e.preventDefault(), { signal: controller.signal });
    if (maskClosable) dialog.addEventListener('click', e => {
        const rect = dialog.getBoundingClientRect();
        if (e.target === dialog && (e.clientX < rect.left || e.clientX > rect.right ||
            e.clientY < rect.top || e.clientY > rect.bottom)) dialog.querySelector('header button')?.click();
    }, { signal: controller.signal });
    dialog.showModal();
    dialog.querySelector('input:not([disabled],[type=hidden]), select:not([disabled]), textarea:not([disabled])')?.focus();
}
