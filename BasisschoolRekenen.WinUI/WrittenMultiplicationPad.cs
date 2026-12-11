using System.Globalization;
using Windows.System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace BasisschoolRekenen_WinUI;

public sealed partial class WrittenMultiplicationPad : StackPanel
{
    private readonly TextBox _answer;

    /// <summary>
    /// Creates a written multiplication layout with optional intermediate results.
    /// </summary>
    /// <param name="left">The first number to multiply.</param>
    /// <param name="right">The second number to multiply.</param>
    /// <param name="english">Whether to use English labels instead of Dutch.</param>
    public WrittenMultiplicationPad(int left, int right, bool english)
    {
        Width = 220;
        HorizontalAlignment = HorizontalAlignment.Left;
        Spacing = 6;

        var font = new FontFamily("Consolas");
        // Leave room for the text box's built-in clear button.
        Children.Add(new TextBlock
        {
            Text = left.ToString(CultureInfo.InvariantCulture),
            FontFamily = font, FontSize = 22, TextAlignment = TextAlignment.Right,
            Margin = new Thickness(0, 0, 44, 0)
        });
        Children.Add(new TextBlock
        {
            Text = $"× {right.ToString(CultureInfo.InvariantCulture)}",
            FontFamily = font, FontSize = 22, TextAlignment = TextAlignment.Right,
            Margin = new Thickness(0, 0, 44, 0)
        });
        Children.Add(new Border
        {
            BorderThickness = new Thickness(0, 0, 0, 2),
            BorderBrush = new SolidColorBrush(Colors.DarkSlateBlue)
        });

        var digits = right.ToString(CultureInfo.InvariantCulture).Length;
        for (var i = 0; i < digits; i++)
        {
            var label = english ? $"Partial result {i + 1} (optional)" : $"Tussenantwoord {i + 1} (optioneel)";
            var partial = Field(label);
            Children.Add(partial);
        }

        Children.Add(new Border
        {
            BorderThickness = new Thickness(0, 0, 0, 2),
            BorderBrush = new SolidColorBrush(Colors.DarkSlateBlue),
            Margin = new Thickness(0, 2, 0, 0)
        });
        _answer = Field(english ? "Answer" : "Antwoord");
        _answer.KeyDown += (_, e) =>
        {
            if (e.Key == VirtualKey.Enter)
            {
                SubmitRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            }
        };
        Children.Add(_answer);
    }

    public string Answer => _answer.Text;
    public event EventHandler? SubmitRequested;

    /// <summary>
    /// Moves focus to the final answer field.
    /// </summary>
    public void FocusAnswer()
    {
        _answer.Focus(FocusState.Programmatic);
    }

    private static TextBox Field(string label)
    {
        var field = new TextBox
        {
            Header = new TextBlock { Text = label, FontSize = 13, FontFamily = new FontFamily("Segoe UI") },
            TextAlignment = TextAlignment.Right,
            FontFamily = new FontFamily("Consolas"), FontSize = 22
        };
        AutomationProperties.SetName(field, label);
        field.InputScope = new InputScope();
        field.InputScope.Names.Add(new InputScopeName { NameValue = InputScopeNameValue.Number });
        return field;
    }
}
