namespace SeasonsApp;
public partial class ManualPage : ContentPage
{

    public ManualPage()
    {
        InitializeComponent();

        // При любом изменении выбора радиокнопки — очищаем поле результата
        // Это нужно чтобы старый ответ не оставался если пользователь поменял выбор
        SpringRb.CheckedChanged += (_, _) => ResultEntry.Text = "";
        SummerRb.CheckedChanged += (_, _) => ResultEntry.Text = "";
        AutumnRb.CheckedChanged += (_, _) => ResultEntry.Text = "";
        WinterRb.CheckedChanged += (_, _) => ResultEntry.Text = "";
    }

    // Метод который вызывается при нажатии кнопки Рассчитать
    private void OnCalculateClicked(object sender, EventArgs e)
    {
        // Переменная для хранения выбранного времени года
        string? season = null;

        // Проверяем какая радиокнопка выбрана и запоминаем название сезона
        if (SpringRb.IsChecked) season = "Весна";
        else if (SummerRb.IsChecked) season = "Лето";
        else if (AutumnRb.IsChecked) season = "Осень";
        else if (WinterRb.IsChecked) season = "Зима";

        // Если какой-то сезон выбран  показываем месяцы иначе просим выбрать
        ResultEntry.Text = season != null
            ? GetMonths(season)               // получить месяцы по сезону
            : "Выберите сезон";               // сообщение если ничего не выбрано
    }

    // Вспомогательный метод по названию сезона возвращает строку с месяцами
    private string GetMonths(string season) => season switch
    {
        "Весна" => "Март, Апрель, Май",
        "Лето" => "Июнь, Июль, Август",
        "Осень" => "Сентябрь, Октябрь, Ноябрь",
        "Зима" => "Декабрь, Январь, Февраль",
        // Если вдруг пришёл неизвестный сезон — возвращаем пустую строку
        _ => ""
    };
}