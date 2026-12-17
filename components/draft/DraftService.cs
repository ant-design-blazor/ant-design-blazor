// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
#if NET8_0_OR_GREATER
using System.Runtime.CompilerServices;
#endif
using System.Text;
using System.Text.Json;
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Text.Json.Serialization.Metadata;
#endif
using System.Threading;
using System.Threading.Tasks;
using Microsoft.JSInterop;

namespace AntDesign
{
    /// <summary>
    /// Draft service implementation
    /// </summary>
    public class DraftService : IDraftService
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        , IDraftServiceJsonMetadata
#endif
    {
        private readonly IJSRuntime _jsRuntime;
        private readonly IDraftStorageProvider _defaultStorageProvider;
        private readonly Dictionary<string, CancellationTokenSource> _pendingSaves = new();
        private readonly object _lockObject = new();

        public DraftService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            _defaultStorageProvider = new LocalStorageDraftProvider(jsRuntime);
        }

        public async Task SaveDraftAsync<T>(string key, T data, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return;

            // Cancel previous pending save
            CancelPendingSave(key);

            // Create new delayed save task
            var cts = new CancellationTokenSource();
            lock (_lockObject)
            {
                _pendingSaves[key] = cts;
            }

            try
            {
                await Task.Delay(options.DelayMilliseconds, cts.Token);
                await SaveDraftImmediateAsync(key, data, options);
            }
            catch (TaskCanceledException)
            {
                // Delay was cancelled, ignore
            }
            finally
            {
                lock (_lockObject)
                {
                    if (_pendingSaves.TryGetValue(key, out var existingCts) && existingCts == cts)
                    {
                        _pendingSaves.Remove(key);
                        cts.Dispose();
                    }
                }
            }
        }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        public async Task SaveDraftWithJsonTypeInfoAsync<T>(string key, T data, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return;

            CancelPendingSave(key);
            var cts = new CancellationTokenSource();
            lock (_lockObject)
            {
                _pendingSaves[key] = cts;
            }

            try
            {
                await Task.Delay(options.DelayMilliseconds, cts.Token);
                await SaveDraftImmediateWithJsonTypeInfoAsync(key, data, jsonTypeInfo, options);
            }
            catch (TaskCanceledException)
            {
                // Delay was cancelled, ignore
            }
            finally
            {
                lock (_lockObject)
                {
                    if (_pendingSaves.TryGetValue(key, out var existingCts) && existingCts == cts)
                    {
                        _pendingSaves.Remove(key);
                        cts.Dispose();
                    }
                }
            }
        }
#endif

#if NET8_0_OR_GREATER
#if NET6_0_OR_GREATER
        [UnconditionalSuppressMessage(
#endif
            "Trimming",
            "IL2026",
            Justification = "This reflection-based compatibility overload is guarded by the runtime JSON reflection switch; trimmed and Native AOT callers can use the JsonTypeInfo overload.")]
#endif
        public async Task SaveDraftImmediateAsync<T>(string key, T data, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return;

            var draftData = new DraftData<T>
            {
                Data = data,
                Version = options.Version,
                SavedAt = DateTime.UtcNow,
                Key = key
            };

#if NET8_0_OR_GREATER
            if (!RuntimeFeature.IsDynamicCodeSupported || !JsonSerializer.IsReflectionEnabledByDefault)
            {
                throw new NotSupportedException(
                    $"Draft serialization for '{typeof(T)}' requires source-generated JSON metadata. " +
                    "Use the DraftService overload that accepts JsonTypeInfo<T> when trimming or Native AOT is enabled.");
            }
#endif
            var json = JsonSerializer.Serialize(draftData);
            var provider = options.StorageProvider ?? _defaultStorageProvider;
            await provider.SaveAsync(key, json);
        }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        public async Task SaveDraftImmediateWithJsonTypeInfoAsync<T>(string key, T data, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return;

            var draftData = new DraftData<T>
            {
                Data = data,
                Version = options.Version,
                SavedAt = DateTime.UtcNow,
                Key = key
            };

            var json = SerializeDraft(draftData, jsonTypeInfo);
            var provider = options.StorageProvider ?? _defaultStorageProvider;
            await provider.SaveAsync(key, json);
        }
#endif

#if NET8_0_OR_GREATER
#if NET6_0_OR_GREATER
        [UnconditionalSuppressMessage(
#endif
            "Trimming",
            "IL2026",
            Justification = "This reflection-based compatibility overload is guarded by the runtime JSON reflection switch; trimmed and Native AOT callers can use the JsonTypeInfo overload.")]
#endif
        public async Task<DraftData<T>> LoadDraftAsync<T>(string key, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return null;

            var provider = options.StorageProvider ?? _defaultStorageProvider;
            var json = await provider.LoadAsync(key);

            if (string.IsNullOrEmpty(json))
                return null;

            try
            {
#if NET8_0_OR_GREATER
                if (!RuntimeFeature.IsDynamicCodeSupported || !JsonSerializer.IsReflectionEnabledByDefault)
                {
                    throw new NotSupportedException(
                        $"Draft deserialization for '{typeof(T)}' requires source-generated JSON metadata. " +
                        "Use the DraftService overload that accepts JsonTypeInfo<T> when trimming or Native AOT is enabled.");
                }
#endif
                var draftData = JsonSerializer.Deserialize<DraftData<T>>(json);

                // Version check
                if (options.EnableVersionCheck && draftData.Version != options.Version)
                {
                    return null;
                }

                return draftData;
            }
            catch
            {
                return null;
            }
        }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        public async Task<DraftData<T>> LoadDraftWithJsonTypeInfoAsync<T>(string key, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return null;

            var provider = options.StorageProvider ?? _defaultStorageProvider;
            var json = await provider.LoadAsync(key);
            if (string.IsNullOrEmpty(json)) return null;

            try
            {
                var draftData = DeserializeDraft(json, jsonTypeInfo);
                if (options.EnableVersionCheck && draftData.Version != options.Version)
                {
                    return null;
                }

                return draftData;
            }
            catch
            {
                return null;
            }
        }
#endif

