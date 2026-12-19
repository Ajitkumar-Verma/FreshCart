// Renders deck.html to FreshCart-Presentation.pdf with the installed Microsoft Edge.
// Usage: node render-pdf.mjs <path to playwright-core index.mjs or package folder> [--slides <folder>]
// The optional --slides folder also receives one PNG per slide for a visual check.
import { createRequire } from 'node:module';
import { pathToFileURL, fileURLToPath } from 'node:url';
import path from 'node:path';
import fs from 'node:fs';

const here = path.dirname(fileURLToPath(import.meta.url));
const modulePath = process.argv[2];
if (!modulePath) {
  console.error('Pass the path of the playwright-core package folder as the first argument.');
  process.exit(1);
}
const require = createRequire(path.resolve(modulePath) + path.sep);
const { chromium } = require(path.resolve(modulePath));
const slidesIndex = process.argv.indexOf('--slides');
const slidesFolder = slidesIndex > 0 ? path.resolve(process.argv[slidesIndex + 1]) : null;

const browser = await chromium.launch({ channel: 'msedge', headless: true });
const page = await browser.newPage({ viewport: { width: 1280, height: 720 } });
await page.goto(pathToFileURL(path.join(here, 'deck.html')).href);
await page.waitForFunction(() => [...document.images].every((image) => image.complete && image.naturalWidth > 0));
const count = await page.locator('.slide').count();
if (slidesFolder) {
  fs.mkdirSync(slidesFolder, { recursive: true });
  for (let index = 0; index < count; index += 1) {
    await page.locator('.slide').nth(index).screenshot({ path: path.join(slidesFolder, `slide-${String(index + 1).padStart(2, '0')}.png`) });
  }
}
await page.pdf({ path: path.join(here, 'FreshCart-Presentation.pdf'), width: '1280px', height: '720px', printBackground: true, preferCSSPageSize: true });
console.log(`Slides: ${count}`);
await browser.close();
