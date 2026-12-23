import { uploadHelper } from '../../../../../components/core/JsInterop/modules/components/uploadHelper';
import '../../domInit';
import { expect } from 'chai';

type Part = { name: string, value: any };

describe('uploadHelper', () => {
  const originals = { FormData: global['FormData'], XMLHttpRequest: global['XMLHttpRequest'], createObjectURL: window.URL.createObjectURL };
  let requests: Part[][];
  let pasted: any[];
  let instance: any;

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
    pasted = [];
    instance = {
      invokeMethodAsync: async (method: string, files: any[]) => {
        if (method === 'OnPasteResult') pasted.push(...files);
      }
    };
  });

  const file = (name: string, content: string = name): File => new window['File']([content], name, { type: 'text/plain' });

  const sentFiles = () => requests.map(parts => parts.filter(x => x.name === 'file').map(x => x.value.name));

  const upload = (objectURLs: string[], fileIds: string[]) => uploadHelper.uploadFile({
    objectURLs, fileIds, instance, url: '/upload', name: 'file', method: 'post', data: null, headers: null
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

  describe('paste', () => {
    let element: HTMLElement;

    beforeEach(() => {
      element = document.createElement('span');
      element.innerHTML = '<textarea></textarea><input type="file">';
    });

    const paste = (...files: File[]) => {
      const e = new window['Event']('paste', { bubbles: true, cancelable: true });
      const items: any[] = files.map(x => ({ kind: 'file', getAsFile: () => x }));
      if (!items.length) items.push({ kind: 'string' });
      Object.defineProperty(e, 'clipboardData', { value: { items } });
      element.querySelector('textarea').dispatchEvent(e);
      return e;
    };

    it('should send the file of every paste once', () => {
      uploadHelper.addPasteEventListener(element, instance);

      paste(file('a.txt'));
      paste(file('b.txt'));
      pasted.forEach((x, i) => upload([x.objectURL], [`id-${i}`]));

      expect(sentFiles()).to.eql([['a.txt'], ['b.txt']]);
    });

    it('should not prevent pasting of text', () => {
      uploadHelper.addPasteEventListener(element, instance);

      expect(paste().defaultPrevented).to.equal(false);
      expect(paste(file('a.txt')).defaultPrevented).to.equal(true);
    });

    it('should ignore files after the listener was removed', () => {
      uploadHelper.addPasteEventListener(element, instance);
      uploadHelper.removePasteEventListener(element);

      expect(paste(file('a.txt')).defaultPrevented).to.equal(false);
      expect(pasted).to.eql([]);
    });

    it('should pass a file once after the listener was removed and added again', () => {
      uploadHelper.addPasteEventListener(element, instance);
      uploadHelper.removePasteEventListener(element);
      uploadHelper.addPasteEventListener(element, instance);

      paste(file('a.txt'));

      expect(pasted.map(x => x.fileName)).to.eql(['a.txt']);
    });
  });
});
