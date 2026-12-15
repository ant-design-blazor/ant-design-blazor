// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using AntDesign.Extensions.Localization;
using AntDesign.Theming;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace AntDesign.Docs.Pages
{
    public partial class Index : ComponentBase, IDisposable
    {
        private static readonly StyleFactory HomeStyleFactory = new();
        private static readonly IThemeContext HomeTheme = new ThemeContext(new ThemeConfig());
        private static readonly StyleSheetResult _styles = HomeStyleFactory.CreateStyles("docs-home", HomeTheme, context => new
        {
            root = new
            {
                fontFamily = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'",
                typography = CssStyleRule.Selector("& h1.ant-typography, & h2.ant-typography, & h3.ant-typography, & h4.ant-typography", new { fontWeight = 400 }),
                image = CssStyleRule.Selector("& img", new { objectFit = "cover" }),
                content = CssStyleRule.Selector("& .home-block-content", new { margin = "88px 40px 124px" }),
                contentHeading = CssStyleRule.Selector("& .home-block-content h2.ant-typography", new { marginBottom = 56 }),
                contentExtra = CssStyleRule.Selector("& .home-block-content-extra", new { @float = "right", paddingTop = 12, fontWeight = 200, fontSize = 16 }),
                rtlContentExtra = CssStyleRule.Selector("html.rtl & .home-block-content-extra", new { @float = "left" }),
                linkArrow = CssStyleRule.Selector("& .home-link-arrow", new { position = "relative", marginLeft = "0.3em", fontSize = "0.85em", opacity = 0.75, transition = "all 0.2s" }),
                rtlLinkArrow = CssStyleRule.Selector("& .home-link-arrow-rtl", new { marginRight = "0.3em", marginLeft = 0 }),
                hoverLinkArrow = CssStyleRule.Selector("& a:hover .home-link-arrow", new { transform = "translateX(3px)", opacity = 1 }),
                hoverRtlLinkArrow = CssStyleRule.Selector("& a:hover .home-link-arrow-rtl", new { transform = "translateX(-3px)", opacity = 1 }),
                mobileContent = CssStyleRule.Media("(max-width: 576px)", new
                {
                    content = CssStyleRule.Selector("& .home-block-content", new { marginTop = 64, marginBottom = 96 }),
                    contentHeading = CssStyleRule.Selector("& .home-block-content h2.ant-typography", new { marginBottom = 44 })
                }),
                tabletContent = CssStyleRule.Media("only screen and (max-width: 767.99px)", new
                {
                    content = CssStyleRule.Selector("& .home-block-content", new { marginRight = 24, marginLeft = 24 })
                })
            },
            contentWidth = new { maxWidth = 1256, margin = "0 auto" },
            sectionTitle = new { fontWeight = "lighter", color = "var(--ant-color-text-heading)" },
            recommendRow = new { margin = "-12px -12px -36px" },
            nestedRecommendRow = new { margin = "-12px -12px 12px" },
            recommendColumn = new { padding = 12 },
            productsContent = new { marginBottom = -28 },
            miniPanels = new
            {
                margin = "40px -20px 20px",
                body = CssStyleRule.Selector("& .ant-card-body", new { padding = "16px 16px 20px" }),
                title = CssStyleRule.Selector("& .ant-card-meta-title", new { marginBottom = 4, fontSize = 18 }),
                mobile = CssStyleRule.Media("(max-width: 576px)", new { marginTop = "-23px !important" })
            },
            productColumn = new { padding = 20 },
            miniPanel = new
            {
                hover = CssStyleRule.Selector("&:hover", new { boxShadow = "0 3px 6px -4px rgba(0, 0, 0, 0.12), 0 6px 16px 0 rgba(0, 0, 0, 0.08), 0 9px 28px 8px rgba(0, 0, 0, 0.05)" }),
                title = CssStyleRule.Selector("& .ant-card-meta-title", new { color = "var(--ant-color-text)", fontWeight = 400, fontSize = 20 }),
                body = CssStyleRule.Selector("& .ant-card-body", new { padding = "16px 20px 20px" }),
                description = CssStyleRule.Selector("& .ant-card-meta-description", new { color = "var(--ant-color-text-secondary)" })
            },
            sponsorRow = new { margin = "-16px -12px 16px" },
            sponsorColumn = new { padding = "16px 12px" },
            sponsorCard = new { marginTop = 16 },
            bannerTitle = new { fontSize = "3.7em" },
            homeNews = new
            {
                display = "grid", gridTemplateColumns = "minmax(0,368fr) minmax(0,376fr) minmax(0,376fr)", gap = 40,
                width = "100%", maxWidth = 1200, margin = "-311px auto 0", paddingInline = 0, boxSizing = "border-box", position = "relative", zIndex = 2,
                mobile = CssStyleRule.Media("(max-width:767.98px)", new { gridTemplateColumns = "1fr", gap = 16, marginTop = 0, paddingInline = 16 })
            },
            newsCard = new
            {
                position = "relative", display = "flex", flexDirection = "column", justifyContent = "space-between",
                minWidth = 0, minHeight = 198, padding = "20px 24px", boxSizing = "border-box",
                fontFamily = "-apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'",
                border = "1px solid var(--ant-color-border-secondary,#f0f0f0)", borderRadius = 8,
                background = "color-mix(in srgb, var(--ant-color-bg-container, #fff) 30%, transparent)", color = "var(--ant-color-text,#1f1f1f)", textDecoration = "none",
                transition = "box-shadow .2s,border-color .2s",
                hover = CssStyleRule.Selector("&:hover", new { borderColor = "var(--ant-color-primary,#1677ff)", boxShadow = "0 6px 20px rgba(0,0,0,.08)" }),
                heading = CssStyleRule.Selector("& h2", new { margin = "0 0 8px", fontSize = 16, fontWeight = 600, lineHeight = "24px", color = "var(--ant-color-text,#1f1f1f)" }),
                paragraph = CssStyleRule.Selector("& p", new { margin = 0, fontSize = 14, lineHeight = "22px", color = "var(--ant-color-text-tertiary,rgba(0,0,0,.45))" }),
                time = CssStyleRule.Selector("& time", new { marginTop = 24, fontSize = 14, lineHeight = "22px", color = "var(--ant-color-text,#1f1f1f)" }),
                mobile = CssStyleRule.Media("(max-width:767.98px)", new
                {
                    minHeight = 160, padding = 20,
                    paragraph = CssStyleRule.Selector("& p", new { fontSize = 16, lineHeight = "26px" })
                })
            },
            newsRibbon = new
            {
                fontFamily = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif",
                text = CssStyleRule.Selector("& .ant-ribbon-text", new { color = "#fff" })
            },
            newsHotCard = new { fontFamily = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif" },
            sponsorRail = new
            {
                display = "flex", alignItems = "center", justifyContent = "center", gap = 0,
                fontFamily = "-apple-system, BlinkMacSystemFont, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif",
                width = "100%", maxWidth = 1200, height = 55, margin = "32px auto 26px", padding = "20px 0 0", boxSizing = "border-box",
                borderTop = "1px solid var(--ant-color-border-secondary,#f0f0f0)", overflowX = "auto", scrollbarWidth = "none", position = "relative", zIndex = 2,
                mobile = CssStyleRule.Media("(max-width:767.98px)", new { justifyContent = "flex-start", paddingInline = 16, minHeight = 80 })
            },
            sponsorRailLabel = new { flex = "none", marginRight = 16, color = "var(--ant-color-text-quaternary,rgba(0,0,0,.25))", fontSize = 11, letterSpacing = "0.5px", whiteSpace = "nowrap", textTransform = "uppercase" },
            sponsorRailItem = new
            {
                display = "flex", flex = "none", alignItems = "center", gap = 8, padding = "6px 14px",
                color = "var(--ant-color-text-secondary,rgba(0,0,0,.65))", fontSize = 14, fontWeight = 400, textDecoration = "none", whiteSpace = "nowrap",
                hover = CssStyleRule.Selector("&:hover", new { color = "var(--ant-color-text,#1f1f1f)" }),
                image = CssStyleRule.Selector("& img", new { display = "block", width = 22, height = 22, borderRadius = "50%", objectFit = "contain" }),
                label = CssStyleRule.Selector("& span", new { fontSize = 13, fontWeight = 500 })
            },
            sponsorSeparator = new { flex = "none", width = 1, height = 16, marginInline = 4, background = "var(--ant-color-border-secondary,#f0f0f0)" },
            banner = new
            {
                position = "relative", height = 640, overflow = "hidden", display = "flex", alignItems = "flex-start", justifyContent = "center",
                perspective = "800px", transform = "translateZ(1000px)",
                holder = CssStyleRule.Selector("& .home-banner-holder", new { position = "relative", zIndex = 1, width = "100%", paddingTop = 26 }),
                content = CssStyleRule.Selector("& .home-banner-content", new { margin = "0 auto", paddingInline = "var(--ant-padding-xl)", textAlign = "center" }),
                paragraph = CssStyleRule.Selector("& .home-banner-content p", new { margin = "var(--ant-margin-lg) 0 0", fontSize = "calc(var(--ant-font-size-lg) * 1.5)", fontWeight = 400, color = "var(--ant-color-text-tertiary)" }),
                operations = CssStyleRule.Selector("& .home-banner-content-operations", new { marginTop = "var(--ant-margin-xl)", display = "flex", justifyContent = "center", gap = "var(--ant-margin)" }),
                mobile = CssStyleRule.Media("(max-width: 575.99px)", new
                {
                    height = "auto", minHeight = 380, boxSizing = "border-box", paddingBlock = "48px 40px",
                    holder = CssStyleRule.Selector("& .home-banner-holder", new { paddingTop = 0 }),
                    content = CssStyleRule.Selector("& .home-banner-content", new { transform = "none" }),
                    title = CssStyleRule.Selector("& .home-banner-normal", new { fontSize = "clamp(42px,12vw,64px)" }),
                    paragraph = CssStyleRule.Selector("& .home-banner-content p", new { fontSize = 20, lineHeight = "30px" }),
                    operations = CssStyleRule.Selector("& .home-banner-content-operations", new { flexWrap = "wrap" })
                }),
                logo = CssStyleRule.Selector("& .home-card-logo", new { position = "relative" }),
                miniLogo = CssStyleRule.Selector("& .home-card-logo .home-banner-mini", new { display = "none" }),
                mainLogo = CssStyleRule.Selector("& .home-card-logo .home-banner-normal", new { margin = 0, fontWeight = 900, fontSize = "calc(var(--ant-font-size-heading-1) * 2)", lineHeight = "var(--ant-line-height-heading-1)", color = "var(--ant-color-text)", textShadow = "0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container),0 0 4px var(--ant-color-bg-container)" })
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
