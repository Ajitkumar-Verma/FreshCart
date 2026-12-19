import path from "node:path";
import { createRequire } from "node:module";
import { fileURLToPath, pathToFileURL } from "node:url";

const source = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const frontend = path.resolve(source, "FreshCart-UI");
const require = createRequire(path.join(frontend, "package.json"));
const { build } = await import(pathToFileURL(require.resolve("vite")).href);
const react = require("@vitejs/plugin-react");
const root = process.argv[2] ? path.resolve(process.argv[2]) : frontend;
await build({
  root,
  configFile: false,
  plugins: [react()],
  resolve: { alias: { react: path.join(frontend, "node_modules/react"), "react-dom": path.join(frontend, "node_modules/react-dom") } },
  build: { outDir: path.join(source, "FreshCart-API/API/FreshCart.Api/obj/FrontendBuild"), emptyOutDir: true },
});
