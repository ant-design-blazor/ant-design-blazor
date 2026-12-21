// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using AntDesign.Core.JsInterop.Modules.Components;
using AntDesign.JsInterop;
using AntDesign.TableModels;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Table
{
    public class TableTests : AntDesignTestBase
    {
        private sealed class Person
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
            public string Surname { get; set; } = default!;
            public List<Person>? NestedRows { get; set; }
        }

        private IRenderedComponent<Table<Person>> CreatePersonsTable(
            IReadOnlyList<Person> persons,
            Action<ComponentParameterCollectionBuilder<Table<Person>>>? callback = null,
            bool enableSelection = false,
            IEnumerable<TableFilter<string>>? nameFilters = null,
            bool closeFilterOnOutsideClick = true,
            bool filterOnClose = true,
            int? surnameMinWidth = null,
            bool sortableName = false,
            RenderFragment<SortDirection?>? sortIcon = null,
            Func<object, Microsoft.AspNetCore.Components.Web.MouseEventArgs, Task>? onCellClick = null,
            Action<ComponentParameterCollectionBuilder<Selection>>? selectionCallback = null)
        {
            return Context.RenderComponent<Table<Person>>(x =>
            {
                x
                    .Add(b => b.DataSource, persons)
                    .Add(b => b.ChildContent, p =>
                    {
                        var selectionBuilder = new ComponentParameterCollectionBuilder<Selection>()
                                .Add(q => q.Key, p.Id.ToString());
                        selectionCallback?.Invoke(selectionBuilder);
                        var selection = selectionBuilder.Build().ToRenderFragment<Selection>();

                        var nameColumnBuilder = new ComponentParameterCollectionBuilder<Column<string>>()
                                .Add(q => q.Field, p.Name);
                        if (onCellClick != null)
                        {
                            nameColumnBuilder.Add(q => q.OnCellClick, onCellClick);
                        }
                        if (nameFilters != null)
                        {
                            nameColumnBuilder.Add(q => q.Filters, nameFilters);
                            nameColumnBuilder.Add(q => q.FilterDropdownAutoClose, closeFilterOnOutsideClick);
                            nameColumnBuilder.Add(q => q.FilterOnClose, filterOnClose);
                        }
                        if (sortableName)
                        {
                            nameColumnBuilder.Add(q => q.Sortable, true);
                        }
                        if (sortIcon != null)
                        {
                            nameColumnBuilder.Add(q => q.SortIcon, sortIcon);
                        }
                        var nameCol = nameColumnBuilder.Build().ToRenderFragment<Column<string>>();

                        var surnameColumnBuilder = new ComponentParameterCollectionBuilder<Column<string>>()
                                .Add(q => q.Field, p.Surname);
                        if (surnameMinWidth.HasValue)
                        {
                            surnameColumnBuilder.Add(q => q.MinWidth, surnameMinWidth.Value);
                        }
                        var surnameCol = surnameColumnBuilder.Build().ToRenderFragment<Column<string>>();

                        return builder =>
                        {
                            if (enableSelection) selection(builder);
                            nameCol(builder);
                            surnameCol(builder);
                        };
                    }
                    );

                callback?.Invoke(x);
            }
            );
        }

        [Fact]
        public void Selection_can_hide_select_all_checkbox()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var cut = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "Ada", Surname = "Lovelace" } },
                enableSelection: true,
                selectionCallback: selection => selection.Add(parameter => parameter.HideSelectAll, true));

            Assert.True(cut.FindComponent<Selection>().Instance.CheckStrictly);
            Assert.Empty(cut.FindAll("thead th.ant-table-selection-column input[type='checkbox']"));
        }

        [Fact]
        public async Task Selection_on_select_reports_changed_record_and_current_selection()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var people = new[]
            {
                new Person { Id = 1, Name = "Ada", Surname = "Lovelace" },
                new Person { Id = 2, Name = "Grace", Surname = "Hopper" },
            };
            TableRowSelectionEventArgs selectionChange = null;
            var table = CreatePersonsTable(
                people,
                enableSelection: true,
                selectionCallback: selection => selection.Add(parameter => parameter.OnSelect, args => selectionChange = args));

            await table.FindAll("tbody tr input.ant-checkbox-input")[0].ChangeAsync(new ChangeEventArgs { Value = true });

            Assert.NotNull(selectionChange);
            Assert.Same(people[0], selectionChange.Record);
            Assert.True(selectionChange.Selected);
            Assert.Equal(new object[] { people[0] }, selectionChange.SelectedRows);
        }

        [Fact]
        public void Selection_column_title_receives_default_checkbox_and_title_props()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var changed = false;
            var cut = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "Ada", Surname = "Lovelace" } },
                enableSelection: true,
                selectionCallback: selection => selection
                    .Add(parameter => parameter.ColumnTitleTemplate, (RenderFragment<RenderFragment>)(defaultCheckbox => builder =>
                    {
                        builder.OpenElement(0, "span");
                        builder.AddAttribute(1, "class", "custom-selection-title");
                        builder.AddContent(2, "Select records");
                        builder.AddContent(3, defaultCheckbox);
                        builder.CloseElement();
                    }))
                    .Add(parameter => parameter.GetTitleCheckboxProps, () => new Dictionary<string, object>
                    {
                        ["aria-label"] = "Select every record",
                        ["title"] = "Toggle all records",
                        ["onChange"] = (Func<bool, Task>)(selected =>
                        {
                            changed = selected;
                            return Task.CompletedTask;
                        }),
                    }));

            Assert.Contains("Select records", cut.Find("thead th.ant-table-selection-column").TextContent);
            var checkbox = cut.Find("thead th.ant-table-selection-column input[type='checkbox']");
            Assert.Equal("Select every record", checkbox.GetAttribute("aria-label"));
            Assert.Equal("Toggle all records", checkbox.GetAttribute("title"));
            checkbox.Change(true);
            Assert.True(changed);
        }

        [Fact]
        public void Selection_checkbox_props_apply_in_quick_render_without_overriding_selection_state()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var cut = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "Ada", Surname = "Lovelace" } },
                enableSelection: true,
                selectionCallback: selection => selection.Add(parameter => parameter.GetCheckboxProps, record => new Dictionary<string, object>
                {
                    ["disabled"] = true,
                    ["title"] = "Selection is unavailable",
                    ["checked"] = true,
                }));

            var checkbox = cut.Find("tbody tr input.ant-checkbox-input");

            Assert.True(checkbox.HasAttribute("disabled"));
            Assert.Equal("Selection is unavailable", checkbox.GetAttribute("title"));
            Assert.False(checkbox.HasAttribute("checked"));
        }

        [Fact]
        public async Task Selection_menu_invokes_custom_action_with_selectable_current_page_keys()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            JSInterop.SetupVoid("AntDesign.interop.styleHelper.addClsToFirstChild", _ => true).SetVoidResult();
            JSInterop.SetupVoid("AntDesign.interop.styleHelper.removeClsFromFirstChild", _ => true).SetVoidResult();
            IReadOnlyList<string> selectedKeys = null;
            var table = CreatePersonsTable(
                new[]
                {
                    new Person { Id = 1, Name = "Ada", Surname = "Lovelace" },
                    new Person { Id = 2, Name = "Grace", Surname = "Hopper" },
                },
                callback: parameters => parameters.Add(parameter => parameter.RowKey, person => person.Id),
                enableSelection: true,
                selectionCallback: selection => selection
                    .Add(parameter => parameter.GetCheckboxProps, record => new Dictionary<string, object>
                    {
                        ["disabled"] = ((Person)record).Id == 2,
                    })
                    .Add(parameter => parameter.Selections, new[]
                    {
                        new TableSelectionMenuItem
                        {
                            Key = "archive",
                            Text = "Archive selected",
                            OnSelect = keys =>
                            {
                                selectedKeys = keys;
                                return Task.CompletedTask;
                            },
                        },
                    }));

            var menu = table.FindComponent<AntDesign.Dropdown>().Instance.Menu;
            Assert.Contains(menu.Items, item => item.Label == "Archive selected");
            var clickInfo = (DropdownMenuClickInfo)Activator.CreateInstance(
                typeof(DropdownMenuClickInfo),
                BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null,
                args: new object[] { "archive", new[] { "archive" }, new Microsoft.AspNetCore.Components.Web.MouseEventArgs() },
                culture: null)!;
            await table.InvokeAsync(() => menu.OnClick.InvokeAsync(clickInfo));

            Assert.Equal(new[] { "1" }, selectedKeys);
        }

        [Fact]
        public async Task Selection_menu_default_presets_select_invert_and_clear_while_preserving_disabled_rows()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            JSInterop.SetupVoid("AntDesign.interop.styleHelper.addClsToFirstChild", _ => true).SetVoidResult();
            JSInterop.SetupVoid("AntDesign.interop.styleHelper.removeClsFromFirstChild", _ => true).SetVoidResult();
            IEnumerable<Person> selectedRows = Array.Empty<Person>();
            var people = new[]
            {
                new Person { Id = 1, Name = "Ada", Surname = "Lovelace" },
                new Person { Id = 2, Name = "Grace", Surname = "Hopper" },
            };
            var table = CreatePersonsTable(
                people,
                callback: parameters => parameters
                    .Add(parameter => parameter.PageSize, 1)
                    .Add(parameter => parameter.RowKey, person => person.Id)
                    .Add(parameter => parameter.SelectedRowsChanged, rows => selectedRows = rows),
                enableSelection: true,
                selectionCallback: selection => selection
                    .Add(parameter => parameter.GetCheckboxProps, record => new Dictionary<string, object>
                    {
                        ["disabled"] = ((Person)record).Id == 2,
                    })
                    .Add(parameter => parameter.Selections, true));

            var menu = table.FindComponent<AntDesign.Dropdown>().Instance.Menu;
            Assert.Equal(new[] { "Select all data", "Invert current page", "Select none" }, menu.Items.Select(item => item.Label));
            await table.InvokeAsync(() => table.Instance.SetSelection(people[1]));

            await InvokeSelectionMenuItem(table, "__selection_all");
            Assert.Equal(new[] { 1, 2 }, selectedRows.Select(person => person.Id).OrderBy(id => id));

            await InvokeSelectionMenuItem(table, "__selection_invert");
            Assert.Equal(new[] { 2 }, selectedRows.Select(person => person.Id));

            await InvokeSelectionMenuItem(table, "__selection_none");
            Assert.Equal(new[] { 2 }, selectedRows.Select(person => person.Id));
        }

        private static Task InvokeSelectionMenuItem(IRenderedComponent<Table<Person>> table, string key)
        {
            var menu = table.FindComponent<AntDesign.Dropdown>().Instance.Menu;
            var clickInfo = (DropdownMenuClickInfo)Activator.CreateInstance(
                typeof(DropdownMenuClickInfo),
                BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null,
                args: new object[] { key, new[] { key }, new Microsoft.AspNetCore.Components.Web.MouseEventArgs() },
                culture: null)!;
            return table.InvokeAsync(() => menu.OnClick.InvokeAsync(clickInfo));
        }

        [Theory]
        [InlineData(false, 0)]
        [InlineData(true, 1)]
        public async Task Selection_can_preserve_selected_records_when_the_data_source_removes_them(bool preserve, int expectedSelectedCount)
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var table = CreatePersonsTable(
                new[]
                {
                    new Person { Id = 1, Name = "Ada", Surname = "Lovelace" },
                    new Person { Id = 2, Name = "Grace", Surname = "Hopper" },
                },
                callback: parameters => parameters.Add(parameter => parameter.RowKey, person => person.Id),
                enableSelection: true,
                selectionCallback: selection => selection.Add(parameter => parameter.PreserveSelectedRowKeys, preserve));

            await table.Find("tbody tr[data-row-key='1'] input.ant-checkbox-input").ChangeAsync(new ChangeEventArgs { Value = true });
            Assert.Single(table.Instance.SelectedRows);

            table.SetParametersAndRender(parameters => parameters.Add(parameter => parameter.DataSource,
                new[] { new Person { Id = 2, Name = "Grace", Surname = "Hopper" } }));

            Assert.Equal(expectedSelectedCount, table.Instance.SelectedRows.Count());
            if (preserve)
            {
                Assert.Equal(1, Assert.Single(table.Instance.SelectedRows).Id);
            }
        }

        [Fact]
        public void ShouldCellUpdate_can_keep_previous_cell_content_when_record_changes()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var previous = new Person { Id = 1, Name = "Ada", Surname = "Lovelace" };
            var current = new Person { Id = 1, Name = "Grace", Surname = "Hopper" };
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, new[] { previous })
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<PropertyColumn<Person, string>>(0);
                    builder.AddAttribute(1, nameof(PropertyColumn<Person, string>.Property), (Expression<Func<Person, string>>)(person => person.Name));
                    builder.AddAttribute(2, nameof(Column<string>.ShouldCellUpdate), (Func<object, object, bool>)((_, _) => false));
                    builder.CloseComponent();
                }));

            table.SetParametersAndRender(parameters => parameters.Add(x => x.DataSource, new[] { current }));

            Assert.Contains("Ada", table.Find(".ant-table-tbody").TextContent);
        }

        [Fact]
        public void ShouldCellUpdate_receives_current_and_previous_row_records()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var previous = new Person { Id = 1, Name = "Ada" };
            var updatedRecord = new Person { Id = 1, Name = "Grace" };
            var sawExpectedRecords = false;
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, new[] { previous })
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<PropertyColumn<Person, string>>(0);
                    builder.AddAttribute(1, nameof(PropertyColumn<Person, string>.Property), (Expression<Func<Person, string>>)(person => person.Name));
                    builder.AddAttribute(2, nameof(Column<string>.ShouldCellUpdate), (Func<object, object, bool>)((current, previousRecord) =>
                    {
                        sawExpectedRecords |= ReferenceEquals(current, updatedRecord) && ReferenceEquals(previousRecord, previous);
                        return true;
                    }));
                    builder.CloseComponent();
                }));

            table.SetParametersAndRender(parameters => parameters.Add(p => p.DataSource, new[] { updatedRecord }));

            Assert.True(sawExpectedRecords);
            Assert.Contains("Grace", table.Find(".ant-table-tbody").TextContent);
        }

        [Fact]
        public async Task OnCellClick_receives_the_row_record_and_mouse_event_in_quick_rendering()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            object? clickedRecord = null;
            Microsoft.AspNetCore.Components.Web.MouseEventArgs? receivedEvent = null;
            var person = new Person { Id = 1, Name = "Ada", Surname = "Lovelace" };

            var table = CreatePersonsTable(
                new[] { person },
                onCellClick: (record, args) =>
                {
                    clickedRecord = record;
                    receivedEvent = args;
                    return Task.CompletedTask;
                });

            await table.InvokeAsync(() => table.Find("tbody tr td").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs { ClientX = 42 }));

            Assert.Same(person, clickedRecord);
            Assert.Equal(42, receivedEvent?.ClientX);
        }

        [Fact]
        public void Summary_receives_currently_displayed_rows_and_renders_inside_summary_footer()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            IReadOnlyList<Person> receivedRows = null;
            RenderFragment<IEnumerable<Person>> summary = rows => builder =>
            {
                receivedRows = rows.ToList();
                builder.OpenElement(0, "tr");
                builder.AddAttribute(1, "class", "custom-summary-row");
                builder.OpenElement(2, "td");
                builder.AddContent(3, receivedRows.Count.ToString());
                builder.CloseElement();
                builder.CloseElement();
            };
            var person = new Person { Id = 1, Name = "Ada", Surname = "Lovelace" };

            var table = CreatePersonsTable(
                new[] { person },
                callback: parameters => parameters.Add(component => component.Summary, summary));

            Assert.Same(person, Assert.Single(receivedRows));
            Assert.Contains(table.Find("tfoot.ant-table-summary tr.custom-summary-row").TextContent, "1");
        }

        [Fact]
        public void Table_applies_react_compatible_root_class_name()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var table = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "Ada", Surname = "Lovelace" } },
                callback: parameters => parameters.Add(component => component.RootClassName, "react-root"));

            Assert.Contains("react-root", table.Find(".ant-table-wrapper").ClassList);
        }

        [Fact]
        public void Column_min_width_is_applied_to_col_header_and_body_cells()
        {
            JSInterop.SetupVoid("AntDesign.interop.styleHelper.addCls", _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();

            var table = CreatePersonsTable(new[] { new Person { Id = 1, Name = "John", Surname = "Smith" } }, surnameMinWidth: 180);

            Assert.Contains("min-width: 180px", table.Markup);
            Assert.Contains(table.FindAll("col"), column => column.GetAttribute("style")?.Contains("min-width: 180px") == true);
        }

        [Fact]
        public void Column_sort_icon_renders_custom_content_with_unsorted_context()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            SortDirection? receivedSortOrder = SortDirection.Ascending;
            RenderFragment<SortDirection?> sortIcon = sortOrder => builder =>
            {
                receivedSortOrder = sortOrder;
                builder.AddMarkupContent(0, "<span class=\"custom-sort-icon\">sort</span>");
            };

            var table = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "John", Surname = "Smith" } },
                sortableName: true,
                sortIcon: sortIcon);

            Assert.Contains(table.FindAll(".custom-sort-icon"), _ => true);
            Assert.DoesNotContain(table.FindAll(".ant-table-column-sorter-up"), _ => true);
            Assert.Null(receivedSortOrder);
        }

        [Fact]
        public async Task SortOrder_controls_the_column_and_reports_sort_requests()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var requestedSortOrders = new List<SortDirection>();
            var data = new[]
            {
                new Person { Id = 1, Name = "Ada", Surname = "Lovelace" },
                new Person { Id = 2, Name = "Grace", Surname = "Hopper" }
            };

            RenderFragment<Person> columns(SortDirection? sortOrder) => _ => builder =>
            {
                builder.OpenComponent<PropertyColumn<Person, string>>(0);
                builder.AddAttribute(1, nameof(PropertyColumn<Person, string>.Property), (Expression<Func<Person, string>>)(person => person.Name));
                builder.AddAttribute(2, nameof(Column<string>.Sortable), true);
                builder.AddAttribute(3, nameof(Column<string>.SortOrder), sortOrder);
                builder.CloseComponent();
            };

            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, data)
                .Add(p => p.HidePagination, true)
                .Add(p => p.OnChange, model => requestedSortOrders.Add(model.SortModel.Single().SortDirection))
                .Add(p => p.ChildContent, columns(SortDirection.Ascending)));

            Assert.Contains("active", table.Find(".ant-table-column-sorter-up").ClassList);

            requestedSortOrders.Clear();
            await table.Find(".ant-table-column-sorters").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());

            Assert.Equal(new[] { SortDirection.Descending }, requestedSortOrders);
            Assert.Contains("active", table.Find(".ant-table-column-sorter-up").ClassList);

            table.SetParametersAndRender(parameters => parameters
                .Add(p => p.ChildContent, columns(SortDirection.Descending)));
            Assert.Contains("active", table.Find(".ant-table-column-sorter-down").ClassList);

            table.SetParametersAndRender(parameters => parameters
                .Add(p => p.ChildContent, columns(null)));
            Assert.DoesNotContain("active", table.Find(".ant-table-column-sorter-up").ClassList);
            Assert.DoesNotContain("active", table.Find(".ant-table-column-sorter-down").ClassList);
        }

        [Fact]
        public void NonExpandableRow_renders_spaced_expand_icon_with_expanded_state()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var persons = new[]
            {
                new Person { Id = 1, Name = "Expandable", Surname = "Row" },
                new Person { Id = 2, Name = "Not expandable", Surname = "Row" }
            };
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, persons)
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.RowExpandable, row => row.Data.Id == 1)
                .Add(p => p.ExpandTemplate, _ => builder => builder.AddContent(0, "Details"))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            var expandableIcon = table.Find("tbody tr[data-row-key='1'] .ant-table-row-expand-icon");
            Assert.Equal("false", expandableIcon.GetAttribute("aria-expanded"));

            var spacedIcon = table.Find("tbody tr[data-row-key='2'] .ant-table-row-expand-icon-spaced");
            Assert.Equal("Expand row", spacedIcon.GetAttribute("aria-label"));
            Assert.Equal("false", spacedIcon.GetAttribute("aria-expanded"));
        }

        [Fact]
        public void ForceRender_renders_collapsed_expand_content_hidden()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var persons = new[]
            {
                new Person { Id = 1, Name = "Expandable", Surname = "Row" },
                new Person { Id = 2, Name = "Also expandable", Surname = "Row" }
            };

            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, persons)
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.HidePagination, true)
                .Add(p => p.RowExpandable, _ => true)
                .Add(p => p.ForceRender, true)
                .Add(p => p.ExpandTemplate, row => builder => builder.AddMarkupContent(0, $"<span class=\"expanded-content\">{row.Data.Name} details</span>"))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            var expandedRows = table.FindAll("tbody tr.ant-table-expanded-row");
            Assert.Equal(2, expandedRows.Count);
            Assert.All(expandedRows, row => Assert.Contains("display: none", row.GetAttribute("style")));
            Assert.Contains(table.FindAll("tbody .expanded-content"), content => content.TextContent == "Expandable details");
            Assert.Contains(table.FindAll("tbody .expanded-content"), content => content.TextContent == "Also expandable details");
        }

        [Fact]
        public async Task ExpandIcon_renders_context_and_toggles_the_row()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            Person expandedRecord = null;
            RenderFragment<TableExpandIconContext<Person>> expandIcon = context => builder =>
            {
                builder.OpenElement(0, "button");
                builder.AddAttribute(1, "type", "button");
                builder.AddAttribute(2, "class", "custom-expand-icon");
                builder.AddAttribute(3, "data-record", context.Record.Name);
                builder.AddAttribute(4, "data-expanded", context.Expanded.ToString().ToLowerInvariant());
                builder.AddAttribute(5, "onclick", context.OnExpand);
                builder.CloseElement();
            };
            var person = new Person { Id = 1, Name = "Ada", Surname = "Lovelace" };

            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, new[] { person })
                .Add(p => p.RowKey, item => item.Id)
                .Add(p => p.RowExpandable, _ => true)
                .Add(p => p.ExpandIcon, expandIcon)
                .Add(p => p.ExpandTemplate, row => builder => builder.AddMarkupContent(0, $"<span class=\"expanded-content\">{row.Data.Name} details</span>"))
                .Add(p => p.OnExpand, row => expandedRecord = row.Data)
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            var icon = table.Find("tbody .custom-expand-icon");
            Assert.Equal("Ada", icon.GetAttribute("data-record"));
            Assert.Equal("false", icon.GetAttribute("data-expanded"));

            await icon.ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());

            Assert.Equal("true", table.Find("tbody .custom-expand-icon").GetAttribute("data-expanded"));
            Assert.Equal("Ada details", table.Find("tbody .expanded-content").TextContent);
            Assert.Same(person, expandedRecord);
        }

        [Fact]
        public void Caption_renders_once_before_table_columns_and_header()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, new[] { new Person { Id = 1, Name = "Ada", Surname = "Lovelace" } })
                .Add(p => p.HidePagination, true)
                .Add(p => p.ScrollY, "200px")
                .Add(p => p.Caption, builder => builder.AddContent(0, "People table"))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            var captions = table.FindAll("table > caption");
            Assert.Single(captions);
            Assert.Equal("People table", captions[0].TextContent);
            Assert.Equal("CAPTION", captions[0].ParentElement.Children[0].TagName);
        }

        [Fact]
        public void Sticky_boolean_and_offsets_render_the_sticky_header_and_scrollbar()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableScroll, _ => true).SetVoidResult();
            var stickyContainer = new ElementReference("sticky-container");
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, new[] { new Person { Id = 1, Name = "Ada", Surname = "Lovelace" } })
                .Add(p => p.HidePagination, true)
                .Add(p => p.ScrollX, "1200px")
                .Add(p => p.Sticky, true)
                .Add(p => p.StickyOffsetHeader, 32)
                .Add(p => p.StickyOffsetScroll, 18)
                .Add(p => p.StickyContainer, stickyContainer)
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<PropertyColumn<Person, string>>(0);
                    builder.AddAttribute(1, nameof(PropertyColumn<Person, string>.Property), (Expression<Func<Person, string>>)(person => person.Name));
                    builder.CloseComponent();
                }));

            Assert.Contains("ant-table-sticky-holder", table.Find(".ant-table-header").ClassList);
            Assert.Contains("top: 32px", table.Find(".ant-table-header").GetAttribute("style"));
            Assert.Contains("bottom: 18px", table.Find(".ant-table-sticky-scroll").GetAttribute("style"));
            Assert.Equal(stickyContainer, JSInterop.Invocations[JSInteropConstants.BindTableScroll][0].Arguments[8]);
            Assert.Equal(18, JSInterop.Invocations[JSInteropConstants.BindTableScroll][0].Arguments[9]);
        }

        [Fact]
        public void ChildrenColumnName_reads_nested_tree_rows_by_property_name()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableScroll, _ => true).SetVoidResult();
            var root = new Person
            {
                Id = 1,
                Name = "Root",
                NestedRows = [new Person { Id = 2, Name = "Child" }]
            };

            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, new[] { root })
                .Add(p => p.ChildrenColumnName, nameof(Person.NestedRows))
                .Add(p => p.DefaultExpandAllRows, true)
                .Add(p => p.HidePagination, true)
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<PropertyColumn<Person, string>>(0);
                    builder.AddAttribute(1, nameof(PropertyColumn<Person, string>.Property), (Expression<Func<Person, string>>)(person => person.Name));
                    builder.CloseComponent();
                }));

            Assert.Equal(new[] { "Root", "Child" }, table.FindAll("tbody .ant-table-row").Select(row => row.TextContent.Trim()).ToArray());
        }

        [Fact]
        public async Task ShowExpandAll_toggles_expandable_rows_and_reports_state()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var expandedStates = new List<bool>();
            var expandedKeys = new List<string[]>();
            var persons = new[]
            {
                new Person { Id = 1, Name = "John", Surname = "Smith" },
                new Person { Id = 2, Name = "Jane", Surname = "Doe" }
            };
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, persons)
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.ShowExpandAll, true)
                .Add(p => p.OnExpandAll, state => expandedStates.Add(state))
                .Add(p => p.OnExpandedRowsChange, keys => expandedKeys.Add(keys.ToArray()))
                .Add(p => p.ExpandTemplate, _ => builder => builder.AddMarkupContent(0, "<span class=\"expanded-content\">Details</span>"))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            var expandAll = table.Find("thead .ant-table-row-expand-icon");
            Assert.Equal("Expand all rows", expandAll.GetAttribute("aria-label"));
            await expandAll.ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());

            Assert.Equal(new[] { true }, expandedStates);
            Assert.Equal(new[] { "1", "2" }, expandedKeys[0]);
            Assert.Equal(2, table.FindAll(".ant-table-expanded-row").Count);
            Assert.Equal("Collapse all rows", table.Find("thead .ant-table-row-expand-icon").GetAttribute("aria-label"));

            await table.Find("thead .ant-table-row-expand-icon").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            Assert.Equal(new[] { true, false }, expandedStates);
            Assert.Empty(expandedKeys[1]);
            Assert.Equal(0, table.FindAll(".ant-table-expanded-row:not([style*=display])").Count);

            await table.Find("tbody .ant-table-row-expand-icon-collapsed").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            Assert.Equal(new[] { "1" }, expandedKeys[2]);
        }

        [Fact]
        public async Task ExpandRowByClick_toggles_expandable_rows_and_reports_keys()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var expandedRows = new List<RowData<Person>>();
            var expandedKeys = new List<string[]>();
            var people = new[]
            {
                new Person { Id = 1, Name = "John", Surname = "Smith" },
                new Person { Id = 2, Name = "Jane", Surname = "Doe" }
            };

            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, people)
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.HidePagination, true)
                .Add(p => p.ExpandRowByClick, true)
                .Add(p => p.ExpandTemplate, row => builder => builder.AddMarkupContent(0, $"<span class=\"expanded-content\">{row.Data.Name} details</span>"))
                .Add(p => p.OnExpand, row => expandedRows.Add(row))
                .Add(p => p.OnExpandedRowsChange, keys => expandedKeys.Add(keys.ToArray()))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            var firstRow = table.Find("tbody tr.ant-table-row");
            await table.InvokeAsync(() => firstRow.ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs()));

            Assert.Contains(table.FindAll("tbody .expanded-content"), content => content.TextContent == "John details");
            Assert.Single(expandedRows);
            Assert.Equal(new[] { "1" }, expandedKeys[0]);

            await table.InvokeAsync(() => table.Find("tbody tr.ant-table-row").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs()));

            Assert.Equal(0, table.FindAll("tbody .ant-table-expanded-row:not([style*=display]) .expanded-content").Count);
            Assert.Equal(2, expandedRows.Count);
            Assert.Empty(expandedKeys[1]);
        }

        [Fact]
        public async Task ExpandedRowKeys_controls_expansion_and_reports_requested_keys()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var expandedKeys = new List<string[]>();
            var people = new[]
            {
                new Person { Id = 1, Name = "John", Surname = "Smith" },
                new Person { Id = 2, Name = "Jane", Surname = "Doe" }
            };
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, people)
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.HidePagination, true)
                .Add(p => p.ExpandedRowKeys, new[] { "1" })
                .Add(p => p.OnExpandedRowsChange, keys => expandedKeys.Add(keys.ToArray()))
                .Add(p => p.ExpandTemplate, _ => builder => builder.AddMarkupContent(0, "<span>Details</span>"))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            Assert.Equal("true", table.Find("tbody tr[data-row-key='1'] .ant-table-row-expand-icon").GetAttribute("aria-expanded"));
            Assert.Equal("false", table.Find("tbody tr[data-row-key='2'] .ant-table-row-expand-icon").GetAttribute("aria-expanded"));

            await table.Find("tbody tr[data-row-key='2'] .ant-table-row-expand-icon").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());

            Assert.Equal(new[] { "1", "2" }, Assert.Single(expandedKeys));
            Assert.Equal("false", table.Find("tbody tr[data-row-key='2'] .ant-table-row-expand-icon").GetAttribute("aria-expanded"));

            table.SetParametersAndRender(parameters => parameters.Add(p => p.ExpandedRowKeys, new[] { "2" }));

            Assert.Equal("false", table.Find("tbody tr[data-row-key='1'] .ant-table-row-expand-icon").GetAttribute("aria-expanded"));
            Assert.Equal("true", table.Find("tbody tr[data-row-key='2'] .ant-table-row-expand-icon").GetAttribute("aria-expanded"));
        }

        [Fact]
        public void ExpandedRowKeys_null_controls_all_rows_to_collapsed()
        {
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var people = new[]
            {
                new Person { Id = 1, Name = "John", Surname = "Smith" },
                new Person { Id = 2, Name = "Jane", Surname = "Doe" }
            };
            var table = Context.RenderComponent<Table<Person>>(parameters => parameters
                .Add(p => p.DataSource, people)
                .Add(p => p.RowKey, person => person.Id)
                .Add(p => p.HidePagination, true)
                .Add(p => p.DefaultExpandAllRows, true)
                .Add(p => p.ExpandedRowKeys, (IEnumerable<string>)null!)
                .Add(p => p.ExpandTemplate, _ => builder => builder.AddMarkupContent(0, "<span>Details</span>"))
                .Add(p => p.ChildContent, _ => builder =>
                {
                    builder.OpenComponent<Column<string>>(0);
                    builder.AddAttribute(1, nameof(Column<string>.Title), "Name");
                    builder.AddAttribute(2, nameof(Column<string>.Field), "Name");
                    builder.CloseComponent();
                }));

            Assert.All(table.FindAll("tbody tr[data-row-key] .ant-table-row-expand-icon"),
                icon => Assert.Equal("false", icon.GetAttribute("aria-expanded")));
        }

        [Theory]
        [InlineData(true, 1)]
        [InlineData(false, 0)]
        public async Task ScrollToFirstRowOnChange_controls_sort_scroll(bool enabled, int expectedCalls)
        {
            var scrollToIdentifier = JSInteropConstants.TableComponentHelper.ScrollTo;
            JSInterop.SetupVoid(scrollToIdentifier, _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.BindTableScroll, _ => true).SetVoidResult();
            JSInterop.Setup<double>(JSInteropConstants.DomMainpulationHelper.GetScrollBarSize, _ => true).SetResult(0);
            var table = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "John", Surname = "Smith" } },
                parameters => parameters
                    .Add(component => component.ScrollY, "120px")
                    .Add(component => component.ScrollToFirstRowOnChange, enabled),
                sortableName: true);

            var column = table.FindComponents<Column<string>>().First(component => component.Instance.IsHeader && !component.Instance.IsMeasure).Instance;
            var changeSorter = typeof(ITable).GetMethod("ColumnSorterChange", BindingFlags.Instance | BindingFlags.NonPublic)!;
            await table.InvokeAsync(() => changeSorter.Invoke(table.Instance, new object[] { column }));

            Assert.Equal(expectedCalls, JSInterop.Invocations[scrollToIdentifier].Count);
            if (enabled)
            {
                Assert.Equal(0d, JSInterop.Invocations[scrollToIdentifier][0].Arguments[3]);
            }
        }

        [Fact]
        public void RowHoverable_binds_by_default_and_can_be_toggled()
        {
            var bindIdentifier = JSInteropConstants.TableComponentHelper.BindTableRowHover;
            var unbindIdentifier = JSInteropConstants.TableComponentHelper.UnbindTableRowHover;
            JSInterop.SetupVoid(bindIdentifier, _ => true).SetVoidResult();
            JSInterop.SetupVoid(unbindIdentifier, _ => true).SetVoidResult();
            var cut = CreatePersonsTable(new[] { new Person { Id = 1, Name = "Lucy", Surname = "Liu" } });

            Assert.Contains(JSInterop.Invocations, call => call.Identifier == bindIdentifier);

            cut.SetParametersAndRender(parameters => parameters.Add(table => table.RowHoverable, false));
            Assert.Contains(JSInterop.Invocations, call => call.Identifier == unbindIdentifier);

            var unbindCount = JSInterop.Invocations[unbindIdentifier].Count;
            cut.SetParametersAndRender(parameters => parameters.Add(table => table.RowHoverable, true));
            Assert.Equal(unbindCount, JSInterop.Invocations[unbindIdentifier].Count);
            Assert.Equal(2, JSInterop.Invocations[bindIdentifier].Count);
        }

        [Fact]
        public void OnScroll_is_invoked_for_table_content_scroll()
        {
            var scrollCount = 0;
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var cut = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "Lucy", Surname = "Liu" } },
                parameters => parameters.Add(table => table.OnScroll,
                    EventCallback.Factory.Create<EventArgs>(this, _ => scrollCount++)));

            cut.Find(".ant-table-content").TriggerEvent("onscroll", EventArgs.Empty);

            Assert.Equal(1, scrollCount);
        }

        [Fact]
        public void GetPopupContainer_is_forwarded_to_table_filter_dropdown()
        {
            JSInterop.SetupVoid(JSInteropConstants.StyleHelper.AddCls, _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            Func<ElementReference, ElementReference> getPopupContainer = element => element;
            var filters = new[] { new TableFilter<string>("Lucy", "Lucy", false, default, default) };
            var cut = CreatePersonsTable(
                new[] { new Person { Id = 1, Name = "Lucy", Surname = "Liu" } },
                parameters => parameters.Add(table => table.GetPopupContainer, getPopupContainer),
                nameFilters: filters);

            Assert.Contains(cut.FindComponents<AntDesign.Dropdown>(), dropdown => dropdown.Instance.GetPopupContainer == getPopupContainer);
        }

        [Fact]
        public void FilterDropdownProps_are_forwarded_to_the_popup()
        {
            var popupContainer = new ElementReference();
            Func<ElementReference, ElementReference> getPopupContainer = _ => popupContainer;
            RenderFragment<RenderFragment> popupRender = content => builder => builder.AddContent(0, content);
            var options = new TableFilterDropdownOptions
            {
                Placement = Placement.TopLeft,
                Arrow = true,
                ArrowPointAtCenter = true,
                AutoAdjustOverflow = false,
                RootClassName = "custom-filter-popup",
                GetPopupContainer = getPopupContainer,
                PopupRender = popupRender,
            };

            var cut = CreateFilterableTable(filterDropdownProps: options);

            var dropdown = Assert.Single(cut.FindComponents<AntDesign.Dropdown>()).Instance;
            Assert.Equal(Placement.TopLeft, dropdown.Placement);
            Assert.True(dropdown.Arrow);
            Assert.True(dropdown.ArrowPointAtCenter);
            Assert.False(dropdown.AutoAdjustOverflow);
            Assert.Equal("custom-filter-popup", dropdown.RootClassName);
            Assert.Same(getPopupContainer, dropdown.GetPopupContainer);
            Assert.Same(popupRender, dropdown.PopupRender);
        }

        [Fact]
        public void ConfigProvider_render_empty_is_used_for_empty_table_filter_options()
        {
            string? componentName = null;
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var cut = Context.RenderComponent<ConfigProvider>(parameters => parameters
                .Add(provider => provider.RenderEmpty, name =>
                {
                    componentName = name;
                    return builder => builder.AddContent(0, $"Custom empty: {name}");
                })
                .Add(provider => provider.ChildContent, builder =>
                {
                    builder.OpenComponent<Table<Person>>(0);
                    builder.AddAttribute(1, nameof(Table<Person>.DataSource), new[]
                    {
                        new Person { Id = 1, Name = "Lucy", Surname = "Liu" }
                    });
                    builder.AddAttribute(2, nameof(Table<Person>.ChildContent), (RenderFragment<Person>)(_ => columnBuilder =>
                    {
                        columnBuilder.OpenComponent<PropertyColumn<Person, string>>(0);
                        columnBuilder.AddAttribute(1, nameof(PropertyColumn<Person, string>.Property), (Expression<Func<Person, string>>)(person => person.Name));
                        columnBuilder.AddAttribute(2, nameof(PropertyColumn<Person, string>.Filters), Array.Empty<TableFilter<string>>());
                        columnBuilder.AddAttribute(3, nameof(PropertyColumn<Person, string>.FilterDropdownOpen), true);
                        columnBuilder.CloseComponent();
                    }));
                    builder.CloseComponent();
                }));

            Assert.Equal("Table.filter", componentName);
            Assert.Contains("Custom empty: Table.filter", cut.Markup);
        }

        [Fact]
        public async Task Ref_exposes_the_native_element_and_scrollTo_options()
        {
            var scrollToIdentifier = JSInteropConstants.TableComponentHelper.ScrollTo;
            JSInterop.SetupVoid(scrollToIdentifier, _ => true).SetVoidResult();
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();
            var cut = CreatePersonsTable(new[] { new Person { Id = 1, Name = "Lucy", Surname = "Liu" } });
            ITable tableRef = cut.Instance;

            await tableRef.ScrollTo(new TableScrollToOptions { Index = 0, Offset = 12, Align = "start" });

            Assert.NotNull(tableRef.NativeElement);
            var invocation = Assert.Single(JSInterop.Invocations[scrollToIdentifier]);
            Assert.Equal(0, invocation.Arguments[2]);
            Assert.Equal(12d, invocation.Arguments[4]);
            Assert.Equal("start", invocation.Arguments[5]);
        }

        //[Fact]
        public void Renders_an_empty_table()
        {
            var persons = Array.Empty<Person>();

            var cut = CreatePersonsTable(persons);

            cut.RecordedMarkupMatches();
        }

        //[Fact]
        public void Renders_a_table_with_two_rows()
        {
            var persons = new[]
            {
                new Person {Id = 1, Name = "John", Surname = "Smith"},
                new Person {Id = 2, Name = "Jane", Surname = "Doe"}
            };

            var cut = CreatePersonsTable(persons);

            cut.RecordedMarkupMatches();
        }

        //[Fact]
        public void Can_render_after_changes_to_the_dataSource()
        {
            var persons = new List<Person>
            {
                new Person {Id = 1, Name = "John", Surname = "Smith"},
                new Person {Id = 2, Name = "Jane", Surname = "Doe"},
                new Person {Id = 3, Name = "Joe", Surname = "Doe"}
            };

            var cut = CreatePersonsTable(persons, b => b
                .Add(q => q.PageSize, 1)
                .Add(q => q.PageIndex, 3)
            );

            persons.RemoveAt(0);

            cut.SetParametersAndRender(b => b.Add(q => q.DataSource, persons));

            cut.RecordedMarkupMatches();
        }

        //[Fact]
        public void Set_colspan_and_rowspan()
        {
            var persons = new[]
             {
                new Person {Id = 1, Name = "John", Surname = "Smith"},
                new Person {Id = 2, Name = "Jane", Surname = "Doe"}
            };

            var cut = Context.RenderComponent<Table<Person>>(x =>
            {
                x.Add(b => b.DataSource, persons)
                .Add(b => b.ChildContent, p =>
                {
                    var selection = new ComponentParameterCollectionBuilder<Selection>()
                        .Add(q => q.Key, p.Id.ToString())
                        .Add(q => q.HeaderColSpan, 2)
                        .Add(q => q.ColSpan, 1)
                        .Add(q => q.RowSpan, 2)
                        .Build()
                        .ToRenderFragment<Selection>();

                    var nameCol = new ComponentParameterCollectionBuilder<Column<string>>()
                        .Add(q => q.Field, p.Name)
                        .Add(q => q.HeaderColSpan, 0)
                        .Add(q => q.ColSpan, 2)
                        .Add(q => q.RowSpan, 1)
                        .Build()
                        .ToRenderFragment<Column<string>>();

                    var surnameCol = new ComponentParameterCollectionBuilder<Column<string>>()
                        .Add(q => q.Field, p.Surname)
                        .Add(q => q.HeaderColSpan, 1)
                        .Add(q => q.ColSpan, 0)
                        .Add(q => q.RowSpan, 0)
                        .Build()
                        .ToRenderFragment<Column<string>>();

                    return builder =>
                    {
                        nameCol(builder);
                        surnameCol(builder);
                    };
                });
            });

            cut.RecordedMarkupMatches();
        }

        [Fact]
        public void Cascaded_pagination_props_override_the_table_internal_pagination()
        {
            var props = new PaginationProps
            {
                ShowQuickJumper = true,
                ShowSizeChanger = true,
            };

            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new DomRect());
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();

            var cut = Context.RenderComponent<CascadingValue<PaginationProps>>(parameters => parameters
                .Add(p => p.Value, props)
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<Table<Person>>(0);
                    builder.AddAttribute(1, nameof(Table<Person>.DataSource), new[]
                    {
                        new Person { Id = 1, Name = "John", Surname = "Smith" },
                        new Person { Id = 2, Name = "Jane", Surname = "Doe" },
                    });
                    builder.AddAttribute(2, nameof(Table<Person>.PageSize), 20);
                    builder.AddAttribute(3, nameof(Table<Person>.ChildContent), (RenderFragment<Person>)(_ => builder => { }));
                    builder.CloseComponent();
                }));

            var pagination = cut.FindComponent<Pagination>().Instance;
            Assert.Same(props, pagination.CascadingPaginationProps);
            Assert.True(pagination.ShowQuickJumper);
            Assert.True(pagination.ShowSizeChanger);
            Assert.Equal(20, pagination.PageSize);
        }

        [Fact]
        public void Cascaded_props_collection_targets_each_table_pagination_by_key()
        {
            var props = new ComponentPropsCollection(new PaginationProps { ShowQuickJumper = true })
            {
                [Table<Person>.BottomPaginationId] = new PaginationProps { ShowSizeChanger = true },
            };

            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new DomRect());
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();

            var cut = Context.RenderComponent<CascadingValue<ComponentPropsCollection>>(parameters => parameters
                .Add(p => p.Value, props)
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<Table<Person>>(0);
                    builder.AddAttribute(1, nameof(Table<Person>.DataSource), new[] { new Person { Id = 1 } });
                    builder.AddAttribute(2, nameof(Table<Person>.PaginationPosition), "topRight,bottomRight");
                    builder.AddAttribute(3, nameof(Table<Person>.ChildContent), (RenderFragment<Person>)(_ => builder => { }));
                    builder.CloseComponent();
                }));

            var paginations = cut.FindComponents<Pagination>();
            Assert.Equal(2, paginations.Count);
            Assert.True(paginations[0].Instance.ShowQuickJumper);
            Assert.False(paginations[0].Instance.ShowSizeChanger);
            Assert.True(paginations[1].Instance.ShowQuickJumper);
            Assert.True(paginations[1].Instance.ShowSizeChanger);
        }

        [Fact]
        public void Component_props_provider_applies_global_and_id_specific_props()
        {
            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new DomRect());
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true).SetVoidResult();

            var cut = Context.RenderComponent<ComponentPropsProvider>(parameters => parameters
                .Add(p => p.Props, new ComponentPropsCollection(new PaginationProps { ShowQuickJumper = true }))
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<ComponentPropsProvider>(0);
                    builder.AddAttribute(1, nameof(ComponentPropsProvider.Props), new ComponentPropsCollection { [Table<Person>.BottomPaginationId] = new PaginationProps { ShowSizeChanger = true } });
                    builder.AddAttribute(2, nameof(ComponentPropsProvider.ChildContent), (RenderFragment)(childBuilder =>
                    {
                        childBuilder.OpenComponent<Table<Person>>(0);
                        childBuilder.AddAttribute(1, nameof(Table<Person>.DataSource), new[] { new Person { Id = 1 } });
                        childBuilder.AddAttribute(2, nameof(Table<Person>.PaginationPosition), "topRight,bottomRight");
                        childBuilder.AddAttribute(3, nameof(Table<Person>.ChildContent), (RenderFragment<Person>)(_ => builder => { }));
                        childBuilder.CloseComponent();
                    }));
                    builder.CloseComponent();
                }));

            var paginations = cut.FindComponents<Pagination>();
            Assert.True(paginations[0].Instance.ShowQuickJumper);
            Assert.False(paginations[0].Instance.ShowSizeChanger);
            Assert.True(paginations[1].Instance.ShowQuickJumper);
            Assert.True(paginations[1].Instance.ShowSizeChanger);
        }

        [Fact]
        public async Task Filter_dropdown_closes_on_outside_click_by_default()
        {
            var cut = CreateFilterableTable();
            cut.Find(".ant-table-filter-trigger").Click();

            await cut.InvokeAsync(() => cut.FindComponent<AntDesign.Dropdown>().Instance.OnMaskClick.InvokeAsync());

            cut.WaitForAssertion(() => Assert.DoesNotContain("ant-dropdown-open", cut.Find(".ant-table-filter-trigger").ClassList));
        }

        [Fact]
        public async Task Filter_dropdown_open_change_callback_reports_open_and_close()
        {
            var openStates = new List<bool>();
            var cut = CreateFilterableTable(onFilterDropdownOpenChange: openStates.Add);

            await cut.Find(".ant-table-filter-trigger").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            Assert.Equal(new[] { true }, openStates);

            await cut.InvokeAsync(() => cut.FindComponent<AntDesign.Dropdown>().Instance.OnMaskClick.InvokeAsync());
            Assert.Equal(new[] { true, false }, openStates);
        }

        [Fact]
        public async Task Filter_dropdown_can_remain_open_on_outside_click()
        {
            var cut = CreateFilterableTable(closeOnOutsideClick: false);
            cut.Find(".ant-table-filter-trigger").Click();

            Assert.False(cut.FindComponent<AntDesign.Dropdown>().Instance.CloseOnOutsideClick);
            cut.WaitForAssertion(() => Assert.Contains("ant-dropdown-open", cut.Find(".ant-table-filter-trigger").ClassList));
        }

        [Fact]
        public async Task Filter_dropdown_does_not_apply_selected_values_when_filterOnClose_is_false()
        {
            var openStates = new List<bool>();
            var cut = CreateFilterableTable(filterOnClose: false, onFilterDropdownOpenChange: openStates.Add);
            await cut.Find(".ant-table-filter-trigger").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            cut.WaitForElement(".ant-dropdown-menu-item");
            cut.Find(".ant-dropdown-menu-item").Click();
            cut.WaitForAssertion(() => Assert.Contains(GetFilterableHeaderColumn(cut).Filters, filter => filter.Selected));

            await cut.InvokeAsync(() => cut.FindComponent<AntDesign.Dropdown>().Instance.OnMaskClick.InvokeAsync());

            Assert.Equal(new[] { true, false }, openStates);
            cut.WaitForAssertion(() =>
            {
                Assert.False(cut.FindComponent<AntDesign.Dropdown>().Instance.Visible);
                Assert.Contains("Jane", cut.Find(".ant-table-tbody").TextContent);
            });
        }

        [Fact]
        public async Task Filter_dropdown_applies_selected_values_when_filterOnClose_is_true()
        {
            var cut = CreateFilterableTable();
            await cut.Find(".ant-table-filter-trigger").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            cut.WaitForElement(".ant-dropdown-menu-item");
            cut.Find(".ant-dropdown-menu-item").Click();
            cut.WaitForAssertion(() => Assert.Contains(GetFilterableHeaderColumn(cut).Filters, filter => filter.Selected));

            await cut.InvokeAsync(() => cut.FindComponent<AntDesign.Dropdown>().Instance.OnMaskClick.InvokeAsync());

            cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".ant-table-tbody > tr")));
        }

        [Fact]
        public async Task Filter_reset_restores_default_values_as_pending_selection()
        {
            var cut = CreateFilterableTable(
                filterResetToDefaultFilteredValue: true,
                defaultFilteredValue: new[] { "John" });
            cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".ant-table-tbody > tr")));
            cut.Find(".ant-table-filter-trigger").Click();

            Assert.True(GetFilterableHeaderColumn(cut).FilterResetToDefaultFilteredValue);
            Assert.Equal("John", Assert.Single(GetFilterableHeaderColumn(cut).DefaultFilteredValue));
            Assert.Single(GetFilterableHeaderColumn(cut).Filters.Where(filter => filter.Selected));
            Assert.True(GetFilterResetButton(cut).Instance.Disabled);
            cut.FindAll(".ant-dropdown-menu-item")[1].Click();
            cut.WaitForAssertion(() => Assert.Equal(2, GetFilterableHeaderColumn(cut).Filters.Count(filter => filter.Selected)));
            cut.WaitForAssertion(() => Assert.False(GetFilterResetButton(cut).Instance.Disabled));
            Assert.Single(cut.FindAll(".ant-table-tbody > tr"));

            cut.Find(".ant-table-filter-dropdown-btns .ant-btn-link").Click();

            Assert.Single(GetFilterableHeaderColumn(cut).Filters.Where(filter => filter.Selected));
            Assert.True(GetFilterResetButton(cut).Instance.Disabled);
            Assert.Contains("ant-dropdown-open", cut.Find(".ant-table-filter-trigger").ClassList);
            Assert.Single(cut.FindAll(".ant-table-tbody > tr"));

            cut.Find(".ant-table-filter-dropdown-btns .ant-btn-primary").Click();
            cut.WaitForAssertion(() =>
            {
                Assert.Single(cut.FindAll(".ant-table-tbody > tr"));
                Assert.Contains("John", cut.Find(".ant-table-tbody").TextContent);
                Assert.DoesNotContain("Jane", cut.Find(".ant-table-tbody").TextContent);
            });
        }

        [Fact]
        public void FilteredValue_applies_external_controlled_value_changes()
        {
            var cut = CreateFilterableTable(filteredValue: new[] { "John" });

            cut.WaitForAssertion(() =>
            {
                Assert.Contains("John", cut.Find(".ant-table-tbody").TextContent);
                Assert.DoesNotContain("Jane", cut.Find(".ant-table-tbody").TextContent);
            });

            cut.FindComponent<PropertyColumn<Person, string>>().SetParametersAndRender(parameters =>
                parameters.Add(column => column.FilteredValue, new[] { "Jane" }));

            cut.WaitForAssertion(() =>
            {
                Assert.Contains("Jane", cut.Find(".ant-table-tbody").TextContent);
                Assert.DoesNotContain("John", cut.Find(".ant-table-tbody").TextContent);
                Assert.Equal("Jane", Assert.Single(GetFilterableHeaderColumn(cut).Filters.Where(filter => filter.Selected)).Value);
            });
        }

        [Fact]
        public async Task FilteredValue_notifies_binding_and_restores_value_when_owner_does_not_update()
        {
            IEnumerable? requestedValues = null;
            var cut = CreateFilterableTable(
                filteredValue: new[] { "John" },
                filteredValueChanged: values => requestedValues = values);

            await cut.Find(".ant-table-filter-trigger").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            cut.WaitForElement(".ant-dropdown-menu-item");
            cut.FindAll(".ant-dropdown-menu-item").Single(item => item.TextContent.Contains("John")).Click();
            cut.Find(".ant-table-filter-dropdown-btns .ant-btn-primary").Click();

            cut.WaitForAssertion(() => Assert.NotNull(requestedValues));
            Assert.Empty(requestedValues!.Cast<object>());
            cut.WaitForAssertion(() =>
            {
                Assert.Contains("John", cut.Find(".ant-table-tbody").TextContent);
                Assert.DoesNotContain("Jane", cut.Find(".ant-table-tbody").TextContent);
            });
        }

        [Fact]
        public void FilteredValue_null_controls_the_column_to_no_selected_values()
        {
            var cut = CreateFilterableTable(filteredValue: null, filteredValueSupplied: true);

            cut.WaitForAssertion(() =>
            {
                Assert.Contains("John", cut.Find(".ant-table-tbody").TextContent);
                Assert.Contains("Jane", cut.Find(".ant-table-tbody").TextContent);
                Assert.Empty(GetFilterableHeaderColumn(cut).Filters.Where(filter => filter.Selected));
            });
        }

        private IRenderedComponent<Table<Person>> CreateFilterableTable(
            bool closeOnOutsideClick = true,
            bool filterOnClose = true,
            bool filterResetToDefaultFilteredValue = false,
            IEnumerable<string>? defaultFilteredValue = null,
            IEnumerable? filteredValue = null,
            bool filteredValueSupplied = false,
            Action<IEnumerable>? filteredValueChanged = null,
            Action<bool>? onFilterDropdownOpenChange = null,
            TableFilterDropdownOptions? filterDropdownProps = null)
        {
            var persons = new[]
            {
                new Person { Id = 1, Name = "John", Surname = "Smith" },
                new Person { Id = 2, Name = "Jane", Surname = "Doe" }
            };
            var filters = new[]
            {
                new TableFilter<string>("John", "John", false, default, default),
                new TableFilter<string>("Jane", "Jane", false, default, default)
            };
            JSInterop.SetupVoid("AntDesign.interop.styleHelper.addCls", _ => true);
            JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer, _ => true)
                .SetResult(new OverlayPosition());
            JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.UpdateOverlayPosition, _ => true)
                .SetResult(new OverlayPosition());
            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new DomRect());
            JSInterop.SetupVoid(JSInteropConstants.TableComponentHelper.BindTableRowHover, _ => true)
                .SetVoidResult();

            return Context.RenderComponent<Table<Person>>(x => x
                .Add(q => q.DataSource, persons)
                .Add(q => q.ChildContent, _ => builder =>
                {
                    var columnParameters = new ComponentParameterCollectionBuilder<PropertyColumn<Person, string>>()
                        .Add(q => q.Property, person => person.Name)
                        .Add(q => q.Filters, filters)
                        .Add(q => q.FilterDropdownAutoClose, closeOnOutsideClick)
                        .Add(q => q.FilterOnClose, filterOnClose)
                        .Add(q => q.FilterResetToDefaultFilteredValue, filterResetToDefaultFilteredValue)
                        .Add(q => q.DefaultFilteredValue, defaultFilteredValue);
                    if (filterDropdownProps != null)
                    {
                        columnParameters.Add(q => q.FilterDropdownProps, filterDropdownProps);
                    }
                    if (filteredValue != null || filteredValueSupplied)
                    {
                        columnParameters.Add(q => q.FilteredValue, filteredValue);
                    }

                    if (filteredValueChanged != null)
                    {
                        columnParameters.Add(q => q.FilteredValueChanged,
                            EventCallback.Factory.Create<IEnumerable>(this, filteredValueChanged));
                    }

                    if (onFilterDropdownOpenChange != null)
                    {
                        columnParameters.Add(q => q.OnFilterDropdownOpenChange, onFilterDropdownOpenChange);
                    }

                    columnParameters.Build().ToRenderFragment<PropertyColumn<Person, string>>()(builder);
                }));
        }

        private static PropertyColumn<Person, string> GetFilterableHeaderColumn(IRenderedComponent<Table<Person>> table)
        {
            return table.FindComponents<PropertyColumn<Person, string>>()
                .Single(column => column.Instance.IsHeader && !column.Instance.IsMeasure)
                .Instance;
        }

        private static IRenderedComponent<AntDesign.Button> GetFilterResetButton(IRenderedComponent<Table<Person>> table)
        {
            return table.FindComponents<AntDesign.Button>()
                .Single(button => button.Instance.Type == ButtonType.Link);
        }
    }
}
