type HelpAnimationState = {
  animations: Animation[];
};

const helpAnimations = new WeakMap<HTMLElement, HelpAnimationState>();

export class formHelper {
  static async animateHelp(root: HTMLElement, entering: boolean, updating = false): Promise<void> {
    if (!root?.isConnected) return;

    const previous = helpAnimations.get(root);
    if (previous) {
      previous.animations.forEach(animation => animation.cancel());
      helpAnimations.delete(root);
    }

    if (window.matchMedia?.('(prefers-reduced-motion: reduce)').matches) return;

    const durationValue = getComputedStyle(root).getPropertyValue('--ant-motion-duration-fast').trim();
    const parsedDuration = Number.parseFloat(durationValue);
    const duration = parsedDuration > 0
      ? parsedDuration * (durationValue.endsWith('ms') ? 1 : 1000)
      : 100;
    const state: HelpAnimationState = { animations: [] };

    // React's CSSMotion animates the help holder's opacity while CSSMotionList
    // independently collapses and moves each message. Animating the holder's
    // height as well causes the entire FormItem to jump during validation.
    const animations: Animation[] = updating ? [] : [root.animate(
      entering
        ? [{ opacity: 0 }, { opacity: 1 }]
        : [{ opacity: 1 }, { opacity: 0 }],
      { duration, easing: 'ease-in-out', fill: 'both' },
    )];

    for (const item of Array.from(root.querySelectorAll<HTMLElement>('.ant-form-show-help-item'))) {
      const height = item.getBoundingClientRect().height;
      animations.push(item.animate(
        entering || updating
          ? [
              { height: '0px', transform: 'translateY(-5px)', opacity: 0 },
              { height: `${height}px`, transform: 'translateY(0)', opacity: 1 },
            ]
          : [
              { height: `${height}px`, transform: 'translateY(0)', opacity: 1 },
              { height: '0px', transform: 'translateY(-5px)', opacity: 0 },
            ],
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
      }
    }
  }
}
