// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Text.Json.Serialization.Metadata;
#endif

namespace AntDesign
{
    /// <summary>
    /// Draft service interface.
    /// </summary>
    public interface IDraftService
    {
        /// <summary>
        /// Save draft with delay.
        /// </summary>
        /// <typeparam name="T">The data type</typeparam>
        /// <param name="key">The draft key</param>
        /// <param name="data">The data</param>
        /// <param name="options">The configuration options</param>
        public Task SaveDraftAsync<T>(string key, T data, DraftOptions options = null);

        /// <summary>
        /// Save draft immediately without delay.
        /// </summary>
        /// <typeparam name="T">The data type</typeparam>
        /// <param name="key">The draft key</param>
        /// <param name="data">The data</param>
        /// <param name="options">The configuration options</param>
        public Task SaveDraftImmediateAsync<T>(string key, T data, DraftOptions options = null);

        /// <summary>
        /// Load draft.
        /// </summary>
        /// <typeparam name="T">The data type</typeparam>
        /// <param name="key">The draft key</param>
        /// <param name="options">The configuration options</param>
        /// <returns>Draft data, or null if not exists or version mismatch</returns>
        public Task<DraftData<T>> LoadDraftAsync<T>(string key, DraftOptions options = null);

        /// <summary>
        /// Remove draft.
        /// </summary>
        /// <param name="key">The draft key</param>
        /// <param name="options">The configuration options</param>
        public Task RemoveDraftAsync(string key, DraftOptions options = null);

        /// <summary>
        /// Check if draft exists.
        /// </summary>
        /// <param name="key">The draft key</param>
        /// <param name="options">The configuration options</param>
        /// <returns>True if exists and version matches</returns>
        public Task<bool> HasDraftAsync(string key, DraftOptions options = null);

        /// <summary>
        /// Cancel pending delay save.
        /// </summary>
        /// <param name="key">The draft key</param>
        public void CancelPendingSave(string key);
    }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
    /// <summary>
    /// Optional JSON metadata-aware operations for draft services.
    /// Implement this interface to support trimmed and Native AOT applications
    /// without adding members to <see cref="IDraftService"/>.
    /// </summary>
    public interface IDraftServiceJsonMetadata
    {
        Task SaveDraftWithJsonTypeInfoAsync<T>(string key, T data, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null);

        Task SaveDraftImmediateWithJsonTypeInfoAsync<T>(string key, T data, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null);

        Task<DraftData<T>> LoadDraftWithJsonTypeInfoAsync<T>(string key, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null);
    }

    /// <summary>
    /// Convenience methods for draft services that support generated JSON metadata.
    /// </summary>
    public static class DraftServiceJsonMetadataExtensions
    {
        public static Task SaveDraftAsync<T>(this IDraftService service, string key, T data, JsonTypeInfo<T> jsonTypeInfo = null, DraftOptions options = null)
        {
            return jsonTypeInfo == null
                ? service.SaveDraftAsync(key, data, options)
                : GetMetadataService(service).SaveDraftWithJsonTypeInfoAsync(key, data, jsonTypeInfo, options);
        }

        public static Task SaveDraftImmediateAsync<T>(this IDraftService service, string key, T data, JsonTypeInfo<T> jsonTypeInfo = null, DraftOptions options = null)
        {
            return jsonTypeInfo == null
                ? service.SaveDraftImmediateAsync(key, data, options)
                : GetMetadataService(service).SaveDraftImmediateWithJsonTypeInfoAsync(key, data, jsonTypeInfo, options);
        }

        public static Task<DraftData<T>> LoadDraftAsync<T>(this IDraftService service, string key, JsonTypeInfo<T> jsonTypeInfo = null, DraftOptions options = null)
        {
            return jsonTypeInfo == null
                ? service.LoadDraftAsync<T>(key, options)
                : GetMetadataService(service).LoadDraftWithJsonTypeInfoAsync(key, jsonTypeInfo, options);
        }

        private static IDraftServiceJsonMetadata GetMetadataService(IDraftService service)
        {
            if (service is IDraftServiceJsonMetadata metadataService)
            {
                return metadataService;
            }

            throw new NotSupportedException($"The registered draft service '{service?.GetType().FullName}' does not support generated JSON metadata. Implement {nameof(IDraftServiceJsonMetadata)} to use this overload.");
        }
    }
#endif
}
