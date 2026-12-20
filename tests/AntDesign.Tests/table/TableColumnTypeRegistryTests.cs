using System.Collections.Generic;
using AntDesign;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace AntDesign.Tests.table;

public class TableColumnTypeRegistryTests
{
    [Fact]
    public void RegisteredColumn_RendersClosedComponentAndConfiguredParameters()
    {
        TableColumnTypeRegistry.Register<RegisteredModel, string>(
            nameof(RegisteredModel.Name),
            column => new[] { new KeyValuePair<string, object>("Title", column.Title) });

        Assert.True(TableColumnTypeRegistry.TryGet(typeof(RegisteredModel), nameof(RegisteredModel.Name), out var registration));
        Assert.Equal(typeof(Column<string>), registration.ComponentType);

        var column = Assert.IsType<Column<string>>(registration.CreateInstance());
        column.Title = "Name";
        var builder = new RenderTreeBuilder();

        registration.Render(builder, 0, nameof(RegisteredModel.Name), column);

        var frames = builder.GetFrames();
        Assert.Equal(typeof(Column<string>), frames.Array[0].ComponentType);
        Assert.Equal("DataIndex", frames.Array[1].AttributeName);
        Assert.Equal(nameof(RegisteredModel.Name), frames.Array[1].AttributeValue);
        Assert.Equal("Title", frames.Array[2].AttributeName);
        Assert.Equal("Name", frames.Array[2].AttributeValue);
    }

    private sealed class RegisteredModel
    {
        public string Name { get; set; }
    }
}
