namespace GamePadStudio.Core;

public enum Compatibility
{
    /// <summary>Emulated today, verified against the real driver.</summary>
    Full,
    /// <summary>Driver exists but the wire protocol is not implemented in this build.</summary>
    NotImplemented,
}

public class ConsoleDef
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public string NameFa { get; init; } = "";
    public string Accent { get; init; } = "#38bdf8";
    public Compatibility Compat { get; init; }
    public string Protocol { get; init; } = "";
    public string ProtocolFa { get; init; } = "";
    public string Notes { get; init; } = "";
    public string NotesFa { get; init; } = "";
    /// <summary>Labels shown in the UI, keyed by physical index, per the selected console.</summary>
    public IReadOnlyDictionary<string, string> ButtonLabels { get; init; }
        = new Dictionary<string, string>();
}

public static class ConsoleCatalog
{
    public static readonly IReadOnlyList<ConsoleDef> Consoles = new List<ConsoleDef>
    {
        new()
        {
            Id = "xbox360",
            Name = "Xbox 360",
            NameFa = "ایکس‌باکس ۳۶۰",
            Accent = "#22c55e",
            Compat = Compatibility.Full,
            Protocol = "XInput via ViGEmBus (Xbox 360 class virtual device)",
            ProtocolFa = "XInput از طریق درایور ViGEmBus (دسته مجازی کلاس ایکس‌باکس ۳۶۰)",
            Notes = "Primary target. Games see a real Xbox 360 controller through the ViGEmBus driver.",
            NotesFa = "هدف اصلی. بازی‌ها یک دسته واقعی ایکس‌باکس ۳۶۰ از طریق درایور ViGEmBus می‌بینند.",
            ButtonLabels = XboxLabels,
        },
        new()
        {
            Id = "xboxone",
            Name = "Xbox One",
            NameFa = "ایکس‌باکس وان",
            Accent = "#3b82f6",
            Compat = Compatibility.NotImplemented,
            Protocol = "GIP wire protocol is not public; no driver ships it",
            ProtocolFa = "پروتکل GIP عمومی نیست و درایوری آن را ارائه نمی‌دهد",
            Notes = "NOT emulated. Games treat Xbox-class pads the same; use Xbox 360 target instead.",
            NotesFa = "شبیه‌سازی نمی‌شود. بازی‌ها دسته‌های کلاس اکس‌باکس را یکسان می‌بینند؛ از هدف ایکس‌باکس ۳۶۰ استفاده کنید.",
            ButtonLabels = XboxLabels,
        },
        new()
        {
            Id = "xboxseries",
            Name = "Xbox Series X|S",
            NameFa = "ایکس‌باکس سری X و S",
            Accent = "#0ea5e9",
            Compat = Compatibility.NotImplemented,
            Protocol = "GIP wire protocol is not public; no driver ships it",
            ProtocolFa = "پروتکل GIP عمومی نیست و درایوری آن را ارائه نمی‌دهد",
            Notes = "NOT emulated. Use the Xbox 360 target; games accept it identically.",
            NotesFa = "شبیه‌سازی نمی‌شود. از هدف ایکس‌باکس ۳۶۰ استفاده کنید؛ بازی‌ها آن را همان‌گونه می‌پذیرند.",
            ButtonLabels = XboxLabels,
        },
        new()
        {
            Id = "ps3",
            Name = "PlayStation 3",
            NameFa = "پلی‌استیشن ۳",
            Accent = "#64748b",
            Compat = Compatibility.NotImplemented,
            Protocol = "DualShock 3 USB protocol not implemented",
            ProtocolFa = "پروتکل یو‌اس‌بی DualShock 3 پیاده‌سازی نشده",
            Notes = "NOT emulated. No maintained driver exists for a virtual DualShock 3.",
            NotesFa = "شبیه‌سازی نمی‌شود. درایور پشتیبانی‌شده‌ای برای دسته مجازی DualShock 3 وجود ندارد.",
            ButtonLabels = DualShockLabels,
        },
        new()
        {
            Id = "ps4",
            Name = "PlayStation 4",
            NameFa = "پلی‌استیشن ۴",
            Accent = "#3b82f6",
            Compat = Compatibility.Full,
            Protocol = "DualShock 4 class virtual device via ViGEmBus",
            ProtocolFa = "دسته مجازی هم‌رده DualShock 4 از طریق درایور ViGEmBus",
            Notes = "Emulated as a DualShock 4 class device. Some games and launchers that check genuine Sony hardware IDs may still reject it.",
            NotesFa = "به‌صورت دسته هم‌رده DualShock 4 شبیه‌سازی می‌شود. برخی بازی‌ها و لانچرهایی که شناسه سخت‌افزاری اصلی سونی را بررسی می‌کنند ممکن است آن را نپذیرند.",
            ButtonLabels = DualShockLabels,
        },
        new()
        {
            Id = "ps5",
            Name = "PlayStation 5",
            NameFa = "پلی‌استیشن ۵",
            Accent = "#e2e8f0",
            Compat = Compatibility.NotImplemented,
            Protocol = "DualSense HID — no maintained virtual DualSense driver",
            ProtocolFa = "HID نوع DualSense — درایور پشتیبانی‌شده‌ای برای DualSense مجازی وجود ندارد",
            Notes = "NOT emulated. No stable driver ecosystem as of this build.",
            NotesFa = "شبیه‌سازی نمی‌شود. تا این نسخه، اکوسیستم درایور پایداری وجود ندارد.",
            ButtonLabels = DualSenseLabels,
        },
        new()
        {
            Id = "switchpro",
            Name = "Nintendo Switch Pro",
            NameFa = "نینتندو سوییچ پرو",
            Accent = "#e2000f",
            Compat = Compatibility.NotImplemented,
            Protocol = "Switch HID protocol not implemented",
            ProtocolFa = "پروتکل HID سوییچ پیاده‌سازی نشده",
            Notes = "NOT emulated. Steam handles physical Pro pads separately.",
            NotesFa = "شبیه‌سازی نمی‌شود. استیم دسته فیزیکی سوییچ را جداگانه مدیریت می‌کند.",
            ButtonLabels = SwitchLabels,
        },
        new()
        {
            Id = "directinput",
            Name = "Generic DirectInput",
            NameFa = "دسته عمومی DirectInput",
            Accent = "#38bdf8",
            Compat = Compatibility.NotImplemented,
            Protocol = "vJoy-style virtual stick not wired in this build",
            ProtocolFa = "دسته مجازی به سبک vJoy در این نسخه وصل نشده",
            Notes = "Planned. Xbox 360 target works today and covers most PC games.",
            NotesFa = "در برنامه آینده. هدف ایکس‌باکس ۳۶۰ امروز کار می‌کند و بیشتر بازی‌های رایانه‌ای را پوشش می‌دهد.",
            ButtonLabels = DirectInputLabels,
        },
    };

