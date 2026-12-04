using System.Globalization;
using System.Windows;

using LiveCaptionsTranslator.Localization;
using LiveCaptionsTranslator.utils;

namespace LiveCaptionsTranslator
{
    public partial class App : Application
    {
        App()
        {
            var setting = Translator.Setting;
            var culture = string.IsNullOrEmpty(setting?.UiLanguage)
                ? CultureInfo.CurrentUICulture
                : new CultureInfo(setting.UiLanguage);
            Strings.Culture = culture;
            I18NExtension.Culture = culture;

            AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
            setting?.Save();

            Task.Run(() => Translator.SyncLoop());
            Task.Run(() => Translator.TranslateLoop());
            Task.Run(() => Translator.DisplayLoop());
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            if (Translator.Window != null)
            {
                LiveCaptionsHandler.RestoreLiveCaptions(Translator.Window);
                LiveCaptionsHandler.KillLiveCaptions(Translator.Window);
            }
        }
    }
}
