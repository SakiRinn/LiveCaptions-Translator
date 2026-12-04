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
