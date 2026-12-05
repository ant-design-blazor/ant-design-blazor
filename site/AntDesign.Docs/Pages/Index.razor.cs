// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using AntDesign.Extensions.Localization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace AntDesign.Docs.Pages
{
    public partial class Index : ComponentBase, IDisposable
    {
        private static readonly CssStyleSheet _styles = CssInJs.CreateStyles("docs-home", new System.Collections.Generic.Dictionary<string, object>
        {
            ["root"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["fontFamily"] = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'",
                ["& h1.ant-typography, & h2.ant-typography, & h3.ant-typography, & h4.ant-typography"] = new System.Collections.Generic.Dictionary<string, object> { ["fontWeight"] = 400 },
                ["& img"] = new System.Collections.Generic.Dictionary<string, object> { ["objectFit"] = "cover" },
                ["& .home-block-content"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "88px 40px 124px" },
                ["& .home-block-content h2.ant-typography"] = new System.Collections.Generic.Dictionary<string, object> { ["marginBottom"] = 56 },
                ["& .home-block-content-extra"] = new System.Collections.Generic.Dictionary<string, object> { ["float"] = "right", ["paddingTop"] = 12, ["fontWeight"] = 200, ["fontSize"] = 16 },
                ["html.rtl & .home-block-content-extra"] = new System.Collections.Generic.Dictionary<string, object> { ["float"] = "left" },
                ["& .home-link-arrow"] = new System.Collections.Generic.Dictionary<string, object> { ["position"] = "relative", ["marginLeft"] = "0.3em", ["fontSize"] = "0.85em", ["opacity"] = 0.75, ["transition"] = "all 0.2s" },
                ["& .home-link-arrow-rtl"] = new System.Collections.Generic.Dictionary<string, object> { ["marginRight"] = "0.3em", ["marginLeft"] = 0 },
                ["& a:hover .home-link-arrow"] = new System.Collections.Generic.Dictionary<string, object> { ["transform"] = "translateX(3px)", ["opacity"] = 1 },
                ["& a:hover .home-link-arrow-rtl"] = new System.Collections.Generic.Dictionary<string, object> { ["transform"] = "translateX(-3px)", ["opacity"] = 1 },
                ["@media (max-width: 576px)"] = new System.Collections.Generic.Dictionary<string, object> { ["& .home-block-content"] = new System.Collections.Generic.Dictionary<string, object> { ["marginTop"] = 64, ["marginBottom"] = 96 }, ["& .home-block-content h2.ant-typography"] = new System.Collections.Generic.Dictionary<string, object> { ["marginBottom"] = 44 } },
                ["@media only screen and (max-width: 767.99px)"] = new System.Collections.Generic.Dictionary<string, object> { ["& .home-block-content"] = new System.Collections.Generic.Dictionary<string, object> { ["marginRight"] = 24, ["marginLeft"] = 24 } }
            },
            ["contentWidth"] = new System.Collections.Generic.Dictionary<string, object> { ["maxWidth"] = 1256, ["margin"] = "0 auto" },
            ["sectionTitle"] = new System.Collections.Generic.Dictionary<string, object> { ["fontWeight"] = "lighter", ["color"] = "var(--ant-color-text-heading)" },
            ["recommendRow"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "-12px -12px -36px" },
            ["nestedRecommendRow"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "-12px -12px 12px" },
            ["recommendColumn"] = new System.Collections.Generic.Dictionary<string, object> { ["padding"] = 12 },
            ["productsContent"] = new System.Collections.Generic.Dictionary<string, object> { ["marginBottom"] = -28 },
            ["miniPanels"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["margin"] = "40px -20px 20px",
                ["& .ant-card-body"] = new System.Collections.Generic.Dictionary<string, object> { ["padding"] = "16px 16px 20px" },
                ["& .ant-card-meta-title"] = new System.Collections.Generic.Dictionary<string, object> { ["marginBottom"] = 4, ["fontSize"] = 18 },
                ["@media (max-width: 576px)"] = new System.Collections.Generic.Dictionary<string, object> { ["marginTop"] = "-23px !important" }
            },
            ["productColumn"] = new System.Collections.Generic.Dictionary<string, object> { ["padding"] = 20 },
            ["miniPanel"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["&:hover"] = new System.Collections.Generic.Dictionary<string, object> { ["boxShadow"] = "0 3px 6px -4px rgba(0, 0, 0, 0.12), 0 6px 16px 0 rgba(0, 0, 0, 0.08), 0 9px 28px 8px rgba(0, 0, 0, 0.05)" },
                ["& .ant-card-meta-title"] = new System.Collections.Generic.Dictionary<string, object> { ["color"] = "var(--ant-color-text)", ["fontWeight"] = 400, ["fontSize"] = 20 },
                ["& .ant-card-body"] = new System.Collections.Generic.Dictionary<string, object> { ["padding"] = "16px 20px 20px" },
                ["& .ant-card-meta-description"] = new System.Collections.Generic.Dictionary<string, object> { ["color"] = "var(--ant-color-text-secondary)" }
            },
            ["sponsorRow"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "-16px -12px 16px" },
            ["sponsorColumn"] = new System.Collections.Generic.Dictionary<string, object> { ["padding"] = "16px 12px" },
            ["sponsorCard"] = new System.Collections.Generic.Dictionary<string, object> { ["marginTop"] = 16 },
            ["bannerTitle"] = new System.Collections.Generic.Dictionary<string, object> { ["fontSize"] = "3.7em" },
            ["homeNews"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["display"] = "grid", ["gridTemplateColumns"] = "minmax(0,368fr) minmax(0,376fr) minmax(0,376fr)", ["gap"] = 40,
                ["width"] = "100%", ["maxWidth"] = 1200, ["margin"] = "-311px auto 0", ["paddingInline"] = 0, ["boxSizing"] = "border-box", ["position"] = "relative", ["zIndex"] = 2,
                ["@media(max-width:767.98px)"] = new System.Collections.Generic.Dictionary<string, object> { ["gridTemplateColumns"] = "1fr", ["gap"] = 16, ["marginTop"] = 0, ["paddingInline"] = 16 }
            },
            ["newsCard"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["position"] = "relative", ["display"] = "flex", ["flexDirection"] = "column", ["justifyContent"] = "space-between",
                ["minWidth"] = 0, ["minHeight"] = 198, ["padding"] = "20px 24px", ["boxSizing"] = "border-box",
                ["fontFamily"] = "-apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'",
                ["border"] = "1px solid var(--ant-color-border-secondary,#f0f0f0)", ["borderRadius"] = 8,
                ["background"] = "color-mix(in srgb, var(--ant-color-bg-container, #fff) 30%, transparent)", ["color"] = "var(--ant-color-text,#1f1f1f)", ["textDecoration"] = "none",
                ["transition"] = "box-shadow .2s,border-color .2s", ["&:hover"] = new System.Collections.Generic.Dictionary<string, object> { ["borderColor"] = "var(--ant-color-primary,#1677ff)", ["boxShadow"] = "0 6px 20px rgba(0,0,0,.08)" },
                ["& h2"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "0 0 8px", ["fontSize"] = 16, ["fontWeight"] = 600, ["lineHeight"] = "24px", ["color"] = "var(--ant-color-text,#1f1f1f)" },
                ["& p"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = 0, ["fontSize"] = 14, ["lineHeight"] = "22px", ["color"] = "var(--ant-color-text-tertiary,rgba(0,0,0,.45))" },
                ["& time"] = new System.Collections.Generic.Dictionary<string, object> { ["marginTop"] = 24, ["fontSize"] = 14, ["lineHeight"] = "22px", ["color"] = "var(--ant-color-text,#1f1f1f)" },
                ["@media(max-width:767.98px)"] = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["minHeight"] = 160, ["padding"] = 20,
                    ["& p"] = new System.Collections.Generic.Dictionary<string, object> { ["fontSize"] = 16, ["lineHeight"] = "26px" }
                }
            },
            ["newsRibbon"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["fontFamily"] = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif",
                ["& .ant-ribbon-text"] = new System.Collections.Generic.Dictionary<string, object> { ["color"] = "#fff" }
            },
            ["newsHotCard"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["fontFamily"] = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif"
            },
            ["sponsorRail"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["display"] = "flex", ["alignItems"] = "center", ["justifyContent"] = "center", ["gap"] = 0,
                ["fontFamily"] = "-apple-system, BlinkMacSystemFont, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif",
                ["width"] = "100%", ["maxWidth"] = 1200, ["height"] = 55, ["margin"] = "32px auto 26px", ["padding"] = "20px 0 0", ["boxSizing"] = "border-box",
                ["borderTop"] = "1px solid var(--ant-color-border-secondary,#f0f0f0)", ["overflowX"] = "auto", ["scrollbarWidth"] = "none", ["position"] = "relative", ["zIndex"] = 2,
                ["@media(max-width:767.98px)"] = new System.Collections.Generic.Dictionary<string, object> { ["justifyContent"] = "flex-start", ["paddingInline"] = 16, ["minHeight"] = 80 }
            },
            ["sponsorRailLabel"] = new System.Collections.Generic.Dictionary<string, object> { ["flex"] = "none", ["marginRight"] = 16, ["color"] = "var(--ant-color-text-quaternary,rgba(0,0,0,.25))", ["fontSize"] = 11, ["letterSpacing"] = "0.5px", ["whiteSpace"] = "nowrap", ["textTransform"] = "uppercase" },
            ["sponsorRailItem"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["display"] = "flex", ["flex"] = "none", ["alignItems"] = "center", ["gap"] = 8, ["padding"] = "6px 14px",
                ["color"] = "var(--ant-color-text-secondary,rgba(0,0,0,.65))", ["fontSize"] = 14, ["fontWeight"] = 400, ["textDecoration"] = "none", ["whiteSpace"] = "nowrap",
                ["&:hover"] = new System.Collections.Generic.Dictionary<string, object> { ["color"] = "var(--ant-color-text,#1f1f1f)" },
                ["& img"] = new System.Collections.Generic.Dictionary<string, object> { ["display"] = "block", ["width"] = 22, ["height"] = 22, ["borderRadius"] = "50%", ["objectFit"] = "contain" },
                ["& span"] = new System.Collections.Generic.Dictionary<string, object> { ["fontSize"] = 13, ["fontWeight"] = 500 }
            },
            ["sponsorSeparator"] = new System.Collections.Generic.Dictionary<string, object> { ["flex"] = "none", ["width"] = 1, ["height"] = 16, ["marginInline"] = 4, ["background"] = "var(--ant-color-border-secondary,#f0f0f0)" },
            ["banner"] = new System.Collections.Generic.Dictionary<string, object>
            {
                ["position"] = "relative", ["height"] = 640, ["overflow"] = "hidden",
                ["display"] = "flex", ["alignItems"] = "flex-start", ["justifyContent"] = "center",
                ["perspective"] = "800px", ["transform"] = "translateZ(1000px)",
                ["& .home-banner-holder"] = new System.Collections.Generic.Dictionary<string, object> { ["position"] = "relative", ["zIndex"] = 1, ["width"] = "100%", ["paddingTop"] = 26 },
                ["& .home-banner-content"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "0 auto", ["paddingInline"] = "var(--ant-padding-xl)", ["textAlign"] = "center" },
                ["& .home-banner-content p"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = "var(--ant-margin-lg) 0 0", ["fontSize"] = "calc(var(--ant-font-size-lg) * 1.5)", ["fontWeight"] = 400, ["color"] = "var(--ant-color-text-tertiary)" },
                ["& .home-banner-content-operations"] = new System.Collections.Generic.Dictionary<string, object> { ["marginTop"] = "var(--ant-margin-xl)", ["display"] = "flex", ["justifyContent"] = "center", ["gap"] = "var(--ant-margin)" },
                ["@media (max-width: 575.99px)"] = new System.Collections.Generic.Dictionary<string, object>
                {
                    ["height"] = "auto", ["minHeight"] = 380, ["boxSizing"] = "border-box", ["paddingBlock"] = "48px 40px",
                    ["& .home-banner-holder"] = new System.Collections.Generic.Dictionary<string, object> { ["paddingTop"] = 0 },
                    ["& .home-banner-content"] = new System.Collections.Generic.Dictionary<string, object> { ["transform"] = "none" },
                    ["& .home-banner-normal"] = new System.Collections.Generic.Dictionary<string, object> { ["fontSize"] = "clamp(42px,12vw,64px)" },
                    ["& .home-banner-content p"] = new System.Collections.Generic.Dictionary<string, object> { ["fontSize"] = 20, ["lineHeight"] = "30px" },
                    ["& .home-banner-content-operations"] = new System.Collections.Generic.Dictionary<string, object> { ["flexWrap"] = "wrap" },
                },
                ["& .home-card-logo"] = new System.Collections.Generic.Dictionary<string, object> { ["position"] = "relative" },
                ["& .home-card-logo .home-banner-mini"] = new System.Collections.Generic.Dictionary<string, object> { ["display"] = "none" },
                ["& .home-card-logo .home-banner-normal"] = new System.Collections.Generic.Dictionary<string, object> { ["margin"] = 0, ["fontWeight"] = 900, ["fontSize"] = "calc(var(--ant-font-size-heading-1) * 2)", ["lineHeight"] = "var(--ant-line-height-heading-1)", ["color"] = "var(--ant-color-text)", ["textShadow"] = "0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container)" }
            }
        });

        [Parameter]
        public string Locale { get; set; }

        private Recommend[] _recommends = { };

        private Product[] _products = { };

        private MoreProps[] _moreArticles = { };

        [Inject] private DemoService DemoService { get; set; }
        [Inject] private ILocalizationService Language { get; set; }

        [Inject] private IStringLocalizer Localizer { get; set; }

        private bool _rendered;

        protected override void OnInitialized()
        {
            base.OnInitialized();
        }

        protected override async Task OnInitializedAsync()
        {
            await FetchData();
            await base.OnInitializedAsync();

            Language.LanguageChanged += HandleLanguageChanged;
        }

        private void HandleLanguageChanged(object _, CultureInfo culture)
        {
            _rendered = true;
            _ = FetchData();
        }

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
            if (firstRender)
            {
                _rendered = true;
                StateHasChanged();
                return;
            }

            //if (_rendered)
            //{
            //    _rendered = false;
            //    _ = FetchData();
            //}
        }

        private async Task FetchData()
        {
            _recommends = await DemoService.GetRecommend();
            _products = await DemoService.GetProduct();
            //_moreArticles = await DemoService.GetMore();
            await InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            Language.LanguageChanged -= HandleLanguageChanged;
        }
    }
}
