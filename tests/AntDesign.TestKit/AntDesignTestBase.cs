// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace AntDesign.Tests
{
#if NET11_0
    public class AntDesignTestBase : BunitContext, IDisposable
#else
    public class AntDesignTestBase : TestContext, IDisposable
#endif
    {
        protected const string DateFormat = "dd/MM/yyyy";
        protected const string TimeFormat = "yyyy-MM-dd HH:mm:ss";
        protected readonly CultureInfo Culture = CultureInfo.InvariantCulture;

#if NET11_0
        public AntDesignTestBase Context => this;

        public IRenderedComponent<TComponent> RenderComponent<TComponent>()
            where TComponent : IComponent => Render<TComponent>();

        public IRenderedComponent<TComponent> RenderComponent<TComponent>(Action<ComponentParameterCollectionBuilder<TComponent>> parameterBuilder)
            where TComponent : IComponent => Render<TComponent>(parameterBuilder);
#else
        public TestContext Context => this;
#endif
        public NavigationManager NavigationManager => Services.GetRequiredService<NavigationManager>();

        public Mock<IDomEventListener> MockedDomEventListener { get; set; } = new Mock<IDomEventListener>();

        public AntDesignTestBase(bool useMoq = false)
        {
            Services.AddAntDesign();

            //Needed for Tests using Overlay
            Services.AddScoped<DomEventService>(sp => new TestDomEventService(Context.JSInterop.JSRuntime, MockedDomEventListener));
            JSInterop.SetupVoid(JSInteropConstants.OverlayComponentHelper.DeleteOverlayFromContainer, _ => true);
            JSInterop.SetupVoid("AntDesign.interop.tableHelper.bindTableScroll", _ => true);
            JSInterop.SetupVoid("AntDesign.interop.domManipulationHelper.blur", _ => true);
            JSInterop.SetupVoid("AntDesign.interop.domManipulationHelper.smoothScrollTo", _ => true);

            // Provide a default getWindow stub so layout components calling into domInfoHelper.getWindow do not fail in tests
            JSInterop.Setup<Window>(JSInteropConstants.GetWindow, _ => true).SetResult(new Window());

            JSInterop.Mode = JSRuntimeMode.Strict;

            LocaleProvider.SetLocale("en-US");
        }

        public new void Dispose()
        {
#if NET11_0
            base.Dispose();
#else
            Context?.Dispose();
#endif
        }
    }


#if NET11_0
    public static class BunitV1CompatibilityExtensions
    {
        public static void SetParametersAndRender<TComponent>(
            this IRenderedComponent<TComponent> renderedComponent,
            Action<ComponentParameterCollectionBuilder<TComponent>> parameterBuilder)
            where TComponent : IComponent => renderedComponent.Render(parameterBuilder);

        public static IReadOnlyList<AngleSharp.Dom.IElement> FindAll<TComponent>(
            this IRenderedComponent<TComponent> renderedComponent,
            string selector,
            bool refresh)
            where TComponent : IComponent => renderedComponent.FindAll(selector);
    }
#endif

}
