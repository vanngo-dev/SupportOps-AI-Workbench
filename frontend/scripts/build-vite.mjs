import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { build } from "vite";

const projectRoot = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const tempRoot = path.join(projectRoot, ".vite-tmp");
const tempSrc = path.join(tempRoot, "src");
const tempVendor = path.join(tempRoot, "vendor");
const distVendor = path.join(projectRoot, "dist", "vendor");

function copyDirectory(source, destination) {
  if (!fs.existsSync(source)) {
    return;
  }

  fs.mkdirSync(destination, { recursive: true });

  for (const entry of fs.readdirSync(source, { withFileTypes: true })) {
    const sourcePath = path.join(source, entry.name);
    const destinationPath = path.join(destination, entry.name);

    if (entry.isDirectory()) {
      copyDirectory(sourcePath, destinationPath);
    } else {
      fs.copyFileSync(sourcePath, destinationPath);
    }
  }
}

fs.mkdirSync(tempRoot, { recursive: true });
copyDirectory(path.join(projectRoot, "src", "styles"), path.join(tempSrc, "styles"));
fs.mkdirSync(tempVendor, { recursive: true });
fs.copyFileSync(
  path.join(projectRoot, "node_modules/react/umd/react.production.min.js"),
  path.join(tempVendor, "react.production.min.js")
);
fs.copyFileSync(
  path.join(projectRoot, "node_modules/react-dom/umd/react-dom.production.min.js"),
  path.join(tempVendor, "react-dom.production.min.js")
);

const supportOpsClientPath = path.join(tempSrc, "api", "supportOpsClient.js");
if (fs.existsSync(supportOpsClientPath)) {
  const clientSource = fs
    .readFileSync(supportOpsClientPath, "utf8")
    .replaceAll("import.meta.env.VITE_SUPPORTOPS_API_BASE_URL", "undefined");

  fs.writeFileSync(supportOpsClientPath, clientSource);
}

const indexHtml = fs
  .readFileSync(path.join(projectRoot, "index.html"), "utf8")
  .replace("/src/main.tsx", "/src/main.js");

fs.writeFileSync(path.join(tempRoot, "index.html"), indexHtml);

fs.writeFileSync(
  path.join(tempRoot, "react-shim.js"),
  [
    "const React = window.React;",
    "export const StrictMode = React.StrictMode;",
    "export const useEffect = React.useEffect;",
    "export const useState = React.useState;",
    "export default React;"
  ].join("\n")
);

fs.writeFileSync(
  path.join(tempRoot, "jsx-runtime-shim.js"),
  [
    "const React = window.React;",
    "export const Fragment = React.Fragment;",
    "export function jsx(type, props, key) {",
    "  return React.createElement(type, key === undefined ? props : { ...props, key });",
    "}",
    "export const jsxs = jsx;"
  ].join("\n")
);

fs.writeFileSync(
  path.join(tempRoot, "react-dom-client.js"),
  [
    "const ReactDOM = window.ReactDOM;",
    "export const createRoot = ReactDOM.createRoot;",
    "export const hydrateRoot = ReactDOM.hydrateRoot;",
    "export default { createRoot, hydrateRoot };"
  ].join("\n")
);

await build({
  configFile: false,
  root: tempRoot,
  resolve: {
    alias: [
      { find: /^react$/, replacement: path.join(tempRoot, "react-shim.js") },
      { find: /^react\/jsx-runtime$/, replacement: path.join(tempRoot, "jsx-runtime-shim.js") },
      { find: /^react-dom\/client$/, replacement: path.join(tempRoot, "react-dom-client.js") }
    ],
    preserveSymlinks: true
  },
  build: {
    emptyOutDir: true,
    minify: false,
    target: "esnext",
    outDir: path.join(projectRoot, "dist")
  }
});

fs.mkdirSync(distVendor, { recursive: true });
fs.copyFileSync(path.join(tempVendor, "react.production.min.js"), path.join(distVendor, "react.production.min.js"));
fs.copyFileSync(
  path.join(tempVendor, "react-dom.production.min.js"),
  path.join(distVendor, "react-dom.production.min.js")
);

const distIndexPath = path.join(projectRoot, "dist", "index.html");
const distIndexHtml = fs
  .readFileSync(distIndexPath, "utf8")
  .replace(
    "<script type=\"module\"",
    [
      "<script src=\"/vendor/react.production.min.js\"></script>",
      "    <script src=\"/vendor/react-dom.production.min.js\"></script>",
      "    <script type=\"module\""
    ].join("\n")
  );

fs.writeFileSync(distIndexPath, distIndexHtml);
