using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>Overflow button and dropdown settings for Tabs.</summary>
    public sealed class TabsMore
    {
        public RenderFragment Icon { get; set; }
        public Trigger Trigger { get; set; } = Trigger.Hover;
        public Placement Placement { get; set; } = Placement.BottomLeft;
        public bool? Open { get; set; }
        public EventCallback<bool> OnOpenChange { get; set; }
        public RenderFragment<TabsMoreContext> PopupRender { get; set; }
    }
}
