type CollapseDotNet = {
  invokeMethodAsync(method: string, ...args: unknown[]): Promise<unknown>;
};

type CollapseRoot = HTMLElement & { __antCollapseDispose?: () => void };

const triggerSelector = '[data-collapse-trigger]';
const itemSelector = '.ant-collapse-item[data-collapse-key]';
const contentSelector = ':scope > .ant-collapse-panel';
const transitions = new WeakMap<HTMLElement, () => void>();

function getPanelItems(root: HTMLElement) {
  return Array.from(root.querySelectorAll<HTMLElement>(itemSelector))
    .filter(item => item.closest<HTMLElement>('[data-collapse-root]') === root);
}

function transitionTimeout(element: HTMLElement) {
  const parseTime = (value: string) => value.trim().endsWith('ms')
    ? Number.parseFloat(value)
    : Number.parseFloat(value) * 1000;
  const style = window.getComputedStyle(element);
  const durations = style.transitionDuration.split(',').map(parseTime);
  const delays = style.transitionDelay.split(',').map(parseTime);
  const count = Math.max(durations.length, delays.length);
  let longest = 0;
  for (let index = 0; index < count; index++) {
    longest = Math.max(longest, durations[index % durations.length] + delays[index % delays.length]);
  }
  return longest;
}

function setExpanded(item: HTMLElement, active: boolean) {
  item.classList.toggle('ant-collapse-item-active', active);
  item.querySelectorAll<HTMLElement>(':scope > .ant-collapse-header[data-collapse-trigger], :scope > .ant-collapse-header > [data-collapse-trigger]').forEach((trigger) => {
    trigger.setAttribute('aria-expanded', String(active));
  });

  const arrow = item.querySelector<SVGElement>(':scope > .ant-collapse-header .ant-collapse-arrow svg');
  if (arrow) {
    const rtl = item.closest('.ant-collapse-rtl') !== null;
    arrow.style.transform = active ? `rotate(${rtl ? -90 : 90}deg)` : 'rotate(0deg)';
  }
}

// Inline menus and collapse panels use the same token-driven height/opacity
// transition. Freeze the live dimensions before reversing an unfinished motion.
function animateHeight(content: HTMLElement, active: boolean, hiddenClass: string): Promise<boolean> {
  const hidden = content.hidden || content.classList.contains(hiddenClass);
  const height = hidden ? 0 : content.offsetHeight;
  const opacity = hidden ? '0' : getComputedStyle(content).opacity;
  transitions.get(content)?.();

  content.hidden = false;
  content.classList.remove(hiddenClass);
  content.style.setProperty('transition', 'none', 'important');
  content.style.height = height + 'px';
  content.style.opacity = opacity;
  void content.offsetHeight;
  content.style.removeProperty('transition');

  const target = active ? content.scrollHeight : 0;
  const duration = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ? 0 : transitionTimeout(content);
  return new Promise(resolve => {
    let timeout: number;
    const end = (event: TransitionEvent) => {
      if (event.target === content && event.propertyName === 'height') finish(true);
    };
    const finish = (completed: boolean) => {
      window.clearTimeout(timeout);
      content.removeEventListener('transitionend', end);
      transitions.delete(content);
      if (completed) {
        content.classList.toggle(hiddenClass, !active);
        content.hidden = !active;
        content.style.removeProperty('height');
        content.style.removeProperty('opacity');
      }
      resolve(completed);
    };
    if (!duration || height === target) {
      // Removing the start opacity must not itself trigger a fade.
      content.style.setProperty('transition', 'none', 'important');
      finish(true);
      void content.offsetHeight;
      content.style.removeProperty('transition');
      return;
    }

    content.addEventListener('transitionend', end);
    transitions.set(content, () => finish(false));
    timeout = window.setTimeout(() => finish(true), duration + 50);
    content.style.height = target + 'px';
    content.style.opacity = active ? '1' : '0';
  });
}

export class collapseHelper {
  static toggle(content: HTMLElement, active: boolean, hiddenClass: string) {
    if (content) return animateHeight(content, active, hiddenClass);
  }

