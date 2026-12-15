import { mkdir, readFile, readdir, writeFile } from 'node:fs/promises';
import { existsSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { spawnSync } from 'node:child_process';
import { createArtifact, createBaseline, sha256, writeBaseline } from './baseline.mjs';
import { loadReactPreview } from './react-preview-runtime.mjs';

const COMPONENT_ALIASES = {
  'back-top': 'FloatButton',
  'qr-code': 'QRCode',
  qrcode: 'QRCode',
  message: 'message',
  notification: 'notification',
};

function pascalCase(value) {
  return String(value).split(/[-_\s]+/).filter(Boolean)
    .map((part) => part[0].toUpperCase() + part.slice(1)).join('');
}

function git(root, args) {
  const result = spawnSync('git', ['-C', root, ...args], { encoding: 'utf8' });
  if (result.status !== 0) throw new Error(result.stderr.trim() || `git ${args.join(' ')} failed`);
  return result.stdout.trim();
}

async function discoverComponents(root, antd) {
  const entries = await readdir(join(root, 'components'), { withFileTypes: true });
  const exports = new Set(Object.keys(antd));
  const components = [];
  for (const entry of entries) {
    if (!entry.isDirectory() || entry.name.startsWith('_')) continue;
    if (!existsSync(join(root, 'components', entry.name, 'style', 'index.ts'))) continue;
    const exportName = COMPONENT_ALIASES[entry.name] ?? pascalCase(entry.name);
    components.push({
      directory: entry.name,
      exportName,
      available: exports.has(exportName) || ['message', 'notification'].includes(exportName),
    });
  }
  return components.sort((left, right) => left.directory.localeCompare(right.directory));
}

function discoverDocsThemeModes() {
  return [
    { key: 'light-compact', algorithm: ['defaultAlgorithm', 'compactAlgorithm'], token: {}, components: {} },
    { key: 'dark-compact', algorithm: ['darkAlgorithm', 'compactAlgorithm'], token: {}, components: {} },
  ];
}

function renderCss(runtime, theme, includes) {
  const algorithmNames = Array.isArray(theme.algorithm) ? theme.algorithm : [theme.algorithm];
  const algorithm = algorithmNames.map((name) => runtime.algorithms[name]);
  // React falls back to useId() when cssVar.key is omitted. That makes the
  // extracted selector vary with the render tree (for example css-var-_R_0_).
  // Keep the React extraction deterministic, then normalize this internal key
  // to the Blazor theme ancestor at the artifact boundary below.
  const themeConfig = {
    hashed: false,
    cssVar: { key: 'css-var-root' },
    algorithm,
    token: theme.token,
    components: theme.components,
  };
  return runtime.extractStyle({
    includes,
    antdInstance: runtime.antd,
    customTheme: (node) => runtime.React.createElement(runtime.antd.ConfigProvider, { theme: themeConfig }, node),
  });
}

// React's static extractor uses an internal css-in-js scope such as
// `css-var-_R_0_`. That identifier is an implementation detail of the React
// render process and is not a portable Blazor contract. The Blazor runtime
// provides the stable `.ant-theme` ancestor through ConfigProvider instead.
// Keep the React baseline untouched for exact upstream comparisons, but
// normalize the CSS artifact that is shipped to the Blazor application.
export function normalizeBlazorThemeScope(css) {
  return css
    .replace(/\.css-var-root\.(?=ant-)/g, '.ant-theme .')
    .replace(/\.css-var-root/g, '.ant-theme')
    .replace(/\.css-var-_R_[A-Za-z0-9]+_\.(?=ant-)/g, '.ant-theme .')
    .replace(/\.css-var-_R_[A-Za-z0-9]+_/g, '.ant-theme');
}

const generator = {
  name: 'ant-design-styles',
  version: '1.0.0',
  engine: '@ant-design/static-style-extract',
  cssInJs: '@ant-design/cssinjs',
};

async function getGeneratorMetadata(root) {
  const getVersion = async (name) => {
    const packageJsonPath = join(root, 'node_modules', ...name.split('/'), 'package.json');
    const packageJson = JSON.parse(await readFile(packageJsonPath, 'utf8'));
    return packageJson.version;
  };

  return {
    ...generator,
    engineVersion: await getVersion(generator.engine),
    cssInJsVersion: await getVersion(generator.cssInJs),
  };
}

// Publish the same normalized sheets in a full parity audit or an ordinary
// sync. A sync only needs one render per theme, not every component fixture.
export async function publishThemeCss(runtime, upstream, destination, fullCss = new Map(), generatorMetadata = generator) {
  const docsModes = discoverDocsThemeModes();
  const sheets = new Map();
  for (const theme of [...runtime.themes, ...docsModes]) {
    const css = normalizeBlazorThemeScope(fullCss.get(theme.key) ?? renderCss(runtime, theme));
    if (!css.includes('.ant-theme') || !css.includes('.ant-select')) throw new Error('Incomplete CSS for ' + theme.key);
    sheets.set(theme.key, css);
  }
  await mkdir(destination, { recursive: true });
  for (const [key, css] of sheets) await writeFile(join(destination, key + '.css'), css);
  const themes = runtime.themes.map(({ key }) => ({
    key, path: 'css/antd-v6/' + key + '.css', sha256: sha256(sheets.get(key)), bytes: Buffer.byteLength(sheets.get(key)),
  }));
  const modes = docsModes.map(({ key }) => ({ key, file: key + '.css', sha256: sha256(sheets.get(key)) }));
  const manifest = { schemaVersion: 1, phase: 1, source: { ...upstream, generator: generatorMetadata }, themes };
  await writeFile(join(destination, 'manifest.json'), JSON.stringify(manifest, null, 2) + '\n');
  await writeFile(join(destination, 'docs-theme-modes.manifest.json'),
    JSON.stringify({ upstream, generator: generatorMetadata, scope: 'ant-theme', modes }, null, 2) + '\n');
}

export async function generateAntDesignStyles({ antdPath, output, docsThemeOutput }) {
  const root = resolve(antdPath);
  const target = resolve(output);
  const packageJson = JSON.parse(await readFile(join(root, 'package.json'), 'utf8'));
  if (packageJson.name !== 'antd') throw new Error(`expected package name "antd", got "${packageJson.name ?? ''}"`);
  const generatorMetadata = await getGeneratorMetadata(root);
  const runtime = loadReactPreview(root);
  const components = await discoverComponents(root, runtime.antd);
  const { themes } = runtime;
  const docsThemeModes = discoverDocsThemeModes();
  const available = components.filter((component) => component.available);
  const unsupported = components.filter((component) => !component.available).map((component) => component.directory);
  const revision = git(root, ['rev-parse', 'HEAD']);
  const artifacts = [];
  const cssById = new Map();
  const themeFullCss = new Map();

  for (const theme of [...themes, ...docsThemeModes]) {
    for (const component of available) {
      const css = renderCss(runtime, theme, [component.exportName]);
      const fileName = `${component.directory}.${theme.key}.css`;
      const id = `${component.directory}.${theme.key}.static`;
      const artifact = createArtifact({ id, path: `static/${fileName}`, layer: 'static', component: component.directory, theme: theme.key, css, allowMissingTrailingNewline: true });
      artifacts.push(artifact); cssById.set(id, css);
    }
    const fullCss = renderCss(runtime, theme);
    const fullName = `${theme.key}.css`;
    const fullId = `all.${theme.key}.static`;
    const fullArtifact = createArtifact({ id: fullId, path: `full/${fullName}`, layer: 'static', component: 'all', theme: theme.key, css: fullCss, allowMissingTrailingNewline: true });
    artifacts.push(fullArtifact); cssById.set(fullId, fullCss); themeFullCss.set(theme.key, fullCss);
  }

  const upstream = { repository: 'ant-design', revision, version: packageJson.version };
  const baseline = createBaseline({ upstream, generator: generatorMetadata, inputDigest: sha256(JSON.stringify({ revision, themes, docsThemeModes, components })), artifacts });
  await writeBaseline(target, baseline, cssById);
  await mkdir(join(target, 'themes'), { recursive: true });
  for (const [theme, css] of themeFullCss) await writeFile(join(target, 'themes', `${theme}.css`), normalizeBlazorThemeScope(css), 'utf8');
  await writeFile(join(target, 'components.json'), `${JSON.stringify({ total: components.length, generated: available.length, unsupported }, null, 2)}\n`, 'utf8');
  await writeFile(join(target, 'themes.json'), `${JSON.stringify(themes, null, 2)}\n`, 'utf8');
  await writeFile(join(target, 'docs-theme-modes.json'), `${JSON.stringify(docsThemeModes, null, 2)}\n`, 'utf8');
  if (docsThemeOutput) await publishThemeCss(runtime, upstream, resolve(docsThemeOutput), themeFullCss, generatorMetadata);
  return { output: target, revision, version: packageJson.version, components: components.length, generatedComponents: available.length, themes: themes.length, docsThemeModes: docsThemeModes.length, artifacts: artifacts.length, unsupported };
}
