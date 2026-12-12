import { resolve, sep } from 'node:path';
import { pathToFileURL } from 'node:url';

export const reactRoot = process.env.ANTD_PATH
  ? pathToFileURL(resolve(process.env.ANTD_PATH) + sep)
  : new URL('../../../../ant-design/', import.meta.url);
