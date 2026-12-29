// less-plugin-clean-css 1.5 uses clean-css 3, which calls util.isRegExp. Node.js 23 removed that function.
// Newer plugin versions do not need it, but they minify the styles differently.
const util = require('util');

if (!util.isRegExp) {
  util.isRegExp = util.types.isRegExp;
}

module.exports = require('less-plugin-clean-css');
