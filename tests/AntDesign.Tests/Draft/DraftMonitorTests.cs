// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Locales;
using Bunit;
using Xunit;

namespace AntDesign.Tests.Draft
{
    public class DraftMonitorTests : AntDesignTestBase
    {
        [Theory]
        [InlineData(null)]
        [InlineData("Saved at: {time}")]
        [InlineData("Saved at: ${time}")]
        public void Recovery_dialog_shows_the_saved_time(string? recoveryContent)
        {
            var savedAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
            var draft = new DraftData<string> { Data = "text", SavedAt = savedAt };
            var storage = new MemoryStorage { ["draft"] = JsonSerializer.Serialize(draft) };

            // Most locales have no texts for the draft and use these defaults.
            var locale = new DraftLocale();
            if (recoveryContent != null)
            {
                locale.RecoveryContent = recoveryContent;
            }

            JSInterop.Mode = JSRuntimeMode.Loose;
            var container = RenderComponent<ComfirmContainer>();
            RenderComponent<DraftMonitor<string>>(p => p
                .Add(x => x.Data, "")
                .Add(x => x.Locale, locale)
                .Add(x => x.Options, new DraftOptions { Key = "draft", StorageProvider = storage, EnableVersionCheck = false }));

            container.WaitForAssertion(() =>
                Assert.EndsWith($"Saved at: {savedAt.ToLocalTime():yyyy-MM-dd HH:mm:ss}", container.Find(".ant-modal-confirm-content").TextContent.Trim()));
        }

        private sealed class MemoryStorage : Dictionary<string, string>, IDraftStorageProvider
        {
            public Task SaveAsync(string key, string data)
            {
                this[key] = data;
                return Task.CompletedTask;
            }

            public Task<string> LoadAsync(string key) => Task.FromResult(this[key]);

            public Task RemoveAsync(string key)
            {
                Remove(key);
                return Task.CompletedTask;
            }

            public Task<bool> ExistsAsync(string key) => Task.FromResult(ContainsKey(key));
        }
    }
}
