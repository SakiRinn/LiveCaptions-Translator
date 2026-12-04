# Localization

UI strings for LiveCaptions Translator.

## How it works

- `Strings.resx` - neutral/default resources containing the original English text,
  unchanged. English remains the fallback for unsupported cultures.
- `Strings.zh-CN.resx` - Simplified Chinese.
- `Strings.zh-TW.resx` - Taiwan Traditional Chinese, authored with Taiwan terminology.
- `Strings.Designer.cs` - hand-maintained strongly typed translated-value accessors.
- `LangKeys.cs` - uses `ResourceKeysOf(typeof(Strings))` from
  `Antelcat.I18N.SourceGenerators` 1.1.0 to generate resource keys and a registered
  resource provider. `Antelcat.I18N.WPF` is pinned to 1.1.0 as well.

The setting page offers Follow system, Simplified Chinese, Traditional Chinese,
and English. `Setting.UiLanguage` is saved in `setting.json`; an empty value follows
`CultureInfo.CurrentUICulture`. App startup loads settings and assigns
`Strings.Culture` before initializing `I18NExtension.Culture`, so the generated
provider's first lookup uses the saved culture before any window is built.

XAML uses the generated keys, not the translated `Strings` values:

```xml
xmlns:loc="clr-namespace:LiveCaptionsTranslator.Localization"
xmlns:i18n="clr-namespace:System.Windows;assembly=Antelcat.I18N.WPF"
...
Title="{i18n:I18N {x:Static loc:LangKeys.SettingPageTitle}}"
```

Code-behind looks up the current translated value:

```csharp
using LiveCaptionsTranslator.Localization;
...
ButtonText.Text = Strings.ButtonHide;
```

On a runtime language change, assign `I18NExtension.Culture` before assigning
`Strings.Culture`: the generated provider compares the old culture before it
raises resource-change notifications. The setting page then refreshes its
code-behind Show/Hide caption without changing its state. Dialogs and notifications
look up `Strings` when created. Follow system continues to use the process's system
UI culture; selecting a UI language does not alter the translation target language.

## Adding a language

Copy `Strings.resx`, rename it to `Strings.<culture>.resx` (e.g. `Strings.ja-JP.resx`)
and translate the `<value>` elements. Retain every key and format placeholder.
For a new resource key, add it to every resource file and expose it in
`Strings.Designer.cs`; the generator then updates `LangKeys` automatically.
Add a selector item when the new culture should be selectable explicitly.

## What is deliberately NOT localized

Translation failure text (`[ERROR] Translation Failed: ...` in `TranslateAPI.cs`
and `Translator.cs`) is left in English on purpose: those strings are parsed as
protocol markers, not just displayed. `Caption.cs`, `Translator.cs` and
`TranslateAPI.cs` check `Contains("[ERROR]")` / `Contains("[WARNING]")` to decide
whether a result counts as a success, whether it is written to history, and
whether the "untranslated, retry once" path fires. Translating them would
silently break those code paths.

## License notice

```text
# UI localization (Simplified Chinese)

Based on SakiRinn/LiveCaptions-Translator, Apache License 2.0
(Copyright 2024 SakiRinn and other contributors).
Modified 2026-12 by Sky-lll27 per Apache-2.0 section 4(b):
user-visible strings moved out of XAML/code-behind into
`src/Localization/Strings.resx` (English, default) and
`src/Localization/Strings.zh-CN.resx` (Simplified Chinese).
No English string was removed; English remains the fallback for
every culture. No layout, binding, event or logic changes.

Files touched:
  src/pages/CaptionPage.xaml,       src/pages/CaptionPage.xaml.cs
  src/pages/HistoryPage.xaml,       src/pages/HistoryPage.xaml.cs
  src/pages/InfoPage.xaml
  src/pages/SettingPage.xaml,       src/pages/SettingPage.xaml.cs
  src/windows/MainWindow.xaml,      src/windows/MainWindow.xaml.cs
  src/windows/OverlayWindow.xaml
  src/windows/SettingWindow.xaml
  src/windows/WelcomeWindow.xaml

Strings that are parsed as protocol markers (`[ERROR]` / `[WARNING]`)
were intentionally left untouched - see src/Localization/README.md.
```

The notice above records the original resource extraction. The localization
rework additionally adds live switching, saved UI-language selection, and Taiwan
Traditional Chinese resources; existing application behavior is retained.
