/**
 * Use of this source code is governed by an MIT-style license that can be
 * found in the LICENSE file at https://github.com/ant-design-blazor/ant-design-blazor/blob/master/LICENSE
 */

import * as fs from 'fs-extra';
import * as path from 'path';
import { buildConfig } from '../build-config';

// The checked-in CSS bundles are the style source of truth. This copy step
// keeps the existing release pipeline without compiling source styles at build time.
export async function copyCssBundles(): Promise<void> {
  const source = path.join(buildConfig.componentsDir, 'wwwroot', 'css');
  const target = buildConfig.publishDir;
  const bundles = (await fs.readdir(source)).filter(file => file.endsWith('.css'));

  if (bundles.length === 0) {
    throw new Error(`No compiled CSS bundles found in ${source}`);
  }

  await Promise.all(bundles.map(file => fs.copyFile(path.join(source, file), path.join(target, file))));
}
