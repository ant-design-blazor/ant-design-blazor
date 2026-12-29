const { defineConfig, devices } = require("@playwright/test");

module.exports = defineConfig({
  testDir: "./tests/e2e",
  reporter: "list",
  workers: 1,
  use: {
    baseURL: "http://127.0.0.1:5187",
    ...devices["Desktop Chrome"],
  },
  webServer: {
    command:
      process.env.PLAYWRIGHT_TEST_NO_BUILD === "1"
        ? "dotnet run --no-build --project site/AntDesign.Docs.Server --no-launch-profile --urls http://127.0.0.1:5187"
        : "dotnet run --project site/AntDesign.Docs.Server --no-launch-profile --urls http://127.0.0.1:5187",
    url: "http://127.0.0.1:5187",
    env: { ASPNETCORE_ENVIRONMENT: "Development" },
    reuseExistingServer: !process.env.CI,
    timeout: 180_000,
  },
});
