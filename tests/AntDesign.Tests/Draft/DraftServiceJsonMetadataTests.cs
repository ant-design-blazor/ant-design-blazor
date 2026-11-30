#if NET8_0_OR_GREATER
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading.Tasks;
using AntDesign;
using Moq;
using Microsoft.JSInterop;
using Xunit;

namespace AntDesign.Tests.Draft;

public class DraftServiceJsonMetadataTests
{
    [Fact]
    public async Task SaveAndLoadDraft_UsesSuppliedJsonTypeInfo()
    {
        var storage = new MemoryDraftStorageProvider();
        var service = new DraftService(Mock.Of<IJSRuntime>());
        var options = new DraftOptions
        {
            Key = "profile",
            Version = "3",
            StorageProvider = storage,
            EnableVersionCheck = true
        };
        var payload = new DraftTestPayload { Name = "Ada", Revision = 7 };
        JsonTypeInfo<DraftTestPayload> metadata = DraftTestJsonContext.Default.DraftTestPayload;

        await service.SaveDraftImmediateAsync(options.Key, payload, metadata, options);

        var loaded = await service.LoadDraftAsync(options.Key, metadata, options);

        Assert.NotNull(loaded);
        Assert.Equal(payload.Name, loaded.Data.Name);
        Assert.Equal(payload.Revision, loaded.Data.Revision);
        Assert.Equal(options.Version, loaded.Version);
        Assert.True(await service.HasDraftAsync(options.Key, options));
    }

    [Fact]
    public async Task LoadDraft_WithMismatchedVersion_ReturnsNull()
    {
        var storage = new MemoryDraftStorageProvider();
        var service = new DraftService(Mock.Of<IJSRuntime>());
        var metadata = DraftTestJsonContext.Default.DraftTestPayload;

        await service.SaveDraftImmediateAsync(
            "profile",
            new DraftTestPayload { Name = "Ada", Revision = 7 },
            metadata,
            new DraftOptions { Key = "profile", Version = "old", StorageProvider = storage });

        var loaded = await service.LoadDraftAsync(
            "profile",
            metadata,
            new DraftOptions { Key = "profile", Version = "new", StorageProvider = storage });

        Assert.Null(loaded);
    }

    private sealed class MemoryDraftStorageProvider : IDraftStorageProvider
    {
        private readonly Dictionary<string, string> _drafts = new();

        public Task SaveAsync(string key, string data)
        {
            _drafts[key] = data;
            return Task.CompletedTask;
        }

        public Task<string> LoadAsync(string key)
        {
            _drafts.TryGetValue(key, out var data);
            return Task.FromResult(data);
        }

        public Task RemoveAsync(string key)
        {
            _drafts.Remove(key);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string key) => Task.FromResult(_drafts.ContainsKey(key));
    }
}

public sealed class DraftTestPayload
{
    public string Name { get; set; }
    public int Revision { get; set; }
}

[JsonSerializable(typeof(DraftTestPayload))]
internal partial class DraftTestJsonContext : JsonSerializerContext
{
}

#endif
