// Cancel native newlines synchronously, even with a high-latency Server circuit.
const drafts = new WeakMap();
export function sync(input, revision, text) {
  const state = drafts.get(input);
  // An in-flight Server render must never overwrite newer edits or an IME candidate.
  if (!state || state.composing || state.revision !== revision || input.value === text) return;
  input.value = text;
}
export function attach(input, revision) {
  if (!input) return;
  const state = {revision, composing:false};
  drafts.set(input,state);
  input.addEventListener("input", () => state.revision++);
  input.addEventListener("compositionstart", () => state.composing = true);
  input.addEventListener("compositionend", () => state.composing = false);
  input.addEventListener("blur", () => state.composing = false);
  input.addEventListener("keydown", e => {
    if (state.composing || e.isComposing || e.keyCode === 229) {
      e.stopPropagation();
      return;
    }
    if (input.closest('[data-suggest=open]')?.querySelector('[role=listbox]') &&
        ["ArrowDown","ArrowUp","ArrowRight","ArrowLeft","Enter","Escape"].includes(e.key)) {
      e.preventDefault();
      return;
    }
    if (e.key === "Enter" && !e.ctrlKey && !e.metaKey && !e.altKey &&
        input.dataset.submit === (e.shiftKey ? "shiftEnter" : "enter")) e.preventDefault();
  });
}
export function scroll(list, key, behavior) {
  if (key == null) list.scrollTo({top:list.scrollHeight,behavior});
  else Array.from(list.children).find(el=>el.dataset.key===key)?.scrollIntoView({block:"nearest",behavior});
}
export function track(list) {
  if (!list) return;
  let pinned = true;
  list.addEventListener("scroll",()=>pinned=list.scrollHeight-list.scrollTop-list.clientHeight<24);
  const observer = new MutationObserver(()=>{
    if (pinned && list.dataset.auto==="true") scroll(list,null,"instant");
  });
  observer.observe(list,{childList:true,subtree:true,characterData:true});
  if (list.dataset.auto==="true") scroll(list,null,"instant");
}
