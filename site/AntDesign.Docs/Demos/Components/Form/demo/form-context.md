---
order: 8
title:
  zh-CN: 多表单联动
  en-US: Form Provider
---

## zh-CN

通过 `FormProvider` 在表单间处理数据。字段变化时 `OnFormChange` 会提供变更表单、`ChangedFields`、当前模型和已注册表单；提交成功时 `OnFormFinish` 会触发。本例子中，Modal 的确认按钮在 Form 之外，通过 `form.Submit` 方法调用表单提交功能。反之，则推荐使用 `<Button HtmlType="submit" />` 调用 web 原生提交逻辑。

## en-US

Use `FormProvider` to coordinate forms. `OnFormChange` reports the changed form, `ChangedFields`, current model, and registered forms; `OnFormFinish` runs after a successful submission. In this example, the submit button is outside the modal's Form, so `Form.Submit` submits it programmatically. For buttons inside a form, use `<Button HtmlType="submit" />` to invoke native form submission.

