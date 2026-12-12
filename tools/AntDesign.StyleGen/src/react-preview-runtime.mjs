import Module, { createRequire } from 'node:module';
import { readFileSync, realpathSync } from 'node:fs';
import { join } from 'node:path';
import { extractPreviewThemeMetadata } from './preview-theme-metadata.mjs';

// Resolve spreads, palette lookups, and calculated values exactly once using
// the upstream preview hook. Both the C# catalog and CSS extractor use it.
export function loadReactPreview(root) {
  const require = createRequire(join(root, 'package.json'));
  const entry = join(realpathSync(root), '.dumi/pages/index/components/ThemePreview/previewThemes/index.ts');
  const catalog = extractPreviewThemeMetadata(readFileSync(entry, 'utf8'));
  const unregister = require('tsx/cjs/api').register();
  const load = Module._load;
  try {
    // Only the Dumi view needs the SVG, locale context, and raw source tabs.
    // Scope these build-time imports to the catalog and restore the loader
    // before returning to the caller, including when an upstream import fails.
    Module._load = function (id, parent, ...args) {
      if (id === 'antd') return require('./components/index.ts');
      if (id === '@ant-design/compatible') return require('@ant-design/compatible/lib/theme');
      if (parent?.filename === entry) {
        if (id.endsWith('?raw')) return '';
        if (id.endsWith('/hooks/useLocale')) return locales => [locales.en];
        if (id === '../svg-component') return { SereneIcon: () => null };
      }
      return load.call(this, id, parent, ...args);
    };

    const React = require('react');
    const { renderToStaticMarkup } = require('react-dom/server');
    const antd = require('./components/index.ts');
    const { extractStyle } = require('@ant-design/static-style-extract');
    const usePreviewThemes = require(entry).default;
    let previews;
    function ReadThemes() {
      previews = usePreviewThemes();
      return null;
    }
    renderToStaticMarkup(React.createElement(ReadThemes));
    if (!catalog.length || previews.length !== catalog.length) {
      throw new Error('React preview metadata does not match the rendered themes');
    }

    const algorithms = {
      defaultAlgorithm: antd.theme.defaultAlgorithm,
      darkAlgorithm: antd.theme.darkAlgorithm,
      compactAlgorithm: antd.theme.compactAlgorithm,
      compatibleAlgorithm: require('@ant-design/compatible/lib/theme').defaultAlgorithm,
    };
    const themes = previews.map(({ name, props }, index) => {
      const meta = catalog[index];
      if (name !== meta.name || !props?.theme) throw new Error('Missing or out-of-order React theme: ' + meta.key);
      const { algorithm = algorithms.defaultAlgorithm, token = {}, components = {} } = props.theme;
      const keys = [algorithm].flat().map(fn => {
        const key = Object.keys(algorithms).find(key => algorithms[key] === fn);
        if (!key) throw new Error('Unknown React algorithm in ' + meta.key);
        return key;
      });
      return { ...meta, algorithm: keys.length === 1 ? keys[0] : keys, token, components };
    });
    return { React, antd, extractStyle, themes, algorithms };
  } finally {
    Module._load = load;
    unregister();
  }
}
