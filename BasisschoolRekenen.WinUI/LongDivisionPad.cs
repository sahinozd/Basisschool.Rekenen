using System.Globalization;
using Windows.System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace BasisschoolRekenen_WinUI;

public sealed partial class LongDivisionPad : StackPanel
{
    private readonly TextBox _quotient;
    private readonly TextBox _remainder;
    private readonly CheckBox _alignWholeNumbers;

    /// <summary>
    /// Creates a long division layout with answer, remainder and optional working fields.
    /// </summary>
    /// <param name="dividend">The nonnegative number being divided.</param>
    /// <param name="divisor">The positive number used as the divisor.</param>
    /// <param name="english">Whether to use English labels instead of Dutch.</param>
    /// <param name="alignWholeNumbers">Whether working is aligned to the whole dividend.</param>
    public LongDivisionPad(int dividend, int divisor, bool english, bool alignWholeNumbers = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dividend);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(divisor);

        var digits = dividend.ToString(CultureInfo.InvariantCulture);
        var divisorText = divisor.ToString(CultureInfo.InvariantCulture);
        const double digitWidth = 48;
        Spacing = 4;
        HorizontalAlignment = HorizontalAlignment.Stretch;

        _alignWholeNumbers = new CheckBox
        {
            Content = english ? "Align working with the whole number" : "Lijn tussenstappen uit op het hele getal",
            IsChecked = alignWholeNumbers
        };
        _alignWholeNumbers.Checked += (_, _) => AlignmentChanged?.Invoke(this, EventArgs.Empty);
        _alignWholeNumbers.Unchecked += (_, _) => AlignmentChanged?.Invoke(this, EventArgs.Empty);
        Children.Add(_alignWholeNumbers);

