// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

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

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        /// <summary>
        /// Save draft with delay using statically generated JSON metadata.
        /// </summary>
        public Task SaveDraftAsync<T>(string key, T data, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null);
#endif

        /// <summary>
        /// Save draft immediately without delay.
        /// </summary>
        /// <typeparam name="T">The data type</typeparam>
        /// <param name="key">The draft key</param>
        /// <param name="data">The data</param>
        /// <param name="options">The configuration options</param>
        public Task SaveDraftImmediateAsync<T>(string key, T data, DraftOptions options = null);

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        /// <summary>
        /// Save draft immediately using statically generated JSON metadata.
        /// </summary>
        public Task SaveDraftImmediateAsync<T>(string key, T data, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null);
#endif

        /// <summary>
        /// Load draft.
        /// </summary>
        /// <typeparam name="T">The data type</typeparam>
        /// <param name="key">The draft key</param>
        /// <param name="options">The configuration options</param>
        /// <returns>Draft data, or null if not exists or version mismatch</returns>
        public Task<DraftData<T>> LoadDraftAsync<T>(string key, DraftOptions options = null);

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        /// <summary>
        /// Load draft using statically generated JSON metadata.
        /// </summary>
        public Task<DraftData<T>> LoadDraftAsync<T>(string key, JsonTypeInfo<T> jsonTypeInfo, DraftOptions options = null);
#endif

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
}
