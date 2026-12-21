namespace AgriTechPlatform.App.Main;

public enum AppLanguage
{
    English,
    Tamil
}

public static class Localization
{
    public static AppLanguage Current { get; set; } = AppLanguage.English;

    private static readonly Dictionary<string, (string En, string Ta)> Labels = new()
    {
        ["app_title"]       = ("AgriTech Precision Farming & Farm-to-Market Platform", "வேளாண் தொழில்நுட்பப் பண்ணை மற்றும் சந்தை தளம்"),
        ["main_menu"]       = ("Main Menu", "முதன்மைப் பட்டியல்"),
        ["role"]            = ("Role", "பங்கு"),
        ["active_role"]     = ("Active role set to", "தற்போதைய பங்கு"),
        ["select_role"]     = ("Select Role:", "பங்கைத் தேர்ந்தெடுக்கவும்:"),
        ["role_farmer"]     = ("Farmer", "விவசாயி"),
        ["role_agronomist"] = ("Agronomist", "வேளாண் நிபுணர்"),
        ["role_buyer"]      = ("Buyer", "வாங்குபவர்"),
        ["role_admin"]      = ("Admin (All Features)", "நிர்வாகி (அனைத்து அம்சங்களும்)"),
        ["enter_choice"]    = ("Enter your choice: ", "உங்கள் தேர்வை உள்ளிடவும்: "),
        ["invalid_option"]  = ("Invalid option. Please try again.", "தவறான தேர்வு. மீண்டும் முயற்சிக்கவும்."),
        ["exit"]            = ("Exit", "வெளியேறு"),
        ["goodbye"]         = ("Goodbye! Exiting AgriTech Platform.", "வணக்கம்! AgriTech தளத்திலிருந்து வெளியேறுகிறது."),
        ["switch_role"]     = ("Switch Role", "பங்கை மாற்று"),
        ["switch_lang"]     = ("Switch Language (English / தமிழ்)", "மொழி மாற்றம் (English / தமிழ்)"),
        ["lang_switched"]   = ("Language switched to", "மொழி மாற்றப்பட்டது"),

        ["reg_farmer"]      = ("Register Farmer", "விவசாயியைப் பதிவு செய்"),
        ["reg_plot"]        = ("Register Plot", "நிலத்தைப் பதிவு செய்"),
        ["plan_cycle"]      = ("Plan Crop Cycle", "பயிர் சுழற்சியைத் திட்டமிடு"),
        ["mark_sown"]       = ("Mark Crop Cycle as Sown", "பயிர் சுழற்சியை விதைத்ததாகக் குறி"),
        ["record_harvest"]  = ("Record Harvest", "அறுவடையைப் பதிவு செய்"),
        ["list_lot"]        = ("List Produce Lot", "விளைபொருள் தொகுதியை பட்டியலிடு"),
        ["analyse_profit"]  = ("Analyse Crop Cycle Profit", "பயிர் சுழற்சி லாபத்தை ஆய்வு செய்"),

        ["reg_crop"]        = ("Register Crop", "பயிரைப் பதிவு செய்"),
        ["log_input"]       = ("Log Input Usage", "இடுபொருள் பயன்பாட்டைப் பதிவு செய்"),
        ["yield_benchmark"] = ("View Yield Benchmark", "விளைச்சல் அளவுகோலைக் காண்"),

        ["reg_buyer"]       = ("Register Buyer", "வாங்குபவரைப் பதிவு செய்"),
        ["view_lots"]       = ("View Listed Produce Lots", "பட்டியலிடப்பட்ட விளைபொருட்களைக் காண்"),
        ["record_sale"]     = ("Record Sale of Lot", "விற்பனையைப் பதிவு செய்"),

        ["r1_report"]       = ("Report: Yield per Acre per Crop", "அறிக்கை: ஏக்கருக்கு பயிர் விளைச்சல்"),
        ["r2_report"]       = ("Report: Cost vs Revenue per Crop Cycle", "அறிக்கை: பயிர் சுழற்சி செலவு மற்றும் வருவாய்"),
        ["r3_report"]       = ("Report: Most Profitable Crops", "அறிக்கை: அதிக லாபம் தரும் பயிர்கள்"),
        ["view_alerts"]     = ("View Active Harvest & Safety Alerts", "அறுவடை மற்றும் பாதுகாப்பு எச்சரிக்கைகளைக் காண்"),
        ["view_audit"]      = ("View Recent Audit Logs", "சமீபத்திய தணிக்கை பதிவுகளைக் காண்"),
        ["alerts_header"]   = ("AUTOMATED HARVEST & SAFETY ALERTS", "தானியங்கி அறுவடை மற்றும் பாதுகாப்பு எச்சரிக்கைகள்"),
        ["no_alerts"]       = ("No urgent harvest or pesticide lockout alerts right now.", "தற்போது அவசர அறுவடை அல்லது பூச்சிக்கொல்லி எச்சரிக்கைகள் இல்லை.")
    };

    public static string T(string key)
    {
        if (!Labels.TryGetValue(key, out var pair))
            return key;

        return Current == AppLanguage.Tamil ? pair.Ta : pair.En;
    }

    public static void ToggleLanguage()
    {
        Current = Current == AppLanguage.English ? AppLanguage.Tamil : AppLanguage.English;
    }
}