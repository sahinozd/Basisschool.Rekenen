using System.Globalization;
using System.Text.Json;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.System;
using Windows.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using Path = System.IO.Path;

namespace BasisschoolRekenen_WinUI;

public sealed partial class MainPage
{
    private const int QuestionsPerRound = 10;
    private readonly MediaPlayer _correctSound;
    private readonly MediaPlayer _incorrectSound;

    private readonly string _languagePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BasisschoolRekenen", "language.txt");

    private readonly string _progressPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BasisschoolRekenen", "progress.json");

    private readonly List<int> _selectedCoins = [];
    private readonly Queue<int> _tableFactors = new();
    private ClockAnswerPad? _clockPad;
    private int _completed;
    private int _correctFirstTime;
    private LongDivisionPad? _divisionPad;
    private bool _english;
    private Exercise? _exercise;
    private FractionAnswerPad? _fractionPad;
    private int _group;
    private bool _hintShown;
    private readonly bool _initialized;
    private readonly bool _languageCanSave = true;
    private int _level;
    private WrittenMultiplicationPad? _multiplicationPad;
    private Progress _progress = new();
    private ExerciseQuestion? _question;
    private string? _selectedClock;
    private int? _selectedCoin;
    private int? _selectedTable;
    private bool _tried;

    /// <summary>
    /// Creates the main page and loads the saved language and progress.
    /// </summary>
    public MainPage()
    {
        InitializeComponent();
        _correctSound = CreateFeedbackSound("correct.wav");
        _incorrectSound = CreateFeedbackSound("try-again.wav");
        string? languageError = null;
        try
        {
            var language = File.ReadAllText(_languagePath).Trim();
            if (language is not ("en" or "nl"))
            {
                throw new InvalidDataException("Invalid language setting.");
            }

            _english = language == "en";
        }
        catch (FileNotFoundException)
        {
        }
        catch (DirectoryNotFoundException)
        {
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            _languageCanSave = false;
            languageError = ex.Message;
        }

        LanguageBox.SelectedIndex = _english ? 1 : 0;
        ApplyLanguage();
        LoadProgress();
        for (var item = 3; item <= 8; item++)
        {
            GroupBox.Items.Add(item);
        }

        LevelBox.SelectedIndex = 0;
        GroupBox.SelectedIndex = 0;
        _initialized = true;
        UpdateProgressText();
        if (languageError is not null)
        {
            ShowStatus(L($"Taalkeuze kon niet worden geladen: {languageError}. Het bestand wordt niet overschreven.",
                    $"Language choice could not be loaded: {languageError}. The file will not be overwritten."),
                InfoBarSeverity.Warning);
        }
    }

    private string L(string dutch, string translated)
    {
        return _english ? translated : dutch;
    }

