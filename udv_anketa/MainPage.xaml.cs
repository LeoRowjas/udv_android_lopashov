using System.Text;

namespace udv_anketa;

public partial class MainPage : ContentPage
{
    static readonly DateTime DefaultVisitDate = new(2026, 10, 10);
    const double DefaultRating = 5;
    const double DefaultVisits = 1;

    readonly RadioButton[] _timeRadios;

    public MainPage()
    {
        InitializeComponent();
        _timeRadios = [MorningRadio, DayRadio, EveningRadio];
        VisitDatePicker.MaximumDate = DateTime.Today;
    }

    private void OnNewsToggled(object? sender, ToggledEventArgs e)
    {
        if (!e.Value)
            EmailEntry.Text = string.Empty;
    }

    private void OnShowClicked(object? sender, EventArgs e)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(NameEntry.Text))
            errors.Add("укажите имя");
        if (NewsSwitch.IsToggled && string.IsNullOrWhiteSpace(EmailEntry.Text))
            errors.Add("укажите почту для новостей");
        if (DrinkPicker.SelectedIndex < 0)
            errors.Add("выберите любимый напиток");

        if (errors.Count > 0)
        {
            ErrorLabel.Text = "Заполните обязательные поля: " + string.Join(", ", errors) + ".";
            ErrorLabel.IsVisible = true;
            ResultBorder.IsVisible = false;
            return;
        }

        ErrorLabel.IsVisible = false;

        var time = _timeRadios.FirstOrDefault(r => r.IsChecked)?.Value as string ?? "не указано";
        var extras = new List<string>();
        if (SyrupCheck.IsChecked) extras.Add("добавляю сироп");
        if (TakeawayCheck.IsChecked) extras.Add("беру с собой");

        var sb = new StringBuilder();
        sb.AppendLine($"Имя: {NameEntry.Text.Trim()}");
        sb.AppendLine($"Телефон: {Fallback(PhoneEntry.Text)}");
        sb.AppendLine(NewsSwitch.IsToggled
            ? $"Новости на почту: да ({EmailEntry.Text.Trim()})"
            : "Новости на почту: нет");
        sb.AppendLine($"Напиток: {DrinkPicker.SelectedItem}");
        sb.AppendLine($"Время визита: {time}");
        sb.AppendLine($"Обычно заказываю: {(extras.Count > 0 ? string.Join(", ", extras) : "без добавок")}");
        sb.AppendLine($"Последний визит: {VisitDatePicker.Date:dd.MM.yyyy}");
        sb.AppendLine($"Оценка: {RatingSlider.Value:F0} из 10");
        sb.AppendLine($"Визитов в неделю: {VisitsStepper.Value:F0}");
        sb.Append($"Пожелания: {Fallback(CommentEditor.Text)}");

        ResultLabel.Text = sb.ToString();
        ResultBorder.IsVisible = true;
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        NameEntry.Text = string.Empty;
        PhoneEntry.Text = string.Empty;
        NewsSwitch.IsToggled = false;
        EmailEntry.Text = string.Empty;
        DrinkPicker.SelectedIndex = -1;
        foreach (var radio in _timeRadios)
            radio.IsChecked = false;
        SyrupCheck.IsChecked = false;
        TakeawayCheck.IsChecked = false;
        VisitDatePicker.Date = DefaultVisitDate;
        RatingSlider.Value = DefaultRating;
        VisitsStepper.Value = DefaultVisits;
        CommentEditor.Text = string.Empty;

        ErrorLabel.IsVisible = false;
        ResultLabel.Text = string.Empty;
        ResultBorder.IsVisible = false;
    }

    static string Fallback(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "не указано" : value.Trim();
}
