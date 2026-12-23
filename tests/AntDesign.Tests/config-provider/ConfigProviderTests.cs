// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;
using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.ConfigProviders
{
    public class ConfigProviderTests : AntDesignTestBase
    {
        [Fact]
        public void Theme_can_be_reset_to_null()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            string LastScript() => (string)JSInterop.Invocations["eval"].Last().Arguments[0]!;

            var cut = RenderComponent<ConfigProvider>(p => p.Add(x => x.Theme, GlobalTheme.Dark));
            LastScript().Should().Contain(GlobalTheme.Dark.Value);

            cut.SetParametersAndRender(p => p.Add(x => x.Theme, null));

            LastScript().Should().Contain(GlobalTheme.Light.Value).And.NotContain(GlobalTheme.Dark.Value);
        }
    }
}
