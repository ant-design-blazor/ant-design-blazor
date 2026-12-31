import { enableDraggable, disableDraggable, resetModalPosition } from "../../../../../components/core/JsInterop/modules/dom/dragHelper";
import { expect } from "chai";
import { addElementToBody, Guid } from "../../domInit";

describe("dragHelper", () => {
  it("should keep the current style when the position of a dragged modal is reset", () => {
    const id = Guid.randomId();
    const container = addElementToBody(`<div id="${id}" style="width:520px"><div></div></div>`);
    const trigger = container.firstElementChild as HTMLElement;
    enableDraggable(trigger, container);
    trigger.dispatchEvent(new window.MouseEvent("mousedown"));
    container.style.translate = "80px 100px";

    // Blazor writes the new width while the modal is open
    container.setAttribute("style", "width:900px");
    disableDraggable(trigger);
    resetModalPosition(trigger);

    expect(container.style.width).to.equal("900px");
    expect(container.style.translate).to.equal("");
  });
});
