import { expect } from 'chai';
import '../../domInit';
import { imageHelper } from '../../../../../components/core/JsInterop/modules/components/imageHelper';

describe('imageHelper.mountPreview', () => {
  it('mounts into the requested selector and copies theme variables from the trigger', () => {
    const container = document.createElement('div');
    container.id = 'image-preview-host';
    const trigger = document.createElement('button');
    trigger.style.setProperty('--ant-primary-color', '#1677ff');
    const preview = document.createElement('div');
    document.body.append(container, trigger, preview);

    imageHelper.mountPreview(preview, '#image-preview-host', trigger);

    expect(preview.parentElement).to.equal(container);
    expect(preview.style.getPropertyValue('--ant-primary-color')).to.equal('#1677ff');
    container.remove();
    trigger.remove();
    preview.remove();
  });

  it('leaves the preview at its current location for false', () => {
    const parent = document.createElement('div');
    const preview = document.createElement('div');
    parent.append(preview);
    document.body.append(parent);

    imageHelper.mountPreview(preview, false);

    expect(preview.parentElement).to.equal(parent);
    parent.remove();
  });
});

describe('imageHelper.setupFocusTrap', () => {
  it('keeps Tab navigation inside the preview and restores the previous focus', () => {
    const trigger = document.createElement('button');
    const preview = document.createElement('div');
    preview.tabIndex = -1;
    preview.innerHTML = '<button id="close">Close</button><button id="next">Next</button>';
    document.body.append(trigger, preview);
    trigger.focus();
    preview.querySelectorAll<HTMLElement>('button').forEach(button => {
      Object.defineProperty(button, 'offsetParent', { configurable: true, value: preview });
    });

    imageHelper.setupFocusTrap(preview, true);
    const close = preview.querySelector<HTMLElement>('#close')!;
    const next = preview.querySelector<HTMLElement>('#next')!;
    expect(document.activeElement).to.equal(close);

    const backwards = new window.KeyboardEvent('keydown', { key: 'Tab', shiftKey: true, bubbles: true, cancelable: true });
    close.focus();
    preview.dispatchEvent(backwards);
    expect(backwards.defaultPrevented).to.equal(true);
    expect(document.activeElement).to.equal(next);

    const forwards = new window.KeyboardEvent('keydown', { key: 'Tab', bubbles: true, cancelable: true });
    next.focus();
    preview.dispatchEvent(forwards);
    expect(forwards.defaultPrevented).to.equal(true);
    expect(document.activeElement).to.equal(close);

    imageHelper.restoreFocus(preview);
    expect(document.activeElement).to.equal(trigger);
    trigger.remove();
    preview.remove();
  });
});
