// Each mount owns its File objects, in-flight requests and object URLs.
const mounts = new WeakMap();
export function release(root, id) {
  const state = mounts.get(root);
  const record = state?.files.get(id);
  if (!record) return;
  state.files.delete(id);
  record.xhr?.abort();
  if (record.url) URL.revokeObjectURL(record.url);
}
export function detach(root) {
  const state = mounts.get(root);
  if (!state) return;
  state.observer.disconnect();
  state.listeners.abort();
  for (const id of state.files.keys()) release(root,id);
  mounts.delete(root);
}
export async function read(root,id) {
  const file = mounts.get(root)?.files.get(id)?.file;
  if (file && (file.type.startsWith("text/") || /\.(txt|md)$/i.test(file.name)))
    return file.slice(0,65536).text();
  return null;
}
async function start(root,file,id=crypto.randomUUID()) {
  const state = mounts.get(root);
  if (!state || state.input.disabled) return;
  const record = state.files.get(id) || {file};
  if (record.pending) return;
  record.pending = true;
  state.files.set(id,record);
  const current = () => state.files.get(id) === record;
  const report = async (status,percent,result=null) => {
    if (!current()) return;
    if (status!=="uploading") record.pending=false;
    try {
      await state.ref.invokeMethodAsync("ReportUpload",id,status,percent,result,record.url??null);
    } catch(e) { if(current()) {release(root,id);console.error(e);} }
  };
  try {
    const allowed=await state.ref.invokeMethodAsync("BeginUpload",id,file.name,file.size,file.type);
    if (!current()) return;
    if (!allowed) { release(root,id); return; }
    if (!record.url && ["image/png","image/jpeg","image/webp"].includes(file.type))
      record.url=URL.createObjectURL(file);
    await report("uploading",0);
    if (!current()) return;
    if (!root.dataset.action) { await report("done",100); return; }
    const target=new URL(root.dataset.action,document.baseURI);
    if (target.origin!==location.origin) throw new Error("Upload action must be same-origin");
    target.searchParams.set("name",file.name);
    const xhr=record.xhr=new XMLHttpRequest();
    xhr.open("POST",target.href);
    xhr.timeout=60000;
    xhr.setRequestHeader("Content-Type",file.type||"application/octet-stream");
    if (root.dataset.token) xhr.setRequestHeader("RequestVerificationToken",root.dataset.token);
    let last=0;
    xhr.upload.onprogress=e=>{
      const progress=e.lengthComputable?Math.min(99,Math.round(e.loaded*100/e.total)):0;
      if (progress>last) { last=progress; void report("uploading",progress); }
    };
    xhr.onload=()=>xhr.status>=200&&xhr.status<300
      ?report("done",100,xhr.responseText.slice(0,4096))
      :report("error",last,String(xhr.status));
    xhr.onerror=xhr.ontimeout=()=>report("error",last,"network");
    xhr.send(file);
  } catch(e) {
    if(current()) await report("error",0,"request");
  }
}
export function retry(root,id) {
  const record=mounts.get(root)?.files.get(id);
  if (record) void start(root,record.file,id);
}
export function select(root,accept,multiple) {
  const input=mounts.get(root)?.input;
  if (!input || input.disabled) return;
  const old=[input.accept,input.multiple];
  input.accept=accept??old[0];
  input.multiple=multiple??old[1];
  try { input.click(); } finally { [input.accept,input.multiple]=old; }
}
export function attach(root,ref) {
  if (!root || !root.isConnected) return;
  const input=root.querySelector("input[type=file]");
  const listeners=new AbortController();
  const on=(element,event,handler)=>element.addEventListener(event,handler,{signal:listeners.signal});
  const observer=new MutationObserver(()=>{if(!root.isConnected)detach(root);});
  observer.observe(document.documentElement,{subtree:true,childList:true});
  mounts.set(root,{input,listeners,observer,ref,files:new Map()});
  const accept=async files=>{
    if(input.disabled)return;
    for (const file of Array.from(files).slice(0,input.multiple?undefined:1)) await start(root,file);
  };
  on(root.querySelector("[data-select]"),"click",()=>input.click());
  on(input,"change",()=>{void accept(input.files);input.value="";});
  on(root,"dragover",e=>{e.preventDefault();root.dataset.over="";});
  on(root,"dragleave",()=>delete root.dataset.over);
  on(root,"drop",e=>{e.preventDefault();delete root.dataset.over;void accept(e.dataTransfer.files);});
  on(root,"paste",e=>{
    if(root.dataset.paste==="yes"&&e.clipboardData.files.length) {
      e.preventDefault();void accept(e.clipboardData.files);
    }
  });
  root.dataset.ready="true";
}

export async function removeUpload(endpoint,id,token) {
  const target=new URL(endpoint,document.baseURI);
  if(target.origin!==location.origin||!id||id==="."||id==="..")return false;
  target.pathname=target.pathname.replace(/\/$/,"")+"/"+encodeURIComponent(id);
  const response=await fetch(target,{method:"DELETE",redirect:"error",headers:{RequestVerificationToken:token}});
  return response.ok || response.status===404;
}
