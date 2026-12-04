using AntDesign;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Core;

public class ComponentTypeRegistryTests
{
    [Fact]
    public void ComponentTypeName_ResolvesRegisteredComponent()
    {
        ComponentTypeRegistry.Register<RegisteredTestComponent>("test-component");
        var component = new Component { TypeName = "test-component" };

        Assert.Equal(typeof(RegisteredTestComponent), component.Type);
    }

    private sealed class RegisteredTestComponent : ComponentBase
    {
    }
}
