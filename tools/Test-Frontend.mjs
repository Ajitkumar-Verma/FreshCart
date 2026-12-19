import assert from "node:assert/strict";
import fs from "node:fs";
import path from "node:path";
import { createRequire } from "node:module";
import { fileURLToPath, pathToFileURL } from "node:url";

const source = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const frontend = path.resolve(source, "FreshCart-UI");
const require = createRequire(path.join(frontend, "package.json"));
const { createServer } = await import(pathToFileURL(require.resolve("vite")).href);
const server = await createServer({ root: process.argv[2] ? path.resolve(process.argv[2]) : frontend, configFile: false, optimizeDeps: { noDiscovery: true, entries: [] }, server: { middlewareMode: true }, appType: "custom" });
/** Static checks over FreshCart-UI/src: translations, dialogs, dropdowns and dates. */
function sourceFiles(directory, extensions) {
  return fs.readdirSync(directory, { withFileTypes: true }).flatMap((entry) => {
    const full = path.join(directory, entry.name);
    if (entry.isDirectory()) return sourceFiles(full, extensions);
    return extensions.some((extension) => entry.name.endsWith(extension)) ? [full] : [];
  });
}
function staticChecks() {
  const src = path.join(frontend, "src");
  const relative = (file) => path.relative(src, file).replaceAll("\\", "/");
  const catalogs = Object.fromEntries(
    fs.readdirSync(path.join(src, "translations")).filter((name) => name.endsWith(".json")).map((name) => [name.replace(".json", ""), JSON.parse(fs.readFileSync(path.join(src, "translations", name), "utf8"))]),
  );
  const english = catalogs.en;
  assert.ok(english, "translations/en.json is the reference catalog");
  const placeholders = (text) => [...String(text).matchAll(/\{(\w+)\}/g)].map((match) => match[1]).sort().join(",");
  const registered = fs.readFileSync(path.join(src, "translations", "index.js"), "utf8");
  for (const [language, catalog] of Object.entries(catalogs)) {
    if (language === "en") continue;
    const missing = Object.keys(english).filter((key) => !(key in catalog));
    const extra = Object.keys(catalog).filter((key) => !(key in english));
    assert.deepEqual(missing, [], `${language}.json is missing keys from en.json: ${missing.slice(0, 5).join(", ")}`);
    assert.deepEqual(extra, [], `${language}.json has keys that en.json lacks: ${extra.slice(0, 5).join(", ")}`);
    const changed = Object.keys(english).filter((key) => placeholders(english[key]) !== placeholders(catalog[key]));
    assert.deepEqual(changed, [], `${language}.json changes the {placeholders} of: ${changed.slice(0, 5).join(", ")}`);
    assert.ok(new RegExp(`from "\\./${language}\\.json"`).test(registered), `translations/index.js must import ${language}.json`);
  }
  for (const [language, catalog] of Object.entries(catalogs))
    assert.deepEqual(Object.entries(catalog).filter(([, value]) => typeof value !== "string" || !value.trim()).map(([key]) => key), [], `${language}.json has empty or non-text values`);

  const files = sourceFiles(src, [".js", ".jsx"]).filter((file) => !relative(file).startsWith("translations/"));
  const problems = [];
  const keys = Object.keys(english);
  for (const file of files) {
    const name = relative(file);
    const text = fs.readFileSync(file, "utf8");
    const lines = text.split(/\r?\n/);
    lines.forEach((line, index) => {
      const at = `${name}:${index + 1}`;
      if (/^\s*(\/\/|\*)/.test(line)) return;
      if (/\b(window\.)?confirm\(/.test(line) && !/onConfirm|isConfirm|\.confirm\w/.test(line)) problems.push(`${at} uses confirm(); open a ConfirmDialog`);
      if (/(^|[^\w.])(window\.)?alert\(/.test(line)) problems.push(`${at} uses alert(); use a toast or an Alert`);
      if (/<select[\s>]|<datalist[\s>]/.test(line) && name !== "components/Select.jsx") problems.push(`${at} uses a native select or datalist; use components/Select`);
      if (/type=["'](date|datetime-local|time)["']/.test(line) && !/<(DatePicker|DateTimePicker)\b/.test(line) && !["components/DatePicker.jsx", "components/DateTimePicker.jsx"].includes(name)) problems.push(`${at} uses a native date input; use DatePicker or DateTimePicker`);
    });
    for (const match of text.matchAll(/\btranslate\(\s*(["'`])([^"'`$]+)\1\s*([,)+])/g)) {
      const line = text.slice(0, match.index).split("\n").length;
      if (match[3] === "+") {
        if (!keys.some((key) => key.startsWith(match[2]))) problems.push(`${name}:${line} translate("${match[2]}" + ...) matches no key in en.json`);
      } else if (!(match[2] in english)) problems.push(`${name}:${line} translate("${match[2]}") is not in en.json`);
    }
    for (const match of text.matchAll(/\btranslate\(\s*`([^`$]*)\$\{/g)) {
      const line = text.slice(0, match.index).split("\n").length;
      if (!keys.some((key) => key.startsWith(match[1]))) problems.push(`${name}:${line} translate(\`${match[1]}\${...}\`) matches no key in en.json`);
    }
  }
  const detailLabels = ["config/detailFields.js", ...fs.readdirSync(path.join(src, "pages/management")).filter((file) => file.endsWith(".jsx")).map((file) => "pages/management/" + file)];
  for (const name of detailLabels) {
    for (const match of fs.readFileSync(path.join(src, name), "utf8").matchAll(/\{ label: "([A-Za-z ]+)", value:/g)) {
      const key = "mgmt.field." + match[1].toLowerCase().replace(/[^a-z0-9]+/g, "_");
      if (!(key in english)) problems.push(`${name} detail label "${match[1]}" needs the translation ${key}`);
    }
  }
  assert.deepEqual(problems, [], "Frontend static checks failed:\n" + problems.join("\n"));
  return { languages: Object.keys(catalogs), keys: keys.length, files: files.length };
}
const values = new Map();
globalThis.window = new EventTarget();
Object.defineProperty(globalThis, "localStorage", { configurable: true, value: { getItem: (key) => values.get(key) ?? null, setItem: (key, value) => values.set(key, value), removeItem: (key) => values.delete(key) } });
const realFetch = globalThis.fetch;
const json = (data, status = 200) => new Response(JSON.stringify({ success: status < 400, data, message: status < 400 ? "OK" : "Order unavailable", code: status < 400 ? null : "not_found" }), { status, headers: { "Content-Type": "application/json" } });
try {
  const { httpClient, authStorage } = await server.ssrLoadModule("/src/api/httpClient.js");
  let refreshes = 0;
  authStorage.write({ userId: "test", accessToken: "old", refreshToken: "old-refresh" });
  globalThis.fetch = async (url, options) => {
    if (url.endsWith("/api/auth/refresh")) {
      refreshes++;
      await new Promise((resolve) => setTimeout(resolve, 30));
      return json({ userId: "test", accessToken: "new", refreshToken: "new-refresh" });
    }
    if (options.headers.Authorization === "Bearer old") return json(null, 401);
    if (url.endsWith("/pdf")) return json({ fileName: "FC-test.pdf", contentType: "application/pdf", size: 9, contentBase64: Buffer.from("%PDF-test").toString("base64") });
    return json({ ok: true });
  };
  const [document, pdf] = await Promise.all([httpClient.get("/api/orders/test/invoice"), httpClient.get("/api/orders/test/invoice/pdf")]);
  assert.equal(refreshes, 1, "Parallel page/PDF requests must share one refresh-token rotation");
  assert.equal(document.data.ok, true);
  assert.equal(pdf.data.fileName, "FC-test.pdf");
  assert.equal(pdf.data.contentType, "application/pdf");
  const pdfFiles = await server.ssrLoadModule("/src/utils/fileContent.js");
  assert.equal(Buffer.from(pdfFiles.base64ToBytes(pdf.data.contentBase64)).toString(), "%PDF-test", "Base64 PDF content must round-trip");
  assert.equal(await pdfFiles.fileToBlob(pdf.data).text(), "%PDF-test");
  assert.equal(pdfFiles.fileToBlob(pdf.data).type, "application/pdf");
  globalThis.fetch = async () => json(null, 404);
  await assert.rejects(httpClient.get("/api/orders/other/invoice/pdf"), (error) => error.status === 404 && error.message === "Order unavailable");
  globalThis.fetch = async (_url, options) => { assert.equal(options.headers.Authorization, undefined); return json({ message: "Generic recovery response" }); };
  const { accountApi } = await server.ssrLoadModule("/src/api/accountApi.js");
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
  globalThis.FileReader = class { readAsDataURL(file) { file.arrayBuffer().then((buffer) => { this.result = "data:" + file.type + ";base64," + Buffer.from(buffer).toString("base64"); this.onload(); }, (error) => { this.error = error; this.onerror(); }); } };
  const { fileToUpload, base64ToBytes, fileToBlob } = await server.ssrLoadModule("/src/utils/fileContent.js");
  const picture = new Blob([Uint8Array.from([137, 80, 78, 71])], { type: "image/png" });
  picture.name = "avatar.png";
  const upload = await fileToUpload(picture);
  assert.deepEqual(upload, { fileName: "avatar.png", contentType: "image/png", contentBase64: "iVBORw==" });
  assert.deepEqual([...base64ToBytes(upload.contentBase64)], [137, 80, 78, 71]);
  assert.equal(fileToBlob({ contentBase64: "JVBERi0=", contentType: "application/pdf" }).type, "application/pdf");
  authStorage.write({ userId: "test", accessToken: "token", refreshToken: "refresh" });
  const sent = [];
  globalThis.fetch = async (url, options) => {
    sent.push({ url, method: options.method || "GET", type: options.headers["Content-Type"], body: options.body });
    return json({ fileName: "report.csv", contentType: "text/csv; charset=utf-8", size: 3, contentBase64: "YSxi" });
  };
  const { profileApi } = await server.ssrLoadModule("/src/api/profileApi.js");
  const { operationsApi } = await server.ssrLoadModule("/src/api/operationsApi.js");
  const { allApi } = await server.ssrLoadModule("/src/api/allApi.js");
  const { qualityApi } = await server.ssrLoadModule("/src/api/qualityApi.js");
  await profileApi.uploadPicture(picture);
  await allApi.support.attach("case", "message", picture);
  await qualityApi.attach("case", "message", picture);
  await allApi.images.upload("product", { file: picture, altText: "Fresh", sortOrder: 2 });
  assert.equal(sent.length, 4);
  for (const call of sent) {
    assert.equal(call.method, "POST");
    assert.equal(call.type, "application/json", "Uploads must be JSON bodies, not multipart forms: " + call.url);
    assert.equal(typeof call.body, "string");
    assert.equal(JSON.parse(call.body).contentBase64, "iVBORw==");
  }
  assert.deepEqual({ ...JSON.parse(sent[3].body), contentBase64: "" }, { fileName: "avatar.png", contentType: "image/png", contentBase64: "", altText: "Fresh", sortOrder: 2 });
  for (const result of [await operationsApi.export("shop", "2025-01-01", "2025-01-31"), await allApi.support.download("case", "attachment"), await profileApi.picture()]) {
    assert.equal(result.data.fileName, "report.csv", "Downloads arrive as JSON files");
    assert.equal(new TextDecoder().decode(base64ToBytes(result.data.contentBase64)), "a,b");
  }
  assert.ok(sent.slice(4).every((call) => call.method === "GET" && call.type === undefined));
  const statics = staticChecks();
  console.log(`PASS (static): ${statics.languages.join("/")} catalogs share ${statics.keys} keys, ${statics.files} source files have no confirm(), alert(), native select or date input and every translate() key exists.`);
  console.log("PASS: single refresh for parallel requests, authenticated Base64 PDF files, Base64 JSON file uploads and downloads, JSON download errors, anonymous recovery, session-expiry UI events, malformed storage and formatting.");
} finally {
  globalThis.fetch = realFetch;
  await server.close();
}
