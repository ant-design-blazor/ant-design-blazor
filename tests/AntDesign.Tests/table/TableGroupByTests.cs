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
    public class TableGroupByTests : AntDesignTestBase
    {
        public TableGroupByTests() => JSInterop.Mode = JSRuntimeMode.Loose;

        [Fact]
        public void Columns_created_in_a_loop_are_grouped_by_their_own_key()
        {
            Assert.Equal("Kyiv", RenderGroup("city"));
            Assert.Equal("Docs", RenderGroup("team"));

            string RenderGroup(string groupedKey) => RenderGroupTitle(
                new Dictionary<string, string> { ["city"] = "Kyiv", ["team"] = "Docs" },
                _ => builder =>
                {
                    foreach (var key in new[] { "city", "team" })
                    {
                        Expression<Func<Dictionary<string, string>, string>> property = x => x[key];

                        builder.OpenComponent<PropertyColumn<Dictionary<string, string>, string>>(0);
                        builder.AddAttribute(1, "Property", property);
                        builder.AddAttribute(2, "Grouping", key == groupedKey);
                        builder.CloseComponent();
                    }
                });
        }

        [Fact]
        public void GroupBy_uses_the_state_of_its_own_page()
        {
            Assert.Equal("One", new Page("One").Render(this));
            Assert.Equal("Eins", new Page("Eins").Render(this));
        }

        private string RenderGroupTitle<TItem>(TItem item, RenderFragment<TItem> columns)
            // The table renders again in the background. FindAll returns the element itself, Find one that every render replaces.
            => RenderComponent<Table<TItem>>(parameters => parameters
                .Add(x => x.DataSource, new[] { item })
                .Add(x => x.GroupTitleTemplate, (GroupResult<TItem> group) => builder => builder.AddMarkupContent(0, $"<span class=\"group\">{group.Key}</span>"))
                .Add(x => x.ChildContent, columns)).FindAll(".group").Single().TextContent;

        private class Page
        {
            private readonly string _name;

            public Page(string name) => _name = name;

            public string Render(TableGroupByTests test) => test.RenderGroupTitle(1, _ => builder =>
            {
                Expression<Func<int, int>> property = x => x;

                builder.OpenComponent<PropertyColumn<int, int>>(0);
                builder.AddAttribute(1, "Property", property);
                builder.AddAttribute(2, "Grouping", true);
                builder.AddAttribute(3, "GroupBy", (Func<int, object>)(_ => _name));
                builder.CloseComponent();
            });
        }
    }
}
