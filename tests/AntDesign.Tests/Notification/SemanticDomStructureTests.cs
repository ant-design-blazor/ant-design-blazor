using System;
using AntDesign;
using AntDesign.Docs.Components;
using Bunit;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Notification;

public sealed class SemanticDomStructureTests : AntDesignTestBase
{
    [Fact]
    public void Message_item_renders_v6_notice_semantic_nodes()
    {
        var cut = RenderComponent<MessageItem>(parameters => parameters
            .Add(x => x.Config, new MessageConfig
            {
                Key = "semantic-message",
                Type = MessageType.Success,
                Content = "Hello, Ant Design!",
                Duration = 0,
            }));

        Assert.NotNull(cut.Find(".ant-message-notice"));
        Assert.NotNull(cut.Find(".ant-message-notice-wrapper"));
        Assert.NotNull(cut.Find(".ant-message-notice-icon"));
        Assert.Equal("Hello, Ant Design!", cut.Find(".ant-message-notice-title").TextContent.Trim());

        var customIcon = RenderComponent<MessageItem>(parameters => parameters
            .Add(x => x.Config, new MessageConfig
            {
                Type = MessageType.Info,
                Content = "Custom icon",
                Duration = 0,
                Icon = builder => builder.AddMarkupContent(0, "<span class='custom-message-icon'>custom</span>"),
            }));
        Assert.NotNull(customIcon.Find(".ant-message-notice-icon .custom-message-icon"));
    }

    [Fact]
    public void Message_item_resolves_semantic_class_and_style_callbacks_with_global_then_local_priority()
    {
        var cut = RenderComponent<MessageItem>(parameters => parameters
            .Add(x => x.Config, new MessageConfig
            {
                Key = "semantic-message-callback",
                Type = MessageType.Error,
                Content = "Callback semantics",
                Duration = 0,
                ClassNamesFunc = config => new Dictionary<string, string>
                {
                    ["root"] = $"local-{config.Type.ToString().ToLowerInvariant()}",
                    ["title"] = "local-title"
                },
                StylesFunc = config => new Dictionary<string, string>
                {
                    ["root"] = "border: 2px solid red",
                    ["title"] = config.Type == MessageType.Error ? "color: red" : "color: green"
                }
            })
            .Add(x => x.GlobalClassNamesFunc, config => new Dictionary<string, string>
            {
                ["root"] = $"global-{config.Type.ToString().ToLowerInvariant()}",
                ["wrapper"] = "global-wrapper"
            })
            .Add(x => x.GlobalStylesFunc, _ => new Dictionary<string, string>
            {
                ["root"] = "padding: 4px",
                ["wrapper"] = "margin: 2px"
            }));

        Assert.Contains("global-error", cut.Find(".ant-message-notice").ClassList);
        Assert.Contains("local-error", cut.Find(".ant-message-notice").ClassList);
        Assert.Contains("global-wrapper", cut.Find(".ant-message-notice-wrapper").ClassList);
        Assert.Contains("padding: 4px", cut.Find(".ant-message-notice").GetAttribute("style"));
        Assert.Contains("border: 2px solid red", cut.Find(".ant-message-notice").GetAttribute("style"));
        Assert.Contains("color: red", cut.Find(".ant-message-notice-title").GetAttribute("style"));
    }

    [Fact]
    public async Task Message_service_applies_global_and_per_message_semantic_callbacks()
    {
        var cut = RenderComponent<Message>();
        var service = Services.GetRequiredService<IMessageService>();
        service.Config(new MessageGlobalConfig
        {
            ClassNamesFunc = config => new Dictionary<string, string>
            {
                ["root"] = $"global-{config.Type.ToString().ToLowerInvariant()}-root",
                ["wrapper"] = "global-message-wrapper"
            },
            StylesFunc = _ => new Dictionary<string, string> { ["root"] = "padding: 4px" }
        });

        await cut.InvokeAsync(() => service.Info(new MessageConfig
        {
            Content = "Dynamic message",
            Duration = 0,
            ClassNamesFunc = config => new Dictionary<string, string>
            {
                ["root"] = $"local-{config.Type.ToString().ToLowerInvariant()}-root"
            },
            StylesFunc = _ => new Dictionary<string, string> { ["root"] = "border: 2px solid blue" }
        }));

        cut.WaitForAssertion(() =>
        {
            var notice = cut.Find(".ant-message-notice");
            Assert.Contains("global-info-root", notice.ClassList);
            Assert.Contains("local-info-root", notice.ClassList);
            Assert.Contains("global-message-wrapper", cut.Find(".ant-message-notice-wrapper").ClassList);
            Assert.Contains("padding: 4px", notice.GetAttribute("style"));
            Assert.Contains("border: 2px solid blue", notice.GetAttribute("style"));
        });
    }

