---
order: 99
title: 贡献指南
---

这篇指南会指导你如何为 Ant Design Blazor 贡献一份自己的力量，请在你要提 issue 或者 pull request 之前花几分钟来阅读一遍这篇指南。

## 行为准则

我们有一份 [行为准则](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/CODE_OF_CONDUCT.md)，希望所有的贡献者都能遵守，请花时间阅读一遍全文以确保你能明白哪些是可以做的，哪些是不可以做的。

## 透明的开发

我们所有的工作都会放在 [GitHub](https://github.com/ant-design-blazor/ant-design-blazor) 上。不管是核心团队的成员还是外部贡献者的 pull request 都需要进过同样流程的 review。

## Bugs

我们使用 [GitHub Issues](https://github.com/ant-design-blazor/ant-design-blazor/issues) 来做 bug 追踪。 如果你想要你发现的 bug 被快速解决，最好的办法就是在[新建 issue 页面](https://github.com/ant-design-blazor/ant-design-blazor/issues/new/choose)按照 Bug 报告模板来提 issue。

在你报告一个 bug 之前，请先确保已经搜索过已有的 issue 和阅读了我们的 [常见问题](docs/faq)。

## 新增功能

如果你有改进我们的 API 或者新增功能的想法，我们同样推荐你在[新建 issue 页面](https://github.com/ant-design-blazor/ant-design-blazor/issues/new/choose)按照功能请求模板来新建一个添加新功能的 issue。

## 第一次贡献

如果你还不清楚怎么在 GitHub 上提 Pull Request ，可以阅读下面这些文章来学习：

* [如何为开源做贡献](https://opensource.guide/zh-cn/how-to-contribute/)
* [第一次参与开源](https://github.com/firstcontributions/first-contributions/blob/main/docs/translations/README.zh-cn.md)

为了能帮助你开始你的第一次尝试，我们用 [Good First Issue](https://github.com/ant-design-blazor/ant-design-blazor/labels/good%20first%20issue) 标记了一些比较比较容易修复的 bug 和小功能。这些 issue 可以很好地做为你的首次尝试。

如果你打算开始处理一个 issue，请先检查一下 issue 下面的留言以确保没有别人正在处理这个 issue。如果当前没有人在处理的话你可以留言告知其他人你将会处理这个 issue，以免别人重复劳动。

如果之前有人留言说会处理这个 issue 但是一两个星期都没有动静，那么你也可以接手处理这个 issue，当然还是需要留言告知其他人。

## 贡献代码

Ant Design Blazor 团队会关注所有的 Pull Request，我们会 review 以及合并你的代码，也有可能要求你做一些修改或者告诉你我们为什么不能接受这样的修改。

**在你发送 Pull Request 之前**，请确认你是按照下面的步骤来做的：

1. 在项目根目录下运行了 `dotnet build`。
2. 如果你修复了一个 bug 或者新增了一个功能，请确保写了相应的测试，这很重要。
3. 确认所有的测试都是通过的 `dotnet test`。
4. 确保你的代码通过了 lint 检查 `dotnet build`。
5. 确保你的代码在提交之前经过了正确的 [Rebase](https://www.digitalocean.com/community/tutorials/how-to-rebase-and-update-a-pull-request)。
6. 确保你的提交信息符合[我们的 commit 规范](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/CONTRIBUTING.md#-commit-message-guidelines)。


## 如何提出 Pull Request

1. fork `ant-design-blazor` 仓库，以下所有操作均在 fork 之后的仓库上执行
2. 在 `master` 分支运行：`git remote add upstream https://github.com/ant-design-blazor/ant-design-blazor.git`
3. 在 `master` 分支运行: `git pull upstream master`
4. 在 `master` 分支运行: `git push origin master`
5. 切换到你要工作的 feature 分支 (例如有一个分支叫 `docs-fix`): `git checkout docs-fix`
6. 在 `docs-fix` 分支运行: `git rebase origin/master`
7. 在 `docs-fix` 分支修改代码，并 commit: `git commit -a`，按照我们 [commit 规范](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/CONTRIBUTING.md#-commit-message-guidelines)进行填写。
8. 推送代码 `git push` (可能需要 `-f`)
9. 在 Github 上发起 Pull Request 请求

## 开发流程

在你 clone 了 `ant-design-blazor`  的代码并且使用 `npm install` 安装完依赖后，你还可以运行下面几个常用的命令：

* `npm start` 在本地运行 `ant-design-blazor` 的网站。
* `dotnet build` 构建解决方案并检查代码风格。
* `dotnet test` 运行测试。
* `dotnet pack components/AntDesign.csproj -c Release -o publish` 打包 `AntDesign` NuGet 包到 `publish` 目录。

如果在开发过程中遇到问题，可查看 GitHub 上的 [Wiki](https://github.com/ant-design-blazor/ant-design-blazor/wiki)。
