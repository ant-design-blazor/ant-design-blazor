using AntDesign.Theming;

namespace AntDesign.Docs.Components;

public partial class HomeThemePreview
{
    private static readonly StyleFactory PreviewStyleFactory = new();

    private static StyleSheetResult CreatePreviewStyles(ThemeShell theme)
    {
        return PreviewStyleFactory.CreateStyles("home-theme-preview", new ThemeContext(new ThemeConfig()), _ => new
        {
            root = new
            {
                homeThemePrimary = new StyleDeclaration { Property = "--home-theme-primary", Value = theme.Primary },
                homeThemeBackground = new StyleDeclaration { Property = "--home-theme-bg", Value = theme.Background },
                homeThemeText = new StyleDeclaration { Property = "--home-theme-text", Value = theme.Text },
                homeThemeBorder = new StyleDeclaration { Property = "--home-theme-border", Value = theme.Border },
                homeThemeMuted = new StyleDeclaration { Property = "--home-theme-muted", Value = theme.Muted },
                previewSurface = new StyleDeclaration { Property = "--preview-surface", Value = "var(--home-theme-bg)" },
                previewText = new StyleDeclaration { Property = "--preview-text", Value = "var(--home-theme-text)" },
                previewBorder = new StyleDeclaration { Property = "--preview-border", Value = "var(--home-theme-border)" },
                boxSizing = "border-box",
                width = "100%",
                maxWidth = "none",
                margin = 0,
                position = "relative",
                transition = "all var(--ant-motion-duration-slow)",
                border = 0,
                borderRadius = 0,
                backgroundImage = string.IsNullOrEmpty(theme.BackgroundImage) ? "linear-gradient(180deg, #ffffff 0%, #F5F8FF 100%)" : $"url('{theme.BackgroundImage}')",
                backgroundSize = "cover",
                backgroundPosition = "50% 0%",
                backgroundRepeat = "no-repeat",
                color = "var(--preview-text)",
                boxShadow = "none",
                mobile = CssStyleRule.Media("(max-width:600px)", new { maxWidth = "none" })
            },
            app = new { width = "100%" },
            notificationPanel = new { width = "100%" },
            promptDrawer = new
            {
                display = "flex",
                flexDirection = "column",
                gap = 16,
                width = "100%",
                maxWidth = 900,
                height = "100%",
                marginInline = "auto",
                paddingInline = 8,
                boxSizing = "border-box",
                mobile = CssStyleRule.Media("(max-width:768px)", new { maxWidth = "100%" })
            },
            promptDrawerOverlay = new
            {
                zIndex = "var(--ant-z-index-popup-base, 1000)",
                width = "100vw",
                fontFamily = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif",
                antFontFamily = new StyleDeclaration { Property = "--ant-font-family", Value = "AlibabaSans, -apple-system, 'system-ui', 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif" }
            },
            promptDrawerSplit = new { height = "100%", minHeight = 0, width = "100%" },
            promptPreviewPane = new { height = "100%", paddingInline = 8, boxSizing = "border-box", overflow = "hidden" },
            promptPreviewScroll = new { height = "100%", paddingInline = 8, overflow = "auto", boxSizing = "border-box" },
            promptPreviewCard = new { minHeight = "100%", boxSizing = "border-box", backgroundColor = "rgba(255,255,255,.7)" },
            promptPreviewCanvas = new
            {
                display = "flex",
                flexDirection = "column",
                gap = 16,
                minHeight = "100%",
                padding = 16,
                boxSizing = "border-box",
                heading = CssStyleRule.Selector("& h4", new { margin = 0, fontSize = 16 }),
                input = CssStyleRule.Selector("& .ant-input", new { width = 170, marginLeft = "auto" }),
                mobile = CssStyleRule.Media("(max-width:700px)", new
                {
                    flexWrap = "wrap",
                    input = CssStyleRule.Selector("& .ant-input", new { width = "100%", marginLeft = 0 })
                })
            },
            dashboardTableActions = new { marginBlock = "20px" },
            chart = new
            {
                display = "flex",
                alignItems = "flex-end",
                gap = 10,
                height = 110,
                marginTop = 18,
                padding = "10px 20px",
                border = "1px solid var(--preview-border)",
                borderRadius = 8,
                bar = CssStyleRule.Selector("& span", new
                {
                    height = "45%",
                    flex = 1,
                    borderRadius = "4px 4px 0 0",
                    background = "color-mix(in srgb,var(--home-theme-primary) 65%,var(--home-theme-bg))"
                }),
                barEveryThird = CssStyleRule.Selector("& span:nth-child(3n)", new { height = "78%" }),
                barFirstInGroup = CssStyleRule.Selector("& span:nth-child(3n + 1)", new { height = "60%" }),
                barSecondInGroup = CssStyleRule.Selector("& span:nth-child(3n + 2)", new { height = "90%" }),
                mobile = CssStyleRule.Media("(max-width:600px)", new { height = 90 })
            },
            swatch = new { swatchColor = new StyleDeclaration { Property = "--swatch-color", Value = "var(--ant-color-bg-layout)" } },
            promptContent = new {
                display = "flex",
                flexDirection = "column",
                gap = 16,
                flex = "1 1 0%",
                minHeight = 0,
                paddingBottom = 16,
                overflow = "auto"
            },
            promptWelcome = new {
                display = "flex",
                gap = 16,
                padding = "12px 16px",
                borderRadius = 8,
                background = "linear-gradient(97deg,#f2f9fe 0%,#f7f3ff 100%)",
                rule0 = CssStyleRule.Selector("& .ant-avatar", new {
                    flexShrink = 0
                }),
                rule1 = CssStyleRule.AtRule("@media(max-width:768px)", new {
                    alignItems = "flex-start"
                })
            },
            promptWelcomeCopy = new {
                flex = "1 1 auto",
                minWidth = 0,
                gap = 8,
                rule0 = CssStyleRule.AtRule("@media(max-width:768px)", new {
                    minWidth = 48
                })
            },
            promptWelcomeTitle = new {
                display = "block",
                margin = 0,
                fontSize = 20,
                fontWeight = 600
            },
            promptWelcomeDescription = new {
                display = "block",
                fontSize = 14
            },
            recommendationsSection = new {
                display = "flex",
                flexDirection = "column",
                gap = 12,
                paddingBottom = 32
            },
            recommendationsDivider = new {
                rule0 = CssStyleRule.Selector("&.ant-divider", new {
                    margin = 0,
                    fontSize = 12,
                    lineHeight = 1.5714285714
                })
            },
            recommendationsList = new {
                marginTop = 4,
                width = "100%",
                gap = 12
            },
            recommendation = new {
                flex = "0 0 auto",
                padding = "12px 16px",
                height = "auto",
                whiteSpace = "normal",
                textAlign = "start",
                borderColor = "var(--ant-color-border-secondary, #f0f0f0)",
                borderRadius = 8,
                rule0 = CssStyleRule.Selector("&:hover", new {
                    borderColor = "var(--ant-color-primary-border)"
                }),
                rule1 = CssStyleRule.Selector("& > span", new {
                    fontSize = 14,
                    lineHeight = "22px"
                })
            },
            promptSender = new {
                flex = "0 1 auto",
                border = "1px solid var(--ant-color-border, rgba(0,0,0,.1))",
                borderRadius = 12,
                background = "var(--ant-color-bg-container, #fff)"
            },
            promptSenderContent = new {
                display = "flex",
                alignItems = "flex-end",
                gap = 8,
                padding = 12
            },
            promptSenderInput = new {
                flex = "1 1 auto",
                minHeight = 54,
                maxHeight = 186,
                fieldSizing = "content",
                padding = "5px 0",
                resize = "none",
                border = 0,
                boxShadow = "none"
            },
            promptSenderActions = new {
                display = "flex",
                flex = "0 0 auto",
                alignItems = "center"
            },
            promptSenderButton = new {
                width = 32,
                height = 32,
                padding = 0,
                rule0 = CssStyleRule.Selector("&.ant-btn-primary:disabled", new {
                    color = "#fff",
                    background = "rgba(22,119,255,.45)",
                    borderColor = "transparent"
                })
            },
            promptChat = new {
                display = "flex",
                flexDirection = "column",
                gap = 12,
                overflow = "auto",
                flex = 1,
                minHeight = 0
            },
            promptUserMessage = new {
                alignSelf = "flex-end",
                maxWidth = "85%",
                padding = "12px 16px",
                borderRadius = "16px 16px 4px 16px",
                background = "var(--ant-color-primary)",
                color = "#fff",
                overflowWrap = "anywhere"
            },
            promptResponseCard = new {
                maxWidth = "100%",
                padding = 16,
                borderRadius = 12,
                background = "linear-gradient(135deg,rgba(22,119,255,.06),rgba(114,46,209,.06))"
            },
            promptResponse = new {
                whiteSpace = "pre-wrap",
                overflowWrap = "anywhere",
                margin = 0,
                fontSize = 13,
                lineHeight = 1.6
            },
            contributorOverflow = new {
                display = "flex",
                width = "100%",
                height = "100%",
                alignItems = "center",
                justifyContent = "center"
            },
            groupContainer = new {
                position = "absolute",
                inset = 0,
                overflow = "hidden"
            },
            groupMask = new {
                position = "relative",
                zIndex = 1,
                paddingBlock = "var(--ant-margin-far-sm, 80px)"
            },
            groupMaskDrawerOpen = new {
                zIndex = 1001
            },
            typographyWrapper = new {
                textAlign = "center"
            },
            groupChildren = new {
                width = "100%",
                display = "flex",
                justifyContent = "center",
                alignItems = "center"
            },
            themeContainer = new {
                width = "100%",
                display = "flex",
                flexDirection = "column",
                alignItems = "center"
            },
            wrapper = new {
                width = "100%",
                maxWidth = 1320,
                marginInline = "auto",
                display = "flex",
                flexDirection = "column",
                gap = 16
            },
            heading = new {
                width = "100%",
                textAlign = "center",
                rule0 = CssStyleRule.Selector("&.home-theme-heading h1.ant-typography", new {
                    margin = 0,
                    fontSize = "var(--ant-font-size-heading-1)",
                    fontWeight = 900,
                    lineHeight = "var(--ant-line-height-heading-1)",
                    color = "var(--preview-text)"
                }),
                rule1 = CssStyleRule.Selector("& .ant-typography:not(h1)", new {
                    marginTop = "var(--ant-margin-sm)",
                    marginBottom = "calc(var(--ant-margin-xxl) * 7 / 6)"
                }),
                rule2 = CssStyleRule.AtRule("@media(width < 768px)", new {
                    rule0 = CssStyleRule.Selector("&.home-theme-heading h1.ant-typography", new {
                        fontSize = "var(--ant-font-size-heading-2)"
                    }),
                    rule1 = CssStyleRule.Selector("& .ant-typography:not(h1)", new {
                        marginBottom = "var(--ant-margin-xxl)"
                    })
                })
            },
            headingDark = new {
                rule0 = CssStyleRule.Selector("& .ant-typography", new {
                    color = "#fff"
                })
            },
            headingTitle = new {
                display = "flex",
                alignItems = "center",
                justifyContent = "center",
                gap = 8
            },
            controls = new {
                display = "flex",
                width = "100%",
                alignItems = "center",
                justifyContent = "space-between",
                gap = 16,
                rule0 = CssStyleRule.AtRule("@media(max-width:1200px)", new {
                    justifyContent = "center",
                    flexDirection = "column"
                })
            },
            themeTools = new {
                display = "flex",
                alignItems = "center",
                gap = 12,
                rule0 = CssStyleRule.AtRule("@media(max-width:768px)", new {
                    maxWidth = "100%",
                    flexWrap = "wrap",
                    justifyContent = "center"
                })
            },
            actions = new {
                display = "contents",
                rule0 = CssStyleRule.Selector("& button, & a", new {
                    display = "flex",
                    alignItems = "center",
                    justifyContent = "center",
                    height = 28,
                    width = 28,
                    minWidth = 28,
                    minInlineSize = 28,
                    padding = 0,
                    borderRadius = "50%",
                    fontSize = 15,
                    border = 0,
                    background = "transparent",
                    color = "var(--ant-color-primary-border)",
                    cursor = "pointer"
                }),
                rule1 = CssStyleRule.Selector("& button.ant-btn-icon-only", new {
                    width = 28,
                    inlineSize = 28
                })
            },
            actionCopy = new {
                display = "contents",
                rule0 = CssStyleRule.AtRule("@media(max-width:1200px)", new {
                    display = "none"
                })
            },
            actionEdit = new {
                display = "contents",
                rule0 = CssStyleRule.AtRule("@media(max-width:1200px)", new {
                    display = "none"
                })
            },
            actionAi = new {
                display = "contents",
                rule0 = CssStyleRule.AtRule("@media(max-width:1200px)", new {
                    display = "none"
                })
            },
            previewTabs = new {
                display = "flex",
                gap = 4,
                padding = 3,
                borderRadius = 100,
                background = "var(--ant-color-fill-quaternary, color-mix(in srgb,var(--home-theme-text) 7%,var(--home-theme-bg)))",
                rule0 = CssStyleRule.Selector("& .ant-segmented-group", new {
                    gap = 2
                }),
                rule1 = CssStyleRule.Selector("& .ant-segmented-item-label", new {
                    minHeight = 30,
                    lineHeight = "30px"
                }),
                rule2 = CssStyleRule.AtRule("@media(max-width:768px)", new {
                    width = "60%"
                })
            },
            tabsDark = new {
                backgroundColor = "rgba(255,255,255,.14)",
                backdropFilter = "blur(18px)",
                boxShadow = "inset 0 0 0 1px rgba(255,255,255,.16)",
                rule0 = CssStyleRule.Selector("& .ant-segmented-thumb", new {
                    backgroundColor = "rgba(255,255,255,.96)",
                    boxShadow = "0 8px 18px rgba(0,0,0,.24)"
                })
            },
            tab = new {
                minWidth = 112,
                border = 0,
                borderRadius = 100,
                color = "var(--ant-color-text-tertiary, var(--home-theme-muted))",
                cursor = "pointer",
                transition = "color .2s, background-color .2s",
                rule0 = CssStyleRule.Selector("&.ant-segmented-item-selected", new {
                    color = "var(--ant-color-text, var(--home-theme-text))",
                    background = "var(--ant-color-bg-elevated, var(--home-theme-bg))",
                    boxShadow = "0 2px 8px rgba(0,0,0,.08)"
                }),
                rule1 = CssStyleRule.AtRule("@media(max-width:768px)", new {
                    minWidth = 0,
                    flex = 1,
                    paddingInline = 12,
                    fontSize = 16
                })
            },
            tabsItemDark = new {
                color = "rgba(255,255,255,.78)",
                rule0 = CssStyleRule.Selector("&:not(.ant-segmented-item-selected):not(.ant-segmented-item-disabled):hover", new {
                    color = "#fff",
                    background = "rgba(255,255,255,.08)"
                }),
                rule1 = CssStyleRule.Selector("&.ant-segmented-item-selected", new {
                    color = "var(--ant-color-text, var(--home-theme-text))"
                })
            },
            themeBlock = new {
                display = "grid",
                width = 20,
                height = 20,
                padding = 0,
                border = 0,
                borderRadius = "100%",
                background = "var(--ant-color-bg-layout)",
                boxShadow = "0 4px 8px rgba(0,0,0,.15)",
                cursor = "pointer",
                placeItems = "center",
                flexShrink = 0,
                fontSize = 20,
                outline = "2px solid var(--ant-color-bg-layout)",
                transition = "background-color .1s, transform .1s, opacity .1s",
                rule0 = CssStyleRule.Selector("& img", new {
                    display = "block",
                    width = "100%",
                    height = "100%",
                    borderRadius = "100%"
                }),
                rule1 = CssStyleRule.Selector("&:hover, &:focus-visible", new {
                    outline = "2px solid var(--ant-color-primary-border, var(--home-theme-primary))",
                    transform = "scale(1.1)"
                })
            },
            active = new {
                outline = "2px solid var(--ant-color-primary-border)"
            },
            mainCard = new {
                width = "100%",
                maxWidth = 1320,
                margin = "0 auto",
                padding = 32,
                borderRadius = 16,
                backgroundColor = theme.DarkBackground ? "lab(14% 0 0)" : "transparent",
                backdropFilter = "blur(12px)",
                boxShadow = "0 4px 12px rgba(0,0,0,.08),0 12px 32px rgba(0,0,0,.08)",
                body = CssStyleRule.Selector("& .ant-card-body", new { padding = 0 })
            },
            components = new {
                display = "flex",
                gap = 12,
                alignItems = "flex-start",
                justifyContent = "center",
                margin = "0 auto"
            },
            previewColumn = new {
                flex = 1,
                display = "flex",
                flexDirection = "column",
                gap = "var(--ant-padding-lg)",
                rule0 = CssStyleRule.Selector("&:first-child", new {
                    rule0 = CssStyleRule.AtRule("@media(max-width:768px)", new {
                        display = "none"
                    })
                })
            },
            leftContent = new {
                display = "flex",
                flexDirection = "column",
                gap = "var(--ant-margin)"
            },
            rightColumn = new {
                flex = "0 0 320px",
                width = 320,
                rule0 = CssStyleRule.AtRule("@media(max-width:1200px)", new {
                    display = "none"
                })
            },
            controlGrid = new {
                display = "flex",
                flexDirection = "column",
                gap = "var(--ant-margin)",
                rule0 = CssStyleRule.Selector("& input::placeholder", new {
                    color = "var(--home-theme-muted)"
                }),
                rule1 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    gap = 8
                })
            },
            controlRow = new {
                display = "flex",
                gap = "var(--ant-margin)",
                alignItems = "center",
                rule0 = CssStyleRule.Selector("& > :first-child", new {
                    flex = "1 1 auto",
                    minWidth = 0
                }),
                rule1 = CssStyleRule.Selector("& > .ant-select", new {
                    flex = "0 0 300px",
                    width = "300px",
                    maxWidth = "100%"
                }),
                rule2 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    flexWrap = "wrap",
                    rule0 = CssStyleRule.Selector("& > .ant-select", new {
                        flexBasis = "100%",
                        width = "100%"
                    })
                })
            },
            controlRowSecond = new {
                display = "flex",
                gap = "var(--ant-margin)",
                alignItems = "center",
                rule0 = CssStyleRule.Selector("& > .ant-color-picker-trigger, & > .home-theme-compact", new {
                    flex = "none"
                }),
                rule1 = CssStyleRule.Selector("& > .ant-picker", new {
                    flex = 1,
                    minWidth = 0
                })
            },
            colorPicker = new {
                display = "flex",
                alignItems = "center",
                gap = 8,
                rule0 = CssStyleRule.Selector("& i", new {
                    width = 22,
                    height = 22,
                    borderRadius = 4,
                    background = "var(--home-theme-primary)"
                })
            },
            compact = new {
                display = "flex"
            },
            date = new {
                textAlign = "left",
                color = "var(--home-theme-muted) !important"
            },
            options = new {
                display = "flex",
                alignItems = "center",
                justifyContent = "space-between",
                gap = 8,
                fontSize = 12,
                marginBlockStart = 16,
                rule0 = CssStyleRule.Selector("& label", new {
                    whiteSpace = "nowrap"
                }),
                rule1 = CssStyleRule.Selector("& input", new {
                    accentColor = "var(--home-theme-primary)"
                }),
                rule2 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    flexWrap = "wrap"
                })
            },
            toggle = new {
                width = 42,
                height = 22,
                padding = 2,
                border = 0,
                borderRadius = 20,
                background = "var(--home-theme-primary)",
                rule0 = CssStyleRule.Selector("& i", new {
                    display = "block",
                    width = 18,
                    height = 18,
                    marginLeft = "auto",
                    borderRadius = "50%",
                    background = "#fff"
                })
            },
            spinner = new {
                width = 19,
                height = 19,
                border = "3px solid var(--preview-border)",
                borderTopColor = "var(--home-theme-primary)",
                borderRadius = "50%"
            },
            steps = new {
                marginBlockStart = 16
            },
            progressList = new {
                display = "flex",
                flexDirection = "column",
                gap = 16,
                marginTop = 8
            },
            statuses = new {
                display = "flex",
                alignItems = "center",
                justifyContent = "space-between",
                gap = 6,
                fontSize = 11,
                rule0 = CssStyleRule.Selector("& .ant-badge-status-text", new {
                    marginInlineStart = 4,
                    fontSize = 10
                }),
                rule1 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    flexWrap = "wrap"
                })
            },
            lowerGrid = new {
                display = "flex",
                padding = 0,
                gap = 12
            },
            qr = new {
                flex = "0 0 auto"
            },
            lowerControls = new {
                flex = 1,
                minWidth = 0
            },
            miniIcons = new {
                display = "flex",
                justifyContent = "space-around"
            },
            tagsCard = new {
                justifyContent = "center",
                marginBlockEnd = 8
            },
            tags = new {
                display = "flex",
                alignItems = "center",
                gap = "var(--ant-margin-xs)"
            },
            confirm = new {
                padding = 10,
                borderRadius = 6,
                background = "color-mix(in srgb,var(--home-theme-text) 8%,var(--home-theme-bg))",
                fontSize = 12
            },
            confirmTitle = new {
                fontWeight = 500,
                lineHeight = 1.5
            },
            confirmActions = new {
                display = "flex",
                justifyContent = "flex-end",
                gap = 6,
                marginTop = 12,
                rule0 = CssStyleRule.Selector("& .ant-btn", new {
                    height = 28,
                    paddingInline = 8,
                    fontSize = 12
                })
            },
            segments = new {
                minWidth = 0
            },
            verify = new {
                display = "flex",
                alignItems = "center",
                flexDirection = "column",
                textAlign = "center",
                rule0 = CssStyleRule.Selector("& h5.ant-typography", new {
                    margin = "0 0 8px",
                    fontSize = 16,
                    lineHeight = "24px"
                }),
                rule1 = CssStyleRule.Selector("& .ant-typography-secondary", new {
                    color = "var(--home-theme-muted)",
                    fontSize = 14,
                    lineHeight = "22px"
                }),
                rule2 = CssStyleRule.Selector("& a", new {
                    color = "var(--home-theme-primary)"
                })
            },
            contributors = new {
                width = "100%",
                display = "flex",
                justifyContent = "center",
                marginBlockEnd = 16,
                rule0 = CssStyleRule.Selector("& .ant-avatar", new {
                    position = "relative",
                    width = 46,
                    height = 46,
                    lineHeight = "46px"
                }),
                rule1 = CssStyleRule.Selector("& .ant-avatar-string", new {
                    position = "absolute",
                    left = "50%"
                })
            },
            otp = new {
                marginBlock = 16
            },
            profile = new {
                rule0 = CssStyleRule.Selector("& .ant-card-body", new {
                    display = "flex",
                    alignItems = "flex-start",
                    gap = "var(--ant-margin)"
                }),
                rule1 = CssStyleRule.Selector("& .ant-avatar", new {
                    flex = "0 0 60px",
                    width = 60,
                    height = 60,
                    overflow = "hidden"
                }),
                rule2 = CssStyleRule.Selector("& .ant-avatar img", new {
                    display = "block",
                    width = "100%",
                    height = "100%",
                    objectFit = "contain"
                }),
                rule3 = CssStyleRule.Selector("& h5", new {
                    margin = 0
                }),
                rule4 = CssStyleRule.Selector("& .ant-typography-secondary", new {
                    fontSize = 13
                }),
                rule5 = CssStyleRule.Selector("& p", new {
                    margin = "8px 0",
                    fontSize = 14
                })
            },
            previewAlert = new {
                width = "100%",
                minWidth = 0,
                rule0 = CssStyleRule.Selector("& .ant-alert-description", new {
                    overflowWrap = "anywhere"
                })
            },
            brandMark = new {
                display = "grid",
                flex = "0 0 46px",
                width = 46,
                height = 46,
                placeItems = "center",
                border = "5px solid var(--home-theme-primary)",
                borderRadius = 10,
                color = "#ed4b65",
                fontSize = 24
            },
            notice = new {
                display = "flex",
                gap = 12,
                padding = 16,
                borderRadius = 8,
                background = "color-mix(in srgb,var(--home-theme-text) 8%,var(--home-theme-bg))",
                rule0 = CssStyleRule.Selector("& > b", new {
                    display = "grid",
                    flex = "0 0 24px",
                    width = 24,
                    height = 24,
                    placeItems = "center",
                    borderRadius = "50%",
                    background = "#389e0d",
                    color = "#fff"
                }),
                rule1 = CssStyleRule.Selector("& strong", new {
                    fontSize = 14
                }),
                rule2 = CssStyleRule.Selector("& button", new {
                    @float = "right",
                    border = 0,
                    background = "transparent",
                    color = "var(--home-theme-muted)"
                }),
                rule3 = CssStyleRule.Selector("& p", new {
                    margin = "6px 0 0",
                    fontSize = 12,
                    lineHeight = 1.5
                })
            },
            signup = new {
                textAlign = "center",
                rule0 = CssStyleRule.Selector("& .ant-card-body", new {
                    padding = "32px 24px"
                }),
                rule1 = CssStyleRule.Selector("& .ant-avatar", new {
                    marginBottom = 16
                }),
                rule2 = CssStyleRule.Selector("& h4.ant-typography", new {
                    color = "var(--home-theme-text)"
                })
            },
            signupDescription = new {
                display = "block",
                margin = "0 0 24px",
                color = "var(--home-theme-muted)",
                fontSize = 14,
                lineHeight = "22px",
                textAlign = "center"
            },
            divider = new {
                display = "flex",
                alignItems = "center",
                gap = 10,
                width = "100%",
                margin = "14px 0 4px",
                color = "var(--home-theme-muted)",
                fontSize = 11,
                rule0 = CssStyleRule.Selector("&::before, &::after", new {
                    height = 1,
                    flex = 1,
                    background = "var(--preview-border)"
                })
            },
            dialog = new {
                border = 0,
                borderRadius = 8,
                background = "color-mix(in srgb,var(--home-theme-text) 9%,var(--home-theme-bg))",
                rule0 = CssStyleRule.Selector("& .ant-card-body", new {
                    padding = 18
                }),
                rule1 = CssStyleRule.Selector("& strong", new {
                    display = "block",
                    fontSize = 14
                }),
                rule2 = CssStyleRule.Selector("& p", new {
                    margin = "8px 0 14px",
                    fontSize = 12,
                    lineHeight = 1.5,
                    overflowWrap = "anywhere"
                })
            },
            dialogCopy = new {
                minWidth = 0
            },
            dialogActions = new {
                display = "flex",
                justifyContent = "flex-end",
                gap = 8,
                rule0 = CssStyleRule.Selector("& .ant-btn", new {
                    height = 30,
                    paddingInline = 10,
                    fontSize = 12
                })
            },
            demoCard = new {
                minWidth = 0,
                padding = 22,
                border = "1px solid var(--preview-border)",
                borderRadius = 12,
                background = "color-mix(in srgb,var(--home-theme-bg) 95%,var(--home-theme-primary))",
                rule0 = CssStyleRule.Selector("& h3", new {
                    margin = "0 0 8px",
                    color = "var(--preview-text)",
                    fontSize = 17
                }),
                rule1 = CssStyleRule.Selector("& p", new {
                    margin = "0 0 20px",
                    color = "var(--home-theme-muted)",
                    fontSize = 13
                }),
                rule2 = CssStyleRule.Selector("& .ant-alert", new {
                    marginTop = 16
                })
            },
            cardHeader = new {
                display = "flex",
                alignItems = "center",
                gap = 10,
                marginBottom = 22,
                rule0 = CssStyleRule.Selector("& small", new {
                    fontSize = 11,
                    color = "var(--home-theme-muted)"
                })
            },
            avatar = new {
                display = "grid",
                width = 36,
                height = 36,
                placeItems = "center",
                borderRadius = 10,
                background = "var(--home-theme-primary)",
                color = "white",
                fontWeight = 700
            },
            more = new {
                marginLeft = "auto",
                color = "var(--home-theme-muted)"
            },
            buttonRow = new {
                display = "flex",
                gap = 8,
                flexWrap = "wrap",
                marginBottom = 18,
                rule0 = CssStyleRule.Selector("& .ant-btn", new {
                    padding = "7px 12px",
                    border = "1px solid var(--preview-border)",
                    borderRadius = 6,
                    background = "var(--home-theme-bg)",
                    color = "var(--preview-text)"
                }),
                rule1 = CssStyleRule.Selector("& .ant-btn-primary", new {
                    borderColor = "var(--home-theme-primary)",
                    background = "var(--home-theme-primary)",
                    color = "#fff"
                }),
                rule2 = CssStyleRule.Selector("& .ant-btn-dashed", new {
                    borderStyle = "dashed"
                })
            },
            progress = new {
                height = 6,
                marginTop = 18,
                borderRadius = 8,
                background = "color-mix(in srgb,var(--home-theme-text) 10%,var(--home-theme-bg))",
                overflow = "hidden",
                rule0 = CssStyleRule.Selector("& span", new {
                    display = "block",
                    width = "72%",
                    height = "100%",
                    borderRadius = "inherit",
                    background = "var(--home-theme-primary)"
                })
            },
            formCard = new {
                rule0 = CssStyleRule.Selector("& label", new {
                    display = "block",
                    margin = "12px 0",
                    color = "var(--home-theme-muted)",
                    fontSize = 12
                }),
                rule1 = CssStyleRule.Selector("& input, & select", new {
                    display = "block",
                    width = "100%",
                    marginTop = 6,
                    padding = "8px 10px",
                    border = "1px solid var(--preview-border)",
                    borderRadius = 6,
                    background = "var(--home-theme-bg)",
                    color = "var(--preview-text)"
                })
            },
            check = new {
                display = "flex",
                alignItems = "center",
                gap = 8,
                marginTop = 16,
                fontSize = 13,
                rule0 = CssStyleRule.Selector("& span", new {
                    display = "grid",
                    width = 16,
                    height = 16,
                    placeItems = "center",
                    borderRadius = 4,
                    background = "var(--home-theme-primary)",
                    color = "white"
                })
            },
            @switch = new {
                display = "flex",
                alignItems = "center",
                justifyContent = "space-between",
                gap = 8,
                marginTop = 16,
                fontSize = 13,
                rule0 = CssStyleRule.Selector("& i", new {
                    width = 32,
                    height = 18,
                    borderRadius = 20,
                    background = "var(--home-theme-primary)"
                }),
                rule1 = CssStyleRule.Selector("& i::after", new {
                    display = "block",
                    width = 14,
                    height = 14,
                    margin = "2px 0 0 16px",
                    borderRadius = "50%",
                    background = "white",
                    content = "\"\""
                })
            },
            dashboard = new {
                width = "100%",
                minHeight = 480,
                overflow = "hidden",
                borderRadius = 16,
                background = "rgba(240,242,245,.25)",
                backdropFilter = "blur(50px)",
                boxShadow = "0 2px 10px 2px rgba(0,0,0,.1)",
                transition = "all var(--ant-motion-duration-slow)"
            },
            dashboardDark = new {
                background = "#000"
            },
            dashboardHeaderDark = new {
                borderBottomColor = "rgba(255,255,255,.1)"
            },
            dashboardHeader = new {
                display = "flex",
                alignItems = "center",
                height = "calc(var(--ant-control-height-lg) * 1.2)",
                paddingInline = "var(--ant-padding-lg) !important",
                borderBottom = "1px solid var(--ant-color-split)",
                lineHeight = "calc(var(--ant-control-height-lg) * 1.2)"
            },
            dashboardLogo = new {
                display = "flex",
                alignItems = "center",
                columnGap = "var(--ant-padding)",
                rule0 = CssStyleRule.Selector("& > span", new {
                    width = 30,
                    height = 30,
                    overflow = "hidden"
                }),
                rule1 = CssStyleRule.Selector("& img", new {
                    width = 30,
                    height = 30,
                    verticalAlign = "top"
                }),
                rule2 = CssStyleRule.Selector("& h1", new {
                    margin = 0,
                    fontWeight = 400,
                    fontSize = "var(--ant-font-size-lg)",
                    lineHeight = 1.5
                })
            },
            dashboardMenu = new {
                marginInlineStart = "auto"
            },
            dashboardAvatar = new {
                width = 20,
                height = 20,
                borderRadius = "100%",
                backgroundRepeat = "no-repeat",
                backgroundPosition = "center",
                boxShadow = "0 0 2px rgba(0,0,0,.2)"
            },
            dashboardShell = new {
                width = "100%",
                minHeight = 480,
                overflow = "hidden",
                transition = "all var(--ant-motion-duration-slow)",
                rule0 = CssStyleRule.Selector("& .ant-card", new {
                    height = "100%"
                }),
                rule1 = CssStyleRule.Selector("& .ant-card-body", new {
                    display = "flex",
                    flexDirection = "column",
                    height = "100%"
                })
            },
            dashboardToolbar = new {
                marginBlockEnd = "var(--ant-margin-md)",
                rule0 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    flexWrap = "wrap",
                    gap = "var(--ant-margin)"
                })
            },
            dashboardTabs = new {
                padding = 3,
                borderRadius = 999,
                rule0 = CssStyleRule.Selector("& .ant-segmented-item", new {
                    minWidth = 96,
                    borderRadius = 999,
                    fontWeight = 600
                }),
                rule1 = CssStyleRule.Selector("& .ant-segmented-thumb", new {
                    borderRadius = 999
                })
            },
            dashboardMain = new {
                minWidth = 0,
                padding = "0 24px 24px"
            },
            dashboardBreadcrumb = new {
                margin = "16px 0"
            },
            dashboardStatValue = new {
                display = "flex",
                alignItems = "center",
                justifyContent = "space-between",
                gap = "var(--ant-margin-sm)",
                rule0 = CssStyleRule.Selector("& .ant-statistic-header", new {
                    display = "none"
                }),
                rule1 = CssStyleRule.Selector("& .ant-statistic-content-value", new {
                    fontFeatureSettings = "normal",
                    fontVariantNumeric = "normal"
                }),
                rule2 = CssStyleRule.Selector("& .ant-statistic-content-value-int", new {
                    fontFeatureSettings = "normal",
                    fontVariantNumeric = "normal"
                })
            },
            dashboardStatTrend = new {
                marginInlineStart = "auto",
                border = 0,
                fontWeight = 600
            },
            dashboardPanelTitle = new {
                margin = "0 !important"
            },
            dashboardTableCard = new {
                marginBlockStart = "var(--ant-margin-md)"
            },
            dashboardEmployee = new {
                minWidth = 0
            },
            dashboardEmployeeMeta = new {
                lineHeight = 1.3
            },
            dashboardKpis = new {
                marginBlockEnd = "var(--ant-margin-md)"
            },
            dashboardTable = new {
                borderColor = "var(--preview-border)",
                background = "var(--home-theme-bg)",
                rule0 = CssStyleRule.Selector("& .ant-card-body", new {
                    padding = 16
                }),
                rule1 = CssStyleRule.Selector("& .ant-table", new {
                    background = "var(--home-theme-bg)"
                }),
                rule2 = CssStyleRule.Selector("& .ant-table-thead > tr > th", new {
                    background = "color-mix(in srgb,var(--home-theme-bg) 92%,var(--home-theme-text))"
                }),
                rule3 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    rule0 = CssStyleRule.Selector("& .ant-card-body", new {
                        padding = 10
                    }),
                    overflowX = "auto"
                })
            },
            dashboardTableHeader = new {
                display = "flex",
                alignItems = "center",
                gap = 8,
                marginBottom = 12,
                rule0 = CssStyleRule.Selector("& h4", new {
                    margin = 0,
                    fontSize = 16
                }),
                rule1 = CssStyleRule.Selector("& .ant-input", new {
                    width = 170,
                    marginLeft = "auto"
                }),
                rule2 = CssStyleRule.AtRule("@media(max-width:700px)", new {
                    flexWrap = "wrap",
                    rule0 = CssStyleRule.Selector("& .ant-input", new {
                        width = "100%",
                        marginLeft = 0
                    })
                })
            }
        });
    }

    private sealed record ThemeShell(string Primary, string Background, string Text, string Border, string Muted, string BackgroundImage, bool DarkBackground);
}
