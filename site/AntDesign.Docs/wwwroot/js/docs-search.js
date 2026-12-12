let resizeObserver;
let mutationObserver;

export function updatePopoverArrow() {
    const trigger = document.querySelector('#search-box.docs-search-box');
    const popover = document.querySelector('.docs-search-overlay');
    const container = popover?.querySelector('.ant-popover-container');
    if (!trigger || !popover || !container) return;

    const triggerRect = trigger.getBoundingClientRect();
    const headerRect = document.querySelector('#header')?.getBoundingClientRect();
    const popoverWidth = popover.offsetWidth || popover.getBoundingClientRect().width;
    const maxPanelLeft = Math.max(16, window.innerWidth - popoverWidth - 16);
    // React offsets the results panel 12px from the search control's left edge.
    // Clamp only when the viewport is too narrow to retain that alignment.
    const panelLeft = Math.min(maxPanelLeft, Math.max(16, triggerRect.left + 12));

    // OverlayTrigger initially measures the trigger, but does not recalculate its
    // fixed coordinates when responsive header items move without resizing it.
    // Keep the result panel directly under the header, matching React's 1.5px
    // visual gap (the remainder is the border/shadow edge).
    const top = headerRect ? headerRect.bottom + 1.5 : null;
    if (popover.style.position !== 'fixed') popover.style.position = 'fixed';
    if (popover.style.left !== `${panelLeft}px`) popover.style.left = `${panelLeft}px`;
    if (popover.style.right !== 'unset') popover.style.right = 'unset';
    if (top !== null && popover.style.top !== `${top}px`) popover.style.top = `${top}px`;

    const center = triggerRect.left + triggerRect.width / 2 - panelLeft;
    const inset = Math.min(8, popoverWidth / 2);
    const arrowLeft = `${Math.min(popoverWidth - inset, Math.max(inset, center))}px`;
    if (container.style.getPropertyValue('--docs-search-arrow-left') !== arrowLeft) {
        container.style.setProperty('--docs-search-arrow-left', arrowLeft);
    }
}

export function observePopoverArrow() {
    const trigger = document.querySelector('#search-box.docs-search-box');
    const popover = document.querySelector('.docs-search-overlay');

    resizeObserver?.disconnect();
    resizeObserver = new ResizeObserver(updatePopoverArrow);
    if (trigger) resizeObserver.observe(trigger);
    if (popover) resizeObserver.observe(popover);

    mutationObserver?.disconnect();
    mutationObserver = new MutationObserver(() => requestAnimationFrame(updatePopoverArrow));
    mutationObserver.observe(document.body, { childList: true, subtree: true });
    const header = document.querySelector('#header');
    if (header) mutationObserver.observe(header, { attributes: true, attributeFilter: ['class', 'style'], childList: true, subtree: true });
    if (trigger) mutationObserver.observe(trigger, { attributes: true, attributeFilter: ['class', 'style'] });
    window.addEventListener('resize', updatePopoverArrow);
    window.addEventListener('scroll', updatePopoverArrow, true);
    updatePopoverArrow();
}

export function disconnectPopoverArrow() {
    resizeObserver?.disconnect();
    mutationObserver?.disconnect();
    window.removeEventListener('resize', updatePopoverArrow);
    window.removeEventListener('scroll', updatePopoverArrow, true);
}

// A new gallery can mount during enhanced navigation before this timer fires.
const iconScrollTimers = new WeakMap();
export function scrollToIconGallery(heading) {
    if (!heading) return;
    clearTimeout(iconScrollTimers.get(heading));
    iconScrollTimers.set(heading, setTimeout(() => {
        iconScrollTimers.delete(heading);
        if (!heading.isConnected) return;
        const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        heading.scrollIntoView({ behavior: reduced ? 'instant' : 'smooth' });
    }, 300));
}
