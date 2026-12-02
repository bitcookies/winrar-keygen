namespace WinRarKeygenGui.Services;

public sealed class AppText
{
    public required string Username { get; init; }
    public required string LicenseName { get; init; }
    public required string Encoding { get; init; }
    public required string Output { get; init; }
    public required string Browse { get; init; }
    public required string ActivateWinRar { get; init; }
    public required string WriteTo { get; init; }
    public required string GenerateKey { get; init; }
    public required string Settings { get; init; }
    public required string Back { get; init; }
    public required string CheckForUpdatesTooltip { get; init; }
    public required string Appearance { get; init; }
    public required string Theme { get; init; }
    public required string Language { get; init; }
    public required string WindowsDefault { get; init; }
    public required string Light { get; init; }
    public required string Dark { get; init; }
    public required string RememberSettings { get; init; }
    public required string RememberSettingsDescription { get; init; }
    public required string AutofillLicenseName { get; init; }
    public required string AutofillLicenseNameDescription { get; init; }
    public required string BackUpExistingKey { get; init; }
    public required string BackUpExistingKeyDescription { get; init; }
    public required string CheckForUpdates { get; init; }
    public required string CheckForUpdatesDescription { get; init; }
    public required string GeneratedKey { get; init; }
    public required string Generated { get; init; }
    public required string Copy { get; init; }
    public required string Copied { get; init; }
    public required string KeyWrittenTo { get; init; }
    public required string Saved { get; init; }
    public required string Activated { get; init; }
    public required string ErrorPrefix { get; init; }
    public required string CheckingForUpdates { get; init; }
    public required string LatestVersion { get; init; }
    public required string AsciiWarning { get; init; }
    public required string AnsiWarning { get; init; }
    public required string UsernameNonAsciiError { get; init; }
    public required string LicenseNameNonAsciiError { get; init; }
    public required string SaveDialogFilter { get; init; }

    public static AppText English { get; } = new()
    {
        Username = "Username",
        LicenseName = "License Name",
        Encoding = "Encoding",
        Output = "Output",
        Browse = "Browse",
        ActivateWinRar = "Activate WinRAR",
        WriteTo = "Write to ",
        GenerateKey = "Generate Key",
        Settings = "Settings",
        Back = "Back",
        CheckForUpdatesTooltip = "Check for updates",
        Appearance = "Appearance",
        Theme = "Theme",
        Language = "Language",
        WindowsDefault = "System",
        Light = "Light",
        Dark = "Dark",
        RememberSettings = "Remember Settings",
        RememberSettingsDescription = "Persist preferences between sessions",
        AutofillLicenseName = "Autofill License Name",
        AutofillLicenseNameDescription = "Defaults to Single PC usage license",
        BackUpExistingKey = "Back Up Existing Key",
        BackUpExistingKeyDescription = "Back up rarreg.key before overwriting",
        CheckForUpdates = "Check for Updates",
        CheckForUpdatesDescription = "Automatically check GitHub for new releases",
        GeneratedKey = "Generated Key",
        Generated = "Generated",
        Copy = "Copy",
        Copied = "Copied",
        KeyWrittenTo = "Key written to ",
        Saved = "Saved",
        Activated = "Activated",
        ErrorPrefix = "Error",
        CheckingForUpdates = "Checking for updates",
        LatestVersion = "You have the latest version",
        AsciiWarning = "Contains non-ASCII characters. Name may appear garbled in the license.",
        AnsiWarning = "Contains non-ASCII characters. ANSI encoding is locale-dependent and may produce garbled text on other systems.",
        UsernameNonAsciiError = "Username contains non-ASCII characters. Use UTF-8 encoding.",
        LicenseNameNonAsciiError = "License name contains non-ASCII characters. Use UTF-8 encoding.",
        SaveDialogFilter = "Key files (*.key)|*.key|All files (*.*)|*.*"
    };

