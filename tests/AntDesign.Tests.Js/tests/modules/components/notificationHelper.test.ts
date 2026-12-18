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
      Object.defineProperty(notice, "offsetHeight", { configurable: true, get: () => height });
      Object.defineProperty(notice, "offsetWidth", { configurable: true, get: () => 360 });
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
    list.querySelectorAll<HTMLElement>("[data-notification-index]").forEach(notice => {
      const height = notice.offsetHeight;
      notice.getBoundingClientRect = () => ({ height: height * 0.82, width: 295 } as DOMRect);
    });

    notificationHelper.updateStackPosition(".ant-notification", true, 2, 8, false);

    const notices = Array.from(list.querySelectorAll<HTMLElement>("[data-notification-index]"));
    const positions = notices.map(notice => Number.parseFloat(notice.style.getPropertyValue("--notification-y")));
    expect(positions[0]).to.be.closeTo(-0.4, 0.001);
    expect(positions[1]).to.be.closeTo(-0.2, 0.001);
    expect(positions[2]).to.equal(0);
    expect(content.style.height).to.equal("24.4px");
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

  it("keeps expanded gaps steady while notice transforms animate", () => {
    const { list, content } = createList([40, 30, 20]);
    const notices = Array.from(list.querySelectorAll<HTMLElement>("[data-notification-index]"));
    notificationHelper.updateStackPosition(".ant-notification", true, 2, 8, false);
    notificationHelper.updateStackPosition(".ant-notification", true, 2, 8, true);

    const notice = notices[2];
    const originalRect = notice.getBoundingClientRect;
    notice.getBoundingClientRect = () => ({ height: 10, width: 360 } as DOMRect);
    const originalRaf = window.requestAnimationFrame;
    const originalGlobalRaf = globalThis.requestAnimationFrame;
    const frames: FrameRequestCallback[] = [];
    const queueFrame = (callback: FrameRequestCallback) => { frames.push(callback); return frames.length; };
    window.requestAnimationFrame = queueFrame;
    globalThis.requestAnimationFrame = queueFrame;
    try {
      const transitionRun = new window.Event("transitionrun", { bubbles: true });
      Object.defineProperty(transitionRun, "propertyName", { value: "transform" });
      notice.dispatchEvent(transitionRun);
      expect(frames).to.have.length(1);
      frames.shift()!(16);
      expect(notices[1].style.getPropertyValue("--notification-y")).to.equal("18px");
      expect(content.style.height).to.equal("96px");

      const transitionEnd = new window.Event("transitionend", { bubbles: true });
      Object.defineProperty(transitionEnd, "propertyName", { value: "transform" });
      notice.dispatchEvent(transitionEnd);
      expect(notices[1].style.getPropertyValue("--notification-y")).to.equal("18px");
      expect(frames).to.have.length(1);
      frames.shift()!(32);
      expect(frames).to.have.length(0);
    }
    finally {
      notice.getBoundingClientRect = originalRect;
      window.requestAnimationFrame = originalRaf;
      globalThis.requestAnimationFrame = originalGlobalRaf;
    }
  });
});
