export class mentionsHelper {

  private static readonly activeEditors = new WeakSet<HTMLTextAreaElement>();

  public static setPopShowFlag(show: boolean, element: HTMLElement): void {
    const textarea = mentionsHelper.getTextarea(element);
    if (show) mentionsHelper.activeEditors.add(textarea);
    else mentionsHelper.activeEditors.delete(textarea);
  }

  public static setEditorKeyHandler(mentions: any, element: HTMLElement): void {
    const textarea = mentionsHelper.getTextarea(element);
    textarea.onkeydown = async (event): Promise<void> => {
      if (event.isComposing || !mentionsHelper.activeEditors.has(textarea)) return;
      const action = { ArrowUp: "PrevOption", ArrowDown: "NextOption", Enter: "EnterOption" }[event.key];
      if (typeof action !== "string") return;
      event.preventDefault();
      await mentions.invokeMethodAsync(action);
    };
    // The measurement element must scroll with a multiline editor.
    textarea.onscroll = () => {
      const measure = textarea.closest('.ant-mentions')?.querySelector('.ant-mentions-measure');
      if (measure) measure.scrollTop = textarea.scrollTop;
    };
  }

  public static getProp = function (e: HTMLElement, propName: string): any {
    const textArea = mentionsHelper.getTextarea(e);

    return textArea[propName];
  }

  public static getCursorXY = function (element: HTMLElement) {
    const textArea = mentionsHelper.getTextarea(element);
    const format = function (value) {
      value = value.replace(/<|>|`|"|&/g, '?');
      return value;
    };
    const inputorValue = textArea.value;
    const pos = textArea.selectionStart;
    let start_range = inputorValue.slice(0, pos);
    if (start_range.length > 0) start_range = start_range.substring(0, start_range.length - 1);
    const end_range = inputorValue.slice(pos);
    let html = format(start_range);
    html += "<span>@</span>";
    html += format(end_range);

    const div_mirror = document.createElement("div");
    div_mirror.className = "ant-mentions-measure"
    div_mirror.innerHTML = html;
    textArea.parentNode.append(div_mirror);

    const flag: HTMLSpanElement = div_mirror.querySelector("span");
        //  let flagPos = flag.getBoundingClientRect();
        //  let textAreaPos = textArea.getBoundingClientRect();
        //  let bodyPos = document.body.getBoundingClientRect();
    const left = flag.offsetLeft - textArea.scrollLeft + 16;
    const top = flag.offsetTop - textArea.scrollTop + 16;

    div_mirror.remove();
    return [left, top];
  };

  private static getTextarea(element: HTMLElement): HTMLTextAreaElement {
    const textAreaTag = "TEXTAREA";
    let textarea = element;
    if (element.tagName != textAreaTag) {
      const allTextareas = element.getElementsByTagName(textAreaTag);
      if (allTextareas.length == 0) {
        throw "Mentions requires a textarea to be rendered, but none were found.";
      }
      textarea = allTextareas[0] as HTMLTextAreaElement;
    }

    return textarea as HTMLTextAreaElement;
  }
}
