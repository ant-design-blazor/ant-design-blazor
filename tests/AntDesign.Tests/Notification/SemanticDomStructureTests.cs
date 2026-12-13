using AntDesign;
using AntDesign.Docs.Components;
using Bunit;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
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
    public void Live_message_list_applies_the_v6_css_variable_scope()
    {
        var cut = RenderComponent<Message>();
        Services.GetRequiredService<MessageService>().Open(new MessageConfig
        {
            Key = "css-var-message",
            Type = MessageType.Success,
            Content = "CSS variable scope",
            Duration = 0,
        });

        Assert.NotNull(cut.Find(".ant-message.ant-message-list.ant-message-top.ant-message-css-var"));
    }
}
