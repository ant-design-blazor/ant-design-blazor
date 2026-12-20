// Run the large AOT WASM Brotli decode away from the UI thread.
self.window = self;
importScripts('decode.js');

self.onmessage = function (event) {
    const { id, buffer } = event.data;
    try {
        const decoded = BrotliDecode(new Int8Array(buffer));
        const result = decoded.buffer.slice(decoded.byteOffset, decoded.byteOffset + decoded.byteLength);
        self.postMessage({ id, buffer: result }, [result]);
    } catch (error) {
        self.postMessage({ id, error: error?.message || String(error) });
    }
};
