// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace AntDesign.Tests.Table
{
    // The threads of this test would take the CPU from the tests of other collections.
    [CollectionDefinition("GenerateColumns tests", DisableParallelization = true)]
    public class GenerateColumnsTestCollection
    {
    }

    [Collection("GenerateColumns tests")]
    public class GenerateColumnsTests
    {
        // Several circuits show a table of the same type for the first time.
        [Fact]
        public void Columns_can_be_generated_for_the_first_time_in_parallel()
        {
            const int Users = 8;
            var errors = new ConcurrentQueue<Exception>();

            // Every type is a new first time, one attempt does not always hit the race.
            var types = new[]
            {
                typeof(sbyte), typeof(byte), typeof(short), typeof(ushort), typeof(int), typeof(uint), typeof(long), typeof(ulong), typeof(float), typeof(double),
                typeof(decimal), typeof(char), typeof(bool), typeof(string), typeof(Guid), typeof(DateTime), typeof(DateTimeOffset), typeof(TimeSpan), typeof(Uri), typeof(Version)
            };

            foreach (var type in types)
            {
                var page = typeof(Page<>).MakeGenericType(typeof(Row<>).MakeGenericType(type));
                using var barrier = new Barrier(Users);
                var threads = Enumerable.Range(0, Users).Select(_ => new Thread(() =>
                {
                    using var user = new AntDesignTestBase();
                    user.JSInterop.Mode = JSRuntimeMode.Loose;
                    barrier.SignalAndWait();
                    try
                    {
                        user.Render(builder =>
                        {
                            builder.OpenComponent(0, page);
                            builder.CloseComponent();
                        });
                    }
                    catch (Exception e)
                    {
                        errors.Enqueue(e);
                    }
                })).ToList();

                threads.ForEach(x => x.Start());
                threads.ForEach(x => x.Join());
            }

            Assert.Empty(errors);
        }

        private class Page<TRow> : ComponentBase where TRow : new()
        {
            protected override void BuildRenderTree(RenderTreeBuilder builder)
            {
                builder.OpenComponent<Table<TRow>>(0);
                builder.AddAttribute(1, "DataSource", new[] { new TRow() });
                builder.AddAttribute(2, "ChildContent", (RenderFragment<TRow>)(_ => columns =>
                {
                    columns.OpenComponent<GenerateColumns<TRow>>(0);
                    columns.CloseComponent();
                }));
                builder.CloseComponent();
            }
        }

        private class Row<T>
        {
            public int A { get; set; }
            public int B { get; set; }
            public int C { get; set; }
            public int D { get; set; }
            public int E { get; set; }
            public int F { get; set; }
            public int G { get; set; }
            public int H { get; set; }
        }
    }
}
