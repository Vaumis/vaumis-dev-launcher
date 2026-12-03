using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace VaumisDevLauncher
{
    internal static class UiLanguage
    {
        internal static bool Supported(string code){return code=="en"||code=="fa"||code=="de";}
        internal static bool IsRtl(string code){return code=="fa";}
        private static readonly Dictionary<string,string[]> Map=new Dictionary<string,string[]>(StringComparer.Ordinal)
        {
            {"Home",new[]{"خانه","Start"}},
            {"Connection",new[]{"اتصال","Verbindung"}},
            {"Clients",new[]{"ابزارها","Clients"}},
            {"Settings",new[]{"تنظیمات","Einstellungen"}},
            {"Your development workspace",new[]{"محیط توسعه شما","Ihre Entwicklungsumgebung"}},
            {"Choose your client and check readiness before opening a session.",new[]{"ابزار خود را انتخاب و آمادگی آن را پیش از شروع بررسی کنید.","Wählen Sie Ihren Client und prüfen Sie die Bereitschaft vor dem Start."}},
            {"Active client",new[]{"ابزار فعال","Aktiver Client"}},
            {"Client",new[]{"ابزار","Client"}},
            {"Installation not checked.",new[]{"نصب هنوز بررسی نشده است.","Installation noch nicht geprüft."}},
            {"System route",new[]{"مسیر شبکه سیستم","Systemroute"}},
            {"Check the selected environment to begin.",new[]{"برای شروع، محیط انتخاب‌شده را بررسی کنید.","Prüfen Sie zunächst die gewählte Umgebung."}},
            {"Ready to check",new[]{"آماده بررسی","Bereit zur Prüfung"}},
            {"Check environment",new[]{"بررسی آمادگی","Umgebung prüfen"}},
            {"Open selected client",new[]{"اجرای ابزار","Client öffnen"}},
            {"Check & launch",new[]{"بررسی و اجرا","Prüfen und starten"}},
            {"Open Codex Desktop",new[]{"اجرای Codex Desktop","Codex Desktop öffnen"}},
            {"Cancel",new[]{"لغو","Abbrechen"}},
            {"Save preferences",new[]{"ذخیره تنظیمات","Einstellungen speichern"}},
            {"Forget preferences",new[]{"حذف تنظیمات ذخیره‌شده","Gespeicherte Einstellungen löschen"}},
            {"Browse",new[]{"انتخاب پوشه","Durchsuchen"}},
            {"Review the selected route and development directory. Technical details are optional.",new[]{"مسیر شبکه و پوشه پروژه را بررسی کنید. جزئیات فنی اختیاری است.","Prüfen Sie Netzwerkroute und Projektordner. Technische Details sind optional."}},
            {"Network route",new[]{"مسیر شبکه","Netzwerkroute"}},
            {"Route",new[]{"مسیر","Route"}},
            {"Advanced settings",new[]{"تنظیمات پیشرفته","Erweiterte Einstellungen"}},
            {"HTTP proxy",new[]{"پروکسی HTTP","HTTP-Proxy"}},
            {"Project",new[]{"پروژه","Projekt"}},
            {"Diagnostic details",new[]{"جزئیات عیب‌یابی","Diagnosedetails"}},
            {"Show advanced settings",new[]{"نمایش تنظیمات پیشرفته","Erweiterte Einstellungen anzeigen"}},
            {"Hide advanced settings",new[]{"پنهان‌کردن تنظیمات پیشرفته","Erweiterte Einstellungen ausblenden"}},
            {"Development clients",new[]{"ابزارهای توسعه","Entwicklungsclients"}},
            {"Local installation is separate from sign-in and service access.",new[]{"نصب محلی، ورود به حساب و دسترسی به سرویس وضعیت‌های جداگانه‌اند.","Lokale Installation, Anmeldung und Dienstzugriff sind getrennte Zustände."}},
            {"Select Codex",new[]{"انتخاب Codex","Codex auswählen"}},
            {"Official setup",new[]{"راهنمای نصب رسمی","Offizielle Installation"}},
            {"Select Claude Code",new[]{"انتخاب Claude Code","Claude Code auswählen"}},
            {"Refresh local inventory",new[]{"بررسی مجدد ابزارها","Lokalen Bestand aktualisieren"}},
            {"Device readiness",new[]{"آمادگی دستگاه","Gerätebereitschaft"}},
            {"Inspect the device locally and copy a report without account information.",new[]{"بررسی محلی دستگاه و کپی گزارش بدون اطلاعات حساب.","Gerät lokal prüfen und Bericht ohne Kontodaten kopieren."}},
            {"Create local report",new[]{"تهیه گزارش محلی","Lokalen Bericht erstellen"}},
            {"Software updates",new[]{"به‌روزرسانی نرم‌افزار","Softwareupdates"}},
            {"Only install a newer release after explicit approval and publisher verification.",new[]{"نصب نسخه جدید فقط پس از تأیید شما و اعتبارسنجی ناشر انجام می‌شود.","Neue Versionen nur nach Zustimmung und Herausgeberprüfung installieren."}},
            {"Update",new[]{"به‌روزرسانی","Aktualisieren"}},
            {"Check now",new[]{"بررسی نسخه جدید","Jetzt prüfen"}},
            {"Open Store updates",new[]{"به‌روزرسانی از Store","Store-Updates öffnen"}},
            {"Release notes",new[]{"یادداشت‌های انتشار","Versionshinweise"}},
            {"Personalize the workspace. Preferences are saved only on request.",new[]{"محیط کار را شخصی‌سازی کنید. تنظیمات فقط با درخواست شما ذخیره می‌شوند.","Arbeitsumgebung anpassen. Einstellungen werden nur auf Wunsch gespeichert."}},
            {"Appearance",new[]{"ظاهر","Darstellung"}},
            {"Theme",new[]{"تم","Design"}},
            {"Language",new[]{"زبان","Sprache"}},
            {"Local preferences",new[]{"تنظیمات محلی","Lokale Einstellungen"}},
            {"Privacy and diagnostics",new[]{"حریم خصوصی و عیب‌یابی","Datenschutz und Diagnose"}},
            {"Automatic release checks",new[]{"بررسی خودکار نسخه جدید","Automatisch nach Updates suchen"}},
            {"Checks release metadata only. No automatic installation.",new[]{"فقط اطلاعات انتشار بررسی می‌شود؛ نصب خودکار انجام نمی‌شود.","Prüft nur Veröffentlichungsdaten. Keine automatische Installation."}},
            {"Dark",new[]{"تیره","Dunkel"}},
            {"Light",new[]{"روشن","Hell"}},
            {"System",new[]{"سیستم","System"}},
            {"Manual",new[]{"دستی","Manuell"}},
            {"Direct",new[]{"مستقیم","Direkt"}},
            {"Installed",new[]{"نصب شده","Installiert"}},
            {"sign-in and service access not verified",new[]{"ورود و دسترسی به سرویس تأیید نشده","Anmeldung und Dienstzugriff nicht geprüft"}},
            {"Not found",new[]{"یافت نشد","Nicht gefunden"}},
            {"review official setup",new[]{"راهنمای نصب رسمی را بررسی کنید","offizielle Installation prüfen"}},
            {"Local sign-in configured",new[]{"ورود محلی پیکربندی شده","Lokale Anmeldung konfiguriert"}},
            {"Local sign-in not confirmed",new[]{"ورود محلی تأیید نشده","Lokale Anmeldung nicht bestätigt"}},
            {"Network checks passed",new[]{"آزمون شبکه موفق بود","Netzwerkprüfung bestanden"}},
            {"Network readiness not confirmed",new[]{"آمادگی شبکه تأیید نشده","Netzwerkbereitschaft nicht bestätigt"}},
            {"Desktop registration found",new[]{"ثبت نسخه Desktop یافت شد","Desktop-Registrierung gefunden"}},
            {"Desktop registration not confirmed",new[]{"ثبت نسخه Desktop تأیید نشده","Desktop-Registrierung nicht bestätigt"}},
            {"Model access not tested",new[]{"دسترسی به مدل آزمایش نشده","Modellzugriff nicht getestet"}},
            {"HTTPS checks passed",new[]{"آزمون HTTPS موفق بود","HTTPS-Prüfung bestanden"}},
            {"Local inventory unavailable.",new[]{"بررسی محلی در دسترس نیست.","Lokale Bestandsprüfung nicht verfügbar."}},
            {"Could not open official setup documentation.",new[]{"بازکردن راهنمای رسمی نصب ممکن نبود.","Offizielle Installationsanleitung konnte nicht geöffnet werden."}},
            {"Open Microsoft Store Library to manage package updates.",new[]{"برای مدیریت به‌روزرسانی، کتابخانه Microsoft Store را باز کنید.","Microsoft Store-Bibliothek für Updates öffnen."}},
            {"Updates are managed by Microsoft Store.",new[]{"به‌روزرسانی‌ها توسط Microsoft Store مدیریت می‌شوند.","Updates werden vom Microsoft Store verwaltet."}},
            {"Package identity unavailable; updates disabled.",new[]{"هویت بسته در دسترس نیست؛ به‌روزرسانی غیرفعال است.","Paketidentität unbekannt; Updates deaktiviert."}},
            {"Update status not checked.",new[]{"وضعیت به‌روزرسانی بررسی نشده است.","Update-Status noch nicht geprüft."}},
            {"Checking the official release channel...",new[]{"در حال بررسی کانال رسمی انتشار…","Offizieller Veröffentlichungskanal wird geprüft…"}},
            {"No newer stable release found.",new[]{"نسخه پایدار جدیدتری یافت نشد.","Keine neuere stabile Version gefunden."}},
            {"Version {0} is available. Signature checked before installation.",new[]{"نسخه {0} موجود است؛ امضا پیش از نصب بررسی می‌شود.","Version {0} ist verfügbar. Signaturprüfung vor der Installation."}},
            {"Version {0} found. Installation requires trusted publisher enrollment.",new[]{"نسخه {0} یافت شد؛ نصب نیازمند ثبت ناشر معتبر است.","Version {0} gefunden. Installation erfordert einen vertrauenswürdigen Herausgeber."}},
            {"Verifying and installing update...",new[]{"در حال اعتبارسنجی و نصب به‌روزرسانی…","Update wird geprüft und installiert…"}},
            {"Update check unavailable. Use Check now to try again.",new[]{"بررسی به‌روزرسانی ممکن نیست؛ دوباره به‌صورت دستی بررسی کنید.","Update-Prüfung nicht verfügbar. Erneut manuell prüfen."}},
            {"Tool changed.",new[]{"ابزار تغییر کرد.","Client gewechselt."}},
            {"Route changed.",new[]{"مسیر تغییر کرد.","Route geändert."}},
            {"Proxy changed.",new[]{"پروکسی تغییر کرد.","Proxy geändert."}},
            {"Project changed.",new[]{"پروژه تغییر کرد.","Projekt geändert."}},
            {"Cancelled.",new[]{"لغو شد.","Abgebrochen."}},
            {"Check expired. Verify again.",new[]{"اعتبار بررسی پایان یافت؛ دوباره بررسی کنید.","Prüfung abgelaufen. Erneut prüfen."}},
            {"Connection not verified",new[]{"اتصال تأیید نشده","Verbindung nicht bestätigt"}},
            {"Not verified",new[]{"تأیید نشده","Nicht bestätigt"}},
            {"Checks completed",new[]{"بررسی‌ها انجام شد","Prüfungen abgeschlossen"}},
            {"Network or power state changed. Recheck.",new[]{"وضعیت شبکه یا برق تغییر کرد؛ دوباره بررسی کنید.","Netzwerk- oder Energiezustand geändert. Erneut prüfen."}},
            {"Checking configured route...",new[]{"در حال بررسی مسیر انتخاب‌شده…","Gewählte Route wird geprüft…"}},
            {"1 / 6   Locate installed tool",new[]{"۱ / ۶   شناسایی ابزار نصب‌شده","1 / 6   Installierten Client suchen"}},
            {"2 / 6   Check selected network route",new[]{"۲ / ۶   بررسی مسیر شبکه","2 / 6   Netzwerkroute prüfen"}},
            {"3 / 6   Verify client startup",new[]{"۳ / ۶   بررسی اجرای ابزار","3 / 6   Clientstart prüfen"}},
            {"4 / 6   Check local authentication",new[]{"۴ / ۶   بررسی ورود محلی","4 / 6   Lokale Anmeldung prüfen"}},
            {"5 / 6   Provider diagnostics and route recheck",new[]{"۵ / ۶   عیب‌یابی سرویس و بررسی مجدد مسیر","5 / 6   Dienstdiagnose und Routenprüfung"}},
            {"6 / 6   Checks finished - review status",new[]{"۶ / ۶   پایان بررسی؛ وضعیت را مرور کنید","6 / 6   Prüfungen beendet – Status prüfen"}},
            {"Client installation not found; no network check was performed.",new[]{"نصب ابزار یافت نشد؛ شبکه بررسی نشد.","Client nicht gefunden; keine Netzwerkprüfung durchgeführt."}},
            {"Client discovery failed",new[]{"شناسایی ابزار ناموفق","Clientsuche fehlgeschlagen"}},
            {"Endpoint check stopped",new[]{"بررسی سرویس متوقف شد","Endpunktprüfung gestoppt"}},
            {"Codex network checks passed.",new[]{"آزمون‌های شبکه Codex موفق بود.","Codex-Netzwerkprüfungen bestanden."}},
            {"HTTPS reachable; tool network readiness not fully verified.",new[]{"HTTPS در دسترس است؛ آمادگی کامل شبکه ابزار تأیید نشده.","HTTPS erreichbar; Client-Netzwerkbereitschaft nicht vollständig bestätigt."}},
            {"Local auth configured.",new[]{"ورود محلی پیکربندی شده است.","Lokale Anmeldung konfiguriert."}},
            {"Auth not confirmed.",new[]{"ورود تأیید نشده است.","Anmeldung nicht bestätigt."}},
            {"No model request was sent.",new[]{"درخواستی به مدل ارسال نشد.","Keine Modellanfrage gesendet."}},
            {"Check cancelled or invalidated. Verify again.",new[]{"بررسی لغو یا نامعتبر شد؛ دوباره بررسی کنید.","Prüfung abgebrochen oder ungültig. Erneut prüfen."}},
            {"Cancelled",new[]{"لغو شد","Abgebrochen"}},
            {"Check failed. Verify the selected route and tool.",new[]{"بررسی ناموفق بود؛ مسیر و ابزار را بررسی کنید.","Prüfung fehlgeschlagen. Route und Client prüfen."}},
            {"Check failed",new[]{"بررسی ناموفق","Prüfung fehlgeschlagen"}},
            {"Inspecting local client installations...",new[]{"در حال بررسی نصب ابزارها…","Lokale Clientinstallationen werden geprüft…"}},
            {"Local inventory completed. No model requests or provider network checks.",new[]{"بررسی محلی کامل شد؛ هیچ درخواست مدل یا بررسی شبکه سرویس انجام نشد.","Lokale Prüfung abgeschlossen. Keine Modellanfragen oder Dienstnetzwerkprüfungen."}},
            {"Local inventory cancelled.",new[]{"بررسی محلی لغو شد.","Lokale Prüfung abgebrochen."}},
            {"Copy report",new[]{"کپی گزارش","Bericht kopieren"}},
            {"Close",new[]{"بستن","Schließen"}},
            {"Copied",new[]{"کپی شد","Kopiert"}},
            {"Clipboard unavailable",new[]{"حافظه موقت در دسترس نیست","Zwischenablage nicht verfügbar"}},
            {"Preparing an explicitly approved software update...",new[]{"آماده‌سازی به‌روزرسانی تأییدشده…","Bestätigtes Softwareupdate wird vorbereitet…"}},
            {"Preferences restored. Check the current connection before launching.",new[]{"تنظیمات بازیابی شد؛ پیش از اجرا اتصال را بررسی کنید.","Einstellungen wiederhergestellt. Verbindung vor dem Start prüfen."}},
            {"Saved preferences unreadable. Review current settings; no automatic launch.",new[]{"تنظیمات ذخیره‌شده خوانا نیست؛ تنظیمات فعلی را بررسی کنید.","Gespeicherte Einstellungen nicht lesbar. Aktuelle Einstellungen prüfen; kein automatischer Start."}},
            {"Desktop verification expired or unavailable.",new[]{"اعتبار بررسی Desktop پایان یافته یا در دسترس نیست.","Desktop-Prüfung abgelaufen oder nicht verfügbar."}},
            {"Desktop verification expired. Recheck.",new[]{"اعتبار بررسی Desktop پایان یافته؛ دوباره بررسی کنید.","Desktop-Prüfung abgelaufen. Erneut prüfen."}},
            {"Windows accepted Desktop activation. Actual Desktop connection remains unverified.",new[]{"ویندوز اجرای Desktop را پذیرفت؛ اتصال واقعی هنوز تأیید نشده.","Windows hat den Desktop-Start akzeptiert; Verbindung nicht bestätigt."}},
            {"Desktop activation failed. Use the official Start menu.",new[]{"اجرای Desktop ناموفق بود؛ از منوی Start استفاده کنید.","Desktop-Start fehlgeschlagen. Offizielles Startmenü verwenden."}},
            {"Network changed. Verify again.",new[]{"شبکه تغییر کرد؛ دوباره بررسی کنید.","Netzwerk geändert. Erneut prüfen."}},
            {"CLI could not be started. Verify again.",new[]{"اجرای CLI ممکن نبود؛ دوباره بررسی کنید.","CLI konnte nicht gestartet werden. Erneut prüfen."}},
            {"CLI process started. Actual account and model status are shown by the official client.",new[]{"ابزار اجرا شد؛ وضعیت حساب و مدل در خود ابزار رسمی نمایش داده می‌شود.","CLI gestartet. Konto- und Modellstatus zeigt der offizielle Client."}},
            {"Installed version {0}",new[]{"نسخه نصب‌شده {0}","Installierte Version {0}"}},
            {"Download and verify version {0}? The current version will be retained.",new[]{"نسخه {0} دریافت و اعتبارسنجی شود؟ نسخه فعلی حفظ می‌شود.","Version {0} herunterladen und prüfen? Die aktuelle Version bleibt erhalten."}},
            {"VAUMIS update",new[]{"به‌روزرسانی VAUMIS","VAUMIS-Update"}},
            {"Signature and integrity verified. Activate this update? Existing client sessions will not be stopped.",new[]{"امضا و یکپارچگی تأیید شد. نسخه جدید فعال شود؟ نشست‌های فعلی متوقف نمی‌شوند.","Signatur und Integrität geprüft. Update aktivieren? Laufende Sitzungen bleiben erhalten."}},
            {"Windows opens the registered Codex app using its own network settings. The launcher cannot verify Desktop proxy inheritance, login or connection. Existing sessions are not restarted. Open the app?",new[]{"ویندوز Codex را با تنظیمات شبکه خود باز می‌کند. لانچر نمی‌تواند پروکسی، ورود یا اتصال Desktop را تأیید کند. نشست‌های فعلی بازنشانی نمی‌شوند. برنامه باز شود؟","Windows öffnet Codex mit eigenen Netzwerkeinstellungen. Proxyübernahme, Anmeldung und Verbindung sind nicht bestätigt. Laufende Sitzungen bleiben erhalten. App öffnen?"}},
            {"Unconfirmed readiness",new[]{"آمادگی تأیید نشده","Bereitschaft nicht bestätigt"}},
            {"Required checks are not confirmed. Open the official CLI for manual troubleshooting only?",new[]{"بررسی‌های لازم تأیید نشده‌اند. ابزار رسمی فقط برای عیب‌یابی دستی باز شود؟","Erforderliche Prüfungen nicht bestätigt. Offiziellen CLI nur zur manuellen Diagnose öffnen?"}},
            {"Preferences saved.",new[]{"تنظیمات ذخیره شد.","Einstellungen gespeichert."}},
            {"Preferences deleted.",new[]{"تنظیمات ذخیره‌شده حذف شد.","Einstellungen gelöscht."}},
            {"Could not save preferences.",new[]{"ذخیره تنظیمات ممکن نبود.","Einstellungen konnten nicht gespeichert werden."}},
            {"Could not delete preferences.",new[]{"حذف تنظیمات ممکن نبود.","Einstellungen konnten nicht gelöscht werden."}},
        };
        internal static string Translate(string code,string text)
        {
            if(code=="en"||!Supported(code)||String.IsNullOrEmpty(text))return text;
            int index=code=="fa"?0:1;
            string[] value;
            if(Map.TryGetValue(text,out value))return value[index];
            foreach(string key in new[]{"Installed version {0}","Version {0} is available. Signature checked before installation.","Version {0} found. Installation requires trusted publisher enrollment."})
            {
                string pattern="\\A"+Regex.Escape(key).Replace("\\{0}",@"([0-9]+\.[0-9]+\.[0-9]+)")+"\\z";
                Match m=Regex.Match(text,pattern);
                if(m.Success)return String.Format(Map[key][index],m.Groups[1].Value);
            }
            if(text.Contains(" • "))
            {
                string[] parts=text.Split(new[]{" • "},StringSplitOptions.None);
                for(int i=0;i<parts.Length;i++)
                {
                    if(parts[i].EndsWith(" route",StringComparison.Ordinal))
                        parts[i]=Translate(code,parts[i].Substring(0,parts[i].Length-6))+" "+Translate(code,"Route");
                    else parts[i]=Translate(code,parts[i]);
                }
                return String.Join(" • ",parts);
            }
            if(text.EndsWith("No model request was sent.",StringComparison.Ordinal))
            {
                var result=text;
                foreach(string key in new[]{"Codex network checks passed.","HTTPS reachable; tool network readiness not fully verified.","Local auth configured.","Auth not confirmed.","No model request was sent."})
                    result=result.Replace(key,Map[key][index]);
                return result;
            }
            return text; // preserve technical text verbatim
        }
        internal static string Format(string code,string key,params object[] args){return String.Format(Translate(code,key),args);}
    }
}
