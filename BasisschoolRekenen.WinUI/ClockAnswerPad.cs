using System.Text;
using System.Text.RegularExpressions;
using Windows.System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace BasisschoolRekenen_WinUI;

public sealed partial class ClockAnswerPad : StackPanel
{
    private readonly List<TextBox> _fields = [];
    private readonly string[] _parts;

    /// <summary>
    /// Creates the fields for entering a spoken clock time in the selected language.
    /// </summary>
    /// <param name="hour">The hour shown on the clock, from 1 through 12.</param>
    /// <param name="minute">The minute shown on the clock, from 0 through 59.</param>
    /// <param name="english">Whether to use English labels instead of Dutch.</param>
    public ClockAnswerPad(int hour, int minute, bool english)
    {
        _parts = Regex.Split(ClockWords.Describe(hour, minute, english), @"(\d+)");
        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 6 };
        var fieldCount = _parts.Count(part => int.TryParse(part, out _));
        var fieldIndex = 0;
        foreach (var part in _parts)
        {
            if (int.TryParse(part, out _))
            {
                var label = fieldCount == 2 && fieldIndex == 0
                    ? english ? "Minutes" : "Minuten"
                    : english
                        ? "Hour"
                        : "Uur";
                var field = new TextBox { Width = 70, VerticalAlignment = VerticalAlignment.Center };
                AutomationProperties.SetName(field, label);
                field.InputScope = new InputScope();
                field.InputScope.Names.Add(new InputScopeName { NameValue = InputScopeNameValue.Number });
                field.KeyDown += (_, e) =>
                {
                    if (e.Key == VirtualKey.Enter)
                    {
                        SubmitRequested?.Invoke(this, EventArgs.Empty);
                        e.Handled = true;
                    }
                };
                _fields.Add(field);
                row.Children.Add(field);
                fieldIndex++;
            }
            else if (!string.IsNullOrWhiteSpace(part))
            {
                row.Children.Add(new TextBlock
                {
                    Text = part.Trim(), VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                });
            }
        }

        Children.Add(row);
        SizeChanged += (_, e) =>
            row.Orientation = e.NewSize.Width < 320 ? Orientation.Vertical : Orientation.Horizontal;
    }

    public string Answer
    {
        get
        {
            var result = new StringBuilder();
            var fieldIndex = 0;
            foreach (var part in _parts)
            {
                result.Append(int.TryParse(part, out _) ? _fields[fieldIndex++].Text : part);
            }

            return result.ToString();
        }
    }

    public event EventHandler? SubmitRequested;
}