    [Fact]
    public void Notification_item_renders_v6_semantic_nodes()
    {
        var cut = RenderComponent<NotificationItem>(parameters => parameters
            .Add(x => x.Config, new NotificationConfig
            {
                Key = "semantic-notification",
                Message = "Hello World!",
                Description = "Hello World?",
                NotificationType = NotificationType.Success,
                Duration = 0,
                ShowProgress = true,
                ProgressValue = 37,
                Btn = builder => builder.AddContent(0, "My Button"),
                Closable = true,
                Role = "status",
                Props = new Dictionary<string, object> { ["data-testid"] = "notice-root" },
                ClassNames = new Dictionary<string, string> { ["root"] = "notice-root", ["title"] = "notice-title", ["close"] = "notice-close" },
                Styles = new Dictionary<string, string> { ["root"] = "outline: 1px solid red", ["progress"] = "accent-color: red" },
            }));

        Assert.NotNull(cut.Find(".ant-notification-notice.notice-root"));
        Assert.Equal("status", cut.Find(".ant-notification-notice").GetAttribute("role"));
        Assert.Equal("notice-root", cut.Find(".ant-notification-notice").GetAttribute("data-testid"));
        Assert.NotNull(cut.Find(".ant-notification-notice-wrapper"));
        Assert.NotNull(cut.Find(".ant-notification-notice-icon"));
        Assert.Equal("Hello World!", cut.Find(".ant-notification-notice-title.notice-title").TextContent.Trim());
        Assert.Equal("Hello World?", cut.Find(".ant-notification-notice-description").TextContent.Trim());
        Assert.Equal("My Button", cut.Find(".ant-notification-notice-actions").TextContent.Trim());
        Assert.NotNull(cut.Find("button.ant-notification-notice-close.notice-close"));
        Assert.NotNull(cut.Find(".ant-notification-close-icon"));
        Assert.Contains("outline: 1px solid red", cut.Find(".ant-notification-notice").GetAttribute("style"));
        Assert.Contains("accent-color: red", cut.Find("progress.ant-notification-notice-progress").GetAttribute("style"));
        Assert.NotNull(cut.Find("progress.ant-notification-notice-progress[value='37'][max='100']"));

        var nonClosable = RenderComponent<NotificationItem>(parameters => parameters
            .Add(x => x.Config, new NotificationConfig { Message = "No close", Description = "Persistent", Duration = 0, Closable = false }));
        Assert.Empty(nonClosable.FindAll(".ant-notification-notice-close"));
    }

    [Fact]
    public void Semantic_preview_fixtures_render_the_documented_message_and_notification_slots()
    {
        var message = RenderComponent<MessageSemanticPreview>();
        Assert.NotNull(message.Find(".ant-message.ant-message-list.ant-message-top.ant-message-css-var .ant-message-list-content.ant-message-list-content-increase"));
        Assert.Equal(2, message.FindAll(".ant-message-notice").Count);

        var notification = RenderComponent<NotificationSemanticPreview>();
        Assert.NotNull(notification.Find(".ant-notification.ant-notification-list .ant-notification-list-content"));
        Assert.Equal(2, notification.FindAll(".ant-notification-notice").Count);
        Assert.Equal(2, notification.FindAll(".ant-notification-notice-wrapper").Count);
        Assert.Equal(2, notification.FindAll(".ant-notification-notice-icon").Count);
        Assert.Equal(2, notification.FindAll(".ant-notification-notice-section").Count);
        Assert.Equal(2, notification.FindAll(".ant-notification-notice-title").Count);
        Assert.Equal(2, notification.FindAll(".ant-notification-notice-description").Count);
        Assert.Equal(2, notification.FindAll(".ant-notification-notice-close").Count);
        Assert.Single(notification.FindAll(".ant-notification-notice-actions"));
        Assert.Single(notification.FindAll(".ant-notification-notice-progress"));
    }

