// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace BasisschoolRekenen_WinUI;

/// <summary>
///     The application window. This hosts a Frame that displays pages. Add your
///     UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
///     can use Page features such as navigation events and the Loaded lifecycle.
/// </summary>
public sealed partial class MainWindow
{
    /// <summary>
    /// Creates the main window and opens the game page.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();
        Instance = this;

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico"));

        // Navigate the root frame to the main page on startup.
        RootFrame.Navigate(typeof(MainPage));
    }

    public static MainWindow? Instance { get; private set; }

    /// <summary>
    /// Updates the window title for the selected language.
    /// </summary>
    /// <param name="english">Whether to use the English title instead of the Dutch title.</param>
    public void SetLanguage(bool english)
    {
        Title = english ? "Primary School Maths" : "Basisschool Rekenen";
        AppTitleBar.Title = Title;
    }
}