  static attach(component: CollapseDotNet, root: CollapseRoot) {
    if (!root || root.__antCollapseDispose) return;
    let disposed = false;
    let syncQueue: Promise<unknown> = Promise.resolve();
    const invokeDotNet = (method: string, ...args: unknown[]) => {
      syncQueue = syncQueue
        .then(() => component.invokeMethodAsync(method, ...args))
        .catch(() => undefined);
      return syncQueue;
    };

    const animatePanel = async (item: HTMLElement, active: boolean) => {
      const content = item.querySelector<HTMLElement>(contentSelector);
      if (!content || disposed || active !== item.classList.contains('ant-collapse-item-active')) return;
      content.toggleAttribute('inert', !active);
      content.classList.toggle('ant-collapse-panel-active', active);
      content.classList.toggle('ant-collapse-panel-inactive', !active);
      const completed = await animateHeight(content, active, 'ant-collapse-panel-hidden');
      if (completed && !disposed) {
        await invokeDotNet('SetPanelClientHidden', item.dataset.collapseKey, !active);
      }
    };

    const toggleTrigger = (trigger: HTMLElement) => {
      if (trigger.getAttribute('aria-disabled') === 'true') return;
      const item = trigger.closest<HTMLElement>(itemSelector);
      const key = item?.dataset.collapseKey;
      if (!item || key == null) return;

      const active = !item.classList.contains('ant-collapse-item-active');
      const accordion = root.dataset.collapseAccordion === 'True' || root.dataset.collapseAccordion === 'true';
      let activeKeys: string[];
      try {
        activeKeys = JSON.parse(root.dataset.collapseActiveKeys || '[]');
      } catch {
        activeKeys = [];
      }
      if (accordion) {
        activeKeys = active ? [key] : [];
      } else if (active && !activeKeys.includes(key)) {
        activeKeys = [...activeKeys, key];
      } else if (!active) {
        activeKeys = activeKeys.filter(activeKey => activeKey !== key);
      }
      root.dataset.collapseActiveKeys = JSON.stringify(activeKeys);
      // Queue logical state first, including for reduced motion. The first
      // render mounts lazy bodies hidden, ready to be measured after the update.
      const rendered = invokeDotNet('ApplyClientActiveKeys', activeKeys, true);
      const touched = accordion && active
        ? getPanelItems(root).filter(panel => panel === item || panel.classList.contains('ant-collapse-item-active'))
        : [item];
      for (const panel of touched) {
        const open = panel === item && active;
        setExpanded(panel, open);
        if (panel.querySelector(contentSelector)) {
          void animatePanel(panel, open);
        } else if (open) {
          void rendered.then(() => animatePanel(panel, true));
        }
      }
    };

    const findTrigger = (event: Event) => {
      const target = event.target instanceof Element ? event.target : event.target instanceof Node ? event.target.parentElement : null;
      const trigger = target?.closest<HTMLElement>(triggerSelector);
      if (trigger?.closest('[data-collapse-root]') !== root) return null;
      // Panels without a key still have their ordinary Blazor click handler.
      return trigger.closest(itemSelector) ? trigger : null;
    };

    const onClick = (event: MouseEvent) => {
      const trigger = findTrigger(event);
      if (!trigger) return;
      event.preventDefault();
      event.stopPropagation();
      toggleTrigger(trigger);
    };

    const onKeyDown = (event: KeyboardEvent) => {
      if ((event.key !== 'Enter' && event.key !== ' ') || event.repeat) return;
      const trigger = findTrigger(event);
      if (!trigger || trigger.getAttribute('aria-disabled') === 'true') return;
      event.preventDefault();
      event.stopPropagation();
      if (event.key === 'Enter') toggleTrigger(trigger);
    };

    const onKeyUp = (event: KeyboardEvent) => {
      if (event.key !== ' ') return;
      const trigger = findTrigger(event);
      if (!trigger || trigger.getAttribute('aria-disabled') === 'true') return;
      event.preventDefault();
      event.stopPropagation();
      toggleTrigger(trigger);
    };

    root.addEventListener('click', onClick);
    root.addEventListener('keydown', onKeyDown);
    root.addEventListener('keyup', onKeyUp);
    root.__antCollapseDispose = () => {
      disposed = true;
      root.removeEventListener('click', onClick);
      root.removeEventListener('keydown', onKeyDown);
      root.removeEventListener('keyup', onKeyUp);
      delete root.__antCollapseDispose;
    };
  }

  static detach(root: CollapseRoot) {
    root?.__antCollapseDispose?.();
  }
}