    private void LanguageBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_initialized || LanguageBox.SelectedIndex < 0)
        {
            return;
        }

        _english = LanguageBox.SelectedIndex == 1;
        ApplyLanguage();
        GroupBox_SelectionChanged(GroupBox, e);
        UpdateProgressText();
        if (!_progress.CanSave)
        {
            ShowStatus(
                L("Voortgang kon niet worden geladen. Er wordt niets overschreven.",
                    "Progress could not be loaded. The file will not be overwritten."), InfoBarSeverity.Error);
        }

        if (!_languageCanSave)
        {
            ShowStatus(L("De eerdere taalkeuze kon niet worden gelezen en wordt niet overschreven.",
                    "The previous language choice could not be read and will not be overwritten."),
                InfoBarSeverity.Warning);
            return;
        }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_languagePath)!);
            File.WriteAllText(_languagePath, _english ? "en" : "nl");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowStatus(L("De taalkeuze kon niet worden opgeslagen.", "The language choice could not be saved."),
                InfoBarSeverity.Warning);
        }
    }

    private void ApplyLanguage()
    {
        Language = _english ? "en-US" : "nl-NL";
        MainWindow.Instance?.SetLanguage(_english);
        SoundToggle.Header = L("Geluid", "Sound");
        SoundToggle.OnContent = L("Aan", "On");
        SoundToggle.OffContent = L("Uit", "Off");
        BrandText.Text = L("REKENAVONTUUR", "MATHS ADVENTURE");
        HeroText.Text = L("Klaar voor de volgende uitdaging?", "Ready for your next challenge?");
        HeroSubtitle.Text = L("Elke stap telt. Kies een onderwerp en ontdek wat je al kunt.",
            "Every step counts. Pick a topic and see what you can do.");
        SetupTitle.Text = L("Kies wat je wilt oefenen", "Choose what to practise");
        SetupSubtitle.Text = L("Begin op jouw niveau, je kunt altijd wisselen.",
            "Start at your level, you can always change it.");
        ChooseText.Text = L("Stel je oefening in", "Set up your practice");
        GroupBox.Header = L("Groep", "Group");
        LevelBox.Header = L("Stap", "Step");
        var levelIndex = LevelBox.SelectedIndex;
        LevelBox.Items.Clear();
        for (var i = 1; i <= 3; i++)
        {
            LevelBox.Items.Add(L($"Stap {i}", $"Step {i}"));
        }

        LevelBox.SelectedIndex = levelIndex < 0 ? 0 : levelIndex;
        CategoryBox.Header = L("Onderwerp", "Topic");
        AutomationProperties.SetName(ActivityGrid, L("Kies een oefening", "Choose an exercise"));
        TableTitle.Text = L("✕  Welke tafel kies jij?", "✕  Which table will you choose?");
        TableSubtitle.Text = L("Oefen alle sommen van één tafel, van 1 tot en met 10.",
            "Practise one multiplication table from 1 through 10.");
        TableBox.Header = L("Tafel", "Table");
        StartTableButton.Content = L("Begin met de tafel", "Start the table");
        TableBackButton.Content = PracticeBackButton.Content = L("Terug", "Back");
        MissionLabel.Text = L("JOUW OPGAVE", "YOUR QUESTION");
        AutomationProperties.SetName(ClockCanvas, L("Analoge klok", "Analogue clock"));
        ScratchBox.Header = L("Kladblok (mag, hoeft niet)", "Scratchpad (optional)");
        AnswerBox.Header = L("Jouw antwoord", "Your answer");
        AnswerBox.PlaceholderText = L("Typ hier je antwoord", "Type your answer here");
        ClearCoinsButton.Content = L("Munten wissen", "Clear coins");
        CheckButton.Content = L("Controleer", "Check");
        HintButton.Content = L("Geef me een tip", "Give me a hint");
        GuideButton.Content = L("ⓘ  Zo werkt het", "ⓘ  How it works");
        ResultTitle.Text = L("Wat heb jij goed geoefend!", "Great practice!");
        NewAdventureLabel.Text = L("Kies een nieuw avontuur", "Choose a new adventure");
    }

    private void GroupBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GroupBox.SelectedItem is not int selectedGroup || CategoryBox is null || ActivityGrid is null)
        {
            return;
        }

        CategoryBox.ItemsSource = new[] { L("Alles", "All") }
            .Concat(Exercises.ForGroup(selectedGroup, _english).Select(item => item.Category).Distinct())
            .ToArray();
        CategoryBox.SelectedIndex = 0;
        RefreshActivities();
    }

    private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RefreshActivities();
    }

    private void RefreshActivities()
    {
        if (GroupBox?.SelectedItem is not int selectedGroup || ActivityGrid is null)
        {
            return;
        }

        var category = CategoryBox?.SelectedItem as string;
        ActivityGrid.ItemsSource = Exercises.ForGroup(selectedGroup, _english)
            .Where(item => category is null || category == L("Alles", "All") || item.Category == category).ToArray();
    }

    private void Activity_Click(object sender, RoutedEventArgs e)
    {
        if (GroupBox.SelectedItem is not int selectedGroup || sender is not Button { DataContext: Exercise selected } ||
            LevelBox.SelectedIndex < 0)
        {
            return;
        }

        _exercise = selected;
        _group = selectedGroup;
        _level = LevelBox.SelectedIndex + 1;
        _selectedTable = null;
        if (selected.Kind == ExerciseKind.Tables)
        {
            TableBox.ItemsSource = Enumerable.Range(1, _group == 4 ? 10 : 20).ToArray();
            TableBox.SelectedIndex = 0;
            SetupPanel.Visibility = Visibility.Collapsed;
            TablePanel.Visibility = Visibility.Visible;
            HeroPanel.Visibility = Visibility.Collapsed;
            SetBackground(selected.Kind);
            PageScrollViewer.ChangeView(null, 0, null, true);
            return;
        }

        StartRound();
    }

    private void StartTable_Click(object sender, RoutedEventArgs e)
    {
        if (TableBox.SelectedItem is not int table)
        {
            return;
        }

        _selectedTable = table;
        var factors = Enumerable.Range(1, 10).ToArray();
        Random.Shared.Shuffle(factors);
        _tableFactors.Clear();
        foreach (var factor in factors)
        {
            _tableFactors.Enqueue(factor);
        }

        StartRound();
    }

    private void StartRound()
    {
        _completed = 0;
        _correctFirstTime = 0;
        GuidePanel.Visibility = Visibility.Collapsed;
        PracticeTitle.Text = _selectedTable.HasValue
            ? L($"✕  Tafel van {_selectedTable}  ·  groep {_group}", $"✕  Table of {_selectedTable}  ·  group {_group}")
            : L($"{_exercise!.Icon}  {_exercise.Name}  ·  groep {_group}",
                $"{_exercise!.Icon}  {_exercise.Name}  ·  group {_group}");
        SetupPanel.Visibility = Visibility.Collapsed;
        TablePanel.Visibility = Visibility.Collapsed;
        ResultPanel.Visibility = Visibility.Collapsed;
        PracticePanel.Visibility = Visibility.Visible;
        HeroPanel.Visibility = Visibility.Collapsed;
        SetBackground(_exercise!.Kind);
        NextQuestion();
    }

    private void NextQuestion()
    {
        _question = Exercises.Create(_group, _level, _exercise!, table: _selectedTable,
            factor: _selectedTable.HasValue ? _tableFactors.Dequeue() : null, english: _english);
        _tried = false;
        _hintShown = false;
        _selectedCoins.Clear();
        _selectedClock = null;
        _selectedCoin = null;
        QuestionText.Text = _question.Prompt;
        InstructionText.Text = _question.Instruction;
        var guide = ExerciseGuides.For(_exercise!.Kind, _english);
        GuideTitle.Text = L($"Uitleg: {_exercise.Name} · groep {_group} · stap {_level}",
            $"How it works: {_exercise.Name} · group {_group} · step {_level}");
        GuideText.Text = guide.Text;
        GuideHint.Text = L($"Tip bij jouw opgave: {_question.Hint}", $"A tip for your question: {_question.Hint}");
        GuideLink.Visibility = guide.Link is null ? Visibility.Collapsed : Visibility.Visible;
        GuideLink.NavigateUri = guide.Link is null ? null : new Uri(guide.Link);
        GuideLink.Content = L("Meer bekijken op de website ↗", "See more on the website ↗");
        RoundText.Text = L($"Missie {_completed + 1} van {QuestionsPerRound}  ·  stap {_level}",
            $"Mission {_completed + 1} of {QuestionsPerRound}  ·  step {_level}");
        RoundProgress.Value = _completed;
        FeedbackText.Text = "";
        HintText.Text = "";
        HintButton.Content = L("Geef me een tip", "Give me a hint");
        HintButton.IsEnabled = true;
        AnswerBox.Text = "";
        ScratchBox.Text = "";
        WorkLayout.Text = _question.WorkLayout ?? "";
        var longDivision = _exercise?.Kind == ExerciseKind.LongDivision && _question.Answer is RemainderAnswer;
        var writtenMultiplication = _exercise?.Kind == ExerciseKind.WrittenMultiply && _question.Operands is not null;
        WorkLayout.Visibility = _question.WorkLayout is null || longDivision || writtenMultiplication
            ? Visibility.Collapsed
            : Visibility.Visible;
        ScratchBox.Visibility = _question.WorkLayout is null || longDivision || writtenMultiplication
            ? Visibility.Collapsed
            : Visibility.Visible;
        _divisionPad = null;
        _fractionPad = null;
        _multiplicationPad = null;
        _clockPad = null;
        DivisionWork.Content = null;
        FractionWork.Content = null;
        MultiplicationWork.Content = null;
        ClockAnswerWork.Content = null;
        DivisionWork.Visibility = longDivision ? Visibility.Visible : Visibility.Collapsed;
        MultiplicationWork.Visibility = writtenMultiplication ? Visibility.Visible : Visibility.Collapsed;
        if (_exercise?.Kind == ExerciseKind.Clock &&
            _question.ClockHour.HasValue && _question.ClockMinute.HasValue)
        {
            ClockAnswerWork.Visibility = Visibility.Visible;
            _clockPad = new ClockAnswerPad(_question.ClockHour.Value, _question.ClockMinute.Value, _english);
            _clockPad.SubmitRequested += (_, _) => CheckAnswer();
            ClockAnswerWork.Content = _clockPad;
            InstructionText.Text = L("Vul de vakjes in of typ de tijd hieronder.",
                "Fill in the boxes or type the time below.");
        }
        else
        {
            ClockAnswerWork.Visibility = Visibility.Collapsed;
        }

        var fraction = _question.Answer is FractionAnswer or DenominatorAnswer or CommonDenominatorAnswer;
        FractionWork.Visibility = fraction ? Visibility.Visible : Visibility.Collapsed;
        if (fraction)
        {
            var allowWhole = _exercise?.Kind is not (ExerciseKind.MixedToFraction or ExerciseKind.WholeToFraction);
            _fractionPad = new FractionAnswerPad(_english, _question.Answer is CommonDenominatorAnswer, allowWhole);
            _fractionPad.SubmitRequested += (_, _) => CheckAnswer();
            FractionWork.Content = _fractionPad;
        }

        if (longDivision)
        {
            var division = _question.Operands ?? throw new InvalidOperationException("Long division requires operands.");
            _divisionPad = new LongDivisionPad(division.Left, division.Right, _english);
            _divisionPad.SubmitRequested += (_, _) => CheckAnswer();
            DivisionWork.Content = _divisionPad;
        }

        if (writtenMultiplication && _question.Operands is { } multiplication)
        {
            _multiplicationPad = new WrittenMultiplicationPad(multiplication.Left, multiplication.Right, _english);
            _multiplicationPad.SubmitRequested += (_, _) => CheckAnswer();
            MultiplicationWork.Content = _multiplicationPad;
        }

        AnswerBox.Visibility = _question.PaymentOptions is null && _question.ClockChoices is null &&
                               _question.CoinChoices is null && _question.SelectionOptions is null && !longDivision &&
                               !fraction &&
                               !writtenMultiplication
            ? Visibility.Visible
            : Visibility.Collapsed;
        PaymentPanel.Visibility = _question.PaymentOptions is null ? Visibility.Collapsed : Visibility.Visible;
        ClockChoicePanel.Visibility = _question.ClockChoices is null ? Visibility.Collapsed : Visibility.Visible;
        CoinChoicePanel.Visibility = _question.CoinChoices is null ? Visibility.Collapsed : Visibility.Visible;
        DrawClock(_question.ClockHour, _question.ClockMinute);
        DrawCoins(_question.Coins);
        DrawPaymentOptions(_question.PaymentOptions);
        DrawClockChoices(_question.ClockChoices);
        DrawCoinChoices(_question.CoinChoices);
        DrawSelectionOptions(_question.SelectionOptions);
        PageScrollViewer.ChangeView(null, 0, null, true);
        if (PageScrollViewer.ActualHeight >= 550)
        {
            if (_divisionPad is not null)
            {
                _divisionPad.FocusAnswer();
            }
            else if (_fractionPad is not null)
            {
                _fractionPad.FocusAnswer();
            }
            else if (_question.PaymentOptions is null && _question.ClockChoices is null &&
                     _question.CoinChoices is null && _question.SelectionOptions is null && _multiplicationPad is null)
            {
                AnswerBox.Focus(FocusState.Programmatic);
            }
        }
    }

    private void AnswerBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            CheckAnswer();
            e.Handled = true;
        }
    }

    private void Guide_Click(object sender, RoutedEventArgs e)
    {
        GuidePanel.Visibility = GuidePanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
    }

    private void Check_Click(object sender, RoutedEventArgs e)
    {
        CheckAnswer();
    }

    private void CheckAnswer()
    {
        if (_question is null)
        {
            return;
        }

        var input = _divisionPad is not null ? _divisionPad.Answer :
            _fractionPad is not null ? _fractionPad.Answer :
            _multiplicationPad is not null ? _multiplicationPad.Answer :
            _clockPad is not null && string.IsNullOrWhiteSpace(AnswerBox.Text) ? _clockPad.Answer :
            _question.SelectionOptions is not null ? string.Join(";", SelectionGrid.Items.OfType<CheckBox>()
                .Where(box => box.IsChecked == true).Select(box => (string)box.Tag)) :
            _question.PaymentOptions is not null ? string.Join(";", _selectedCoins) :
            _question.CoinChoices is not null ? _selectedCoin.HasValue
                ? (_selectedCoin.Value / 100m).ToString(CultureInfo.InvariantCulture)
                : "" :
            _question.ClockChoices is not null ? _selectedClock ?? "" : AnswerBox.Text;
        var result = _question.Answer.Check(input);
        if (result == AnswerResult.Invalid)
        {
            FeedbackText.Text = L("Kijk nog even hoe je het antwoord kunt invullen.",
                "Check how to enter your answer.");
            return;
        }

        if (result == AnswerResult.Incorrect)
        {
            _tried = true;
            PlayFeedbackSound(_incorrectSound);
            FeedbackText.Foreground = Brush(139, 86, 20);
            FeedbackText.Text = L("Bijna! Probeer het nog eens. Een tip kan je helpen.",
                "Almost! Try again. A hint might help.");
            return;
        }

        PlayFeedbackSound(_correctSound);
        if (!_tried)
        {
            _correctFirstTime++;
        }

        _completed++;
        if (_completed < QuestionsPerRound)
        {
            NextQuestion();
            FeedbackText.Foreground = Brush(30, 104, 70);
            FeedbackText.Text = L("Goed gedaan! Op naar de volgende missie.", "Well done! On to the next mission.");
            return;
        }

        var stars = _correctFirstTime >= 9 ? 3 : _correctFirstTime >= 6 ? 2 : 1;
        _progress.CompletedRounds++;
        _progress.CorrectFirstTime += _correctFirstTime;
        _progress.Stars += stars;
        SaveProgress();
        UpdateProgressText();
        _question = null;
        PracticePanel.Visibility = Visibility.Collapsed;
        ResultPanel.Visibility = Visibility.Visible;
        ResultStars.Text = new string('★', stars) + new string('☆', 3 - stars);
        ResultText.Text = L(
            $"Je hebt {QuestionsPerRound} opdrachten opgelost en {stars} {(stars == 1 ? "ster" : "sterren")} verdiend!\n{_correctFirstTime} opdrachten gingen in één keer goed. Oefenen maakt je sterker.",
            $"You solved {QuestionsPerRound} exercises and earned {stars} {(stars == 1 ? "star" : "stars")}!\nYou got {_correctFirstTime} right on the first try. Practice makes you stronger.");
        if (_progress.CompletedRounds is 1 or 5 or 20)
        {
            ResultText.Text += L("\nJe hebt ook een nieuw oefeninsigne verdiend!",
                "\nYou also earned a new practice badge!");
        }
    }

    private void Hint_Click(object sender, RoutedEventArgs e)
    {
        if (_question is null)
        {
            return;
        }

        if (!_hintShown)
        {
            HintText.Text = $"💡  {_question.Hint}";
            HintButton.Content = L("Laat antwoord zien", "Show answer");
            _hintShown = true;
            return;
        }

        _tried = true;
        string answer;
        if (_question.Answer is PaymentAnswer payment)
        {
            answer = string.Join(" + ",
                payment.Example.Split(';').Select(piece => CoinLabel(int.Parse(piece, CultureInfo.InvariantCulture))));
        }
        else if (_question.Answer is SelectionAnswer selection && _question.SelectionOptions is not null)
        {
            answer = string.Join(", ",
                _question.SelectionOptions.Where(option => selection.CorrectValues.Contains(option.Value))
                    .Select(option => option.Label));
        }
        else if (_question.ClockChoices is not null)
        {
            answer = L(
                $"klok {_question.ClockChoices.ToList().FindIndex(choice => choice.Value == _question.Answer.Example) + 1}",
                $"clock {_question.ClockChoices.ToList().FindIndex(choice => choice.Value == _question.Answer.Example) + 1}");
        }
        else
        {
            answer = _question.Answer.ExampleFor(_english);
        }

        HintText.Text = L(
            $"💡  {_question.Hint}\nEen antwoord is: {answer}. Probeer het zelf te kiezen of in te vullen.",
            $"💡  {_question.Hint}\nOne answer is: {answer}. Try choosing or entering it yourself.");
        HintButton.IsEnabled = false;
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        ShowHome();
    }

    private void Home_Click(object sender, RoutedEventArgs e)
    {
        ShowHome();
    }

    private void ShowHome()
    {
        _question = null;
        PracticePanel.Visibility = Visibility.Collapsed;
        ResultPanel.Visibility = Visibility.Collapsed;
        TablePanel.Visibility = Visibility.Collapsed;
        SetupPanel.Visibility = Visibility.Visible;
        HeroPanel.Visibility = Visibility.Visible;
        BackgroundImage.Source = new BitmapImage(new Uri("ms-appx:///Assets/Backgrounds/PanoramaBackground-HD.jpg"));
        PageScrollViewer.ChangeView(null, 0, null, true);
    }

    private void SetBackground(ExerciseKind kind)
    {
        var image = kind switch
        {
            ExerciseKind.Clock or ExerciseKind.DigitalClock => "Clocks-HD.jpg",
            ExerciseKind.Calendar => "CalendarBg-HD.jpg",
            ExerciseKind.CoinValue or ExerciseKind.CoinTotal or ExerciseKind.Pay => "EuroBg-HD.jpg",
            ExerciseKind.Weight => "GewichtBg-HD.jpg",
            ExerciseKind.Length => "LengteBg-HD.jpg",
            _ => "ChalkboardMath-HD.jpg"
        };
        BackgroundImage.Source = new BitmapImage(new Uri($"ms-appx:///Assets/Backgrounds/{image}"));
    }

    private void DrawClock(int? hour, int? minute)
    {
        ClockCanvas.Children.Clear();
        ClockViewbox.Visibility = hour.HasValue && minute.HasValue ? Visibility.Visible : Visibility.Collapsed;
        if (!hour.HasValue || !minute.HasValue)
        {
            return;
        }

        RenderClock(ClockCanvas, hour.Value, minute.Value);
    }

    private void RenderClock(Canvas canvas, int hour, int minute)
    {
        var face = new Ellipse
        {
            Width = 214, Height = 214, Fill = Brush(255, 249, 235),
            Stroke = Brush(83, 60, 151), StrokeThickness = 5
        };
        Canvas.SetLeft(face, 3);
        Canvas.SetTop(face, 3);
        canvas.Children.Add(face);
        for (var i = 0; i < 60; i++)
        {
            var angle = i * Math.PI / 30;
            double inner = i % 5 == 0 ? 93 : 97;
            canvas.Children.Add(new Line
            {
                X1 = 110 + inner * Math.Sin(angle), Y1 = 110 - inner * Math.Cos(angle),
                X2 = 110 + 102 * Math.Sin(angle), Y2 = 110 - 102 * Math.Cos(angle),
                Stroke = Brush(83, 60, 151), StrokeThickness = i % 5 == 0 ? 2 : 1
            });
        }

        for (var i = 1; i <= 12; i++)
        {
            var angle = i * Math.PI / 6;
            var label = new TextBlock
            {
                Text = i.ToString(CultureInfo.InvariantCulture), FontSize = 17,
                FontWeight = FontWeights.Bold, Foreground = Brush(43, 36, 82),
                Width = 30, TextAlignment = TextAlignment.Center
            };
            Canvas.SetLeft(label, 110 + 82 * Math.Sin(angle) - 15);
            Canvas.SetTop(label, 110 - 82 * Math.Cos(angle) - 12);
            canvas.Children.Add(label);
        }

        AddHand(canvas, (hour % 12 + minute / 60.0) * Math.PI / 6, 48, 7);
        AddHand(canvas, minute * Math.PI / 30, 70, 4);
        var center = new Ellipse { Width = 12, Height = 12, Fill = Brush(83, 60, 151) };
        Canvas.SetLeft(center, 104);
        Canvas.SetTop(center, 104);
        canvas.Children.Add(center);
        AutomationProperties.SetName(canvas, ClockDescription(hour, minute));
    }

    private string ClockDescription(int hour, int minute)
    {
        var nextHour = hour == 12 ? 1 : hour + 1;
        var hourDescription = minute == 0
            ? L($"op de {hour}", $"at {hour}")
            : L($"tussen {hour} en {nextHour}", $"between {hour} and {nextHour}");
        var minuteNumber = minute == 0 ? 12 : minute / 5;
        if (minute % 5 != 0)
        {
            var previous = minute / 5 == 0 ? 12 : minute / 5;
            var ticks = minute % 5;
            return L(
                $"De korte wijzer staat {hourDescription}; de lange wijzer staat {ticks} {(ticks == 1 ? "minuutstreepje" : "minuutstreepjes")} na de {previous}.",
                $"The short hand is {hourDescription}; the long hand is {ticks} minute {(ticks == 1 ? "mark" : "marks")} past {previous}.");
        }

        return L($"De korte wijzer staat {hourDescription}; de lange wijzer wijst naar {minuteNumber}.",
            $"The short hand is {hourDescription}; the long hand points to {minuteNumber}.");
    }

    private static void AddHand(Canvas canvas, double angle, double length, double thickness)
    {
        canvas.Children.Add(new Line
        {
            X1 = 110, Y1 = 110, X2 = 110 + length * Math.Sin(angle), Y2 = 110 - length * Math.Cos(angle),
            Stroke = Brush(43, 36, 82), StrokeThickness = thickness,
            StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round
        });
    }

    private void DrawClockChoices(IReadOnlyList<ClockChoice>? choices)
    {
        ClockChoiceGrid.Items.Clear();
        if (choices is null)
        {
            return;
        }

        for (var i = 0; i < choices.Count; i++)
        {
            var choice = choices[i];
            var canvas = new Canvas { Width = 220, Height = 220 };
            RenderClock(canvas, choice.Hour, choice.Minute);
            var content = new StackPanel { Spacing = 3 };
            content.Children.Add(new Viewbox { Width = 100, Height = 100, Child = canvas });
            content.Children.Add(new TextBlock
                { Text = L($"Klok {i + 1}", $"Clock {i + 1}"), HorizontalAlignment = HorizontalAlignment.Center });
            var button = new Button { Content = content, Tag = choice.Value, Margin = new Thickness(0, 0, 8, 8) };
            AutomationProperties.SetName(button,
                L($"Klok {i + 1}. {ClockDescription(choice.Hour, choice.Minute)}",
                    $"Clock {i + 1}. {ClockDescription(choice.Hour, choice.Minute)}"));
            button.Click += ClockChoice_Click;
            ClockChoiceGrid.Items.Add(button);
        }

        ClockChoiceText.Text = L("Kies een klok.", "Choose a clock.");
    }

    private void ClockChoice_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string value } selected)
        {
            return;
        }

        _selectedClock = value;
        foreach (var button in ClockChoiceGrid.Items.OfType<Button>())
        {
            button.BorderThickness = new Thickness(button == selected ? 3 : 1);
            button.BorderBrush = button == selected ? Brush(73, 51, 167) : Brush(210, 204, 230);
        }

        var number = ClockChoiceGrid.Items.IndexOf(selected) + 1;
        ClockChoiceText.Text = L($"Je koos klok {number}.", $"You chose clock {number}.");
    }

    private void DrawCoins(IReadOnlyList<int>? coins)
    {
        CoinDisplay.Items.Clear();
        CoinDisplay.Visibility = coins is null ? Visibility.Collapsed : Visibility.Visible;
        if (coins is null)
        {
            return;
        }

        foreach (var coin in coins)
        {
            var badge = new Border
            {
                Width = 112, Height = 76,
                Margin = new Thickness(0, 0, 8, 8),
                Child = MoneyImage(coin)
            };
            AutomationProperties.SetName(badge, CoinLabel(coin));
            CoinDisplay.Items.Add(badge);
        }
    }

    private static Image MoneyImage(int cents)
    {
        return new Image
        {
            Source = new BitmapImage(new Uri($"ms-appx:///Assets/Geld/cent-{cents}.png")),
            Width = cents >= 500 ? 100 : 70,
            Height = 68,
            Stretch = Stretch.Uniform,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
    }

    private void DrawCoinChoices(IReadOnlyList<int>? choices)
    {
        CoinChoiceGrid.Items.Clear();
        if (choices is null)
        {
            return;
        }

        foreach (var coin in choices)
        {
            var button = new Button
            {
                Content = MoneyImage(coin), Tag = coin, Width = 120, Height = 84,
                Padding = new Thickness(4), Margin = new Thickness(0, 0, 8, 8)
            };
            AutomationProperties.SetName(button, CoinLabel(coin));
            button.Click += CoinChoice_Click;
            CoinChoiceGrid.Items.Add(button);
        }

        CoinChoiceText.Text = L("Kies een munt of biljet.", "Choose a coin or note.");
    }

    private void DrawSelectionOptions(IReadOnlyList<SelectionOption>? options)
    {
        SelectionGrid.Items.Clear();
        SelectionGrid.Visibility = options is null ? Visibility.Collapsed : Visibility.Visible;
        if (options is null)
        {
            return;
        }

        foreach (var option in options)
        {
            SelectionGrid.Items.Add(new CheckBox
            {
                Content = option.Label, Tag = option.Value, MinWidth = 120,
                Margin = new Thickness(0, 0, 8, 8)
            });
        }
    }

    private void CoinChoice_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: int coin } selected)
        {
            return;
        }

        _selectedCoin = coin;
        foreach (var button in CoinChoiceGrid.Items.OfType<Button>())
        {
            button.BorderThickness = new Thickness(button == selected ? 3 : 1);
            button.BorderBrush = button == selected ? Brush(73, 51, 167) : Brush(210, 204, 230);
        }

        CoinChoiceText.Text = L($"Je koos {CoinLabel(coin)}.", $"You chose {CoinLabel(coin)}.");
    }

    private void DrawPaymentOptions(IReadOnlyList<int>? options)
    {
        PaymentGrid.Items.Clear();
        if (options is null)
        {
            return;
        }

        for (var i = 0; i < options.Count; i++)
        {
            var button = new Button
            {
                Content = MoneyImage(options[i]), Tag = options[i], Width = 120, Height = 84,
                Padding = new Thickness(4), Margin = new Thickness(0, 0, 6, 6)
            };
            AutomationProperties.SetName(button, CoinLabel(options[i]));
            button.Click += Coin_Click;
            PaymentGrid.Items.Add(button);
        }

        UpdatePaymentText();
    }

    private void Coin_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: int coin })
        {
            _selectedCoins.Add(coin);
            UpdatePaymentText();
        }
    }

    private void ClearCoins_Click(object sender, RoutedEventArgs e)
    {
        _selectedCoins.Clear();
        UpdatePaymentText();
    }

    private void UpdatePaymentText()
    {
        var coins = _selectedCoins.Count == 0
            ? L("nog geen", "none yet")
            : string.Join(", ", _selectedCoins.Select(CoinLabel));
        var total = (_selectedCoins.Sum() / 100m).ToString("0.00",
            CultureInfo.GetCultureInfo(_english ? "en-US" : "nl-NL"));
        PaymentText.Text = L($"Gekozen: {coins}  •  samen € {total}", $"Selected: {coins}  •  total € {total}");
        SelectedPaymentGrid.Items.Clear();
        for (var i = 0; i < _selectedCoins.Count; i++)
        {
            var coin = _selectedCoins[i];
            var button = new Button
            {
                Content = MoneyImage(coin), Tag = i, Width = 120, Height = 84,
                Padding = new Thickness(4), Margin = new Thickness(0, 0, 6, 6)
            };
            AutomationProperties.SetName(button, L($"Verwijder {CoinLabel(coin)}", $"Remove {CoinLabel(coin)}"));
            button.Click += RemoveCoin_Click;
            SelectedPaymentGrid.Items.Add(button);
        }
    }

    private void RemoveCoin_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: int index } && index >= 0 && index < _selectedCoins.Count)
        {
            _selectedCoins.RemoveAt(index);
            UpdatePaymentText();
        }
    }

    private static string CoinLabel(int cents)
    {
        return cents >= 100 ? $"€ {cents / 100}" : $"{cents} ct";
    }

    private static SolidColorBrush Brush(byte r, byte g, byte b)
    {
        return new SolidColorBrush(Color.FromArgb(255, r, g, b));
    }

    private MediaPlayer CreateFeedbackSound(string file)
    {
        var player = new MediaPlayer
        {
            AutoPlay = false,
            Volume = 0.25
        };
        player.MediaFailed += (_, args) => DispatcherQueue.TryEnqueue(() =>
        {
            SoundToggle.IsOn = false;
            SoundToggle.IsEnabled = false;
            ShowStatus(
                L($"Het geluid kon niet worden afgespeeld: {args.ErrorMessage}",
                    $"Sound could not be played: {args.ErrorMessage}"), InfoBarSeverity.Warning);
        });
        player.Source =
            MediaSource.CreateFromUri(new Uri(Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", file)));
        return player;
    }

    private void PlayFeedbackSound(MediaPlayer player)
    {
        if (!SoundToggle.IsOn)
        {
            return;
        }

        player.Pause();
        player.PlaybackSession.Position = TimeSpan.Zero;
        player.Play();
    }

    private void LoadProgress()
    {
        try
        {
            _progress = ProgressStore.Load(_progressPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            ShowStatus(
                L($"Voortgang kon niet worden geladen: {ex.Message}. Er wordt niets overschreven.",
                    "Progress could not be loaded. The file will not be overwritten."), InfoBarSeverity.Error);
            _progress.CanSave = false;
        }
    }

    private void SaveProgress()
    {
        if (!_progress.CanSave)
        {
            ShowStatus(
                L("Voortgang is niet opgeslagen omdat het eerdere bestand niet kon worden geladen.",
                    "Progress was not saved because the existing file could not be loaded."), InfoBarSeverity.Error);
            return;
        }

        try
        {
            ProgressStore.Save(_progressPath, _progress);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowStatus(L($"Voortgang kon niet worden opgeslagen: {ex.Message}", "Progress could not be saved."),
                InfoBarSeverity.Error);
        }
    }

    private void UpdateProgressText()
    {
        StarsText.Text = L($"★ {_progress.Stars} {(_progress.Stars == 1 ? "ster" : "sterren")}",
            $"★ {_progress.Stars} {(_progress.Stars == 1 ? "star" : "stars")}");
        var badges = (_progress.CompletedRounds >= 1 ? 1 : 0) +
                     (_progress.CompletedRounds >= 5 ? 1 : 0) +
                     (_progress.CompletedRounds >= 20 ? 1 : 0);
        BadgeText.Text = L($"🏅  Oefeninsignes: {badges} van 3  ·  Verdien ze na 1, 5 en 20 avonturen.",
            $"🏅  Practice badges: {badges} of 3  ·  Earn them after 1, 5 and 20 adventures.");
        ProgressText.Text =
            L(
                $"Al {_progress.CompletedRounds} avonturen afgerond  ·  {_progress.CorrectFirstTime} opdrachten in één keer goed",
                $"{_progress.CompletedRounds} adventures completed  ·  {_progress.CorrectFirstTime} exercises correct on the first try");
    }

    private void ShowStatus(string message, InfoBarSeverity severity)
    {
        StatusBar.Message = message;
        StatusBar.Severity = severity;
        StatusBar.IsOpen = true;
    }
}
