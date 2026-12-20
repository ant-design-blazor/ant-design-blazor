// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
#if NET7_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif
using System.Text.Json;
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Text.Json.Serialization.Metadata;
#endif
using AntDesign.Core.Helpers;
using AntDesign.Core.Helpers.MemberPath;

namespace AntDesign
{
    [GeneratePathAccessors]
    public class UploadFileItem
    {
        /// <summary>
        /// GUID to identify the file
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// The file name
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Percentage uploaded
        /// </summary>
        public int Percent { get; set; }

        /// <summary>
        /// Object URL for the file
        /// </summary>
        public string ObjectURL { get; set; }

        /// <summary>
        /// URL for the actual file
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Response from the server
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// State of the upload
        /// </summary>
        public UploadState State { get; set; }

        /// <summary>
        /// Size of the file
        /// </summary>
        public long Size { get; set; }

        /// <summary>
        /// Extension for the file
        /// </summary>
        public string Ext { get; set; }

        /// <summary>
        /// Type of file
        /// </summary>
        public string Type { get; set; }

        public TResponseModel GetResponse<TResponseModel>()
        {
            return GetResponse<TResponseModel>(JsonSerializerHelper.DefaultOptions);
        }

        public TResponseModel GetResponse<TResponseModel>(JsonSerializerOptions options)
        {
#if NET7_0_OR_GREATER
            return DeserializeResponse<TResponseModel>(options ?? JsonSerializerHelper.DefaultOptions);
#else
            return JsonSerializer.Deserialize<TResponseModel>(this.Response, options: options ?? JsonSerializerHelper.DefaultOptions);
#endif
        }

#if NET7_0_OR_GREATER
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection-based overload remains for compatibility. AOT callers can supply generated metadata through options or use the JsonTypeInfo overload.")]
        [UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection-based overload remains for compatibility. AOT callers can supply generated metadata through options or use the JsonTypeInfo overload.")]
        private TResponseModel DeserializeResponse<TResponseModel>(JsonSerializerOptions options)
        {
#if NET8_0_OR_GREATER
            if (!JsonSerializer.IsReflectionEnabledByDefault)
            {
                try
                {
                    return (TResponseModel)JsonSerializer.Deserialize(this.Response, options.GetTypeInfo(typeof(TResponseModel)));
                }
                catch (NotSupportedException exception)
                {
                    throw new NotSupportedException(
                        $"No source-generated JSON metadata is configured for '{typeof(TResponseModel)}'. Call {nameof(GetResponse)} with generated metadata.", exception);
                }
            }
#endif
            return JsonSerializer.Deserialize<TResponseModel>(this.Response, options: options);
        }
#endif

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        /// <summary>
        /// Deserialize the upload response with statically generated JSON metadata.
        /// </summary>
        public TResponseModel GetResponse<TResponseModel>(JsonTypeInfo<TResponseModel> jsonTypeInfo = null)
        {
            if (jsonTypeInfo == null)
            {
                return GetResponse<TResponseModel>();
            }

            return JsonSerializer.Deserialize(this.Response, jsonTypeInfo);
        }
#endif

        /// <summary>
        /// File extensions that are considered images
        /// </summary>
        public static HashSet<string> ImageExtensions { get; set; } = new(StringComparer.InvariantCultureIgnoreCase) { ".jpg", ".png", ".gif", ".ico", ".jfif", ".jpeg", ".bmp", ".tga", ".svg", ".tif", ".webp" };

        /// <summary>
        /// Check if the file is a picture. See <see cref="ImageExtensions"/> for the extensions which will cause this to return true.
        /// </summary>
        /// <returns>Boolean indicating if the file is a picture or not.</returns>
        public bool IsPicture()
        {
            if (string.IsNullOrEmpty(Ext))
            {
                var lastIndex = FileName.LastIndexOf('.');
                if (lastIndex < 0) return false;
                Ext = FileName[lastIndex..];
            }
            return ImageExtensions.Contains(Ext);
        }
    }
}
