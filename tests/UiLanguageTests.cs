using System;
using VaumisDevLauncher;
internal static class UiLanguageTests
{
    private static int Main()
    {
        if(!UiLanguage.Supported("en")||!UiLanguage.Supported("fa")||!UiLanguage.Supported("de")||UiLanguage.Supported("other"))return 1;
        if(!UiLanguage.IsRtl("fa")||UiLanguage.IsRtl("de"))return 2;
        if(UiLanguage.Translate("fa","Settings")!="تنظیمات")return 3;
        if(UiLanguage.Translate("de","Update")!="Aktualisieren")return 4;
        if(UiLanguage.Translate("en","Update")!="Update")return 5;
        if(UiLanguage.Translate("fa","HTTP 403; curl exit 0")!="HTTP 403; curl exit 0")return 6;
        if(!UiLanguage.Translate("fa","Version 2.4.7 found. Installation requires trusted publisher enrollment.").Contains("نسخه 2.4.7"))return 7;
        if(!UiLanguage.Translate("fa","Installed • Model access not tested").Contains("نصب شده"))return 8;
        if(!UiLanguage.Format("de","Installed version {0}","2.4.6").Contains("Installierte Version 2.4.6"))return 9;
        if(UiLanguage.Translate("fa","System route • Not verified")=="System route • Not verified")return 10;
        Console.WriteLine("PASS: 10 localization assertions");return 0;
    }
}
