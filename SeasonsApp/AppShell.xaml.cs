using Microsoft.Maui.Controls;

namespace SeasonsApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Включает или выключает вкладку "Ручной расчёт"
    /// </summary>
    public void SetManualTabEnabled(bool enabled)
    {
        ManualTab.IsEnabled = enabled;
    }

    /// <summary>
    /// Включает или выключает вкладку "Автоматический расчёт"
    /// </summary>
    public void SetAutoTabEnabled(bool enabled)
    {
        AutoTab.IsEnabled = enabled;
    }
}