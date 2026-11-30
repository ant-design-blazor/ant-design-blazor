// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using AntDesign.Docs.Services;
#if !ANTDESIGN_WASM_AOT
using AntDesign.Docs.Wasm.Services;
#endif

namespace AntDesign.Docs.Wasm
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var currentCultureName = CultureInfo.CurrentCulture.Name;
            if (!string.Equals(currentCultureName, "en-US", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(currentCultureName, "zh-CN", StringComparison.OrdinalIgnoreCase))
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            }

            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddTransient(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

            ConfigureServices(builder.Services, builder.HostEnvironment);

            await builder.Build().RunAsync();
        }

        private static void ConfigureServices(IServiceCollection services, IWebAssemblyHostEnvironment hostEnvironment)
        {
            services.AddTransient(sp => new HttpClient { BaseAddress = new Uri(hostEnvironment.BaseAddress) });
#if ANTDESIGN_WASM_AOT
            // Keep assemblies eager under AOT; the .NET 11 lazy-load runtime currently asserts during startup.
            // Browser-side Roslyn compilation is unavailable in the AOT docs build.
            services.AddAntDesignDocs(registerDemoCompiler: false);
            services.AddScoped<IDemoCompiler, AotDemoCompiler>();
#else
            // Roslyn and its direct dependencies are lazy-loaded when a code sample is opened.
            services.AddAntDesignDocs(registerDemoCompiler: false);
            services.AddScoped<IDemoCompiler, LazyDemoCompiler>();
#endif
            Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", hostEnvironment.Environment);
        }
    }
}
