/**
 * Use of this source code is governed by an MIT-style license that can be
 * found in the LICENSE file at https://github.com/ant-design-blazor/ant-design-blazor/blob/master/LICENSE
 */

import { task } from 'gulp';

/** Parse demos and docs to site directory. */
task('init:site', done => {
  try {
    // This legacy site generation path still uses the Less theme pipeline.
    // Load it only when the preview task is requested so library builds do not
    // depend on the removed Less build modules.
    const themeGenerate = require('../../site/generate-theme');
    const colorGenerate = require('../../site/generateColorLess');
    colorGenerate().then(themeGenerate).then(done).catch(done);
  }
  catch (error) {
    done(error);
  }
});