        var grid = new Grid
            { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top };
        grid.ColumnDefinitions.Add(new ColumnDefinition
            { Width = new GridLength(Math.Max(80, divisorText.Length * 15 + 18)) });
        foreach (var _ in digits)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(digitWidth) });
        }

        var slashColumn = digits.Length + 1;
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var prefix = NumberText(divisorText + "/");
        prefix.HorizontalAlignment = HorizontalAlignment.Right;
        grid.Children.Add(prefix);
        for (var i = 0; i < digits.Length; i++)
        {
            var digit = NumberText(digits[i].ToString());
            digit.TextAlignment = TextAlignment.Right;
            // TextBox character spacing includes trailing space after its last digit.
            digit.Margin = new Thickness(0, 0, 9, 0);
            digit.RenderTransform = new TranslateTransform { X = -(digitWidth - 14.4) / 2 };
            Grid.SetColumn(digit, i + 1);
            grid.Children.Add(digit);
        }

        var slash = NumberText("\\");
        Grid.SetColumn(slash, slashColumn);
        grid.Children.Add(slash);

        _quotient = CreateField(english ? "Answer (quotient)" : "Antwoord (quotiënt)", 0);
        _remainder = CreateField(english ? "Remainder" : "Rest", 1);
        _quotient.Header = english ? "Answer" : "Antwoord";
        _remainder.Header = english ? "Remainder" : "Rest";
        _quotient.KeyDown += (_, e) =>
        {
            if (e.Key == VirtualKey.Enter)
            {
                _remainder.Focus(FocusState.Programmatic);
                e.Handled = true;
            }
        };
        _remainder.KeyDown += (_, e) =>
        {
            if (e.Key == VirtualKey.Enter)
            {
                SubmitRequested?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
            }
        };

        var answers = new Grid { ColumnSpacing = 8, Width = 240, VerticalAlignment = VerticalAlignment.Top };
        answers.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        answers.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(_remainder, 1);
        answers.Children.Add(_quotient);
        answers.Children.Add(_remainder);

        // The first step ends at the first digit where the divisor fits; every
        // subsequent digit, including a zero quotient digit, gets its own step.
        var steps = new List<(int End, long Partial, long Product)>();
        long partial = 0;
        var started = false;
        for (var i = 0; i < digits.Length; i++)
        {
            partial = partial * 10 + (digits[i] - '0');
            if (!started && partial < divisor && i < digits.Length - 1)
            {
                continue;
            }

            started = true;
            var product = partial / divisor * divisor;
            steps.Add((i, partial, product));
            partial -= product;
        }

        var workFields = new List<TextBox>();
        for (var i = 0; i < steps.Count; i++)
        {
            var step = steps[i];
            var span = Math.Max(2, Math.Max(DigitCount(step.Partial), DigitCount(step.Product)));
            span = Math.Min(span, step.End + 1);
            var subtract =
                CreateField(english ? $"Step {i + 1}: subtract (optional)" : $"Stap {i + 1}: aftrekken (optioneel)",
                    workFields.Count + 2);
            AddWorkField(grid, subtract, step.End, span, digitWidth, true, _alignWholeNumbers);
            workFields.Add(subtract);

            var last = i == steps.Count - 1;
            var end = last ? step.End : steps[i + 1].End;
            var value = step.Partial - step.Product;
            if (!last)
            {
                value = value * 10 + (digits[end] - '0');
            }

            var nextSpan = Math.Min(end + 1, Math.Max(2, DigitCount(value)));
            var next = CreateField(last
                ? english ? $"Step {i + 1}: final remainder (optional)" : $"Stap {i + 1}: laatste rest (optioneel)"
                : english
                    ? $"Step {i + 1}: remainder and bring down (optional)"
                    : $"Stap {i + 1}: rest en naar beneden halen (optioneel)", workFields.Count + 2);
            AddWorkField(grid, next, end, nextSpan, digitWidth, false, _alignWholeNumbers);
            workFields.Add(next);
        }

        for (var i = 0; i < workFields.Count; i++)
        {
            var next = i + 1 < workFields.Count ? workFields[i + 1] : _quotient;
            workFields[i].AddHandler(KeyDownEvent, new KeyEventHandler((_, e) =>
            {
                if (e.Key == VirtualKey.Enter)
                {
                    next.Focus(FocusState.Programmatic);
                    e.Handled = true;
                }
            }), true);
        }

        var layout = new Grid { HorizontalAlignment = HorizontalAlignment.Left };
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        layout.Children.Add(grid);
        layout.Children.Add(answers);
        Grid.SetRow(answers, 1);
        answers.Margin = new Thickness(0, 8, 0, 0);

        var view = new Viewbox
        {
            Stretch = Stretch.Uniform,
            StretchDirection = StretchDirection.DownOnly,
            HorizontalAlignment = HorizontalAlignment.Left,
            Child = layout
        };
        Children.Add(view);
        SizeChanged += (_, e) =>
        {
            var diagramWidth = Math.Max(80, divisorText.Length * 15 + 18) + 15 + digits.Length * digitWidth;
            var wide = e.NewSize.Width >= diagramWidth + 252;
            Grid.SetRow(answers, wide ? 0 : 1);
            Grid.SetColumn(answers, wide ? 1 : 0);
            answers.Margin = wide ? new Thickness(12, 0, 0, 0) : new Thickness(0, 8, 0, 0);
        };
    }

    public string Answer => $"{_quotient.Text};{_remainder.Text}";
    public bool AlignWholeNumbers => _alignWholeNumbers.IsChecked == true;
    public event EventHandler? AlignmentChanged;
    public event EventHandler? SubmitRequested;

    /// <summary>
    /// Moves focus to the quotient field.
    /// </summary>
    public void FocusAnswer()
    {
        _quotient.Focus(FocusState.Programmatic);
    }

    private static int DigitCount(long value)
    {
        return value.ToString(CultureInfo.InvariantCulture).Length;
    }

    private static TextBlock NumberText(string text)
    {
        return new TextBlock
        {
            Text = text,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 24,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    private static TextBox CreateField(string name, int tabIndex)
    {
        var field = new TextBox
        {
            MinWidth = 0,
            MinHeight = 48,
            Padding = new Thickness(8, 8, 8, 8),
            FontFamily = new FontFamily("Consolas"),
            FontSize = 24,
            TextAlignment = TextAlignment.Right,
            TabIndex = tabIndex
        };
        AutomationProperties.SetName(field, name);
        field.InputScope = new InputScope();
        field.InputScope.Names.Add(new InputScopeName { NameValue = InputScopeNameValue.Number });
        return field;
    }

    private static void AddWorkField(Grid grid, TextBox field, int end, int span, double digitWidth, bool subtract,
        CheckBox alignWholeNumbers)
    {
        field.CharacterSpacing = (int)((digitWidth - 14.4) / 24 * 1000);
        // A multiline TextBox does not show the clear button, which would shift the digits.
        // Enter is handled even when the TextBox marks the key event as handled.
        field.AcceptsReturn = true;
        field.BeforeTextChanging += (_, e) =>
        {
            if (e.NewText.Contains('\r') || e.NewText.Contains('\n'))
            {
                e.Cancel = true;
            }
        };
        var overhang = (digitWidth - 14.4) / 2;
        field.Margin = new Thickness(-digitWidth, 0, -overhang, 0);
        var row = grid.RowDefinitions.Count;
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var startColumn = end + 2 - span;
        Grid.SetRow(field, row);
        Grid.SetColumn(field, startColumn);
        Grid.SetColumnSpan(field, span);
        grid.Children.Add(field);
        TextBlock? minus = null;
        Border? line = null;
        if (subtract)
        {
            minus = NumberText("−");
            minus.HorizontalAlignment = HorizontalAlignment.Right;
            minus.RenderTransform = new TranslateTransform { X = -digitWidth };
            Grid.SetRow(minus, row);
            Grid.SetColumn(minus, startColumn - 1);
            grid.Children.Add(minus);
            line = new Border { BorderThickness = new Thickness(0, 0, 0, 1) };
            line.SetBinding(Border.BorderBrushProperty, new Binding
            {
                Source = field,
                Path = new PropertyPath("Foreground")
            });
            Grid.SetRow(line, row);
            Grid.SetColumn(line, startColumn);
            Grid.SetColumnSpan(line, span);
            line.Margin = field.Margin;
            line.VerticalAlignment = VerticalAlignment.Bottom;
            line.IsHitTestVisible = false;
            grid.Children.Add(line);
        }

        void UpdateAlignment()
        {
            var digitColumns = grid.ColumnDefinitions.Count - 2;
            var expandedSpan = Math.Min(digitColumns, Math.Max(span, field.Text.Length));
            var expandedEnd = alignWholeNumbers.IsChecked == true
                ? digitColumns
                : Math.Min(digitColumns, startColumn + expandedSpan - 1);
            var expandedStart = expandedEnd - expandedSpan + 1;
            Grid.SetColumn(field, expandedStart);
            Grid.SetColumnSpan(field, expandedSpan);
            if (minus is not null && line is not null)
            {
                Grid.SetColumn(minus, expandedStart - 1);
                Grid.SetColumn(line, expandedStart);
                Grid.SetColumnSpan(line, expandedSpan);
            }
        }

        field.TextChanged += (_, _) => UpdateAlignment();
        alignWholeNumbers.Checked += (_, _) => UpdateAlignment();
        alignWholeNumbers.Unchecked += (_, _) => UpdateAlignment();
        UpdateAlignment();
    }
}
