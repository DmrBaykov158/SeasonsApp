using Microsoft.Maui.Controls;

namespace SeasonsApp;

public partial class AutoPage : ContentPage
{
    public AutoPage()
    {
        InitializeComponent();
    }

    private void OnSeasonChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!((RadioButton)sender).IsChecked)
            return;

        string season = ((RadioButton)sender).Content.ToString();
        ResultEntry.Text = GetMonths(season);

        // Включаем вкладку "Ручной расчёт" при первом выборе сезона
        var shell = Shell.Current as AppShell;
        shell?.SetManualTabEnabled(true);
    }

    // Метод для переключения состояния вкладки "Ручной расчёт"
    private void OnToggleManualTabClicked(object sender, EventArgs e)
    {
        var shell = Shell.Current as AppShell;
        if (shell == null) return;

        // Получаем текущее состояние вкладки через AppShell
        bool isEnabled = shell.ManualTab.IsEnabled; // 

        // Переключаем состояние
        shell.SetManualTabEnabled(!isEnabled);

        // Меняем текст кнопки
        ToggleManualTabButton.Text = isEnabled
            ? "Включить 'Ручной расчёт'"
            : "Выключить 'Ручной расчёт'";
    }

    private string GetMonths(string season) => season switch
    {
        "Весна" => "Март, Апрель, Май",
        "Лето" => "Июнь, Июль, Август",
        "Осень" => "Сентябрь, Октябрь, Ноябрь",
        "Зима" => "Декабрь, Январь, Февраль",
        _ => ""
    };
}