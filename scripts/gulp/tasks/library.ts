/**
 * Use of this source code is governed by an MIT-style license that can be
 * found in the LICENSE file at https://github.com/ant-design-blazor/ant-design-blazor/blob/master/LICENSE
 */

import { dest, parallel, series, src, task } from 'gulp';

import { join } from 'path';
import { mkdirsSync } from 'fs-extra';
import { buildConfig } from '../../build-config';
import { copyCssBundles } from '../../build/copy-styles';

task('library:mkdir-dir', done => {
  mkdirsSync(buildConfig.publishDir);
  done();
})

// Copy the checked-in CSS bundles to the release staging directory.
task('library:copy-styles', done => {
  copyCssBundles().then(() => done()).catch(done);
});

// Copies files without ngcc to lib folder.
task('library:copy-libs-js', () => {
  return src([join(buildConfig.publishDir, '*.js*')]).pipe(dest(join(buildConfig.componentsDir, 'wwwroot/js')));
});

task(
  'build:library',
  series(
    'clean',
    'library:mkdir-dir',
    parallel('library:scripts', 'library:copy-styles'),
    'library:copy-libs-js',
  )
);
