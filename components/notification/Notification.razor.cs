// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
        <para>Display a notification message globally.</para>

        <h2>When To Use</h2>

        <para>To display a notification message at any of the four corners of the viewport. Typically it can be used in the following cases:</para>

        <list type="bullet">
            <item>A notification with complex content.</item>
            <item>A notification providing a feedback based on the user interaction. Or it may show some details about upcoming steps the user may have to follow.</item>
            <item>A notification that is pushed by the application.</item>
        </list>

        <para>Note: Please confirm that the <c><AntContainer /></c> component has been added to <c>App.Razor</c>. If notifications are not displaying this is a common problem.</para>
    </summary>
    <seealso cref="AntDesign.NotificationService"/>
    <seealso cref="NotificationConfig"/>
    <seealso cref="NotificationRef"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Feedback, "https://gw.alipayobjects.com/zos/alicdn/Jxm5nw61w/Notification.svg", Title = "Notification", SubTitle = "通知提醒框")]
    public partial class Notification
    {
        [Inject]
        private NotificationService NotificationService { get; set; }

        #region override

        protected override void OnInitialized()
        {
            if (NotificationService != null)
            {
                NotificationService.OnNoticing += NotifyAsync;
                NotificationService.OnClosing += CloseAsync;
                NotificationService.OnDestroying += Destroying;
                NotificationService.OnConfiging += Config;
                NotificationService.OnUpdating += OnUpdating;
            }
        }

        private async Task OnUpdating(string key, OneOf<string, RenderFragment> description, OneOf<string, RenderFragment>? message = null)
        {
            if (_configKeyDict.TryGetValue(key, out var oldConfig))
            {
                oldConfig.Description = description;
                if (message != null)
                {
                    oldConfig.Message = message.Value;
                    oldConfig.Title = message.Value;
                }
                await InvokeAsync(StateHasChanged);
            }
        }

        protected override void Dispose(bool disposing)
        {
            NotificationService.OnNoticing -= NotifyAsync;
            NotificationService.OnClosing -= CloseAsync;
            NotificationService.OnDestroying -= Destroying;
            NotificationService.OnConfiging -= Config;
            NotificationService.OnUpdating -= OnUpdating;

            base.Dispose(disposing);
        }

        #endregion

        private readonly ConcurrentDictionary<NotificationPlacement,
                List<NotificationConfig>>
            _configDict = new ConcurrentDictionary<NotificationPlacement, List<NotificationConfig>>();

        private readonly ConcurrentDictionary<string, NotificationConfig>
            _configKeyDict = new ConcurrentDictionary<string, NotificationConfig>();

        private readonly List<NotificationConfig> _orderedConfigs = new();

        private IReadOnlyDictionary<string, string> _semanticClassNames;
        private IReadOnlyDictionary<string, string> _semanticStyles;
        private ElementReference? _getContainer;
        private readonly Dictionary<NotificationPlacement, ElementReference> _mountedContainers = new();
        private readonly HashSet<NotificationPlacement> _hoveredStackPlacements = new();
        private bool _stackEnabled;
        private bool _stackWasEnabled;
        private int _stackThreshold = 3;

        private string GetContainerHostId(NotificationPlacement placement) => $"{ClassPrefix}-host-{Id}-{placement}";

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            foreach (var placement in _configDict.Keys)
            {
                var entering = _configDict[placement].Where(config => config.AnimationClass == AnimationType.EnterPrepare).ToArray();
                if (entering.Length > 0)
                {
                    await JsInvokeAsync(JSInteropConstants.NotificationComponentHelper.StartEnterAnimation,
                        $"#{GetContainerHostId(placement)} .ant-notification-fade-enter-prepare");
                    foreach (var config in entering)
                    {
                        config.AnimationClass = AnimationType.Enter;
                    }
                }

                if (_getContainer is ElementReference container
                    && (!_mountedContainers.TryGetValue(placement, out var mounted) || !mounted.Equals(container)))
                {
                    var mountedSuccessfully = await JsInvokeAsync<bool>(JSInteropConstants.AddElementTo, $"#{GetContainerHostId(placement)}", container);
                    if (mountedSuccessfully) _mountedContainers[placement] = container;
                }

                if (_stackEnabled || _stackWasEnabled)
                {
                    await JsInvokeAsync(JSInteropConstants.NotificationComponentHelper.UpdateStackPosition,
                        $"#{GetContainerHostId(placement)} .{ClassPrefix}-list", _stackEnabled, _stackThreshold, 8,
                        IsStackExpanded(placement, _configDict[placement].Count));
                }
            }
            _stackWasEnabled = _stackEnabled;
        }

        private string GetSemanticClass(string slot, string baseClass)
        {
            var custom = _semanticClassNames != null && _semanticClassNames.TryGetValue(slot, out var value) ? value : null;
            return string.Join(" ", new[] { baseClass, custom }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var custom = _semanticStyles != null && _semanticStyles.TryGetValue(slot, out var value) ? value : null;
            return string.Join(";", new[] { baseStyle, custom }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private string GetClassName(NotificationPlacement placement)
        {
            var placementStr = placement.ToString();
            placementStr = placementStr[0] == 'T'
                ? "t" + placementStr.Substring(1)
                : "b" + placementStr.Substring(1);
            var className = $"{ClassPrefix} {ClassPrefix}-css-var {ClassPrefix}-list {ClassPrefix}-" + placementStr;

            if (IsRtl())
            {
                className += $" {ClassPrefix}-rtl";
            }
            if (_stackEnabled)
            {
                className += $" {ClassPrefix}-stack";
                if (IsStackExpanded(placement, _configDict.TryGetValue(placement, out var configs) ? configs.Count : 0))
                {
                    className += $" {ClassPrefix}-stack-expanded";
                }
                if (_hoveredStackPlacements.Contains(placement))
                {
                    className += $" {ClassPrefix}-list-hovered";
                }
            }
            return className;
        }

        private bool IsStackExpanded(NotificationPlacement placement, int count) =>
            _stackEnabled && (_hoveredStackPlacements.Contains(placement) || count <= _stackThreshold);

        private void OnStackMouseEnter(NotificationPlacement placement)
        {
            if (_stackEnabled && _hoveredStackPlacements.Add(placement)) InvokeAsync(StateHasChanged);
        }

        private void OnStackMouseLeave(NotificationPlacement placement)
        {
            if (_hoveredStackPlacements.Remove(placement)) InvokeAsync(StateHasChanged);
        }

        private string GetStyle(NotificationPlacement placement)
        {
            switch (placement)
            {
                case NotificationPlacement.Top:
                    return FormattableString.Invariant($"inset: {_top}px auto auto 50%; transform: translateX(-50%);");
                case NotificationPlacement.Bottom:
                    return FormattableString.Invariant($"inset: auto auto {_bottom}px 50%; transform: translateX(-50%);");
                case NotificationPlacement.TopRight:
                    return FormattableString.Invariant($"right: 0px; top:{_top}px; bottom: auto;");
                case NotificationPlacement.TopLeft:
                    return FormattableString.Invariant($"left: 0px; top:{_top}px; bottom: auto;");
                case NotificationPlacement.BottomLeft:
                    return FormattableString.Invariant($"left: 0px; top: auto; bottom: {_bottom}px;");
                default:
                    return FormattableString.Invariant($"right: 0px; top: auto; bottom: {_bottom}px;");
            }
        }

        private bool IsRtl()
        {
            var rtl = RTL;
            if (_isRtl.HasValue)
            {
                rtl = _isRtl.Value;
            }
            return rtl;
        }

        private NotificationPlacement GetDefaultPlacement()
        {
            if (_defaultPlacement.HasValue)
            {
                return _defaultPlacement.Value;
            }

            return IsRtl() ? NotificationPlacement.TopLeft : NotificationPlacement.TopRight;
        }

        #region GlobalConfig

        private double _top = 24;
        private double _bottom = 24;
        private bool? _isRtl;
        private NotificationPlacement? _defaultPlacement;
        private double _defaultDuration = 4.5;
        private bool _defaultPauseOnHover = true;
        private bool _defaultShowProgress;
        private bool _defaultClosable = true;
        private int? _maxCount;

        private RenderFragment _defaultCloseIcon = (builder) =>
        {
            builder.OpenComponent<Icon>(0);
            builder.AddAttribute(1, "Type", "close");
            builder.AddAttribute(2, "Class", $"{ClassPrefix}-notice-close-icon");
            builder.CloseComponent();
        };

        /// <summary>
        /// modify global config
        /// </summary>
        /// <param name="defaultConfig"></param>
        private void Config(
            [NotNull] NotificationGlobalConfig defaultConfig)
        {
            if (defaultConfig == null)
            {
                return;
            }

            if (defaultConfig.Bottom != null)
            {
                _bottom = defaultConfig.Bottom.Value;
            }
            if (defaultConfig.Top != null)
            {
                _top = defaultConfig.Top.Value;
            }
            _isRtl = defaultConfig.Rtl;
            _defaultPlacement = defaultConfig.Placement;
            if (defaultConfig.Duration != null)
            {
                _defaultDuration = defaultConfig.Duration.Value;
            }
            if (defaultConfig.CloseIcon != null)
            {
                _defaultCloseIcon = defaultConfig.CloseIcon;
            }
            _defaultPauseOnHover = defaultConfig.PauseOnHover ?? true;
            _defaultShowProgress = defaultConfig.ShowProgress ?? false;
            _defaultClosable = defaultConfig.Closable ?? true;
            if (defaultConfig.Stack.HasValue)
            {
                var stack = defaultConfig.Stack.Value;
                _stackEnabled = stack.IsT0 ? stack.AsT0 : true;
                _stackThreshold = stack.IsT1 ? Math.Max(1, stack.AsT1.Threshold ?? 3) : 3;
                InvokeAsync(StateHasChanged);
            }
            if (defaultConfig.MaxCount.HasValue)
            {
                _maxCount = defaultConfig.MaxCount.Value > 0 ? defaultConfig.MaxCount : null;
                while (_maxCount is int maxCount && _orderedConfigs.Count > maxCount)
                {
                    var oldest = _orderedConfigs.FirstOrDefault(config => config.AnimationClass == AnimationType.Enter);
                    if (oldest == null) break;
                    _ = RemoveItem(oldest);
                }
            }
            _semanticClassNames = defaultConfig.ClassNames;
            _semanticStyles = defaultConfig.Styles;
            if (defaultConfig.GetContainer.HasValue)
            {
                _getContainer = defaultConfig.GetContainer;
                InvokeAsync(StateHasChanged);
            }
        }

        private NotificationConfig ExtendConfig(NotificationConfig config)
        {
            config.Placement ??= GetDefaultPlacement();
            config.Duration ??= _defaultDuration;
            config.CloseIcon ??= _defaultCloseIcon;
            config.PauseOnHover ??= _defaultPauseOnHover;
            config.ShowProgress ??= _defaultShowProgress;
            config.Closable ??= _defaultClosable;
            if (config.Title.HasValue)
            {
                config.Message = config.Title.Value;
            }
            config.Btn = config.Actions ?? config.Btn;

            return config;
        }

        #endregion GlobalConfig

        private async Task NotifyAsync(NotificationConfig option)
        {
            if (option == null)
            {
                return;
            }
            option = ExtendConfig(option);

            Debug.Assert(option.Placement != null, "option.Placement != null");
            var placement = option.Placement.Value;
            option.AnimationClass = AnimationType.EnterPrepare;
            bool canAdd = true;
            if (!_configDict.ContainsKey(placement))
            {
                canAdd = _configDict.TryAdd(placement, new List<NotificationConfig>());
            }
            if (canAdd)
            {
                if (!string.IsNullOrWhiteSpace(option.Key))
                {
                    if (_configKeyDict.TryGetValue(option.Key, out var oldConfig))
                    {
                        oldConfig.Message = option.Message;
                        oldConfig.Title = option.Title;
                        oldConfig.Description = option.Description;
                        oldConfig.Actions = option.Actions;
                        oldConfig.Btn = option.Actions ?? option.Btn;
                        await InvokeAsync(StateHasChanged);
                        return;
                    }
                    canAdd = _configKeyDict.TryAdd(option.Key, option);
                }

                if (canAdd)
                {
                    _configDict[placement].Add(option);
                    _orderedConfigs.Add(option);
                    if (_maxCount is int maxCount && _orderedConfigs.Count > maxCount)
                    {
                        var oldest = _orderedConfigs.FirstOrDefault(config => config.AnimationClass == AnimationType.Enter);
                        if (oldest != null) await RemoveItem(oldest);
                    }
                    await InvokeAsync(StateHasChanged);
                    await Remove(option);
                }
            }
        }

        private Task Remove(NotificationConfig option)
        {
            var duration = option.RemainingDuration ?? option.Duration ?? 0;
            if (duration > 0)
            {
                var cts = new CancellationTokenSource();
                option.Cts = cts;
                var stopwatch = Stopwatch.StartNew();
                var total = option.Duration ?? duration;
                var startingProgress = option.ProgressValue;
                return Task.Run(async () =>
                {
                    try
                    {
                        while (true)
                        {
                            var elapsed = stopwatch.Elapsed.TotalSeconds;
                            var remaining = duration - elapsed;
                            if (remaining <= 0) break;
                            await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(50, remaining * 1000)), cts.Token);
                            option.ProgressValue = Math.Max(0, startingProgress - 100 * stopwatch.Elapsed.TotalSeconds / total);
                            await InvokeAsync(StateHasChanged);
                        }
                        option.ProgressValue = 0;
                        await RemoveItem(option);
                    }
                    catch (OperationCanceledException)
                    {
                        var elapsed = stopwatch.Elapsed.TotalSeconds;
                        option.RemainingDuration = Math.Max(0, duration - elapsed);
                        option.ProgressValue = Math.Max(0, startingProgress - 100 * elapsed / total);
                        await InvokeAsync(StateHasChanged);
                    }
                });
            }
            return Task.CompletedTask;
        }

        private Task RemoveItem(NotificationConfig option)
        {
            //avoid user do click and option.Duration toggle twice
            if (option.AnimationClass == AnimationType.Enter)
            {
                option.AnimationClass = AnimationType.Leave;
                InvokeAsync(StateHasChanged);

                option.InvokeOnClose();

                Task.Delay(500).ContinueWith((result) =>
                {
                    Debug.Assert(option.Placement != null, "option.Placement != null");
                    if (_configDict.TryGetValue(option.Placement.Value, out var configList))
                    {
                        configList.Remove(option);
                    }
                    _orderedConfigs.Remove(option);

                    if (!string.IsNullOrWhiteSpace(option.Key))
                    {
                        _configKeyDict.TryRemove(option.Key, out var _);
                    }

                    //when next notification item fade out or add new notice item, item will toggle StateHasChanged
                    InvokeAsync(StateHasChanged);
                });
            }

            return Task.CompletedTask;
        }

        private void Destroying()
        {
            _configDict.Clear();
            _configKeyDict.Clear();
        }

        private async Task CloseAsync(string key)
        {
            if (_configKeyDict.TryGetValue(key, out var config))
            {
                await RemoveItem(config);
            }
        }

        private void OnMouseEnter(NotificationItem item)
        {
            if (item.Config.PauseOnHover != false)
            {
                item.Config.Cts?.Cancel();
            }
        }

        private async Task OnMouseLeave(NotificationItem item)
        {
            if (item.Config.PauseOnHover != false && item.Config.Duration > 0)
            {
                item.Config.RemainingDuration ??= item.Config.Duration;
                await Remove(item.Config);
            }
        }
    }
}
