const subscriptions = new Map();
export function watch(id, layout) {
    stop(id);
    const media = [768, 992].map(width => matchMedia(`(min-width: ${width}px)`));
    const resize = () => layout.invokeMethodAsync('Resize', media.filter(m => m.matches).length);
    for (const m of media) m.addEventListener('change', resize);
    subscriptions.set(id, () => {
        for (const m of media) m.removeEventListener('change', resize);
    });
    return resize();
}
export function stop(id) {
    subscriptions.get(id)?.();
    subscriptions.delete(id);
}
