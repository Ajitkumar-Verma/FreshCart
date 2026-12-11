import assert from "node:assert/strict";
import path from "node:path";
import { createRequire } from "node:module";
import { fileURLToPath, pathToFileURL } from "node:url";

const source = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const frontend = path.resolve(source, "../frontend");
const require = createRequire(path.join(frontend, "package.json"));
const { createServer } = await import(pathToFileURL(require.resolve("vite")).href);
const server = await createServer({ root: process.argv[2] ? path.resolve(process.argv[2]) : frontend, configFile: false, optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true }, appType: "custom" });
const values = new Map();
globalThis.window = new EventTarget();
Object.defineProperty(globalThis, "localStorage", { configurable: true, value: { getItem: (key) => values.get(key) ?? null, setItem: (key, value) => values.set(key, value), removeItem: (key) => values.delete(key) } });
const realFetch = globalThis.fetch;
const json = (data, status = 200) => new Response(JSON.stringify({ success: status < 400, data, message: status < 400 ? "OK" : "Order unavailable", code: status < 400 ? null : "not_found" }), { status, headers: { "Content-Type": "application/json" } });
try {
  const { httpClient, authStorage } = await server.ssrLoadModule("/src/apis/httpClient.js");
  let refreshes = 0;
  authStorage.write({ userId: "test", accessToken: "old", refreshToken: "old-refresh" });
  globalThis.fetch = async (url, options) => {
    if (url.endsWith("/api/auth/refresh")) {
      refreshes++;
      await new Promise((resolve) => setTimeout(resolve, 30));
      return json({ userId: "test", accessToken: "new", refreshToken: "new-refresh" });
    }
    if (options.headers.Authorization === "Bearer old") return json(null, 401);
    if (url.endsWith("/pdf")) return new Response("%PDF-test", { headers: { "Content-Type": "application/pdf" } });
    return json({ ok: true });
  };
  const [document, pdf] = await Promise.all([httpClient.get("/api/orders/test/invoice"), httpClient.getBlob("/api/orders/test/invoice/pdf")]);
  assert.equal(refreshes, 1, "Parallel page/PDF requests must share one refresh-token rotation");
  assert.equal(document.data.ok, true);
  assert.equal(await pdf.text(), "%PDF-test");
  globalThis.fetch = async () => json(null, 404);
  await assert.rejects(httpClient.getBlob("/api/orders/other/invoice/pdf"), (error) => error.status === 404 && error.message === "Order unavailable");
  globalThis.fetch = async (_url, options) => { assert.equal(options.headers.Authorization, undefined); return json({ message: "Generic recovery response" }); };
  const { accountApi } = await server.ssrLoadModule("/src/apis/accountApi.js");
  await accountApi.forgotPassword("buyer@example.test");
  let cleared = false;
  const unsubscribe = authStorage.subscribe((value) => { if (!value) cleared = true; });
  globalThis.fetch = async () => json(null, 401);
  await assert.rejects(httpClient.get("/api/account/profile"), (error) => error.status === 401);
  assert.equal(authStorage.read(), null);
  assert.equal(cleared, true, "Expired sessions must notify the app so protected screens disappear");
  unsubscribe();
  values.set("freshcart.auth", "broken-json");
  assert.equal(authStorage.read(), null);
  const { money, localDate } = await server.ssrLoadModule("/src/utils/format.js");
  assert.match(money(410, "INR"), /410/);
  assert.match(localDate(), /^\d{4}-\d{2}-\d{2}$/);
  console.log("PASS: single refresh for parallel requests, authenticated PDF blobs, JSON download errors, anonymous recovery, session-expiry UI events, malformed storage and formatting.");
} finally {
  globalThis.fetch = realFetch;
  await server.close();
}
