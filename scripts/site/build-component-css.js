const fs = require('fs-extra');
const less = require('less');
const CleanCSS = require('clean-css');
const path = require('path');

const root = path.resolve(__dirname, '../..');
const sourcePath = path.join(root, 'components/ant-design-blazor.less');
const outputDir = path.join(root, 'components/wwwroot/css');

async function build() {
  const { css } = await less.render(await fs.readFile(sourcePath, 'utf8'), {
    filename: sourcePath,
    javascriptEnabled: true,
  });

  await fs.ensureDir(outputDir);
  await fs.writeFile(path.join(outputDir, 'ant-design-blazor.css'), css);
  await fs.writeFile(
    path.join(outputDir, 'ant-design-blazor.min.css'),
    new CleanCSS({ level: 2 }).minify(css).styles,
  );
}

build().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
