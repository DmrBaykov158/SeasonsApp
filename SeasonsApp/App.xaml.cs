namespace SeasonsApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Устанавливает начальную страницу приложения.
        MainPage = new AppShell();
    }
}