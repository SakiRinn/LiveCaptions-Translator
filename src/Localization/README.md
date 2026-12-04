# Localization

UI strings for LiveCaptions Translator.

## How it works

- `Strings.resx` — **neutral / default** resources. These hold the original English
  text, unchanged. English stays the fallback for every culture.
- `Strings.zh-CN.resx` — Simplified Chinese. Picked up automatically when the
  system UI language is `zh-CN` (or any `zh-Hans` variant resolves to it).
- `Strings.Designer.cs` — strongly typed accessor (`Strings.SomeKey`).
  Generated file; edit the `.resx` files, not this one.

XAML:

```xml
xmlns:loc="clr-namespace:LiveCaptionsTranslator.Localization"
...
Title="{x:Static loc:Strings.SettingPageTitle}"
```

Code-behind:

```csharp
using LiveCaptionsTranslator.Localization;
...
ButtonText.Text = Strings.Hide;
```

## Adding a language

Copy `Strings.resx`, rename it to `Strings.<culture>.resx` (e.g. `Strings.ja-JP.resx`)
and translate the `<value>` elements. No code or project file changes required.

## What is deliberately NOT localized

Translation failure text (`[ERROR] Translation Failed: ...` in `TranslateAPI.cs`
and `Translator.cs`) is left in English on purpose: those strings are parsed as
protocol markers, not just displayed. `Caption.cs`, `Translator.cs` and
`TranslateAPI.cs` check `Contains("[ERROR]")` / `Contains("[WARNING]")` to decide
whether a result counts as a success, whether it is written to history, and
whether the "untranslated, retry once" path fires. Translating them would
silently break those code paths.
