// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System.Collections.Generic;
using AntDesign.Docs.Services;
using AntDesign.Theming;
using AntDesign.Extensions.Localization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;

namespace AntDesign.Docs.Shared
{
    public partial class MainFooter
    {
        private static readonly StyleSheetResult _footerStyles = new StyleFactory().CreateStyles("docs-footer", new ThemeContext(new ThemeConfig()), _ => new
        {
            root = new
            {
                position = "relative", clear = "both", color = "rgba(255, 255, 255, 0.4)", fontSize = 14, lineHeight = 1.5, backgroundColor = "#000",
                links = CssStyleRule.Selector("& a", new { color = "rgba(255, 255, 255, 0.9)", textDecoration = "none", transition = "color 0.3s" }),
                linkHover = CssStyleRule.Selector("& a:hover", new { color = "#40a9ff" }),
                light = CssStyleRule.Selector("&.rc-footer-light", new { color = "rgba(0, 0, 0, 0.85)", backgroundColor = "transparent" }),
                lightHeadingAndLinks = CssStyleRule.Selector("&.rc-footer-light h2, &.rc-footer-light a", new { color = "rgba(0, 0, 0, 0.85)" }),
                lightBottom = CssStyleRule.Selector("&.rc-footer-light .rc-footer-bottom-container", new { borderTopColor = "#e8e8e8" }),
                lightMuted = CssStyleRule.Selector("&.rc-footer-light .rc-footer-item-separator, &.rc-footer-light .rc-footer-item-description", new { color = "rgba(0, 0, 0, 0.45)" }),
                footerContainer = CssStyleRule.Selector("& .rc-footer-container", new { width = "100%", maxWidth = 1200, margin = "auto", padding = "80px 0 20px" }),
                footerColumns = CssStyleRule.Selector("& .rc-footer-columns", new { display = "flex", justifyContent = "space-around" }),
                footerColumn = CssStyleRule.Selector("& .rc-footer-column", new { marginBottom = 60 }),
                footerHeading = CssStyleRule.Selector("& .rc-footer-column h2", new { position = "relative", margin = "0 auto", color = "#fff", fontSize = 16, fontWeight = 500 }),
                icons = CssStyleRule.Selector("& .rc-footer-column-icon, & .rc-footer-item-icon", new { position = "relative", top = -1, display = "inline-block", textAlign = "center", verticalAlign = "middle" }),
                columnIcon = CssStyleRule.Selector("& .rc-footer-column-icon", new { width = 22, marginInlineEnd = "0.5em" }),
                itemIcon = CssStyleRule.Selector("& .rc-footer-item-icon", new { width = 16, marginInlineEnd = "0.4em" }),
                iconContent = CssStyleRule.Selector("& .rc-footer-column-icon > span, & .rc-footer-column-icon > svg, & .rc-footer-column-icon img, & .rc-footer-item-icon > span, & .rc-footer-item-icon > svg, & .rc-footer-item-icon img", new { display = "block", width = "100%" }),
                footerItem = CssStyleRule.Selector("& .rc-footer-item", new { margin = "12px 0" }),
                separator = CssStyleRule.Selector("& .rc-footer-item-separator", new { margin = "0 0.3em" }),
                bottomContainer = CssStyleRule.Selector("& .rc-footer-bottom-container", new { width = "100%", maxWidth = 1200, margin = "0 auto", padding = "16px 0", borderTop = "1px solid rgba(255, 255, 255, 0.25)", fontSize = 16, lineHeight = "32px", textAlign = "center" }),
                mobile = CssStyleRule.Media("only screen and (max-width: 767.99px)", new
                {
                    root = CssStyleRule.Selector("&", new { textAlign = "center" }),
                    container = CssStyleRule.Selector("& .rc-footer-container", new { padding = "40px 0" }),
                    columns = CssStyleRule.Selector("& .rc-footer-columns", new { display = "block" }),
                    column = CssStyleRule.Selector("& .rc-footer-column", new { display = "block", marginBottom = 40 }),
                    lastColumn = CssStyleRule.Selector("& .rc-footer-column:last-child", new { marginBottom = 0 })
                })
            },
            container = new
            {
                width = "100%", maxWidth = 1200, margin = "auto", padding = "80px 0 20px",
                mobile = CssStyleRule.Media("only screen and (max-width: 767.99px)", new { padding = "40px 0" })
            },
            columns = new
            {
                display = "flex", justifyContent = "space-around",
                mobile = CssStyleRule.Media("only screen and (max-width: 767.99px)", new { display = "block" })
            },
            column = new
            {
                marginBottom = 60,
                mobile = CssStyleRule.Media("only screen and (max-width: 767.99px)", new { display = "block", marginBottom = 40, lastChild = CssStyleRule.Selector("&:last-child", new { marginBottom = 0 }) })
            },
            columnHeading = new { position = "relative", margin = "0 auto", color = "#fff", fontSize = 16, fontWeight = 500 },
            columnIcon = new
            {
                position = "relative", top = -1, display = "inline-block", width = 22, textAlign = "center", verticalAlign = "middle", marginInlineEnd = "0.5em",
                content = CssStyleRule.Selector("& > span, & > svg, & img", new { display = "block", width = "100%" })
            },
            itemIcon = new
            {
                position = "relative", top = -1, display = "inline-block", width = 16, textAlign = "center", verticalAlign = "middle", marginInlineEnd = "0.4em",
                content = CssStyleRule.Selector("& > span, & > svg, & img", new { display = "block", width = "100%" })
            },
            item = new { margin = "12px 0" },
            separator = new { margin = "0 0.3em" },
            bottomContainer = new
            {
                width = "100%", maxWidth = 1200, margin = "0 auto", padding = "16px 0", borderTop = "1px solid rgba(255, 255, 255, 0.25)", fontSize = 16, lineHeight = "32px", textAlign = "center"
            },
            colorPickerItem = new { marginTop = 20 },
            colorPicker = new { width = "100%" },
            footerHeart = new { color = "rgb(255, 255, 255)" }
        });

        private string FooterClass(string key, string existingClass) => $"{existingClass} {_footerStyles[key]}";

        // region: color
        private static string _colorHex = "#1890ff";

        [Inject] private IJSRuntime JS { get; set; }
        [Inject] private IMessageService Message { get; set; }

        [Inject] private ILocalizationService Language { get; set; }
        [Inject] private IStringLocalizer Localizer { get; set; }
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            Language.LanguageChanged += (sender, args) =>
            {
                InvokeAsync(StateHasChanged);
            };
        }

        private async Task ChangeColor(ChangeEventArgs args)
        {
            _colorHex = args.Value.ToString();

            Message.Loading(Localizer["app.footer.primary-color-changing"].Value);

            await JS.InvokeVoidAsync("changeColor", _colorHex, DotNetObjectReference.Create(this));
        }

        [JSInvokable]
        public void OnColorChanged()
        {
            Message.Success(Localizer["app.footer.primary-color-changed"].Value);
        }
    }
}
