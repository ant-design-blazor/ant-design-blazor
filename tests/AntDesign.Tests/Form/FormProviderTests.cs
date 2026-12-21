using System;
using System.Collections.Generic;
using AntDesign;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace AntDesign.Tests.Form;

public sealed class FormProviderTests : AntDesignTestBase
{
    [Fact]
    public void OnFormChange_ignores_forms_without_a_name()
    {
        var model = new ProviderModel { Name = "initial" };
        var changes = new List<FormProviderChangeEventArgs>();
        var cut = RenderComponent<FormProvider>(parameters => parameters
            .Add(provider => provider.OnFormChange, args => changes.Add(args))
            .Add(provider => provider.ChildContent, builder =>
            {
                builder.OpenComponent<AntDesign.Form<ProviderModel>>(0);
                builder.AddAttribute(1, nameof(AntDesign.Form<ProviderModel>.Model), model);
                builder.AddAttribute(2, nameof(AntDesign.Form<ProviderModel>.ChildContent), (RenderFragment<ProviderModel>)(_ => _ => { }));
                builder.CloseComponent();
            }));

        Assert.Empty(changes);
        Assert.Contains("<form", cut.Markup);
    }

    [Fact]
    public void OnFormChange_reports_field_changes_without_Form_OnValuesChange_and_unsubscribes_on_removal()
    {
        var model = new ProviderModel { Name = "initial" };
        var changes = new List<FormProviderChangeEventArgs>();
        var showForm = true;

        var cut = RenderComponent<FormProvider>(parameters => parameters
            .Add(provider => provider.OnFormChange, args => changes.Add(args))
            .Add(provider => provider.ChildContent, BuildProviderContent(model, () => showForm)));

        var input = cut.Find("input");
        input.Input("changed");
        input.KeyUp(string.Empty);

        cut.WaitForAssertion(() =>
        {
            Assert.Single(changes);
            Assert.Equal("profile", changes[0].FormName);
            Assert.Same(model, changes[0].Values);
            var changedField = Assert.Single(changes[0].ChangedFields);
            Assert.Equal(nameof(model.Name), changedField.Name);
            Assert.Equal("changed", changedField.Value);
            Assert.True(changedField.Touched);
            Assert.Empty(changedField.Errors);
            Assert.Equal("changed", changes[0].ChangedValues[nameof(model.Name)]);
            Assert.True(changes[0].Forms.ContainsKey("profile"));
        });

        showForm = false;
        cut.SetParametersAndRender(parameters => parameters
            .Add(provider => provider.OnFormChange, args => changes.Add(args))
            .Add(provider => provider.ChildContent, BuildProviderContent(model, () => showForm)));

        ((IForm)changes[0].ChangedForm).EditContext.NotifyFieldChanged(
            new Microsoft.AspNetCore.Components.Forms.FieldIdentifier(model, nameof(model.Name)));

        cut.WaitForAssertion(() => Assert.Single(changes));
    }

    private RenderFragment BuildProviderContent(ProviderModel model, Func<bool> showForm) => builder =>
    {
        if (!showForm()) return;

        builder.OpenComponent<AntDesign.Form<ProviderModel>>(0);
        builder.AddAttribute(1, nameof(AntDesign.Form<ProviderModel>.Name), "profile");
        builder.AddAttribute(2, nameof(AntDesign.Form<ProviderModel>.Model), model);
        builder.AddAttribute(3, nameof(AntDesign.Form<ProviderModel>.ChildContent), (RenderFragment<ProviderModel>)(_ => content =>
        {
            content.OpenComponent<FormItem>(0);
            content.AddAttribute(1, nameof(FormItem.Name), nameof(model.Name));
            content.AddAttribute(2, nameof(FormItem.ChildContent), (RenderFragment)(field =>
            {
                field.OpenComponent<Input<string>>(0);
                field.AddAttribute(1, nameof(Input<string>.Value), model.Name);
                field.AddAttribute(2, nameof(Input<string>.ValueChanged), EventCallback.Factory.Create<string>(this, value => model.Name = value));
                field.AddAttribute(3, nameof(Input<string>.ValueExpression), (System.Linq.Expressions.Expression<Func<string>>)(() => model.Name));
                field.AddAttribute(4, nameof(Input<string>.DebounceMilliseconds), 0);
                field.CloseComponent();
            }));
            content.CloseComponent();
        }));
        builder.CloseComponent();
    };

    private sealed class ProviderModel
    {
        public string Name { get; set; } = string.Empty;
    }
}
