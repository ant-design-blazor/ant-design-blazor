type HelpAnimationState = {
  animations: Animation[];
  height: string;
  opacity: string;
  overflow: string;
};

const helpAnimations = new WeakMap<HTMLElement, HelpAnimationState>();

export class formHelper {
  static async animateHelp(root: HTMLElement, entering: boolean): Promise<void> {
    if (!root?.isConnected) return;

    const previous = helpAnimations.get(root);
    if (previous) {
      previous.animations.forEach(animation => animation.cancel());
      root.style.height = previous.height;
      root.style.opacity = previous.opacity;
      root.style.overflow = previous.overflow;
      helpAnimations.delete(root);
    }

    if (window.matchMedia?.('(prefers-reduced-motion: reduce)').matches) return;

    const durationValue = getComputedStyle(root).getPropertyValue('--ant-motion-duration-fast').trim();
    const parsedDuration = Number.parseFloat(durationValue);
    const duration = parsedDuration > 0
      ? parsedDuration * (durationValue.endsWith('ms') ? 1 : 1000)
      : 100;
    const height = root.getBoundingClientRect().height;
    const state: HelpAnimationState = {
      animations: [],
      height: root.style.height,
      opacity: root.style.opacity,
      overflow: root.style.overflow,
    };
    root.style.overflow = 'hidden';

    const animations: Animation[] = [root.animate(
      entering
        ? [{ height: '0px', opacity: 0 }, { height: `${height}px`, opacity: 1 }]
        : [{ height: `${height}px`, opacity: 1 }, { height: '0px', opacity: 0 }],
      { duration, easing: 'ease-in-out', fill: 'both' },
    )];

    for (const item of Array.from(root.querySelectorAll<HTMLElement>('.ant-form-show-help-item'))) {
      animations.push(item.animate(
        entering
          ? [{ transform: 'translateY(-5px)', opacity: 0 }, { transform: 'translateY(0)', opacity: 1 }]
          : [{ transform: 'translateY(0)', opacity: 1 }, { transform: 'translateY(-5px)', opacity: 0 }],
        { duration, easing: 'ease-in-out', fill: 'both' },
      ));
    }

    state.animations = animations;
    helpAnimations.set(root, state);
    try {
      await Promise.all(animations.map(animation => animation.finished));
    } catch {
      // A newer validation state can cancel and replace this transition.
    } finally {
      if (helpAnimations.get(root) === state) {
        animations.forEach(animation => animation.cancel());
        helpAnimations.delete(root);
        root.style.height = entering ? state.height : '0px';
        root.style.opacity = entering ? state.opacity : '0';
        root.style.overflow = state.overflow;
      }
    }
  }
}
