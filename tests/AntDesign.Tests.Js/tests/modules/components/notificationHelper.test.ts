import { expect } from "chai";
import "../../domInit";
import { notificationHelper } from "../../../../../components/core/JsInterop/modules/components/notificationHelper";

describe("notificationHelper", () => {
  const createList = (heights: number[]) => {
    const list = document.createElement("div");
    list.className = "ant-notification ant-notification-list ant-notification-topRight ant-notification-stack";
    const content = document.createElement("div");
    content.className = "ant-notification-list-content";
    list.appendChild(content);
    heights.forEach((height, position) => {
      const notice = document.createElement("div");
      notice.dataset.notificationIndex = String(heights.length - position - 1);
      notice.getBoundingClientRect = () => ({ height, width: 360 } as DOMRect);
      content.appendChild(notice);
    });
    document.body.appendChild(list);
    content.style.rowGap = "8px";
    return { list, content };
  };

  afterEach(() => {
    document.body.querySelectorAll(".ant-notification").forEach(node => node.remove());
  });

  it("calculates newest-first collapsed offsets and clips total content height to the threshold", () => {
    const { list, content } = createList([40, 30, 20]);

    notificationHelper.updateStackPosition(".ant-notification", true, 2, 8, false);

    const notices = Array.from(list.querySelectorAll<HTMLElement>("[data-notification-index]"));
    expect(notices.map(notice => notice.style.getPropertyValue("--notification-y"))).to.deep.equal(["-4px", "-2px", "0px"]);
    expect(content.style.height).to.equal("28px");
    expect(content.style.getPropertyValue("--top-notificiation-height")).to.equal("20px");
    expect(content.style.getPropertyValue("--top-notificiation-width")).to.equal("360px");
  });

  it("uses normal gaps while expanded and clears stack measurements when disabled", () => {
    const { list, content } = createList([40, 30, 20]);
    notificationHelper.updateStackPosition(".ant-notification", true, 2, 8, true);
    const notices = Array.from(list.querySelectorAll<HTMLElement>("[data-notification-index]"));
    expect(notices.map(notice => notice.style.getPropertyValue("--notification-y"))).to.deep.equal(["66px", "28px", "0px"]);
    expect(content.style.height).to.equal("106px");

    notificationHelper.updateStackPosition(".ant-notification", false, 2, 8, false);
    expect(content.style.height).to.equal("");
    expect(notices.every(notice => notice.style.getPropertyValue("--notification-y") === "")).to.equal(true);
  });
});
