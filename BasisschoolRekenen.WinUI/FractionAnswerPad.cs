using System.Globalization;
using Windows.System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;

namespace BasisschoolRekenen_WinUI;

/// <summary>Structured entry for one answer or two answers with a common denominator.</summary>
public sealed partial class FractionAnswerPad : StackPanel
{
    private readonly FractionFields _first;
    private readonly FractionFields? _second;

    /// <summary>
    /// Creates the fields for one or two fractions, with an optional whole number field.
    /// </summary>
    /// <param name="english">Whether to use English labels instead of Dutch.</param>
    /// <param name="twoFractions">Whether to show fields for two fractions.</param>
    /// <param name="allowWhole">Whether to show a whole number field for each fraction.</param>
    public FractionAnswerPad(bool english, bool twoFractions = false, bool allowWhole = true)
    {
        Spacing = 12;

        var answers = new StackPanel { Spacing = 16 };
        _first = CreateFraction(english, twoFractions ? 1 : 0, answers, allowWhole);
        if (twoFractions)
        {
            _second = CreateFraction(english, 2, answers, allowWhole);
            SizeChanged += (_, e) =>
                answers.Orientation = e.NewSize.Width >= 500 ? Orientation.Horizontal : Orientation.Vertical;
        }

        Children.Add(answers);
    }

    /// <summary>The answer in the syntax expected by the existing answer rules.</summary>
    public string Answer => _second is null ? Assemble(_first) : $"{Assemble(_first)};{Assemble(_second)}";

    public event EventHandler? SubmitRequested;

    /// <summary>
    /// Moves focus to the first visible answer field.
    /// </summary>
    public void FocusAnswer()
    {
        (_first.Whole.Visibility == Visibility.Visible ? _first.Whole : _first.Numerator).Focus(FocusState.Programmatic);
    }

    /// <summary>
    /// Clears all fraction answer fields.
    /// </summary>
    public void Clear()
    {
        Clear(_first);
        if (_second is not null)
        {
            Clear(_second);
        }
    }

    private FractionFields CreateFraction(bool english, int index, StackPanel parent, bool allowWhole)
    {
        var group = index switch
        {
            1 => english ? "First fraction" : "Eerste breuk",
            2 => english ? "Second fraction" : "Tweede breuk",
            _ => english ? "Answer" : "Antwoord"
        };
        var panel = new StackPanel { Spacing = 4 };
        if (index != 0)
        {
            panel.Children.Add(new TextBlock { Text = group });
        }

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        var whole = CreateField(english ? "Whole" : "Heel getal", group, 105);
        whole.Visibility = allowWhole ? Visibility.Visible : Visibility.Collapsed;
        var numerator = CreateField(english ? "Numerator" : "Teller", group, 125);
        var denominator = CreateField(english ? "Denominator" : "Noemer", group, 125);
        whole.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(whole);

        var fraction = new StackPanel { Spacing = 2 };
        fraction.Children.Add(numerator);
        var bar = new Border { BorderThickness = new Thickness(0, 0, 0, 2) };
        bar.SetBinding(Border.BorderBrushProperty, new Binding
        {
            Source = numerator,
            Path = new PropertyPath("Foreground")
        });
        fraction.Children.Add(bar);
        fraction.Children.Add(denominator);
        row.Children.Add(fraction);
        panel.Children.Add(row);
        parent.Children.Add(panel);
        return new FractionFields(whole, numerator, denominator);
    }

    private TextBox CreateField(string label, string group, double width)
    {
        var field = new TextBox { Header = label, Width = width };
        AutomationProperties.SetName(field, $"{group}: {label}");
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
        return field;
    }

    private static string Assemble(FractionFields fields)
    {
        var whole = fields.Whole.Text.Trim();
        var numerator = fields.Numerator.Text.Trim();
        var denominator = fields.Denominator.Text.Trim();
        if (!IsEmptyOrInteger(whole) || !IsEmptyOrInteger(numerator) || !IsEmptyOrInteger(denominator))
        {
            return string.Empty;
        }

        if (numerator.Length == 0 && denominator.Length == 0)
        {
            return whole;
        }

        if (numerator.Length == 0 || denominator.Length == 0)
        {
            return string.Empty;
        }

        return $"{(whole.Length == 0 ? "" : whole + " ")}{numerator}/{denominator}";
    }

    private static bool IsEmptyOrInteger(string value)
    {
        return value.Length == 0 || int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _);
    }

    private static void Clear(FractionFields fields)
    {
        fields.Whole.Text = string.Empty;
        fields.Numerator.Text = string.Empty;
        fields.Denominator.Text = string.Empty;
    }

    private sealed record FractionFields(TextBox Whole, TextBox Numerator, TextBox Denominator);
}
