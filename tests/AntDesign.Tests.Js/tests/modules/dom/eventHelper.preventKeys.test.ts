import { eventHelper } from "../../../../../components/core/JsInterop/modules/dom/eventHelper";
import { expect } from "chai";
import { JSDOM } from "jsdom";

describe("eventHelper.addPreventKeys", () => {
  it("prevents only configured keys while the overlay is visible", () => {
    const jsdom = new JSDOM("<!doctype html><html><body></body></html>");
    (globalThis as any).document = jsdom.window.document;
    (globalThis as any).KeyboardEvent = jsdom.window.KeyboardEvent;
    const wrapper = document.createElement("div");
    const input = document.createElement("input");
    wrapper.appendChild(input);
    document.body.appendChild(wrapper);
    wrapper.setAttribute("data-ant-overlay-visible", "false");
    eventHelper.addPreventKeys(wrapper, ["ArrowDown", "Enter"], true);

    const closedArrow = new KeyboardEvent("keydown", { key: "ArrowDown", bubbles: true, cancelable: true });
    input.dispatchEvent(closedArrow);
    expect(closedArrow.defaultPrevented).to.equal(false);

    wrapper.setAttribute("data-ant-overlay-visible", "true");
    const openArrow = new KeyboardEvent("keydown", { key: "ArrowDown", bubbles: true, cancelable: true });
    input.dispatchEvent(openArrow);
    expect(openArrow.defaultPrevented).to.equal(true);

    const openCharacter = new KeyboardEvent("keydown", { key: "a", bubbles: true, cancelable: true });
    input.dispatchEvent(openCharacter);
    expect(openCharacter.defaultPrevented).to.equal(false);

    eventHelper.removePreventKeys(wrapper);
    const afterRemoval = new KeyboardEvent("keydown", { key: "Enter", bubbles: true, cancelable: true });
    input.dispatchEvent(afterRemoval);
    expect(afterRemoval.defaultPrevented).to.equal(false);
    wrapper.remove();
  });
});
