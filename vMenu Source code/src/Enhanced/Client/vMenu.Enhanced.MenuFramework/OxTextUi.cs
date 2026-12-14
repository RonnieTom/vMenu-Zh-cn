using vMenu.Enhanced.BrokenNatives;
using vMenu.Enhanced.Serialization;

namespace vMenu.Enhanced.MenuFramework;

/// <summary>Echo911: persistent on-screen key hints via ox_lib TextUI.</summary>
public static class OxTextUi
{
    private const string EventName = "vMenu:oxTextUi";

    private static string? _current;

    public static bool IsShown => _current is not null;

    public static void Show(string text, string position = "bottom-center")
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            Hide();
            return;
        }

        _current = text;

        NativeFixer.EmitLocal(
            EventName,
            ClientJson.Serialize(new OxTextUiMessage
            {
                Action = "show",
                Text = text,
                Position = position,
            }));
    }

    public static void Hide()
    {
        if (_current is null)
        {
            return;
        }

        _current = null;

        NativeFixer.EmitLocal(
            EventName,
            ClientJson.Serialize(new OxTextUiMessage
            {
                Action = "hide",
            }));
    }

    private sealed class OxTextUiMessage
    {
        public required string Action { get; init; }

        public string? Text { get; init; }

        public string? Position { get; init; }
    }
}
