const active = new Map();
export const permission = () => globalThis.Notification?.permission ?? "denied";
export async function requestPermission() {
  return globalThis.Notification ? await Notification.requestPermission() : "denied";
}
function remove(entry) {
  active.delete(entry.id);
  clearTimeout(entry.timer);
  const n=entry.notification;
  n.onshow=n.onclose=n.onclick=n.onerror=null;
}
export function open(owner,id,ref,title,body,tag,duration,icon,lang,dir,silent,requireInteraction) {
  if (permission()!=="granted") return false;
  if (tag && [...active.values()].some(e=>e.tag===tag && e.owner===owner)) return false;
  const options={};
  for (const [key,value] of Object.entries({body,icon,lang,dir,silent,requireInteraction}))
    if (value!=null) options[key]=value;
  const notification=new Notification(title,options);
  const entry={owner,id,tag,notification};
  active.set(id,entry);
  function send(event) {
    if(!active.has(id))return;
    if(event==="error"||event==="close")remove(entry);
    ref.invokeMethodAsync("Dispatch",id,event).catch(()=>{
      if(active.has(id)){remove(entry);notification.close();}
    });
  }
  notification.onshow=()=>send("show");
  notification.onclick=()=>send("click");
  notification.onclose=()=>send("close");
  notification.onerror=()=>send("error");
  if(typeof duration==="number")entry.timer=setTimeout(()=>notification.close(),duration*1000);
  return true;
}
export function closeOne(owner,id) {
  const entry=active.get(id);
  if(entry?.owner===owner)entry.notification.close();
}
export function close(owner,tags) {
  for(const entry of active.values())
    if(entry.owner===owner&&(!tags||tags.includes(entry.tag)))entry.notification.close();
}
export function dispose(owner) {
  for(const entry of active.values())if(owner===entry.owner){
    remove(entry);
    entry.notification.close();
  }
}