    [Fact]
    public async Task Notification_global_semantics_and_v6_config_aliases_are_applied()
    {
        var cut = RenderComponent<AntDesign.Notification>();
        var service = Services.GetRequiredService<INotificationService>();
        service.Config(new NotificationGlobalConfig
        {
            ShowProgress = true,
            PauseOnHover = false,
            Closable = false,
            ClassNames = new Dictionary<string, string> { ["list"] = "custom-list", ["listContent"] = "custom-list-content" },
            Styles = new Dictionary<string, string> { ["list"] = "z-index: 2000", ["listContent"] = "gap: 8px" },
        });

        await cut.InvokeAsync(() =>
        {
            _ = service.Open(new NotificationConfig
            {
                Message = "Legacy title",
                Title = "Current title",
                Description = "Description",
                Actions = builder => builder.AddContent(0, "Action"),
                Duration = 0,
            });
        });

        cut.WaitForAssertion(() =>
        {
            Assert.NotNull(cut.Find(".ant-notification-list.custom-list"));
            Assert.NotNull(cut.Find(".ant-notification-list-content.custom-list-content"));
            Assert.Contains("z-index: 2000", cut.Find(".ant-notification-list").GetAttribute("style"));
            Assert.Contains("gap: 8px", cut.Find(".ant-notification-list-content").GetAttribute("style"));
            Assert.Equal("Current title", cut.Find(".ant-notification-notice-title").TextContent.Trim());
            Assert.Equal("Action", cut.Find(".ant-notification-notice-actions").TextContent.Trim());
            Assert.NotNull(cut.Find(".ant-notification-notice-progress"));
            Assert.Empty(cut.FindAll(".ant-notification-notice-close"));
        });
    }

