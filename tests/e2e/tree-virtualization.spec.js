const { test, expect } = require("@playwright/test");

test("Tree mounts only visible rows and can scroll to the last node", async ({
  page,
}) => {
  await page.goto(
    "/zh-CN/components/tree#components-tree-demo-virtual-scroll",
  );

  const tree = page.locator("#components-tree-demo-virtual-scroll .ant-tree");
  await expect(tree).toBeVisible();

  const totalNodes = Number(await tree.getAttribute("data-node-count"));
  const rows = tree.locator(".ant-tree-treenode");
  await expect(rows.first()).toBeVisible();
  const renderedRows = await rows.count();

  expect(totalNodes).toBeGreaterThan(0);
  expect(renderedRows).toBeGreaterThan(0);
  expect(renderedRows).toBeLessThan(totalNodes);

  await tree.evaluate((element) => {
    element.scrollTop = element.scrollHeight;
  });

  await expect(
    tree.getByText("Leaf 100-10-10", { exact: true }),
  ).toBeVisible();
  expect(await rows.count()).toBeLessThan(totalNodes);
});
