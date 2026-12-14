using vMenu.Enhanced.BrokenNatives;

namespace vMenu.Enhanced.MenuFramework;

/// <summary>
/// Echo911 drop-in for MenuAPI instructional buttons: builds ox_lib TextUI using
/// <c>`KEY`</c> / <c>/</c> / newline markup instead of GTA scaleform prompts.
/// </summary>
public sealed class OxInstructionalHints
{
    private const int ControlGroup = 2;

    private readonly List<Entry> _entries = [];

    private string? _rendered;

    public bool IsShown { get; private set; }

    public OxInstructionalHints Clear()
    {
        _entries.Clear();
        _rendered = null;

        return this;
    }

    public OxInstructionalHints Add(string label, params int[] controls) =>
        Add(() => label, controls);

    public OxInstructionalHints Add(Func<string> label, params int[] controls)
    {
        _entries.Add(new Entry(label, controls));

        return this;
    }

    public void Show()
    {
        var text = Build();

        if (string.IsNullOrWhiteSpace(text))
        {
            Hide();
            return;
        }

        _rendered = text;
        IsShown = true;
        OxTextUi.Show(text);
    }

    public void Hide()
    {
        IsShown = false;
        _rendered = null;
        OxTextUi.Hide();
    }

    /// <summary>Rebuild when a dynamic label changed (e.g. speed).</summary>
    public void Refresh()
    {
        if (!IsShown)
        {
            return;
        }

        var text = Build();

        if (text == _rendered)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            Hide();
            return;
        }

        _rendered = text;
        OxTextUi.Show(text);
    }

    private string Build()
    {
        // Pack about 3 groups per line so the TextUI stays readable.
        const int groupsPerLine = 3;
        var groups = new List<string>(_entries.Count);

        foreach (var entry in _entries)
        {
            var label = entry.Label().Trim();
            var keys = new List<string>(entry.Controls.Length);

            foreach (var control in entry.Controls)
            {
                keys.Add(KeyLabel(control));
            }

            if (keys.Count == 0)
            {
                if (!string.IsNullOrWhiteSpace(label))
                {
                    groups.Add(label);
                }

                continue;
            }

            groups.Add(OxKeyHints.Group(label, keys.ToArray()));
        }

        if (groups.Count == 0)
        {
            return string.Empty;
        }

        var rows = new List<string>();

        for (var i = 0; i < groups.Count; i += groupsPerLine)
        {
            var count = Math.Min(groupsPerLine, groups.Count - i);
            var slice = new string[count];
            groups.CopyTo(i, slice, 0, count);
            rows.Add(OxKeyHints.Row(slice));
        }

        return OxKeyHints.Lines(rows.ToArray());
    }

    private static string KeyLabel(int control)
    {
        try
        {
            var raw = NativeFixer.GetControlInstructionalButton(ControlGroup, control, true);

            if (!string.IsNullOrWhiteSpace(raw))
            {
                return OxKeyHints.NormalizeKey(raw);
            }
        }
        catch
        {
            // Fall through — unbound or sandbox refusal.
        }

        return "?";
    }

    private readonly struct Entry(Func<string> label, int[] controls)
    {
        public Func<string> Label { get; } = label;

        public int[] Controls { get; } = controls;
    }
}
