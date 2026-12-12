import { readFile, writeFile } from 'node:fs/promises';

const BEGIN = '<!-- BEGIN GENERATED GLOBAL TOKEN REFERENCE -->';
const END = '<!-- END GENERATED GLOBAL TOKEN REFERENCE -->';

function kebabCase(value) {
  return String(value)
    .replace(/([a-z0-9])([A-Z])/g, '$1-$2')
    .replace(/([A-Z])([A-Z][a-z])/g, '$1-$2')
    .toLowerCase();
}

function escapeMarkdown(value) {
  return String(value ?? '').replace(/\|/g, '\\|').replace(/[\r\n]+/g, ' ').trim();
}

function escapeHtml(value) {
  return String(value ?? '').replaceAll('&', '&amp;').replaceAll('"', '&quot;').replaceAll('<', '&lt;').replaceAll('>', '&gt;');
}

function renderTokenValue(token, value) {
  const name = token.name;
  const text = String(value ?? '—');
  const motion = name.startsWith('motionEase') && text.match(/^cubic-bezier\(\s*(-?[\d.]+)\s*,\s*(-?[\d.]+)\s*,\s*(-?[\d.]+)\s*,\s*(-?[\d.]+)\s*\)$/i);
  if (motion) {
    const [, ...points] = motion;
    const [x1, y1, x2, y2] = points.map(Number);
    const n = number => Number(number.toFixed(3));
    const id = `global-token-motion-${name.replace(/[^a-zA-Z0-9_-]/g, '-')}`;
    const point1 = `${n(x1 * 180)} ${n(180 - y1 * 180)}`;
    const point2 = `${n(x2 * 180)} ${n(180 - y2 * 180)}`;
    return `<span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve ${escapeHtml(text)}"><title>Cubic Bezier Visualizer</title><defs><pattern id="${id}" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#${id})" /><path class="design-token-motion-path" d="M 0 180 C ${point1}, ${point2}, 180 0" /><path class="design-token-motion-control" d="M 0 180 L ${point1} L ${point2} L 180 0" /><circle class="design-token-motion-point-end" cx="${n(x1 * 180)}" cy="${n(180 - y1 * 180)}" r="5" /><circle class="design-token-motion-point-start" cx="${n(x2 * 180)}" cy="${n(180 - y2 * 180)}" r="5" /></svg><code>${escapeHtml(text)}</code></span>`;
  }
  const colorName = /color|(?:^|)(?:bg|border|outline)$/i.test(name) && !/shadow|gradient/i.test(name);
  if ((colorName || /^(#(?:[\da-f]{3,8})|rgba?\(|hsla?\()/i.test(text)) && /^(#(?:[\da-f]{3,8})|rgba?\(|hsla?\(|transparent$|white$|black$)/i.test(text)) {
    return `<span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:${escapeHtml(text)}" aria-hidden="true"></span><code>${escapeHtml(text)}</code></span>`;
  }
  return `<code>${escapeHtml(text)}</code>`;
}

export function globalTokenDefaults(metadata, reference) {
  const names = Object.keys(metadata?.global ?? {});
  if (!names.length) throw new Error('React token metadata must contain a global token map');
  const values = reference.scenarios.find(scenario => scenario.id === 'default')?.expected;
  const missing = names.filter(name => values?.[name] == null);
  if (missing.length) throw new Error(`Missing React default values for: ${missing.join(', ')}`);
  return Object.fromEntries(names.map(name => [name, String(values[name]).replace(/\s+/g, ' ').trim()]));
}

export function renderGlobalTokenReference(metadata, language, defaultValues = {}) {
  if (!metadata || typeof metadata !== 'object' || !metadata.global || typeof metadata.global !== 'object') {
    throw new Error('React token metadata must contain a global token map');
  }
  const chinese = language.toLowerCase().startsWith('zh');
  const groups = new Map();
  for (const [name, token] of Object.entries(metadata.global)) {
    const source = token.source || 'other';
    (groups.get(source) ?? groups.set(source, []).get(source)).push({ ...token, name });
  }

  const sourceNames = chinese
    ? { seed: 'Seed（基础）', map: 'Map（派生）', alias: 'Alias（语义别名）', other: '其他' }
    : { seed: 'Seed (foundation)', map: 'Map (derived)', alias: 'Alias (semantic aliases)', other: 'Other' };
  const lines = [
    BEGIN,
    `<h2 id="global-token-reference">${chinese ? '全局 Token 参考' : 'Global Token Reference'}</h2>`,
    chinese
      ? `此表由 Ant Design React v6 的 \`components/version/token-meta.json\` 生成，共 ${Object.keys(metadata.global).length} 项。CSS 变量名按 Blazor v6 的变量格式展示。`
      : `Generated from Ant Design React v6 \`components/version/token-meta.json\`; ${Object.keys(metadata.global).length} tokens in total. CSS custom property names follow the Blazor v6 variable format.`,
  ];
  for (const source of ['seed', 'map', 'alias', ...groups.keys()].filter((value, index, all) => all.indexOf(value) === index)) {
    const tokens = groups.get(source);
    if (!tokens?.length) continue;
    lines.push('', `### ${sourceNames[source] ?? source}`, '', '| ' + (chinese ? 'Token 名称' : 'Token Name') + ' | ' + (chinese ? '说明' : 'Description') + ' | ' + (chinese ? '类型' : 'Type') + ' | ' + (chinese ? '默认值' : 'Default Value') + ' | CSS ' + (chinese ? '变量' : 'variable') + ' |', '| --- | --- | --- | --- | --- |');
    for (const token of tokens.sort((left, right) => left.name.localeCompare(right.name))) {
      const description = chinese ? token.desc || token.name : token.descEn || token.nameEn || token.name;
      lines.push(`| \`${token.name}\` | ${escapeMarkdown(description)} | \`${escapeMarkdown(token.type || 'unknown')}\` | ${renderTokenValue(token, defaultValues[token.name])} | \`--ant-${kebabCase(token.name)}\` |`);
    }
  }
  lines.push(END);
  return lines.join('\n');
}

export async function syncGlobalTokenDocs({ metadataPath, defaultValuesPath, englishPath, chinesePath, englishPaths, chinesePaths }) {
  const metadata = JSON.parse(await readFile(metadataPath, 'utf8'));
  const defaults = defaultValuesPath ? JSON.parse(await readFile(defaultValuesPath, 'utf8')) : {};
  const targets = [
    ...[...(englishPaths ?? []), ...(englishPath ? [englishPath] : [])].map(path => [path, 'en-US']),
    ...[...(chinesePaths ?? []), ...(chinesePath ? [chinesePath] : [])].map(path => [path, 'zh-CN']),
  ];
  for (const [path, language] of targets) {
    const source = await readFile(path, 'utf8');
    const start = source.indexOf(BEGIN);
    const end = source.indexOf(END);
    const generated = renderGlobalTokenReference(metadata, language, defaults);
    const next = start >= 0 && end >= start
      ? `${source.slice(0, start)}${generated}${source.slice(end + END.length)}`
      : `${source.trimEnd()}\n\n${generated}\n`;
    await writeFile(path, next, 'utf8');
  }
  return Object.keys(metadata.global).length;
}