        public async Task RemoveDraftAsync(string key, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            var provider = options.StorageProvider ?? _defaultStorageProvider;
            await provider.RemoveAsync(key);
        }

        public async Task<bool> HasDraftAsync(string key, DraftOptions options = null)
        {
            options ??= new DraftOptions { Key = key };
            if (!options.Enabled) return false;

            var provider = options.StorageProvider ?? _defaultStorageProvider;
            var exists = await provider.ExistsAsync(key);

            if (!exists) return false;

            // If version check is enabled, need to validate version
            if (options.EnableVersionCheck)
            {
                var json = await provider.LoadAsync(key);
                if (string.IsNullOrEmpty(json))
                    return false;

                try
                {
                    using var document = JsonDocument.Parse(json);
                    var root = document.RootElement;
                    var version = root.TryGetProperty(nameof(DraftData<object>.Version), out var versionElement) && versionElement.ValueKind != JsonValueKind.Null
                        ? versionElement.GetString()
                        : null;
                    return version == options.Version;
                }
                catch
                {
                    return false;
                }
            }

            return true;
        }

        public void CancelPendingSave(string key)
        {
            lock (_lockObject)
            {
                if (_pendingSaves.TryGetValue(key, out var cts))
                {
                    cts.Cancel();
                    _pendingSaves.Remove(key);
                    cts.Dispose();
                }
            }
        }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        private static string SerializeDraft<T>(DraftData<T> draft, JsonTypeInfo<T> jsonTypeInfo)
        {
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                writer.WriteStartObject();
                writer.WritePropertyName(nameof(DraftData<T>.Data));
                JsonSerializer.Serialize(writer, draft.Data, jsonTypeInfo);
                writer.WriteString(nameof(DraftData<T>.Version), draft.Version);
                writer.WriteString(nameof(DraftData<T>.SavedAt), draft.SavedAt);
                writer.WriteString(nameof(DraftData<T>.Key), draft.Key);
                writer.WriteEndObject();
            }

            return Encoding.UTF8.GetString(stream.ToArray());
        }

        private static DraftData<T> DeserializeDraft<T>(string json, JsonTypeInfo<T> jsonTypeInfo)
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            var data = root.TryGetProperty(nameof(DraftData<T>.Data), out var dataElement)
                ? JsonSerializer.Deserialize(dataElement, jsonTypeInfo)
                : default;
            var version = root.TryGetProperty(nameof(DraftData<T>.Version), out var versionElement) && versionElement.ValueKind != JsonValueKind.Null
                ? versionElement.GetString()
                : null;
            var savedAt = root.TryGetProperty(nameof(DraftData<T>.SavedAt), out var savedAtElement)
                ? savedAtElement.GetDateTime()
                : default;
            var key = root.TryGetProperty(nameof(DraftData<T>.Key), out var keyElement) && keyElement.ValueKind != JsonValueKind.Null
                ? keyElement.GetString()
                : null;

            return new DraftData<T>
            {
                Data = data,
                Version = version,
                SavedAt = savedAt,
                Key = key
            };
        }
#endif
    }
}
