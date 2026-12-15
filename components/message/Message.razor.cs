// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /**
    <summary>
    <para>Display global messages as feedback in response to user operations.</para>

    <h2>When To Use</h2>
    <list type="bullet">
        <item>To provide feedback such as success, warning, error etc.</item>
        <item>A message is displayed at top and center and will be dismissed automatically, as a non-interrupting light-weighted prompt.</item>
    </list>
    </summary>
    <seealso cref="IMessageService" />
    <seealso cref="MessageConfig" />
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Feedback, "https://gw.alipayobjects.com/zos/alicdn/hAkKTIW0K/Message.svg", Title = "Message", SubTitle = "全局提示")]
    public partial class Message : AntDomComponentBase
    {
        [Inject]
        private MessageService MessageService { get; set; }

        protected override void OnInitialized()
        {
            if (MessageService != null)
            {
                MessageService.OnOpening += NotifyAsync;
                MessageService.OnDestroy += Destroy;
                MessageService.OnConfig += Config;
            }

            ClassMapper
                .Add(PrefixCls)
                .If($"{PrefixCls}-rtl", () => RTL);
        }

        protected override void Dispose(bool disposing)
        {
            MessageService.OnOpening -= NotifyAsync;
            MessageService.OnDestroy -= Destroy;
            MessageService.OnConfig -= Config;
            base.Dispose(disposing);
        }

        #region global config

        protected const string PrefixCls = "ant-message";

        private double _duration = 3;

        private int _maxCount = 0;

        private double _top = 24;

        private bool _pauseOnHover = true;

        private Dictionary<string, string> _semanticClassNames;

        private Dictionary<string, string> _semanticStyles;

        private Func<MessageConfig, IReadOnlyDictionary<string, string>> _semanticClassNamesFunc;

        private Func<MessageConfig, IReadOnlyDictionary<string, string>> _semanticStylesFunc;

        private MessageConfig _semanticContextConfig;

        private void Config(MessageGlobalConfig globalConfig)
        {
            _duration = globalConfig.Duration;
            _maxCount = globalConfig.MaxCount;
            _top = globalConfig.Top;
            _pauseOnHover = globalConfig.PauseOnHover;
            _semanticClassNames = globalConfig.ClassNames;
            _semanticStyles = globalConfig.Styles;
            _semanticClassNamesFunc = globalConfig.ClassNamesFunc;
            _semanticStylesFunc = globalConfig.StylesFunc;
            //_rtl = globalConfig.Rtl;
        }

        private MessageConfig Extend(MessageConfig config)
        {
            config.Duration ??= _duration;
            config.RemainingDuration = null;
            config.TimerStopwatch = null;
            config.Cts = null;
            if (string.IsNullOrWhiteSpace(config.Key))
            {
                config.Key = Guid.NewGuid().ToString();
            }
            return config;
        }

        private string GetSemanticClass(string slot, string baseClass = null)
        {
            var classes = _semanticClassNamesFunc?.Invoke(_semanticContextConfig) ?? _semanticClassNames;
            var custom = classes != null && classes.TryGetValue(slot, out var value) ? value : null;
            return string.Join(" ", new[] { baseClass, custom }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var styles = _semanticStylesFunc?.Invoke(_semanticContextConfig) ?? _semanticStyles;
            var custom = styles != null && styles.TryGetValue(slot, out var value) ? value : null;
            return string.Join(";", new[] { baseStyle, custom }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        #endregion global config

        private readonly ConcurrentDictionary<string, MessageConfig> _configDict
            = new ConcurrentDictionary<string, MessageConfig>();

        private static int _counter = 0;

        private Task NotifyAsync(MessageConfig config)
        {
            Debug.Assert(config != null);
            config = Extend(config);
            _semanticContextConfig = config;
            if (_maxCount > 0)
            {
                var count = _configDict.Count;
                if (count >= _maxCount)
                {
                    var removeConfig = _configDict.First().Value;
                    var firstKey = removeConfig.Key;

                    removeConfig.Cts?.Cancel();
                    _configDict.TryRemove(firstKey, out _);
                }
            }

            if (_configDict.TryGetValue(config.Key, out var oldConfig))
            {
                oldConfig.Cts?.Cancel();
                oldConfig.Cts = null;
                oldConfig.TimerStopwatch = null;
                oldConfig.Type = config.Type;
                oldConfig.Content = config.Content;
                oldConfig.Icon = config.Icon;
                oldConfig.Duration = config.Duration;
                oldConfig.PauseOnHover = config.PauseOnHover;
                oldConfig.ClassName = config.ClassName;
                oldConfig.Style = config.Style;
                oldConfig.ClassNames = config.ClassNames;
                oldConfig.Styles = config.Styles;
                oldConfig.ClassNamesFunc = config.ClassNamesFunc;
                oldConfig.StylesFunc = config.StylesFunc;
                oldConfig.OnClick = config.OnClick;
                oldConfig.RemainingDuration = config.Duration;
                oldConfig.AnimationClass = MessageAnimationType.Enter;
                config = oldConfig;
            }
            else
            {
                config.Order = Interlocked.Increment(ref _counter);
                _configDict.TryAdd(config.Key, config);
            }

            InvokeAsync(StateHasChanged);

            return TimingRemove(config);
        }

        private Task TimingRemove(MessageConfig config)
        {
            var duration = config.RemainingDuration ?? config.Duration ?? 0;
            if (duration > 0)
            {
                var cts = new CancellationTokenSource();
                config.Cts = cts;
                config.RemainingDuration = duration;
                var stopwatch = Stopwatch.StartNew();
                config.TimerStopwatch = stopwatch;
                return RemoveAfterDelay(config, cts, stopwatch, duration);
            }
            else
            {
                return new Task(() =>
                {
                    RemoveItem(config);
                });
            }
        }

        private Task RemoveItem(MessageConfig config)
        {
            //avoid user do click and option.Duration toggle twice
            if (config.AnimationClass == MessageAnimationType.Enter)
            {
                config.AnimationClass = MessageAnimationType.Leave;
                InvokeAsync(StateHasChanged);
                config.InvokeOnClose();

                if (config.WaitForAnimation)
                {
                    return Task.Delay(500)
                        .ContinueWith((result) =>
                        {
                            _configDict.TryRemove(config.Key, out _);
                            InvokeAsync(StateHasChanged);
                        }, TaskScheduler.Current);
                }
                else
                {
                    _ = Task.Run(async () =>
                    {
                        await Task.Delay(500);
                        _configDict.TryRemove(config.Key, out _);
                        await InvokeAsync(StateHasChanged);
                    });
                    return Task.CompletedTask;
                }
            }

            return Task.CompletedTask;
        }

        private void Destroy()
        {
            foreach (var config in _configDict.Values)
            {
                config.Cts?.Cancel();
            }
            _configDict.Clear();
            InvokeAsync(StateHasChanged);
        }

        private async Task RemoveAfterDelay(MessageConfig config, CancellationTokenSource cts, Stopwatch stopwatch, double duration)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(duration), cts.Token);
                if (!ReferenceEquals(config.Cts, cts))
                {
                    return;
                }

                config.Cts = null;
                config.TimerStopwatch = null;
                config.RemainingDuration = 0;
                await RemoveItem(config);
            }
            catch (OperationCanceledException)
            {
                if (ReferenceEquals(config.Cts, cts))
                {
                    config.RemainingDuration = Math.Max(0, duration - stopwatch.Elapsed.TotalSeconds);
                    config.TimerStopwatch = null;
                    config.Cts = null;
                }
            }
            finally
            {
                cts.Dispose();
            }
        }

        private bool ShouldPauseOnHover(MessageConfig config) => config.PauseOnHover ?? _pauseOnHover;

        private void OnMouseEnter(MessageItem item)
        {
            var config = item.Config;
            if (!ShouldPauseOnHover(config) || config.Cts is not { } cts)
            {
                return;
            }

            var elapsed = config.TimerStopwatch?.Elapsed.TotalSeconds ?? 0;
            var duration = config.RemainingDuration ?? config.Duration ?? 0;
            try
            {
                cts.Cancel();
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            config.RemainingDuration = Math.Max(0, duration - elapsed);
            config.TimerStopwatch = null;
            config.Cts = null;
        }

        private void OnMouseLeave(MessageItem item)
        {
            var config = item.Config;
            if (!ShouldPauseOnHover(config))
            {
                return;
            }

            if (config.RemainingDuration is <= 0)
            {
                _ = RemoveItem(config);
            }
            else if (config.Duration > 0)
            {
                _ = TimingRemove(config);
            }
        }
    }
}
