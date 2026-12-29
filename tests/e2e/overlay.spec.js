const { test, expect } = require("@playwright/test");

const examples = [
  {
    name: "Popover",
    demo: "popover",
    anchor: "triggertype",
    trigger: "Click me",
    popup: ".ant-popover",
    content: "Content",
    action: "click",
  },
  {
    name: "Tooltip",
    demo: "tooltip",
    anchor: "basic",
    trigger: "Tooltip will show on mouse enter.",
    popup: ".ant-tooltip",
    content: "prompt text",
    action: "hover",
  },
  {
    name: "Dropdown",
    demo: "dropdown",
    anchor: "basic",
    trigger: "Hover me",
    popup: ".ant-dropdown",
    content: "1st menu item",
    action: "click",
  },
  {
    name: "Popconfirm",
    demo: "popconfirm",
    anchor: "basic",
    trigger: "Delete",
    popup: ".ant-popover",
    content: "Are you sure delete this task?",
    action: "click",
  },
];

for (const example of examples) {
  test(`${example.name} opens its overlay and stays within the viewport`, async ({
    page,
  }) => {
    await page.goto("/zh-CN/components/" + example.demo + "#components-" + example.demo + "-demo-" + example.anchor);

    const trigger = page.getByText(example.trigger, { exact: true }).first();
    await expect(trigger).toBeVisible();
    await trigger[example.action]({ force: true });

    const popup = page.locator(example.popup + ":visible").filter({
      hasText: example.content,
    });
    await expect(popup).toBeVisible({ timeout: 15000 });

    const bounds = await popup.boundingBox();
    const viewport = page.viewportSize();
    expect(bounds).not.toBeNull();
    expect(bounds.x).toBeGreaterThanOrEqual(-1);
    expect(bounds.y).toBeGreaterThanOrEqual(-1);
    expect(bounds.x + bounds.width).toBeLessThanOrEqual(viewport.width + 1);
    expect(bounds.y + bounds.height).toBeLessThanOrEqual(viewport.height + 1);
  });
}
