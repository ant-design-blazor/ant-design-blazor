using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using Microsoft.JSInterop;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.Splitter;

public sealed class SplitterLifecycleTests : AntDesignTestBase
{
    [Fact]
    public async Task Orientation_and_resize_events_follow_the_separator_and_preserve_adjacent_sizes()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var events = new System.Collections.Generic.List<string>();
        var cut = RenderComponent<AntDesign.Splitter>(p => p
            .Add(x => x.Vertical, true).Add(x => x.Orientation, SplitterLayout.Horizontal)
            .Add(x => x.Collapsible, new SplitterCollapsibleOptions { Motion = true }).Add(x => x.DestroyOnHidden, true)
            .Add(x => x.OnResizeStart, sizes => events.Add("start " + sizes[0]))
            .Add(x => x.OnResize, sizes => events.Add("resize " + sizes[0]))
            .Add(x => x.OnResizeEnd, sizes => events.Add("end " + sizes[0]))
            .Add(x => x.OnCollapse, e => events.Add(e.Collapsed[0] + " " + e.Sizes[1]))
            .AddChildContent<SplitterPanel>(panel => panel.Add(x => x.Collapsible, true).AddChildContent("First"))
            .AddChildContent<SplitterPanel>(panel => panel.AddChildContent("Second")));
        Assert.Equal("vertical", cut.Find("[role=separator]").GetAttribute("aria-orientation"));
        await cut.InvokeAsync(() => cut.Instance.InitializeSizes(new[] { "80px", "120px" }));
        await cut.InvokeAsync(() => cut.Instance.SetDragging(true, 0));
        Assert.Empty(cut.FindAll(".ant-splitter-panel-transition"));
        await cut.InvokeAsync(() => cut.Instance.ResizeMoving(new[] { "90px", "110px" }));
        await cut.InvokeAsync(() => cut.Instance.SetDragging(false, 0));
        await cut.InvokeAsync(() => cut.Instance.UpdateSize(new[] { "100px", "100px" }));
        Assert.Equal(new[] { "start 80px", "resize 90px", "resize 100px", "end 100px" }, events);
        events.Clear();
        cut.Find(".ant-splitter-bar-collapse-bar-start").Click();
        Assert.DoesNotContain("First", cut.Markup);
        Assert.Equal(2, cut.FindAll(".ant-splitter-panel-transition").Count);
        cut.Find(".ant-splitter-bar-collapse-bar-start").KeyDown("Enter");
        Assert.Contains("First", cut.Markup);
        Assert.Equal(new[] { "resize 0px", "end 0px", "True 200px", "resize 100px", "end 100px", "False 100px" }, events);
    }

    [Fact]
    public async Task Responsive_unmount_keeps_the_callback_reference_alive_until_attach_finishes()
    {
        var runtime = new DelayedRuntime();
        Services.AddSingleton<IJSRuntime>(runtime);
        var cut = RenderComponent<AntDesign.Splitter>(parameters => parameters.AddChildContent(builder => {
            builder.OpenComponent<SplitterPanel>(0); builder.CloseComponent();
            builder.OpenComponent<SplitterPanel>(1); builder.CloseComponent();
        }));
        var reference = runtime.Reference;
        // A real unmount runs on the renderer dispatcher. Let the deferred JS cleanup
        // resume there even when other test collections occupy the xUnit context.
        await cut.InvokeAsync(cut.Instance.Dispose);
        Assert.NotNull(reference.Value);
        await reference.Value.InitializeSizes(new[] { "50px", "50px" });
        var handler = new Handler();
        runtime.Attach.SetResult(handler);
        await handler.Disposed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.True(handler.CleanedUp);
    }

    private sealed class DelayedRuntime : IJSRuntime
    {
        public DotNetObjectReference<AntDesign.Splitter> Reference { get; private set; }
        public TaskCompletionSource<IJSObjectReference> Attach { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object[] args)
        {
            if (identifier == JSInteropConstants.SplitterHelper.Attach)
            {
                Reference = (DotNetObjectReference<AntDesign.Splitter>)args[0];
                return new ValueTask<TValue>(CompleteAsync<TValue>());
            }
            return new ValueTask<TValue>(default(TValue));
        }
        private async Task<TValue> CompleteAsync<TValue>() => (TValue)(object)await Attach.Task;
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object[] args) => InvokeAsync<TValue>(identifier, args);
    }

    private sealed class Handler : IJSObjectReference
    {
        public bool CleanedUp { get; private set; }
        public TaskCompletionSource<bool> Disposed { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object[] args)
        { if (identifier == "dispose") CleanedUp = true; return new ValueTask<TValue>(default(TValue)); }
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object[] args) => InvokeAsync<TValue>(identifier, args);
        public ValueTask DisposeAsync() { Disposed.TrySetResult(true); return default; }
    }
}
