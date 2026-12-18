---
title:
  en-US: Stop at the first error
  zh-CN: 首错短路
---

`ValidateFirst="true"` stops evaluating rules after the first failure. The default collects all failures. `ValidateFirst="parallel"` evaluates all synchronous Blazor rules and displays the first failure in declaration order; asynchronous parallel validation is not available through `FormValidationRule.Validator`.
