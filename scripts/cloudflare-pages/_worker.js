const frameworkAssetTypes = new Map([
  [".wasm", "application/wasm"],
  [".dll", "application/octet-stream"],
  [".pdb", "application/octet-stream"],
  [".dat", "application/octet-stream"],
]);

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    const extension = url.pathname.slice(url.pathname.lastIndexOf("."));

    if (
      url.pathname.startsWith("/_framework/") &&
      frameworkAssetTypes.has(extension) &&
      (request.method === "GET" || request.method === "HEAD")
    ) {
      const compressedUrl = new URL(url);
      compressedUrl.pathname += ".br";
      const compressedResponse = await env.ASSETS.fetch(
        new Request(compressedUrl, request),
      );

      if (compressedResponse.ok) {
        const headers = new Headers(compressedResponse.headers);
        headers.set("Content-Type", frameworkAssetTypes.get(extension));
        headers.set("Content-Encoding", "br");

        return new Response(compressedResponse.body, {
          status: compressedResponse.status,
          statusText: compressedResponse.statusText,
          headers,
          encodeBody: "manual",
        });
      }
    }

    return env.ASSETS.fetch(request);
  },
};
