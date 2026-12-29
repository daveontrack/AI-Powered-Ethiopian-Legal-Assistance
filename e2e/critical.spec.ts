import { test, expect } from "@playwright/test";

test("sign in as lawyer redirects to workspace", async ({ page }) => {
  await page.goto("/en/auth/sign-in");
  await page.locator("#email").fill("lawyer@example.com");
  await page.locator("#password").fill("password123456");
  await page.locator("#password").press("Enter");
  await expect(page).toHaveURL(/\/en\/lawyer/, { timeout: 10000 });
});

test("pending lawyer redirects to pending verification", async ({ page }) => {
  await page.goto("/en/auth/sign-in");
  await page.locator("#email").fill("pending@example.com");
  await page.locator("#password").fill("password123456");
  await page.locator("#password").press("Enter");
  await expect(page).toHaveURL(/pending-verification/, { timeout: 10000 });
});

test("public chat page shows disclaimer after sign in", async ({ page }) => {
  await page.goto("/en/auth/sign-in");
  await page.locator("#email").fill("public@example.com");
  await page.locator("#password").fill("password123456");
  await page.locator("#password").press("Enter");
  await page.goto("/en/public-chat");
  await expect(page.getByText(/general legal information, not legal advice/i)).toBeVisible();
});

test("admin page loads for admin", async ({ page }) => {
  await page.goto("/en/auth/sign-in");
  await page.locator("#email").fill("admin@example.com");
  await page.locator("#password").fill("password123456");
  await page.locator("#password").press("Enter");
  await expect(page).toHaveURL(/\/en\/admin/, { timeout: 10000 });
});