using System;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using AntDesign;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace AntDesign.Tests.Form;

public sealed class FormDependenciesTests : AntDesignTestBase
{
    [Fact]
    public void Changing_a_dependency_revalidates_its_dependent_form_item()
    {
        var model = new DependencyModel { Password = "same", Confirmation = "same", Unrelated = "initial" };
        var cut = RenderComponent<AntDesign.Form<DependencyModel>>(parameters => parameters
            .Add(form => form.Model, model)
            .Add(form => form.ValidateMode, FormValidateMode.Rules)
            .Add(form => form.ChildContent, BuildFormContent(model)));

        model.Unrelated = "changed";
        ((IForm)cut.Instance).EditContext.NotifyFieldChanged(new FieldIdentifier(model, nameof(model.Unrelated)));
        cut.WaitForAssertion(() => Assert.DoesNotContain("Passwords do not match", cut.Markup));

        model.Password = "different";
        ((IForm)cut.Instance).EditContext.NotifyFieldChanged(new FieldIdentifier(model, nameof(model.Password)));
        cut.WaitForAssertion(() => Assert.Contains("Passwords do not match", cut.Markup));
    }

    private RenderFragment<DependencyModel> BuildFormContent(DependencyModel model) => _ => builder =>
    {
        AddField(builder, 0, nameof(model.Password), () => model.Password, value => model.Password = value);
        AddField(builder, 10, nameof(model.Unrelated), () => model.Unrelated, value => model.Unrelated = value);
        AddField(builder, 20, nameof(model.Confirmation), () => model.Confirmation, value => model.Confirmation = value,
            new[] { nameof(model.Password) }, new FormValidationRule
            {
                Validator = context => string.Equals((string)context.Value, ((DependencyModel)context.Model).Password, StringComparison.Ordinal)
                    ? ValidationResult.Success
                    : new ValidationResult("Passwords do not match")
            });
    };

    private void AddField(RenderTreeBuilder builder, int sequence, string name,
        Expression<Func<string>> valueExpression, Action<string> setValue, string[]? dependencies = null, FormValidationRule? rule = null)
    {
        builder.OpenComponent<FormItem>(sequence);
        builder.AddAttribute(sequence + 1, nameof(FormItem.Name), name);
        if (dependencies != null) builder.AddAttribute(sequence + 2, nameof(FormItem.Dependencies), dependencies);
        if (rule != null) builder.AddAttribute(sequence + 3, nameof(FormItem.Rules), new[] { rule });
        builder.AddAttribute(sequence + 4, nameof(FormItem.ChildContent), (RenderFragment)(content =>
        {
            content.OpenComponent<Input<string>>(0);
            content.AddAttribute(1, nameof(Input<string>.Value), valueExpression.Compile().Invoke());
            content.AddAttribute(2, nameof(Input<string>.ValueChanged), EventCallback.Factory.Create<string>(this, setValue));
            content.AddAttribute(3, nameof(Input<string>.ValueExpression), valueExpression);
            content.CloseComponent();
        }));
        builder.CloseComponent();
    }

    private sealed class DependencyModel
    {
        public string Password { get; set; } = string.Empty;
        public string Confirmation { get; set; } = string.Empty;
        public string Unrelated { get; set; } = string.Empty;
    }
}
