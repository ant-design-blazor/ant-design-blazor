import { uploadHelper } from '../../../../../components/core/JsInterop/modules/components/uploadHelper';
import '../../domInit';
import { expect } from 'chai';

type Part = { name: string, value: any };

describe('uploadHelper', () => {
  const originals = { FormData: global['FormData'], XMLHttpRequest: global['XMLHttpRequest'], createObjectURL: window.URL.createObjectURL };
  let requests: Part[][];

  before(() => {
    // jsdom has no object urls, and the requests are only recorded
    let urls = 0;
    window.URL.createObjectURL = () => `blob:${++urls}`;
    global['FormData'] = window['FormData'];
    (global as any).XMLHttpRequest = class {
      upload = {};
      open() { }
      send(data: FormData) {
        const parts: Part[] = [];
        data.forEach((value, name) => parts.push({ name, value }));
        requests.push(parts);
      }
    };
  });

  after(() => {
    window.URL.createObjectURL = originals.createObjectURL;
    global['FormData'] = originals.FormData;
    global['XMLHttpRequest'] = originals.XMLHttpRequest;
  });

  beforeEach(() => {
    requests = [];
  });

  const file = (name: string, content: string = name): File => new window['File']([content], name, { type: 'text/plain' });

  const sentFiles = () => requests.map(parts => parts.filter(x => x.name === 'file').map(x => x.value.name));

  const upload = (objectURLs: string[], fileIds: string[]) => uploadHelper.uploadFile({
    objectURLs, fileIds, instance: null, url: '/upload', name: 'file', method: 'post', data: null, headers: null
  });

  describe('uploadFile', () => {
    const select = (input: HTMLInputElement, ...files: File[]) => {
      Object.defineProperty(input, 'files', { value: files, configurable: true });
      return uploadHelper.getFileInfo(input).map(x => x.objectURL);
    };

    it('should send the file of an earlier selection', () => {
      const input = document.createElement('input');
      const first = select(input, file('a.txt'), file('b.txt'));
      const second = select(input, file('c.txt'));

      upload([first[1]], ['id-b']);
      upload(second, ['id-c']);

      expect(sentFiles()).to.eql([['b.txt'], ['c.txt']]);
      expect(requests[0].find(x => x.name === 'file_id').value).to.equal('id-b');
    });

    it('should send the files of several selections in one request', () => {
      const input = document.createElement('input');
      const urls = [...select(input, file('a.txt')), ...select(input, file('b.txt'))];

      upload(urls, ['id-a', 'id-b']);

      expect(sentFiles()).to.eql([['a.txt', 'b.txt']]);
      expect(requests[0].filter(x => x.name === 'file_id').map(x => x.value)).to.eql(['id-a', 'id-b']);
    });
  });
});
