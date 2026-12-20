// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using AntDesign.TableModels;
using Xunit;
#if NET6_0_OR_GREATER
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using AntDesign.TableModels.JsonConverters;
#endif

namespace AntDesign.Tests.Table
{
    public class QueryModelJsonConverterTests
    {
        [Fact]
        public void Deserialize_ReadsPaginationProperties_UnderTurkishCulture()
        {
            var originalCulture = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

                var json = JsonSerializer.Serialize(
                    new QueryModel<int>(3, 10, 25, new List<ITableSortModel>(), new List<ITableFilterModel>()));

                var model = JsonSerializer.Deserialize<QueryModel<int>>(json);

                Assert.Equal(3, model.PageIndex);
                Assert.Equal(10, model.PageSize);
                Assert.Equal(25, model.StartIndex);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

#if NET6_0_OR_GREATER
        [Fact]
        public void Deserialize_ReadsTypedSortAndFilterModels()
        {
            RegisterAotMetadata();
            var query = new QueryModel<QueryItem>(
                1,
                20,
                0,
                new List<ITableSortModel>
                {
                    new SortModel<int>(0, 0, nameof(QueryItem.Value), SortDirection.Ascending)
                },
                new List<ITableFilterModel>
                {
                    new FilterModel<int>(0, nameof(QueryItem.Value), new[] { "1" }, new List<TableFilter>(), TableFilterType.List)
                });

            var json = JsonSerializer.Serialize(query);
            var model = JsonSerializer.Deserialize<QueryModel<QueryItem>>(json);

            Assert.IsType<SortModel<int>>(Assert.Single(model.SortModel));
            Assert.Equal(nameof(QueryItem.Value), model.SortModel[0].FieldName);
            Assert.IsType<FilterModel<int>>(Assert.Single(model.FilterModel));
            Assert.Equal(nameof(QueryItem.Value), model.FilterModel[0].FieldName);
        }

        [Fact]
        public void Serialize_UsesReflectionFallbackWhenRegistrationIsMissing()
        {
            var query = new QueryModel<UnregisteredQueryItem>(
                1, 10, 0, new List<ITableSortModel>(), new List<ITableFilterModel>());

            var json = JsonSerializer.Serialize(query);
            var restored = JsonSerializer.Deserialize<QueryModel<UnregisteredQueryItem>>(json);

            Assert.Equal(query.PageIndex, restored.PageIndex);
            Assert.Equal(query.PageSize, restored.PageSize);
        }

        private sealed class QueryItem
        {
            public int Value { get; set; }
        }

        private sealed class UnregisteredQueryItem
        {
        }

        private static void RegisterAotMetadata()
        {
            QueryModelJsonConverter.Register<int>();
            QueryModelJsonConverter.Register<QueryItem>();
            QueryModelJsonConverter.RegisterSortModel((JsonTypeInfo<SortModel<int>>)QueryModelTestJsonContext.Default.GetTypeInfo(typeof(SortModel<int>)));
            QueryModelJsonConverter.RegisterFilterModel((JsonTypeInfo<FilterModel<int>>)QueryModelTestJsonContext.Default.GetTypeInfo(typeof(FilterModel<int>)));
        }
#endif
    }

#if NET6_0_OR_GREATER
    [JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
    [JsonSerializable(typeof(SortModel<int>))]
    [JsonSerializable(typeof(FilterModel<int>))]
    internal partial class QueryModelTestJsonContext : JsonSerializerContext
    {
    }
#endif
}
