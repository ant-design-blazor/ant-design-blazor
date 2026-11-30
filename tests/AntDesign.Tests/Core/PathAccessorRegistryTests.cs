using AntDesign.Core.Helpers.MemberPath;
using AntDesign.Internal;
using AntDesign.TableModels;
using AntDesign;
using Xunit;

namespace AntDesign.Tests.Core;

public class PathAccessorRegistryTests
{
    [Fact]
    public void RegisteredGettersAndSetters_AreUsedByGenericPathHelpers()
    {
        PathAccessorRegistry.RegisterGet<PathItem, string>("Name", item => item.Name, item => item.Name);
        PathAccessorRegistry.RegisterSet<PathItem, string>("Name", (item, value) => item.Name = value);
        var item = new PathItem { Name = "before" };

        var getter = PathHelper.GetDelegate<PathItem, string>("Name");
        var selector = PathHelper.GetLambda<PathItem, string>("Name");
        var setter = PathHelper.SetDelegate<PathItem, string>("Name");

        Assert.Equal("before", getter(item));
        Assert.Equal("before", selector.Compile(preferInterpretation: true)(item));
        setter(item, "after");
        Assert.Equal("after", item.Name);
    }

    [Fact]
    public void SourceGeneratedModelAccessors_AreRegistered()
    {
        var getter = PathHelper.GetDelegate<UploadFileItem, string>("FileName");
        var selector = PathHelper.GetLambda<UploadFileItem, string>("FileName");
        var file = new UploadFileItem { FileName = "generated.csv" };

        Assert.Equal("generated.csv", getter(file));
        Assert.Equal("generated.csv", selector.Compile(preferInterpretation: true)(file));
    }

    [Fact]
    public void SourceGeneratedModelAccessors_AreAvailableToRuntimeTypedCallers()
    {
        Assert.True(PathAccessorRegistry.TryGet(typeof(UploadFileItem), "FileName", out var getter));

        var file = new UploadFileItem { FileName = "table-column.csv" };
        Assert.Equal("table-column.csv", getter(file));
    }

    [Fact]
    public void SourceGeneratedDefaultGetter_PreservesNullSafePathBehavior()
    {
        var getter = PathHelper.GetDelegateDefault<UploadFileItem, string>("FileName");
        var file = new UploadFileItem { FileName = "default-path.csv" };

        Assert.Null(getter(null!));
        Assert.Equal("default-path.csv", getter(file));
    }

    [Fact]
    public void TableDataIndex_UsesSourceGeneratedGetterForRuntimeModelType()
    {
        var column = new Column<string> { ItemType = typeof(UploadFileItem), DataIndex = "FileName" };
        var (getValue, getFieldExpression) = ColumnDataIndexHelper<string>.GetDataIndexConfig(column);
        var file = new UploadFileItem { FileName = "registered-column.csv" };
        var row = new RowData<UploadFileItem>(new TableDataItem<UploadFileItem>(file, null));

        Assert.Equal("registered-column.csv", getValue(row));
        Assert.Equal("registered-column.csv", getFieldExpression.Compile().DynamicInvoke(file));
    }

    private sealed class PathItem
    {
        public string Name { get; set; }
    }
}
