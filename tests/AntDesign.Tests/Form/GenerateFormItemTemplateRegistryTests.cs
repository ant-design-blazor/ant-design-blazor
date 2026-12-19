using AntDesign;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Form;

public class GenerateFormItemTemplateRegistryTests : AntDesignTestBase
{
    [Fact]
    public void Register_StoresTypedTemplateForModel()
    {
        RenderFragment<TemplateModel> template = model => builder => builder.AddContent(0, model.Name);

        GenerateFormItemTemplateRegistry.Register(template);

        GenerateFormItemTemplateRegistry.TryGet<TemplateModel>(out var registered).Should().BeTrue();
        registered.Should().BeSameAs(template);
    }

    [Fact]
    public void GenerateFormItem_RendersRegisteredTypedTemplateInsideForm()
    {
        var model = new TemplateModel { Name = "static model" };
        GenerateFormItemTemplateRegistry.Register<TemplateModel>(value => builder =>
            builder.AddContent(0, $"typed:{value.Name}"));

        RenderFragment<TemplateModel> childContent = _ => builder =>
        {
            builder.OpenComponent<GenerateFormItem<TemplateModel>>(0);
            builder.CloseComponent();
        };

        var form = RenderComponent<Form<TemplateModel>>(parameters => parameters
            .Add(component => component.Model, model)
            .Add(component => component.ChildContent, childContent));

        form.Markup.Should().Contain("typed:static model");
    }

    private sealed class TemplateModel
    {
        public string Name { get; set; }
    }
}