    public static AppText SimplifiedChinese { get; } = new()
    {
        Username = "用户名",
        LicenseName = "许可证名称",
        Encoding = "编码",
        Output = "输出",
        Browse = "浏览",
        ActivateWinRar = "激活 WinRAR",
        WriteTo = "写入到 ",
        GenerateKey = "生成密钥",
        Settings = "设置",
        Back = "返回",
        CheckForUpdatesTooltip = "检查更新",
        Appearance = "外观",
        Theme = "主题",
        Language = "语言",
        WindowsDefault = "系统默认",
        Light = "浅色",
        Dark = "深色",
        RememberSettings = "记住设置",
        RememberSettingsDescription = "在会话之间保留偏好设置",
        AutofillLicenseName = "自动填充许可证名称",
        AutofillLicenseNameDescription = "默认使用 Single PC usage license",
        BackUpExistingKey = "备份现有密钥",
        BackUpExistingKeyDescription = "覆盖前备份 rarreg.key",
        CheckForUpdates = "检查更新",
        CheckForUpdatesDescription = "自动检查 GitHub 新版本",
        GeneratedKey = "已生成的密钥",
        Generated = "已生成",
        Copy = "复制",
        Copied = "已复制",
        KeyWrittenTo = "密钥已写入 ",
        Saved = "已保存",
        Activated = "已激活",
        ErrorPrefix = "错误",
        CheckingForUpdates = "正在检查更新",
        LatestVersion = "当前已是最新版本",
        AsciiWarning = "包含非 ASCII 字符。名称在许可证中可能显示为乱码。",
        AnsiWarning = "包含非 ASCII 字符。ANSI 编码依赖系统区域设置，在其他系统上可能产生乱码。",
        UsernameNonAsciiError = "用户名包含非 ASCII 字符。请使用 UTF-8 编码。",
        LicenseNameNonAsciiError = "许可证名称包含非 ASCII 字符。请使用 UTF-8 编码。",
        SaveDialogFilter = "密钥文件 (*.key)|*.key|所有文件 (*.*)|*.*"
    };

    public static AppText HongKongChinese { get; } = new()
    {
        Username = "用戶名稱",
        LicenseName = "授權名稱",
        Encoding = "編碼",
        Output = "輸出",
        Browse = "瀏覽",
        ActivateWinRar = "啟用 WinRAR",
        WriteTo = "寫入至 ",
        GenerateKey = "產生金鑰",
        Settings = "設定",
        Back = "返回",
        CheckForUpdatesTooltip = "檢查更新",
        Appearance = "外觀",
        Theme = "主題",
        Language = "語言",
        WindowsDefault = "跟隨系統",
        Light = "淺色",
        Dark = "深色",
        RememberSettings = "記住設定",
        RememberSettingsDescription = "下次開啟時保留個人偏好設定",
        AutofillLicenseName = "自動填寫授權名稱",
        AutofillLicenseNameDescription = "預設使用 Single PC usage license",
        BackUpExistingKey = "備份現有金鑰",
        BackUpExistingKeyDescription = "覆寫前先備份 rarreg.key",
        CheckForUpdates = "檢查更新",
        CheckForUpdatesDescription = "自動檢查 GitHub 是否有新版本",
        GeneratedKey = "已產生的金鑰",
        Generated = "已產生",
        Copy = "複製",
        Copied = "已複製",
        KeyWrittenTo = "金鑰已寫入至 ",
        Saved = "已儲存",
        Activated = "已啟用",
        ErrorPrefix = "錯誤",
        CheckingForUpdates = "正在檢查更新",
        LatestVersion = "你正使用最新版本",
        AsciiWarning = "含有非 ASCII 字元，授權中的名稱可能會顯示為亂碼。",
        AnsiWarning = "含有非 ASCII 字元。ANSI 編碼視乎系統地區設定，在其他系統上可能會顯示為亂碼。",
        UsernameNonAsciiError = "用戶名稱含有非 ASCII 字元，請改用 UTF-8 編碼。",
        LicenseNameNonAsciiError = "授權名稱含有非 ASCII 字元，請改用 UTF-8 編碼。",
        SaveDialogFilter = "金鑰檔案 (*.key)|*.key|所有檔案 (*.*)|*.*"
    };

    public static AppText FromLanguageMode(string languageMode)
    {
        return languageMode switch { "zh-CN" => SimplifiedChinese, "zh-HK" => HongKongChinese, _ => English };
    }
}
