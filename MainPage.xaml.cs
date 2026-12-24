using System.Text;

namespace QuestionnairePenguin;

public partial class MainPage : ContentPage
{
    private const double InitialActivityLevel = 5;
    private static readonly DateTime InitialMeetingDate = new DateTime(2026, 9, 25);

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnRequiredFieldChanged(object? sender, TextChangedEventArgs eventArgs)
    {
        _RequiredHintLabel_.IsVisible = !AreRequiredFieldsFilled();
    }

    private void OnShowResultClicked(object? sender, EventArgs eventArgs)
    {
        if (!AreRequiredFieldsFilled())
        {
            _ResultTitleLabel_.Text = "Проверьте форму";
            _SummaryLabel_.Text = "Заполните обязательные поля: имя и email.";
            _ResultBorder_.IsVisible = true;
            return;
        }

        var summaryBuilder = new StringBuilder();
        AppendPersonalAnswers(summaryBuilder);
        AppendClubAnswers(summaryBuilder);

        _ResultTitleLabel_.Text = "Ваши ответы";
        _SummaryLabel_.Text = summaryBuilder.ToString();
        _ResultBorder_.IsVisible = true;
    }

    private void OnClearClicked(object? sender, EventArgs eventArgs)
    {
        ResetForm();
    }

    private bool AreRequiredFieldsFilled()
    {
        var hasName = !string.IsNullOrWhiteSpace(_NameEntry_.Text);
        var hasEmail = !string.IsNullOrWhiteSpace(_EmailEntry_.Text);
        return hasName && hasEmail;
    }

    private void AppendPersonalAnswers(StringBuilder summaryBuilder)
    {
        summaryBuilder.AppendLine($"Имя: {_NameEntry_.Text}");
        summaryBuilder.AppendLine($"Email: {_EmailEntry_.Text}");

        var aboutText = string.IsNullOrWhiteSpace(_AboutEditor_.Text)
            ? "не указано"
            : _AboutEditor_.Text;
        summaryBuilder.AppendLine($"О себе: {aboutText}");

        var selectedGenre = _FavoriteGenrePicker_.SelectedItem?.ToString();
        selectedGenre = string.IsNullOrWhiteSpace(selectedGenre) ? "не выбран" : selectedGenre;
        summaryBuilder.AppendLine($"Любимый жанр: {selectedGenre}");
    }

    private void AppendClubAnswers(StringBuilder summaryBuilder)
    {
        var meetingFormat = "Гибрид";
        if (_OfflineRadioButton_.IsChecked)
            meetingFormat = "Очно";
        else if (_OnlineRadioButton_.IsChecked)
            meetingFormat = "Онлайн";

        summaryBuilder.AppendLine($"Формат участия: {meetingFormat}");
        summaryBuilder.AppendLine($"Новости клуба: {FormatYesNo(_NewsCheckBox_.IsChecked)}");
        summaryBuilder.AppendLine($"Напоминания о турнирах: {FormatYesNo(_ReminderCheckBox_.IsChecked)}");
        summaryBuilder.AppendLine($"Рассылка: {FormatYesNo(_NewsletterSwitch_.IsToggled)}");
        summaryBuilder.AppendLine($"Дата турнира: {_MeetingDatePicker_.Date:dd.MM.yyyy}");
        summaryBuilder.AppendLine($"Уровень активности: {_ActivitySlider_.Value:F0} из 10");
    }

    private static string FormatYesNo(bool value)
    {
        return value ? "да" : "нет";
    }

    private void ResetForm()
    {
        ResetTextAnswers();
        ResetChoiceAnswers();
        _RequiredHintLabel_.IsVisible = true;
    }

    private void ResetTextAnswers()
    {
        _NameEntry_.Text = string.Empty;
        _EmailEntry_.Text = string.Empty;
        _AboutEditor_.Text = string.Empty;
        _FavoriteGenrePicker_.SelectedIndex = -1;
    }

    private void ResetChoiceAnswers()
    {
        _OfflineRadioButton_.IsChecked = true;
        _OnlineRadioButton_.IsChecked = false;
        _HybridRadioButton_.IsChecked = false;
        _NewsCheckBox_.IsChecked = true;
        _ReminderCheckBox_.IsChecked = false;
        _NewsletterSwitch_.IsToggled = false;
        _MeetingDatePicker_.Date = InitialMeetingDate;
        _ActivitySlider_.Value = InitialActivityLevel;
        _ResultTitleLabel_.Text = "Ваши ответы";
        _SummaryLabel_.Text = string.Empty;
        _ResultBorder_.IsVisible = false;
    }
}
