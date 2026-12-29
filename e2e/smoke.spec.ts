import { test, expect } from "@playwright/test";

test("home page loads", async ({ page }) => {
  await page.goto("/en");
  await expect(page).toHaveTitle(/Ethiopian Legal Assistance/);
});

test("language switcher changes locale", async ({ page }) => {
  await page.goto("/en");
  await page.getByRole("button", { name: "አማርኛ" }).click();
  await expect(page).toHaveURL(/\/am/);
});