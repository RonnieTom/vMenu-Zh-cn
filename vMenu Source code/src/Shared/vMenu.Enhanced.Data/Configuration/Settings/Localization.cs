namespace vMenu.Enhanced.Data.Configuration.Settings;

public static class Localization
{
    public static readonly StringSetting Languages = new("vMenu.Enhanced.Languages")
    {
        Description =
            "玩家可选的语言，逗号分隔、不含 .json，按选择器顺序排列。每个代码需对应 language/<code>.json。" +
            "本中文版默认仅提供简体中文。不要写 en（英文内置作回退），也不要写 example（模板文件，每次更新会重写）。",
        Default = "zh",
    };
}
