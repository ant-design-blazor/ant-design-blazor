self.Prism={manual:true,disableWorkerMessageHandler:true};
importScripts('renderers/prism.min.js');
self.onmessage=({data:{source,lang,light}})=>{
  try {
    const id=Object.hasOwn(known.aliases,lang)?known.aliases[lang]:null;
    if (!id) return self.postMessage(null);
    const small=new Set('markup css clike javascript typescript csharp python bash json sql java markdown yaml diff go rust cpp c'.split(' '));
    const deps=known.list[id];
    if (light && deps.every(x=>small.has(x))) importScripts(...deps.map(x=>'renderers/prism-'+x+'.min.js'));
    else importScripts('renderers/prism-full.min.js');
    const tokens=Prism.tokenize(source,Prism.languages[id]);
    self.postMessage(tokens);
  } catch { self.postMessage(null); }
};
