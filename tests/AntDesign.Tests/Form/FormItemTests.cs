// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using AntDesign;
using AntDesign.JsInterop;
using AntDesign.Core.Reflection;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Form.Validation
{
    public class FormItemTests : AntDesignTestBase
    {
        public FormItemTests() : base()
        {
        }

        [Fact]
        public void FormItem_HtmlFor_overrides_the_child_control_label_association()
        {
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });

            RenderFragment<object> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "Email");
                builder.AddAttribute(2, nameof(FormItem.HtmlFor), "external-email");
                builder.AddAttribute(3, nameof(FormItem.ChildContent), (RenderFragment)(content => content.AddContent(0, "Email input")));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.ChildContent, childContent));

            Assert.Equal("external-email", cut.Find(".ant-form-item-label label").GetAttribute("for"));
        }

        [Fact]
        public void Layout_can_be_overridden_per_item_in_both_directions()
        {
            static RenderFragment<object> OneItem(FormItemLayout layout, string label) => _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Layout), layout);
                builder.AddAttribute(2, nameof(FormItem.Label), label);
                builder.AddAttribute(3, nameof(FormItem.ChildContent), (RenderFragment)(content => content.AddContent(0, "Control")));
                builder.CloseComponent();
            };

            var verticalItem = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.Layout, FormLayout.Horizontal)
                .Add(form => form.ChildContent, OneItem(FormItemLayout.Vertical, "Vertical:")));

            verticalItem.Find(".ant-form-item").ClassList.Should().Contain("ant-form-item-vertical");
            verticalItem.Find(".ant-form-item-label label").TextContent.Trim().Should().Be("Vertical:");

            var horizontalItem = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.Layout, FormLayout.Vertical)
                .Add(form => form.ChildContent, OneItem(FormItemLayout.Horizontal, "Horizontal:")));

            horizontalItem.Find(".ant-form-item").ClassList.Should().Contain("ant-form-item-horizontal");
            horizontalItem.Find(".ant-form-item-label label").TextContent.Trim().Should().Be("Horizontal");
        }

        [Fact]
        public void NameSetter_ShouldNotifyOnlyWhenNameChanges()
        {
            var item = new FormItem();
            var notifications = 0;
            typeof(FormItem)
                .GetField("_nameChanged", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(item, (Action)(() => notifications++));

            item.Name = "field";
            item.Name = "field";

            Assert.Equal(1, notifications);
        }

        [Fact]
        public void Removing_FormItem_preserves_value_by_default_and_clears_it_when_disabled()
        {
            var preservedModel = new PreserveModel { Value = "kept" };
            DisposeFormItem(preservedModel, itemPreserve: null, formPreserve: true);
            preservedModel.Value.Should().Be("kept");

            var clearedModel = new PreserveModel { Value = "removed" };
            DisposeFormItem(clearedModel, itemPreserve: null, formPreserve: false);
            clearedModel.Value.Should().BeNull();

            var itemOverrideModel = new PreserveModel { Value = "item override" };
            DisposeFormItem(itemOverrideModel, itemPreserve: true, formPreserve: false);
            itemOverrideModel.Value.Should().Be("item override");

            var clearOnDestroyModel = new PreserveModel { Value = "cleared on destroy" };
            DisposeFormItem(clearOnDestroyModel, itemPreserve: true, formPreserve: true, clearOnDestroy: true);
            clearOnDestroyModel.Value.Should().BeNull();
        }

        [Theory]
        [InlineData("initial")]
        [InlineData(null)]
        public void Removing_FormItem_with_preserve_disabled_restores_the_value_from_mount(string? initialValue)
        {
            var model = new PreserveModel { Value = initialValue };
            var showField = true;
            RenderFragment<PreserveModel> childContent = context => builder =>
            {
                if (!showField)
                {
                    return;
                }

                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Name), nameof(PreserveModel.Value));
                builder.AddAttribute(2, nameof(FormItem.Preserve), false);
                builder.AddAttribute(3, nameof(FormItem.ChildContent), (RenderFragment)(content =>
                {
                    content.OpenComponent<Input<string>>(0);
                    content.AddAttribute(1, nameof(Input<string>.Value), context.Value);
                    content.AddAttribute(2, nameof(Input<string>.ValueChanged), EventCallback.Factory.Create<string>(this, value => context.Value = value));
                    content.AddAttribute(3, nameof(Input<string>.ValueExpression), (Expression<Func<string>>)(() => context.Value));
                    content.CloseComponent();
                }));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<PreserveModel>>(parameters => parameters
                .Add(form => form.Model, model)
                .Add(form => form.ChildContent, childContent));

            model.Value = "changed";
            showField = false;
            cut.SetParametersAndRender(parameters => parameters.Add(form => form.ChildContent, childContent));

            model.Value.Should().Be(initialValue);
        }

        [Fact]
        public void FeedbackIcons_are_inherited_from_Form_and_can_be_overridden_by_FormItem()
        {
            FormFeedbackContext? receivedContext = null;
            FormFeedbackIconProvider formIcons = context =>
            {
                receivedContext = context;
                return new Dictionary<FormValidateStatus, FormFeedbackIcon>
                {
                    [FormValidateStatus.Success] = FormFeedbackIcon.Create(builder => builder.AddContent(0, "form icon"))
                };
            };
            FormFeedbackIconProvider itemIcons = _ => new Dictionary<FormValidateStatus, FormFeedbackIcon>
            {
                [FormValidateStatus.Success] = FormFeedbackIcon.Create(builder => builder.AddContent(0, "item icon"))
            };

            var inherited = RenderFeedbackForm(formIcons, null);
            inherited.Find(".ant-form-item-feedback-icon").TextContent.Should().Be("form icon");
            receivedContext.Should().NotBeNull();
            receivedContext!.Status.Should().Be(FormValidateStatus.Success);

            var overridden = RenderFeedbackForm(formIcons, itemIcons);
            overridden.Find(".ant-form-item-feedback-icon").TextContent.Should().Be("item icon");

            var hidden = RenderFeedbackForm(_ => new Dictionary<FormValidateStatus, FormFeedbackIcon>
            {
                [FormValidateStatus.Success] = FormFeedbackIcon.Hidden
            }, null);
            hidden.FindAll(".ant-form-item-feedback-icon").Should().BeEmpty();
        }

        private IRenderedComponent<Form<PreserveModel>> RenderFeedbackForm(
            FormFeedbackIconProvider formIcons,
            FormFeedbackIconProvider itemIcons)
        {
            RenderFragment<PreserveModel> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "Status");
                builder.AddAttribute(2, nameof(FormItem.HasFeedback), true);
                builder.AddAttribute(3, nameof(FormItem.ValidateStatus), FormValidateStatus.Success);
                builder.AddAttribute(4, nameof(FormItem.FeedbackIcons), itemIcons);
                builder.AddAttribute(5, nameof(FormItem.ChildContent), (RenderFragment)(content =>
                {
                    content.OpenComponent<Input<string>>(0);
                    content.AddAttribute(1, "Value", "");
                    content.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<string>(this, _ => { }));
                    content.CloseComponent();
                }));
                builder.CloseComponent();
            };

            return RenderComponent<Form<PreserveModel>>(parameters => parameters
                .Add(form => form.Model, new PreserveModel())
                .Add(form => form.FeedbackIcons, formIcons)
                .Add(form => form.ChildContent, childContent));
        }

        private static void DisposeFormItem(PreserveModel model, bool? itemPreserve, bool formPreserve, bool clearOnDestroy = false)
        {
            var form = new Form<PreserveModel> { Preserve = formPreserve, ClearOnDestroy = clearOnDestroy };
            var item = new FormItem { Preserve = itemPreserve };
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            typeof(FormItem).GetProperty("Form", flags)!.SetValue(item, form);
            typeof(FormItem).GetField("_fieldIdentifier", flags)!
                .SetValue(item, new Microsoft.AspNetCore.Components.Forms.FieldIdentifier(model, nameof(PreserveModel.Value)));
            typeof(FormItem).GetField("_propertyReflector", flags)!
                .SetValue(item, new PropertyReflector(typeof(PreserveModel).GetProperty(nameof(PreserveModel.Value))));
            typeof(FormItem).GetMethod("Dispose", flags)!.Invoke(item, new object[] { true });
        }

        private sealed class PreserveModel
        {
            public string? Value { get; set; }
        }

        [Fact]
        public void FormTooltip_is_inherited_and_item_tooltip_overrides_it()
        {
            var formTooltip = new FormTooltipConfig { Title = "Form help", Placement = Placement.Bottom };
            var itemTooltip = new FormTooltipConfig { Title = "Item help", Placement = Placement.Right };
            RenderFragment<object> fragment = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "Name");
                builder.AddAttribute(2, nameof(FormItem.TooltipConfig), itemTooltip);
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(x => x.ChildContent, fragment)
                .Add(x => x.Model, new { })
                .Add(x => x.TooltipConfig, formTooltip));

            var tooltip = cut.FindComponent<Tooltip>().Instance;
            tooltip.Title.Should().Be("Item help");
            tooltip.Placement.Should().Be(Placement.Right);
        }

        [Fact]
        public void Hidden_FormItem_uses_the_antd_hidden_class_and_keeps_its_field_rendered()
        {
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });

            RenderFragment<object> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Hidden), true);
                builder.AddAttribute(2, nameof(FormItem.ChildContent), (RenderFragment)(content => content.AddContent(0, "Retained field")));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.ChildContent, childContent));

            var item = cut.FindComponent<FormItem>();
            item.Find(".ant-form-item-hidden").TextContent.Trim().Should().Be("Retained field");
        }

        [Fact]
        public void FormSemanticSlots_ShouldApplyClassesAndStylesToTheirNodes()
        {
            JSInterop.SetupVoid(JSInteropConstants.FormComponentHelper.AnimateHelp, _ => true).SetVoidResult();
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });

            var classNames = new Dictionary<string, string>
            {
                ["root"] = "form-root-custom",
                ["label"] = "form-label-custom",
                ["content"] = "form-content-custom",
                ["help"] = "form-help-custom",
                ["helpItem"] = "form-help-item-custom",
                ["extra"] = "form-extra-custom"
            };
            var styles = new Dictionary<string, string>
            {
                ["root"] = "--form-root: 1",
                ["label"] = "--form-label: 1",
                ["content"] = "--form-content: 1",
                ["help"] = "--form-help: 1",
                ["helpItem"] = "--form-help-item: 1",
                ["extra"] = "--form-extra: 1"
            };
            RenderFragment<object> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "Username");
                builder.AddAttribute(2, nameof(FormItem.Help), "A helpful hint");
                builder.AddAttribute(3, nameof(FormItem.Extra), (RenderFragment)(b => b.AddContent(0, "Extra text")));
                builder.AddAttribute(4, nameof(FormItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "Field")));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.ChildContent, childContent)
                .Add(form => form.ClassNames, classNames)
                .Add(form => form.Styles, styles));

            foreach (var (selector, className, style) in new[]
            {
                ("form", "form-root-custom", "--form-root: 1"),
                (".ant-form-item-label", "form-label-custom", "--form-label: 1"),
                (".ant-form-item-control-input-content", "form-content-custom", "--form-content: 1"),
                (".ant-form-item-explain", "form-help-custom", "--form-help: 1"),
                (".ant-form-item-explain", "form-help-item-custom", "--form-help-item: 1"),
                (".ant-form-item-extra", "form-extra-custom", "--form-extra: 1")
            })
            {
                var element = cut.Find(selector);
                Assert.Contains(className, element.ClassList);
                Assert.Contains(style, element.GetAttribute("style"));
            }
        }

        [Theory]
        [InlineData(AntLabelAlignType.Start, true, false)]
        [InlineData(AntLabelAlignType.End, false, false)]
        [InlineData(AntLabelAlignType.Left, true, true)]
        [InlineData(AntLabelAlignType.Right, false, false)]
        public void LabelAlign_uses_logical_start_end_classes_and_keeps_legacy_aliases(
            AntLabelAlignType alignment, bool hasStartClass, bool hasLegacyLeftClass)
        {
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });

            RenderFragment<object> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "Username");
                builder.AddAttribute(2, nameof(FormItem.LabelAlign), alignment);
                builder.AddAttribute(3, nameof(FormItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "Field")));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.ChildContent, childContent));
            var label = cut.Find(".ant-form-item-label");

            Assert.Equal(hasStartClass, label.ClassList.Contains("ant-form-item-label-start"));
            Assert.Equal(hasLegacyLeftClass, label.ClassList.Contains("ant-form-item-label-left"));
        }

        [Fact]
        public void Form_colon_defaults_to_enabled_strips_duplicate_suffix_and_can_be_overridden_per_item()
        {
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });
            RenderFragment<object> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "Default:");
                builder.AddAttribute(2, nameof(FormItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "Field")));
                builder.CloseComponent();
                builder.OpenComponent<FormItem>(3);
                builder.AddAttribute(4, nameof(FormItem.Label), "Override:");
                builder.AddAttribute(5, nameof(FormItem.Colon), false);
                builder.AddAttribute(6, nameof(FormItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "Field")));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.ChildContent, childContent));

            var labels = cut.FindAll(".ant-form-item-label > label");
            Assert.Equal("Default:", labels[0].GetAttribute("title"));
            Assert.Equal("Default", labels[0].TextContent.Trim());
            Assert.DoesNotContain("ant-form-item-no-colon", labels[0].ClassList);
            Assert.Equal("Override:", labels[1].TextContent.Trim());
            Assert.Contains("ant-form-item-no-colon", labels[1].ClassList);
        }

        [Fact]
        public void Form_label_wrap_adds_the_label_column_class()
        {
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });
            RenderFragment<object> childContent = _ => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, nameof(FormItem.Label), "A long label");
                builder.AddAttribute(2, nameof(FormItem.ChildContent), (RenderFragment)(b => b.AddContent(0, "Field")));
                builder.CloseComponent();
            };

            var cut = RenderComponent<Form<object>>(parameters => parameters
                .Add(form => form.Model, new object())
                .Add(form => form.ChildContent, childContent)
                .Add(form => form.LabelWrap, true));

            Assert.Contains("ant-form-item-label-wrap", cut.Find(".ant-form-item-label").ClassList);
        }

        [Theory]
        [MemberData(nameof(RequiredMarkTestData))]
        public void ItShouldRenderProperRequiredMark(bool isRequired, FormRequiredMark requiredMark, string expectedMarkup)
        {
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });

            RenderFragment<object> fragment = model => builder =>
            {
                builder.OpenComponent<FormItem>(0);

                builder.AddAttribute(1, "Label", "Test Label");

                var validationRules = new FormValidationRule[]
                {
                    new()
                    {
                        Required = isRequired
                    }
                };

                builder.AddAttribute(2, "Rules", validationRules);

                builder.CloseComponent();
            };

            var wrappedSystemUnderTest = RenderComponent<Form<object>>(parameters => parameters
                .Add(x => x.ChildContent, fragment)
                .Add(x => x.RequiredMark, requiredMark)
                .Add(x => x.ValidateMode, FormValidateMode.Rules)
                .Add(x => x.Model, new { }));

            wrappedSystemUnderTest.WaitForAssertion(
                () => wrappedSystemUnderTest
                .FindComponent<FormItem>()
                .Find("label")
                .MarkupMatches(expectedMarkup));
        }

        public static IEnumerable<object[]> RequiredMarkTestData()
        {
            yield return new object[]{
                true,
                FormRequiredMark.Optional,
                "<label class=\"\" title=\"Test Label\">Test Label</label>"
            };

            yield return new object[]{
                true,
                FormRequiredMark.Required,
                "<label class=\"ant-form-item-required\" title=\"Test Label\">Test Label</label>"
            };

            yield return new object[]{
                true,
                FormRequiredMark.None,
                "<label class=\"\" title=\"Test Label\">Test Label</label>"
            };

            yield return new object[]{
                false,
                FormRequiredMark.Optional,
                "<label class=\"\" title=\"Test Label\">Test Label<span class=\"ant-form-item-optional\">(optional)</span></label>"
            };

            yield return new object[]{
                false,
                FormRequiredMark.Required,
                "<label class=\"\" title=\"Test Label\">Test Label</label>"
            };

            yield return new object[]{
                false,
                FormRequiredMark.None,
                "<label class=\"\" title=\"Test Label\">Test Label</label>"
            };
        }

        // https://github.com/ant-design-blazor/ant-design-blazor/issues/4793
        [Theory]
        [InlineData(null, 0)]
        [InlineData("", 0)]
        [InlineData("Help text", 1)]
        public void ItShouldRenderExplainOnlyWhenHelpIsSet(string help, int expectedCount)
        {
            JSInterop.SetupVoid(JSInteropConstants.FormComponentHelper.AnimateHelp, _ => true).SetVoidResult();
            JSInterop.Setup<Window>("AntDesign.interop.domInfoHelper.getWindow", _ => true).SetResult(new Window
            {
                InnerHeight = 1000m,
                InnerWidth = 1000m
            });

            RenderFragment<object> fragment = model => builder =>
            {
                builder.OpenComponent<FormItem>(0);
                builder.AddAttribute(1, "Label", "Test Label");
                builder.AddAttribute(2, "Help", help);
                builder.CloseComponent();
            };

            var wrappedSystemUnderTest = RenderComponent<Form<object>>(parameters => parameters
                .Add(x => x.ChildContent, fragment)
                .Add(x => x.Model, new { }));

            var formItem = wrappedSystemUnderTest.FindComponent<FormItem>();

            formItem.FindAll(".ant-form-item-explain").Count.Should().Be(expectedCount);
            formItem.FindAll(".ant-form-item-margin-offset").Count.Should().Be(expectedCount);
        }
    }
}
