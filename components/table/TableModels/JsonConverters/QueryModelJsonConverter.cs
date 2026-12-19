using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AntDesign.TableModels;
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Text.Json.Serialization.Metadata;
#endif

namespace AntDesign.TableModels.JsonConverters
{
    public class QueryModelJsonConverter : JsonConverterFactory
    {
        private const string TypePropertyName = "$type";
        private static readonly ConcurrentDictionary<Type, JsonConverter> RegisteredQueryModelConverters = new();
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        private static readonly ConcurrentDictionary<string, Func<string, ITableSortModel>> RegisteredSortReaders = new(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, Func<ITableSortModel, string>> RegisteredSortWriters = new(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, Func<string, ITableFilterModel>> RegisteredFilterReaders = new(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, Func<ITableFilterModel, string>> RegisteredFilterWriters = new(StringComparer.Ordinal);

        /// <summary>
        /// Registers a closed query model converter without runtime generic construction.
        /// A source generator or application module initializer can call this for every used item type.
        /// </summary>
        public static void Register<TItem>()
        {
            RegisteredQueryModelConverters[typeof(QueryModel<TItem>)] = new QueryModelConverterInner<TItem>();
        }

        /// <summary>
        /// Registers source-generated JSON metadata for a closed sort model type.
        /// </summary>
        public static void RegisterSortModel<TField>(JsonTypeInfo<SortModel<TField>> jsonTypeInfo)
        {
            if (jsonTypeInfo == null) throw new ArgumentNullException(nameof(jsonTypeInfo));
            var typeName = typeof(SortModel<TField>).AssemblyQualifiedName;
            RegisteredSortReaders[typeName] = json => (ITableSortModel)JsonSerializer.Deserialize(json, jsonTypeInfo);
            RegisteredSortWriters[typeName] = model => JsonSerializer.Serialize((SortModel<TField>)model, jsonTypeInfo);
        }

        /// <summary>
        /// Registers source-generated JSON metadata for a closed filter model type.
        /// </summary>
        public static void RegisterFilterModel<TField>(JsonTypeInfo<FilterModel<TField>> jsonTypeInfo)
        {
            if (jsonTypeInfo == null) throw new ArgumentNullException(nameof(jsonTypeInfo));
            var typeName = typeof(FilterModel<TField>).AssemblyQualifiedName;
            RegisteredFilterReaders[typeName] = json => (ITableFilterModel)JsonSerializer.Deserialize(json, jsonTypeInfo);
            RegisteredFilterWriters[typeName] = model => JsonSerializer.Serialize((FilterModel<TField>)model, jsonTypeInfo);
        }
#endif

        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert == typeof(QueryModel) || 
                   (typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(QueryModel<>));
        }

        public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        {
#if NET6_0_OR_GREATER
            if (RegisteredQueryModelConverters.TryGetValue(typeToConvert, out var registeredConverter))
            {
                return registeredConverter;
            }
            if (typeToConvert == typeof(QueryModel))
            {
                return new QueryModelConverterInner<object>();
            }
#if NET8_0_OR_GREATER
            if (!JsonSerializer.IsReflectionEnabledByDefault)
            {
                throw new NotSupportedException($"Register the closed query model type '{typeToConvert}' with {nameof(Register)} for trimming and Native AOT.");
            }
#endif
#endif
            return CreateReflectionConverter(typeToConvert);
        }

#if NET6_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection converter factory preserves the legacy JIT behavior. Native AOT callers register closed query model converters.")]
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2055", Justification = "The reflection converter factory preserves the legacy JIT behavior. Native AOT callers register closed query model converters.")]
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2067", Justification = "The reflection converter factory preserves the legacy JIT behavior. Native AOT callers register closed query model converters.")]
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection converter factory preserves the legacy JIT behavior. Native AOT callers register closed query model converters.")]
#endif
        private static JsonConverter CreateReflectionConverter(Type typeToConvert)
        {
            Type converterType;
            if (typeToConvert.IsGenericType)
            {
                Type elementType = typeToConvert.GetGenericArguments()[0];
                converterType = typeof(QueryModelConverterInner<>).MakeGenericType(elementType);
            }
            else
            {
                converterType = typeof(QueryModelConverterInner<object>);
            }
            
            return (JsonConverter)Activator.CreateInstance(converterType);
        }

        private class QueryModelConverterInner<T> : JsonConverter<QueryModel>
        {
#if NET6_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Assembly-qualified type resolution remains for JIT compatibility. Trimmed and Native AOT callers register each closed sort and filter model with generated metadata.")]
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2057", Justification = "Assembly-qualified type resolution remains for JIT compatibility. Trimmed and Native AOT callers register each closed sort and filter model with generated metadata.")]
#endif
            private Type ResolveType(string typeFullName)
            {
                try
                {
                    // First try direct type resolution
                    var type = Type.GetType(typeFullName);
                    if (type != null)
                        return type;

                    // If that fails, try parsing the type name and assembly name separately
                    var parts = typeFullName.Split(',');
                    if (parts.Length < 2)
                        return null;

                    var typeName = parts[0].Trim();
                    var assemblyName = parts[1].Trim();

                    // Try to find the type in the current assembly domain
                    foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        if (assembly.GetName().Name == assemblyName.Split(',')[0])
                        {
                            type = assembly.GetType(typeName);
                            if (type != null)
                                return type;
                        }
                    }

                    return null;
                }
                catch
                {
                    return null;
                }
            }

            public override QueryModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            {
                if (reader.TokenType != JsonTokenType.StartObject)
                {
                    throw new JsonException("Expected StartObject token");
                }

                int pageIndex = 0;
                int pageSize = 0;
                int startIndex = 0;
                List<ITableSortModel> sortModel = new();
                List<ITableFilterModel> filterModel = new();

                while (reader.Read())
                {
                    if (reader.TokenType == JsonTokenType.EndObject)
                    {
                        break;
                    }

                    if (reader.TokenType != JsonTokenType.PropertyName)
                    {
                        throw new JsonException("Expected PropertyName token");
                    }

                    string propertyName = reader.GetString();
                    reader.Read();

                    switch (propertyName.ToLowerInvariant())
                    {
                        case "pageindex":
                            pageIndex = reader.GetInt32();
                            break;
                        case "pagesize":
                            pageSize = reader.GetInt32();
                            break;
                        case "startindex":
                            startIndex = reader.GetInt32();
                            break;
                        case "sortmodel":
                            if (reader.TokenType != JsonTokenType.StartArray)
                            {
                                throw new JsonException("Expected StartArray token for sortModel");
                            }

                            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                            {
                                if (reader.TokenType != JsonTokenType.StartObject)
                                {
                                    throw new JsonException("Expected StartObject token for sort model item");
                                }

                                string typeFullName = null;
                                JsonDocument itemDoc = null;

                                try
                                {
                                    using (var jsonDoc = JsonDocument.ParseValue(ref reader))
                                    {
                                        var root = jsonDoc.RootElement;
                                        if (root.TryGetProperty(TypePropertyName, out var typeProperty))
                                        {
                                            typeFullName = typeProperty.GetString();
                                        }
                                        itemDoc = JsonDocument.Parse(root.GetRawText());
                                    }

                                    sortModel.Add(DeserializeSortModel(typeFullName, itemDoc.RootElement.GetRawText(), options));
                                }
                                finally
                                {
                                    itemDoc?.Dispose();
                                }
                            }
                            break;
                        case "filtermodel":
                            if (reader.TokenType != JsonTokenType.StartArray)
                            {
                                throw new JsonException("Expected StartArray token for filterModel");
                            }

                            while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
                            {
                                if (reader.TokenType != JsonTokenType.StartObject)
                                {
                                    throw new JsonException("Expected StartObject token for filter model item");
                                }

                                string typeFullName = null;
                                JsonDocument itemDoc = null;

                                try
                                {
                                    using (var jsonDoc = JsonDocument.ParseValue(ref reader))
                                    {
                                        var root = jsonDoc.RootElement;
                                        if (root.TryGetProperty(TypePropertyName, out var typeProperty))
                                        {
                                            typeFullName = typeProperty.GetString();
                                        }
                                        itemDoc = JsonDocument.Parse(root.GetRawText());
                                    }

                                    filterModel.Add(DeserializeFilterModel(typeFullName, itemDoc.RootElement.GetRawText(), options));
                                }
                                finally
                                {
                                    itemDoc?.Dispose();
                                }
                            }
                            break;
                    }
                }

                return new QueryModel<T>(pageIndex, pageSize, startIndex, sortModel, filterModel);
            }

            public override void Write(Utf8JsonWriter writer, QueryModel value, JsonSerializerOptions options)
            {
                writer.WriteStartObject();

                writer.WriteNumber("pageIndex", value.PageIndex);
                writer.WriteNumber("pageSize", value.PageSize);
                writer.WriteNumber("startIndex", value.StartIndex);

                writer.WriteStartArray("sortModel");
                foreach (var sort in value.SortModel)
                {
                    var sortTypeName = sort.GetType().AssemblyQualifiedName;
                    var json = SerializeSortModel(sort, sortTypeName, options);
                    using var doc = JsonDocument.Parse(json);
                    writer.WriteStartObject();
                    writer.WriteString(TypePropertyName, sortTypeName);
                    foreach (var property in doc.RootElement.EnumerateObject())
                    {
                        property.WriteTo(writer);
                    }
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();

                writer.WriteStartArray("filterModel");
                foreach (var filter in value.FilterModel)
                {
                    var filterTypeName = filter.GetType().AssemblyQualifiedName;
                    var json = SerializeFilterModel(filter, filterTypeName, options);
                    using var doc = JsonDocument.Parse(json);
                    writer.WriteStartObject();
                    writer.WriteString(TypePropertyName, filterTypeName);
                    foreach (var property in doc.RootElement.EnumerateObject())
                    {
                        property.WriteTo(writer);
                    }
                    writer.WriteEndObject();
                }
                writer.WriteEndArray();

                writer.WriteEndObject();
            }

#if NET6_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed sort models with generated metadata.")]
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed sort models with generated metadata.")]
#endif
            private ITableSortModel DeserializeSortModel(string typeFullName, string json, JsonSerializerOptions options)
            {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
                if (!string.IsNullOrEmpty(typeFullName) && RegisteredSortReaders.TryGetValue(typeFullName, out var registeredReader))
                {
                    return registeredReader(json);
                }
#endif
#if NET8_0_OR_GREATER
                if (!JsonSerializer.IsReflectionEnabledByDefault)
                {
                    throw new NotSupportedException($"Register sort model '{typeFullName}' with {nameof(RegisterSortModel)} and generated JSON metadata for trimming and Native AOT.");
                }
#endif
                var type = string.IsNullOrEmpty(typeFullName) ? null : ResolveType(typeFullName);
                var modelType = type == null
                    ? typeof(SortModel<T>)
                    : type.IsGenericTypeDefinition ? type.MakeGenericType(typeof(T)) : type;
                return (ITableSortModel)JsonSerializer.Deserialize(json, modelType, options);
            }

#if NET6_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed filter models with generated metadata.")]
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed filter models with generated metadata.")]
#endif
            private ITableFilterModel DeserializeFilterModel(string typeFullName, string json, JsonSerializerOptions options)
            {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
                if (!string.IsNullOrEmpty(typeFullName) && RegisteredFilterReaders.TryGetValue(typeFullName, out var registeredReader))
                {
                    return registeredReader(json);
                }
#endif
#if NET8_0_OR_GREATER
                if (!JsonSerializer.IsReflectionEnabledByDefault)
                {
                    throw new NotSupportedException($"Register filter model '{typeFullName}' with {nameof(RegisterFilterModel)} and generated JSON metadata for trimming and Native AOT.");
                }
#endif
                var type = string.IsNullOrEmpty(typeFullName) ? null : ResolveType(typeFullName);
                var modelType = type == null
                    ? typeof(FilterModel<T>)
                    : type.IsGenericTypeDefinition ? type.MakeGenericType(typeof(T)) : type;
                return (ITableFilterModel)JsonSerializer.Deserialize(json, modelType, options);
            }

#if NET6_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed sort models with generated metadata.")]
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed sort models with generated metadata.")]
#endif
            private string SerializeSortModel(ITableSortModel model, string typeFullName, JsonSerializerOptions options)
            {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
                if (!string.IsNullOrEmpty(typeFullName) && RegisteredSortWriters.TryGetValue(typeFullName, out var registeredWriter))
                {
                    return registeredWriter(model);
                }
#endif
#if NET8_0_OR_GREATER
                if (!JsonSerializer.IsReflectionEnabledByDefault)
                {
                    throw new NotSupportedException($"Register sort model '{typeFullName}' with {nameof(RegisterSortModel)} and generated JSON metadata for trimming and Native AOT.");
                }
#endif
                return JsonSerializer.Serialize(model, model.GetType(), options);
            }

#if NET6_0_OR_GREATER
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed filter models with generated metadata.")]
            [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection fallback preserves JIT compatibility when reflection JSON is enabled. AOT callers register closed filter models with generated metadata.")]
#endif
            private string SerializeFilterModel(ITableFilterModel model, string typeFullName, JsonSerializerOptions options)
            {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
                if (!string.IsNullOrEmpty(typeFullName) && RegisteredFilterWriters.TryGetValue(typeFullName, out var registeredWriter))
                {
                    return registeredWriter(model);
                }
#endif
#if NET8_0_OR_GREATER
                if (!JsonSerializer.IsReflectionEnabledByDefault)
                {
                    throw new NotSupportedException($"Register filter model '{typeFullName}' with {nameof(RegisterFilterModel)} and generated JSON metadata for trimming and Native AOT.");
                }
#endif
                return JsonSerializer.Serialize(model, model.GetType(), options);
            }
        }
    }
}