    [Fact]
    public async Task Notification_global_max_count_dismisses_the_oldest_notice()
    {
        var cut = RenderComponent<AntDesign.Notification>();
        var service = Services.GetRequiredService<INotificationService>();
        service.Config(new NotificationGlobalConfig { MaxCount = 2 });

        await cut.InvokeAsync(async () =>
        {
            await service.Open(new NotificationConfig { Message = "Notice 1", Description = "First", Duration = 0 });
            await service.Open(new NotificationConfig { Message = "Notice 2", Description = "Second", Duration = 0 });
            await service.Open(new NotificationConfig { Message = "Notice 3", Description = "Third", Duration = 0 });
        });

        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.FindAll(".ant-notification-notice").Count);
            Assert.DoesNotContain(cut.FindAll(".ant-notification-notice-title"), element => element.TextContent.Trim() == "Notice 1");
            Assert.Contains(cut.FindAll(".ant-notification-notice-title"), element => element.TextContent.Trim() == "Notice 2");
            Assert.Contains(cut.FindAll(".ant-notification-notice-title"), element => element.TextContent.Trim() == "Notice 3");
        }, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public async Task Notification_global_get_container_moves_the_notice_host_to_the_configured_element()
    {
        JSInterop.Setup<bool>(JSInteropConstants.AddElementTo, _ => true).SetResult(true);
        var cut = RenderComponent<AntDesign.Notification>();
        var service = Services.GetRequiredService<INotificationService>();
        var container = new Microsoft.AspNetCore.Components.ElementReference("notification-target");
        service.Config(new NotificationGlobalConfig { GetContainer = container });

        await cut.InvokeAsync(() => service.Open(new NotificationConfig
        {
            Message = "Mounted notice",
            Description = "Configured target",
            Duration = 0,
        }));

        cut.WaitForAssertion(() =>
        {
            var invocation = Assert.Single(JSInterop.Invocations.Where(call => call.Identifier == JSInteropConstants.AddElementTo));
            Assert.Equal(container, invocation.Arguments[1]);
        });
    }

    [Fact]
    public async Task Notification_stack_uses_threshold_offsets_and_expands_on_hover()
    {
        var cut = RenderComponent<AntDesign.Notification>();
        JSInterop.SetupVoid(JSInteropConstants.NotificationComponentHelper.UpdateStackPosition, _ => true);
        var service = Services.GetRequiredService<INotificationService>();
        service.Config(new NotificationGlobalConfig { Stack = new NotificationStackOptions { Threshold = 2 } });

        await cut.InvokeAsync(async () =>
        {
            await service.Open(new NotificationConfig { Key = "stack-one", Message = "One", Description = "First", Duration = 0 });
            await service.Open(new NotificationConfig { Key = "stack-two", Message = "Two", Description = "Second", Duration = 0 });
            await service.Open(new NotificationConfig { Key = "stack-three", Message = "Three", Description = "Third", Duration = 0 });
        });

        cut.WaitForAssertion(() =>
        {
            var list = cut.Find(".ant-notification-list");
            Assert.Contains(JSInterop.Invocations, call =>
                call.Identifier == JSInteropConstants.NotificationComponentHelper.StartEnterAnimation
                && call.Arguments.OfType<string>().Any(argument => argument.Contains("ant-notification-fade-enter-prepare", StringComparison.Ordinal)));
            Assert.Contains("ant-notification-stack", list.ClassName);
            Assert.DoesNotContain("ant-notification-stack-expanded", list.ClassName);
            Assert.Equal(new[] { "2", "1", "0" }, cut.FindAll(".ant-notification-notice").Select(item => item.GetAttribute("data-notification-index")));
            cut.Find(".ant-notification-list-content").TriggerEvent("onmouseenter", new MouseEventArgs());
            Assert.Contains("ant-notification-stack-expanded", cut.Find(".ant-notification-list").ClassName);
        }, TimeSpan.FromSeconds(2));
    }

    [Fact]
    public async Task Live_message_list_applies_the_v6_css_variable_scope_and_semantic_config()
    {
        var cut = RenderComponent<Message>();
        var service = Services.GetRequiredService<MessageService>();
        service.Config(new MessageGlobalConfig
        {
            ClassNames = new Dictionary<string, string>
            {
                ["list"] = "message-list-custom",
                ["listContent"] = "message-list-content-custom",
                ["root"] = "message-root-global",
                ["wrapper"] = "message-wrapper-custom",
                ["icon"] = "message-icon-custom",
                ["title"] = "message-title-global",
            },
            Styles = new Dictionary<string, string>
            {
                ["list"] = "z-index: 2000",
                ["listContent"] = "gap: 8px",
                ["root"] = "outline: 1px solid red",
            },
        });
        var clicked = false;
        service.Open(new MessageConfig
        {
            Key = "css-var-message",
            Type = MessageType.Success,
            Content = "CSS variable scope",
            Duration = 0,
            ClassName = "message-custom-class",
            Style = "border-width: 2px",
            ClassNames = new Dictionary<string, string> { ["root"] = "message-root-local", ["title"] = "message-title-local" },
            Styles = new Dictionary<string, string> { ["root"] = "border-color: red", ["title"] = "font-weight: 700" },
            OnClick = _ => clicked = true,
        });

        Assert.NotNull(cut.Find(".ant-message.ant-message-list.ant-message-top.ant-message-css-var"));
        Assert.NotNull(cut.Find(".message-list-custom .message-list-content-custom"));
        var notice = cut.Find(".message-root-global.message-root-local.message-custom-class");
        Assert.Contains("outline: 1px solid red", notice.GetAttribute("style"));
        Assert.Contains("border-color: red", notice.GetAttribute("style"));
        Assert.NotNull(cut.Find(".message-wrapper-custom"));
        Assert.NotNull(cut.Find(".message-icon-custom"));
        Assert.NotNull(cut.Find(".message-title-global.message-title-local"));
        await notice.TriggerEventAsync("onclick", new MouseEventArgs());
        Assert.True(clicked);
    }

    [Fact]
    public async Task Message_hover_pauses_and_resumes_with_the_remaining_duration()
    {
        var cut = RenderComponent<Message>();
        var config = new MessageConfig
        {
            Key = "pause-message-timer",
            Type = MessageType.Info,
            Content = "Timer pauses on hover",
            Duration = 3,
        };
        Services.GetRequiredService<MessageService>().Open(config);
        cut.WaitForAssertion(() => Assert.NotNull(cut.Find(".ant-message-notice")));

        await Task.Delay(100);
        await cut.Find(".ant-message-notice").TriggerEventAsync("onmouseenter", new MouseEventArgs());
        var remaining = config.RemainingDuration!.Value;
        Assert.InRange(remaining, 0.1, 3);

        await Task.Delay(3200);
        Assert.Equal(remaining, config.RemainingDuration!.Value, precision: 2);

        await cut.Find(".ant-message-notice").TriggerEventAsync("onmouseleave", new MouseEventArgs());
        await Task.Delay(TimeSpan.FromSeconds(remaining + 0.7));
        Assert.Empty(cut.FindAll(".ant-message-notice"));
    }
}
