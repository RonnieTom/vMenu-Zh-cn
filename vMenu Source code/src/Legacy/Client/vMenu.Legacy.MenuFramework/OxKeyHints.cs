using System.Text;

namespace vMenu.Enhanced.MenuFramework;

/// <summary>
/// Echo911: format strings for a custom ox_lib that treats
/// <c>`KEY`</c> as a key badge, <c>/</c> as spacing between groups, and <c>\n</c> as a line break.
/// </summary>
public static class OxKeyHints
{
    /// <summary>One group: <c>`KEY` label</c>. Extra keys share the same label: <c>`A` `D` 转向</c>.</summary>
    public static string Group(string label, params string[] keys)
    {
        if (keys.Length == 0)
        {
            return label;
        }

        var builder = new StringBuilder();

        for (var i = 0; i < keys.Length; i++)
        {
            if (i > 0)
            {
                builder.Append(' ');
            }

            builder.Append('`');
            builder.Append(NormalizeKey(keys[i]));
            builder.Append('`');
        }

        if (!string.IsNullOrWhiteSpace(label))
        {
            builder.Append(' ');
            builder.Append(label.Trim());
        }

        return builder.ToString();
    }

    /// <summary>Join groups with <c> / </c> (ox_lib interval).</summary>
    public static string Row(params string[] groups)
    {
        var parts = new List<string>(groups.Length);

        foreach (var group in groups)
        {
            if (!string.IsNullOrWhiteSpace(group))
            {
                parts.Add(group.Trim());
            }
        }

        return string.Join(" / ", parts);
    }

    /// <summary>Join rows with a real newline (ox_lib line break).</summary>
    public static string Lines(params string[] rows)
    {
        var parts = new List<string>(rows.Length);

        foreach (var row in rows)
        {
            if (!string.IsNullOrWhiteSpace(row))
            {
                parts.Add(row.Trim());
            }
        }

        return string.Join("\n", parts);
    }

    public static string NormalizeKey(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return "?";
        }

        key = key.Trim();

        // GET_CONTROL_INSTRUCTIONAL_BUTTON: "t_W", "t_LSHIFT", "b_1004", ...
        if (key.Length > 2 && (key[0] == 't' || key[0] == 'b' || key[0] == 'T' || key[0] == 'B') && key[1] == '_')
        {
            key = key[2..];
        }

        return key.ToUpperInvariant() switch
        {
            "LSHIFT" or "LEFTSHIFT" or "LEFT SHIFT" => "Shift",
            "RSHIFT" or "RIGHTSHIFT" or "RIGHT SHIFT" => "RShift",
            "LCONTROL" or "LCTRL" or "LEFTCTRL" or "LEFT CONTROL" => "Ctrl",
            "RCONTROL" or "RCTRL" or "RIGHTCTRL" or "RIGHT CONTROL" => "RCtrl",
            "LMENU" or "LALT" or "LEFTALT" => "Alt",
            "RMENU" or "RALT" or "RIGHTALT" => "RAlt",
            "RETURN" or "ENTER" => "Enter",
            "ESCAPE" or "ESC" => "Esc",
            "PAGEUP" => "PgUp",
            "PAGEDOWN" => "PgDn",
            "INSERT" => "Ins",
            "DELETE" => "Del",
            "BACK" or "BACKSPACE" => "Backspace",
            "SPACE" or "SPACEBAR" => "Space",
            "IOM_WHEEL_UP" or "MOUSE_WHEEL_UP" => "滚轮↑",
            "IOM_WHEEL_DOWN" or "MOUSE_WHEEL_DOWN" => "滚轮↓",
            "ADD" => "+",
            "SUBTRACT" => "-",
            "LEFT" => "←",
            "RIGHT" => "→",
            "UP" => "↑",
            "DOWN" => "↓",
            _ => Pretty(key),
        };
    }

    private static string Pretty(string key)
    {
        if (key.Length <= 3)
        {
            return key.ToUpperInvariant();
        }

        // Keep F-keys and mixed tokens readable.
        if (key.Length >= 2 && (key[0] == 'F' || key[0] == 'f') && char.IsDigit(key[1]))
        {
            return key.ToUpperInvariant();
        }

        return key;
    }
}