    public static ConsoleDef? Find(string id) =>
        Consoles.FirstOrDefault(c => c.Id == id);

    private static IReadOnlyDictionary<string, string> XboxLabels { get; } = new Dictionary<string, string>
    {
        ["0"] = "A", ["1"] = "B", ["2"] = "X", ["3"] = "Y",
        ["4"] = "LB", ["5"] = "RB", ["6"] = "LT", ["7"] = "RT",
        ["8"] = "VIEW", ["9"] = "MENU", ["10"] = "LS", ["11"] = "RS",
        ["12"] = "UP", ["13"] = "DOWN", ["14"] = "LEFT", ["15"] = "RIGHT",
        ["16"] = "XBOX", ["17"] = "PILOT",
    };

    private static IReadOnlyDictionary<string, string> DualShockLabels { get; } = new Dictionary<string, string>
    {
        ["0"] = "✕", ["1"] = "◯", ["2"] = "□", ["3"] = "△",
        ["4"] = "L1", ["5"] = "R1", ["6"] = "L2", ["7"] = "R2",
        ["8"] = "SHARE", ["9"] = "OPTIONS", ["10"] = "L3", ["11"] = "R3",
        ["12"] = "UP", ["13"] = "DOWN", ["14"] = "LEFT", ["15"] = "RIGHT",
        ["16"] = "PS", ["17"] = "TOUCH",
    };

    private static IReadOnlyDictionary<string, string> DualSenseLabels { get; } = new Dictionary<string, string>
    {
        ["0"] = "✕", ["1"] = "◯", ["2"] = "□", ["3"] = "△",
        ["4"] = "L1", ["5"] = "R1", ["6"] = "L2", ["7"] = "R2",
        ["8"] = "SHARE", ["9"] = "OPTIONS", ["10"] = "L3", ["11"] = "R3",
        ["12"] = "UP", ["13"] = "DOWN", ["14"] = "LEFT", ["15"] = "RIGHT",
        ["16"] = "PS", ["17"] = "MUTE",
    };

    private static IReadOnlyDictionary<string, string> SwitchLabels { get; } = new Dictionary<string, string>
    {
        ["0"] = "B", ["1"] = "A", ["2"] = "Y", ["3"] = "X",
        ["4"] = "L", ["5"] = "R", ["6"] = "ZL", ["7"] = "ZR",
        ["8"] = "−", ["9"] = "+", ["10"] = "LS", ["11"] = "RS",
        ["12"] = "UP", ["13"] = "DOWN", ["14"] = "LEFT", ["15"] = "RIGHT",
        ["16"] = "HOME", ["17"] = "CAPTURE",
    };

    private static IReadOnlyDictionary<string, string> DirectInputLabels { get; } = new Dictionary<string, string>
    {
        ["0"] = "B1", ["1"] = "B2", ["2"] = "B3", ["3"] = "B4",
        ["4"] = "B5", ["5"] = "B6", ["6"] = "B7", ["7"] = "B8",
        ["8"] = "B9", ["9"] = "B10", ["10"] = "B11", ["11"] = "B12",
        ["12"] = "UP", ["13"] = "DOWN", ["14"] = "LEFT", ["15"] = "RIGHT",
    };
}
