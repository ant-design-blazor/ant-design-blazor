const jobs=new WeakMap();
export function stop(root){jobs.get(root)?.();}
function render(root,start){
  stop(root);
  return new Promise(resolve=>{
    let dispose;
    const done=(ok,apply)=>{
      if(jobs.get(root)!==cancel)return;
      apply?.();
      clearTimeout(timer);
      jobs.delete(root);
      dispose?.();
      resolve(ok);
    };
    const cancel=()=>done(false);
    jobs.set(root,cancel);
    const timer=setTimeout(cancel,8000);
    try{dispose=start(done);}catch{cancel();}
  });
}
function addTokens(node,tokens){
  if(typeof tokens==='string')node.append(document.createTextNode(tokens));
  else if(Array.isArray(tokens))for(const item of tokens)addTokens(node,item);
  else{
    const span=document.createElement('span');
    span.className='token '+tokens.type;
    addTokens(span,tokens.content);
    node.append(span);
  }
}
export function highlight(root,source,lang,light){
  if(!root||!root.isConnected)return false;
  root.replaceChildren();
  if(source.length>131072||!lang)return false;
  return render(root,done=>{
    const worker=new Worker(new URL('./highlight-worker.js',import.meta.url));
    worker.onmessage=e=>{
      try{
        if(!e.data||!root.isConnected)return done(false);
        const code=document.createDocumentFragment();
        addTokens(code,e.data);
        if(code.textContent!==source)return done(false);
        root.replaceChildren(code);
        done(true);
      }catch{done(false);}
    };
    worker.onerror=()=>done(false);
    worker.postMessage({source,lang:lang.toLowerCase(),light});
    return ()=>worker.terminate();
  });
}
export function diagram(root,source,theme){
  if(!root||!root.isConnected)return false;
  root.replaceChildren();
  return render(root,done=>{
    const frame=document.createElement('iframe');
    frame.setAttribute('sandbox','allow-scripts');
    frame.style.cssText='position:fixed;left:-12000px;width:1000px;height:800px;border:0;pointer-events:none';
    frame.setAttribute('aria-hidden','true');
    frame.tabIndex=-1;
    const channel=new MessageChannel();
    channel.port1.onmessage=({data})=>{
      if(typeof data!=='string'||!root.isConnected)return done(false);
      // Never insert SVG markup into the application document.
      const img=new Image();
      img.alt=root.dataset.alt;
      img.style.cssText='max-width:100%;display:block;margin:auto';
      img.onload=()=>done(true,()=>root.replaceChildren(img));
      img.onerror=()=>done(false);
      img.src='data:image/svg+xml;charset=utf-8,'+encodeURIComponent(data);
    };
    frame.onload=()=>frame.contentWindow.postMessage({source,theme},'*',[channel.port2]);
    frame.src=new URL('./diagram.html',import.meta.url);
    document.body.append(frame);
    return ()=>{channel.port1.close();frame.remove();};
  });
}
export function download(root){
  const img=root.querySelector('img');
  if(!img)return;
  const canvas=document.createElement('canvas');
  canvas.width=Math.min(img.naturalWidth,4096);
  canvas.height=Math.min(img.naturalHeight,4096);
  canvas.getContext('2d').drawImage(img,0,0,canvas.width,canvas.height);
  const a=document.createElement('a');
  a.href=canvas.toDataURL('image/png');
  a.download='diagram.png';
  a.click();
}
