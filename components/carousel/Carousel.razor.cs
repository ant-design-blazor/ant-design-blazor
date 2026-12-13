// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
        <para>A carousel component. Scales with its container.</para>

        <h2>When To Use</h2>

        <list type="bullet">
            <item>When there is a group of content on the same level.</item>
            <item>When there is insufficient content space, it can be used to save space in the form of a revolving door.</item>
            <item>Commonly used for a group of pictures/cards.</item>
        </list>
    </summary>
    <seealso cref="CarouselSlick"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/antfincdn/%24C9tmj978R/Carousel.svg", Title = "Carousel", SubTitle = "走马灯")]
    public partial class Carousel : AntDomComponentBase, IAsyncDisposable
    {
        private const string PrefixCls = "ant-carousel";

        internal bool IsFade => Fade || Effect == CarouselEffect.Fade;
        internal int TransitionSpeed => _skipAnimation ? 0 : Speed;
        private bool _skipAnimation;
        private bool _observing;

        private string TrackStyle
        {
            get
            {
                var size = IsHorizontal ? $"width: {TotalWidth}px;" : $"height: {TotalHeight}px;";
                if (IsFade)
                    return $"{size} opacity: 1;";

                var index = IndexOfSlick(ActiveSlick) + CloneCount;
                var offset = IsHorizontal ? $"{-SlickWidth * index}px, 0px" : $"0px, {-SlickHeight * index}px";
                return $"{size} opacity: 1; transform: translate3d({offset}, 0px); transition: transform {TransitionSpeed}ms {Easing} 0s;";
            }
        }

        internal string SlickClonedStyle => IsHorizontal ? $"width: {SlickWidth}px;" : $"height: {SlickHeight}px;";
        private string SlickListStyle => IsHorizontal ? string.Empty : $"height: {ContainerHeight}px";
        internal int SlickWidth { get; set; } = -1;
        internal int SlickHeight { get; set; } = -1;
        private int ContainerWidth { get; set; }
        private int ContainerHeight { get; set; }
        private int TotalWidth => SlickWidth * (_slicks.Count + CloneCount * 2);
        private int TotalHeight => SlickHeight * (_slicks.Count + CloneCount * 2);
        internal int VisibleSlideCount => Math.Min(EffectiveSlidesToShow, _slicks.Count);
        private int EffectiveSlidesToShow => IsFade ? 1 : Math.Max(1, SlidesToShow);
        private int EffectiveSlidesToScroll => IsFade ? 1 : Math.Max(1, SlidesToScroll);
        internal int CloneCount => Infinite && !IsFade && _slicks.Count > EffectiveSlidesToShow
            ? EffectiveSlidesToShow
            : 0;
        private bool CanWrap => Infinite && _slicks.Count > VisibleSlideCount;
        private int MaxStartIndex => Math.Max(0, _slicks.Count - VisibleSlideCount);
        private int DotCount => _slicks.Count == 0 ? 0 : Infinite && CloneCount > 0
            ? (int)Math.Ceiling((double)_slicks.Count / EffectiveSlidesToScroll)
            : (int)Math.Ceiling((double)MaxStartIndex / EffectiveSlidesToScroll) + 1;
        private int ActiveDotIndex
        {
            get
            {
                if (DotCount == 0) return 0;
                var activeIndex = IndexOfSlick(ActiveSlick);
                var activeDotIndex = !CanWrap && activeIndex >= MaxStartIndex
                    ? (int)Math.Ceiling((double)MaxStartIndex / EffectiveSlidesToScroll)
                    : activeIndex / EffectiveSlidesToScroll;
                return Math.Min(activeDotIndex, DotCount - 1);
            }
        }
        private List<CarouselSlick> _slicks = new List<CarouselSlick>();
        internal CarouselSlick ActiveSlick { get; set; }
        private Timer _timer;
        private int _transitionVersion;
        private bool _initialSlideResolved;
        private bool _swipe = true;
        private long _animationLockUntilTicks;
        private ClassMapper SlickSliderClassMapper { get; } = new ClassMapper();
        private bool IsVertical => Vertical ?? (EffectiveDotPlacement is CarouselDotPosition.Start or CarouselDotPosition.End or CarouselDotPosition.Left or CarouselDotPosition.Right);
        internal bool IsHorizontal => !IsVertical;
        private bool IsAutoplayEnabled => Autoplay.IsT0
            ? Autoplay.AsT0
            : Autoplay.IsT1 ? Autoplay.AsT1 != TimeSpan.Zero : true;
        private bool IsDotDurationEnabled => DotDuration || (Autoplay.IsT2 && Autoplay.AsT2.DotDuration);
        private TimeSpan AutoplayInterval => Autoplay.IsT1 && Autoplay.AsT1 > TimeSpan.Zero
            ? Autoplay.AsT1
            : TimeSpan.FromMilliseconds(AutoplaySpeed);
        private string RootStyle
        {
            get
            {
                var style = SemanticSlots.Style(Styles, "root", Style);
                if (IsDotDurationEnabled && IsAutoplayEnabled)
                {
                    style += $";--dot-duration:{AutoplayInterval.TotalMilliseconds}ms;";
                }

                var componentStyle = GetComponentStyle("Carousel", style);
                return string.IsNullOrWhiteSpace(componentStyle) ? null : componentStyle;
            }
        }
        private CarouselDotPosition EffectiveDotPlacement => DotPlacement ?? DotPosition;
        internal string DotPositionClass => EffectiveDotPlacement switch
        {
            CarouselDotPosition.Left or CarouselDotPosition.Start => "start",
            CarouselDotPosition.Right or CarouselDotPosition.End => "end",
            _ => EffectiveDotPlacement.ToString().ToLowerInvariant(),
        };
        internal bool DotsEnabled => Dots.IsT0 ? Dots.AsT0 : true;
        internal string EffectiveDotsClassName => $"slick-dots slick-dots-{DotPositionClass}{GetDotsClassNames()}";

        private string GetDotsClassNames()
        {
            var className = DotsClass;
            if (Dots.IsT1 && !string.IsNullOrWhiteSpace(Dots.AsT1?.ClassName))
            {
                className = string.IsNullOrWhiteSpace(className)
                    ? Dots.AsT1.ClassName
                    : $"{Dots.AsT1.ClassName} {className}";
            }

            return string.IsNullOrWhiteSpace(className) ? string.Empty : $" {className}";
        }
        internal bool IsPreviousDisabled => !CanWrap && IndexOfSlick(ActiveSlick) <= 0;
        internal bool IsNextDisabled => !CanWrap && IndexOfSlick(ActiveSlick) >= MaxStartIndex;

        private DotNetObjectReference<Carousel> _dotNetHelper;
        private bool _dragInitialized;
        private bool? _dragInfinite;
        private bool? _dragVertical;
        private bool? _dragEnabledSwipe;
        private bool? _dragEnabledMouse;
        #region Parameters

        /// <summary>
        /// Content of the carousel. Typically <see cref="CarouselSlick"/> elements
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// The position of the dots, which can be one of Top, Bottom, Left or Right, <see cref="CarouselDotPosition"/>
        /// </summary>
        [Parameter]
        public CarouselDotPosition DotPosition { get; set; } = CarouselDotPosition.Bottom;

        /// <summary>
        /// The position of the dots: Top, Bottom, Start, or End.
        /// </summary>
        [Parameter]
        public CarouselDotPosition? DotPlacement { get; set; }

        /// <summary>
        /// Whether to scroll automatically
        /// </summary>
        [Parameter]
        public OneOf<bool, TimeSpan, CarouselAutoplayOptions> Autoplay { get; set; } = false;

        /// <summary>
        /// Autoplay interval in milliseconds.
        /// </summary>
        [Parameter]
        public int AutoplaySpeed { get; set; } = 3000;

        /// <summary>
        /// Whether to animate the active dot for the autoplay interval.
        /// </summary>
        [Parameter]
        public bool DotDuration { get; set; }

        /// <summary>Transition duration in milliseconds.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public int Speed { get; set; } = 500;

        /// <summary>CSS timing function used for slide transitions.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string Easing { get; set; } = "linear";

        /// <summary>Called before the active slide changes, with the current and next slide indexes.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Action<int, int> BeforeChange { get; set; }

        /// <summary>Called after the active slide transition completes.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public EventCallback<int> AfterChange { get; set; }

        /// <summary>
        /// Whether to show switch arrows.
        /// </summary>
        [Parameter]
        public bool Arrows { get; set; }

        /// <summary>
        /// Whether to infinitely wrap around at the start or end.
        /// </summary>
        [Parameter]
        public bool Infinite { get; set; } = true;

        /// <summary>Adjust the list height to the active slide.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public bool AdaptiveHeight { get; set; }

        /// <summary>
        /// Transition effect, <see cref="CarouselEffect"/>
        /// </summary>
        [Parameter]
        public CarouselEffect Effect { get; set; } = CarouselEffect.ScrollX;

        /// <summary>Enable fading between individual slides, equivalent to Effect="Fade".</summary>
        [Parameter]
        public bool Fade { get; set; }

        /// <summary>Classes for root, list, track, slide, prevArrow, nextArrow, and dots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Styles for root, list, track, slide, prevArrow, nextArrow, and dots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Whether to scroll vertically. Dot placement does not change the slide direction.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public bool? Vertical { get; set; }

        /// <summary>Initial slide index. Values outside the available slide range are clamped to the nearest slide.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public int InitialSlide { get; set; }

        /// <summary>Ignore slide changes while the current transition is running.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public bool WaitForAnimate { get; set; }

        /// <summary>Number of slides visible at once.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public int SlidesToShow { get; set; } = 1;

        /// <summary>Number of slides to advance by each navigation action.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public int SlidesToScroll { get; set; } = 1;

        [Parameter]
        public OneOf<bool, CarouselDotsOptions> Dots { get; set; } = true;

        /// <summary>Additional class name applied to the carousel root.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string RootClassName { get; set; }

        [Parameter]
        public string DotsClass { get; set; }

        /// <summary>
        /// Whether to enable swipe gestures for the carousel
        /// </summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public bool Swipe
        {
            get => _swipe;
            set => _swipe = value;
        }

        /// <summary>Legacy alias for <see cref="Swipe"/>.</summary>
        [Parameter]
        [Obsolete("Use Swipe instead.")]
        public bool EnableSwipe
        {
            get => Swipe;
            set => Swipe = value;
        }

        /// <summary>Enable slide navigation by dragging with a mouse on desktop.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public bool Draggable { get; set; }

        #endregion Parameters

        [Inject]
        private IDomEventListener DomEventListener { get; set; }

        [JSInvokable]
        public void HandleSwipe(string direction)
        {
            switch (direction)
            {
                case "left":
                    if (IsHorizontal) Next();
                    break;
                case "right":
                    if (IsHorizontal) Previous();
                    break;
                case "up":
                    if (!IsHorizontal) Next();
                    break;
                case "down":
                    if (!IsHorizontal) Previous();
                    break;
            }
        }

        /// <summary>
        /// Slides the carousel to the next slide
        /// </summary>
        public void Next() => GoTo(_slicks.IndexOf(ActiveSlick) + EffectiveSlidesToScroll);

        /// <summary>
        /// Slides the carousel to the previous slide
        /// </summary>
        public void Previous() => GoTo(_slicks.IndexOf(ActiveSlick) - EffectiveSlidesToScroll);

        /// <summary>
        /// Slides the carousel to the specified slide
        /// </summary>
        /// <param name="index"></param>
        public void GoTo(int index) => GoTo(index, false);

        /// <summary>Go to a slide, optionally skipping the transition.</summary>
        public void GoTo(int index, bool dontAnimate)
        {
            if (_slicks.Count == 0)
            {
                return;
            }

            if (CanWrap && index >= _slicks.Count)
            {
                index %= _slicks.Count;
            }
            else if (CanWrap && index < 0)
            {
                index = (_slicks.Count + (index % _slicks.Count)) % _slicks.Count;
            }
            else
            {
                index = Math.Clamp(index, 0, CanWrap ? _slicks.Count - 1 : MaxStartIndex);
            }

            Activate(_slicks[index], dontAnimate);
        }

        private void SetClass()
        {
            SlickSliderClassMapper.Clear()
                .Add("slick-slider slick-initialized")
                .If("slick-vertical", () => IsVertical);

            ClassMapper.Clear()
                .Add(PrefixCls)
                .Add(RootClassName)
                .If($"{PrefixCls}-vertical", () => IsVertical)
                .If($"{PrefixCls}-rtl", () => RTL)
                .Add("css-var-root");
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            SetClass();

            if (Effect != CarouselEffect.ScrollX && Effect != CarouselEffect.Fade)
            {
                throw new ArgumentOutOfRangeException($"{nameof(Effect)} must be one of {nameof(CarouselEffect)}.{nameof(CarouselEffect.ScrollX)} or {nameof(CarouselEffect)}.{nameof(CarouselEffect.Fade)}.");
            }

            _timer?.Dispose();
            if (AutoplaySpeed <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(AutoplaySpeed), "AutoplaySpeed must be greater than zero.");
            }

            if (Speed < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Speed), "Speed cannot be negative.");
            }

            if (SlidesToShow < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(SlidesToShow), "SlidesToShow must be greater than zero.");
            }

            if (SlidesToScroll < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(SlidesToScroll), "SlidesToScroll must be greater than zero.");
            }

            UpdateSlideMeasurements();

            if (IsAutoplayEnabled)
            {
                var interval = (int)AutoplayInterval.TotalMilliseconds;
                _timer = new Timer(AutoplaySlick, null, interval, interval);
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                ResolveInitialSlide();
                await Resize();
                // Theme and parent layout changes need not resize the window.
                await DomEventListener.AddResizeObserver(Ref, Resize);
                _observing = true;
            }

            if (AdaptiveHeight && IsHorizontal)
            {
                await Js.InvokeVoidAsync("AntDesign.interop.carouselDragHelper.updateAdaptiveHeight", Ref);
            }

            if ((Swipe || Draggable) && _dotNetHelper == null)
            {
                _dotNetHelper = DotNetObjectReference.Create(this);
            }

            var vertical = !IsHorizontal;
            if ((Swipe || Draggable) && (!_dragInitialized || _dragInfinite != Infinite || _dragVertical != vertical || _dragEnabledSwipe != Swipe || _dragEnabledMouse != Draggable))
            {
                if (_dragInitialized)
                {
                    await Js.InvokeVoidAsync("AntDesign.interop.carouselDragHelper.dispose", Ref);
                }
                await Js.InvokeVoidAsync("AntDesign.interop.carouselDragHelper.initialize", new { element = Ref, dotNetHelper = _dotNetHelper, vertical, infinite = Infinite, draggable = Draggable, swipe = Swipe, touchThreshold = 5 });
                _dragInitialized = true;
                _dragInfinite = Infinite;
                _dragVertical = vertical;
                _dragEnabledSwipe = Swipe;
                _dragEnabledMouse = Draggable;
            }
            else if (!Swipe && !Draggable && _dragInitialized)
            {
                await Js.InvokeVoidAsync("AntDesign.interop.carouselDragHelper.dispose", Ref);
                _dragInitialized = false;
            }

            if (!Swipe && !Draggable)
            {
                _dotNetHelper?.Dispose();
                _dotNetHelper = null;
            }
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                if (_observing)
                    await DomEventListener.DisposeResizeObserver(Ref);
                if (_dragInitialized)
                    await Js.InvokeVoidAsync("AntDesign.interop.carouselDragHelper.dispose", Ref);
            }
            catch (JSDisconnectedException)
            {
                // The host has already disconnected.
            }
            finally
            {
                _dotNetHelper?.Dispose();
                Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            Interlocked.Increment(ref _transitionVersion);
            _timer?.Dispose();
            DomEventListener?.Dispose();
            _slicks.Clear();
            base.Dispose(disposing);
        }

        private async Task Resize(List<ResizeObserverEntry> entries = null)
        {
            var observed = entries is { Count: > 0 } ? entries[0].ContentRect : null;
            var listRect = observed ?? await JsInvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, Ref);
            if (listRect == null || IsDisposed)
                return;

            // react-slick uses offsetWidth / offsetHeight and rounds each slide up.
            var containerWidth = (int)Math.Round(listRect.Width, MidpointRounding.AwayFromZero);
            var containerHeight = (int)Math.Round(listRect.Height, MidpointRounding.AwayFromZero);
            if (ContainerWidth != containerWidth || ContainerHeight != containerHeight)
            {
                ContainerWidth = containerWidth;
                ContainerHeight = containerHeight;
                UpdateSlideMeasurements();
                StateHasChanged();
            }
        }

        private void UpdateSlideMeasurements()
        {
            SlickWidth = (int)Math.Ceiling((double)ContainerWidth / EffectiveSlidesToShow);
            SlickHeight = (int)Math.Ceiling((double)ContainerHeight / EffectiveSlidesToShow);
        }

        internal void RemoveSlick(CarouselSlick slick)
        {
            if (IsDisposed)
                return;

            var slicks = new List<CarouselSlick>(_slicks ?? new List<CarouselSlick>());
            slicks.Remove(slick);
            _slicks = slicks;
            InvokeAsync(async () =>
            {
                await InvokeAsync(StateHasChanged).ConfigureAwait(false);
            });
        }

        internal void AddSlick(CarouselSlick slick)
        {
            var slicks = new List<CarouselSlick>(_slicks ?? new List<CarouselSlick>());
            slicks.Add(slick);
            _slicks = slicks;
            if (!_initialSlideResolved && InitialSlide >= 0 && _slicks.Count > InitialSlide)
            {
                ActiveSlick = _slicks[InitialSlide];
                _initialSlideResolved = true;
            }
            InvokeStateHasChanged();
        }

        private void ResolveInitialSlide()
        {
            if (_initialSlideResolved || _slicks.Count == 0)
            {
                return;
            }

            ActiveSlick = _slicks[Math.Clamp(InitialSlide, 0, _slicks.Count - 1)];
            _initialSlideResolved = true;
            InvokeStateHasChanged();
        }

        internal int IndexOfSlick(CarouselSlick slick)
        {
            return _slicks.IndexOf(slick);
        }

        internal bool IsSlideActive(CarouselSlick slick)
        {
            var index = IndexOfSlick(slick);
            var activeIndex = IndexOfSlick(ActiveSlick);
            return index >= activeIndex && index < activeIndex + VisibleSlideCount;
        }

        internal bool IsTrailingCloneActive(int cloneIndex)
        {
            var activeIndex = IndexOfSlick(ActiveSlick);
            return Infinite && activeIndex >= 0 && cloneIndex < activeIndex + VisibleSlideCount - _slicks.Count;
        }

        private void Activate(CarouselSlick slick, bool dontAnimate = false)
        {
            var currentIndex = IndexOfSlick(ActiveSlick);
            var nextIndex = IndexOfSlick(slick);
            if (currentIndex < 0 || nextIndex < 0 || currentIndex == nextIndex)
            {
                return;
            }

            var now = DateTime.UtcNow.Ticks;
            if (WaitForAnimate && Speed > 0 && now < Interlocked.Read(ref _animationLockUntilTicks))
            {
                return;
            }

            _skipAnimation = dontAnimate;
            var duration = TransitionSpeed;
            Interlocked.Exchange(ref _animationLockUntilTicks, now + TimeSpan.FromMilliseconds(duration).Ticks);
            BeforeChange?.Invoke(currentIndex, nextIndex);
            var transitionVersion = Interlocked.Increment(ref _transitionVersion);
            ActiveSlick = slick;
            InvokeStateHasChanged();
            _ = NotifyAfterChangeAsync(nextIndex, transitionVersion, duration);
        }

        private async Task NotifyAfterChangeAsync(int index, int transitionVersion, int duration)
        {
            if (!AfterChange.HasDelegate)
            {
                return;
            }

            if (duration > 0)
            {
                await Task.Delay(duration).ConfigureAwait(false);
            }

            if (transitionVersion == Volatile.Read(ref _transitionVersion))
            {
                await InvokeAsync(() => AfterChange.InvokeAsync(index));
            }
        }

        private void AutoplaySlick(object state)
        {
            _ = InvokeAsync(() =>
            {
                if (IsDisposed || _slicks.Count == 0 || !IsAutoplayEnabled)
                    return;

                if (IsNextDisabled)
                {
                    _timer?.Change(Timeout.Infinite, Timeout.Infinite);
                    return;
                }

                Next();
            });
        }
    }
}
