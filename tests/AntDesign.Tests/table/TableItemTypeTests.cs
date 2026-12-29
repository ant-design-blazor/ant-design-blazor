// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using AntDesign.TableModels;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Table
{
    public class TableItemTypeTests : AntDesignTestBase
    {
        public TableItemTypeTests() => JSInterop.Mode = JSRuntimeMode.Loose;

        [Fact]
        public void Table_renders_string_items()
        {
            var cut = RenderTable(new[] { "first", "second" }, Column<string, int>("Length", x => x.Length));

            Assert.Equal(new[] { "Length" }, GetHeader(cut));
            Assert.Equal(new[] { "5", "6" }, GetCells(cut));
        }

        [Fact]
        public void Table_without_string_items_renders_the_header_and_requests_data()
        {
            var requests = 0;

            var cut = RenderComponent<Table<string>>(parameters => parameters
                .Add(x => x.RemoteDataSource, true)
                .Add(x => x.DataSource, Array.Empty<string>())
                .Add(x => x.OnChange, (QueryModel<string> _) => { requests++; })
                .Add(x => x.ChildContent, Column<string, int>("Length", x => x.Length)));

            Assert.Equal(new[] { "Length" }, GetHeader(cut));
            Assert.Equal(1, requests);
        }

        [Fact]
        public void Table_renders_array_items()
        {
            var cut = RenderTable(new[] { new[] { "a1" }, new[] { "a2" } }, Column<string[], string>("A", x => x[0]));

            Assert.Equal(new[] { "A" }, GetHeader(cut));
            Assert.Equal(new[] { "a1", "a2" }, GetCells(cut));
        }

        [Fact]
        public void Table_renders_array_items_that_arrive_later()
        {
            var cut = RenderTable(Array.Empty<string[]>(), Column<string[], string>("A", x => x[0]));
            Assert.Empty(cut.FindAll("tbody tr.ant-table-row"));

            cut.SetParametersAndRender(parameters => parameters.Add(x => x.DataSource, new[] { new[] { "a1" } }));

            Assert.Equal(new[] { "A" }, GetHeader(cut));
            Assert.Equal(new[] { "a1" }, GetCells(cut));
        }

        [Fact]
        public void Header_of_an_abstract_item_type_uses_the_data_of_its_own_table()
        {
            Assert.Equal(new[] { "Header first" }, RenderHeader("first"));
            Assert.Equal(new[] { "Header second" }, RenderHeader("second"));

            IEnumerable<string> RenderHeader(string name) => GetHeader(RenderTable(
                new Animal[] { new Cat { Name = name } },
                row => Column<Animal, string>($"Header {row.Name}", x => x.Name)(row)));
        }

        private IRenderedComponent<Table<TItem>> RenderTable<TItem>(IEnumerable<TItem> items, RenderFragment<TItem> columns)
            => RenderComponent<Table<TItem>>(parameters => parameters.Add(x => x.DataSource, items).Add(x => x.ChildContent, columns));

        private static RenderFragment<TItem> Column<TItem, TProp>(string title, Expression<Func<TItem, TProp>> property) => _ => builder =>
        {
            builder.OpenComponent<PropertyColumn<TItem, TProp>>(0);
            builder.AddAttribute(1, "Title", title);
            builder.AddAttribute(2, "Property", property);
            builder.CloseComponent();
        };

        private static IEnumerable<string> GetHeader(IRenderedFragment cut) => cut.FindAll("thead th").Select(x => x.TextContent.Trim());

        private static IEnumerable<string> GetCells(IRenderedFragment cut) => cut.FindAll("tbody tr.ant-table-row td").Select(x => x.TextContent.Trim());

        private abstract class Animal
        {
            public string Name { get; set; } = default!;
        }

        private class Cat : Animal
        {
        }
    }
}
