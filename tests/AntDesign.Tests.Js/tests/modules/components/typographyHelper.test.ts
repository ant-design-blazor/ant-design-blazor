import { expect } from 'chai';
import { typographyHelper } from '../../../../../components/core/JsInterop/modules/components/typographyHelper';

describe('typographyHelper.findEllipsisMiddlePrefix', () => {
  it('keeps the longest prefix that fits before the suffix', () => {
    const result = typographyHelper.findEllipsisMiddlePrefix('abcdefghij', '.razor', value => value.length <= 14);

    expect(result).to.deep.equal({ prefix: 'abcde', showEllipsis: true });
  });

  it('keeps all text when the suffix fits without ellipsis', () => {
    const result = typographyHelper.findEllipsisMiddlePrefix('abc', '.razor', value => value.length <= 9);

    expect(result).to.deep.equal({ prefix: 'abc', showEllipsis: false });
  });
});
