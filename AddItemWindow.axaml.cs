using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class AddItemWindow : Window
{
    public CatalogItem? AddedItem { get; private set; }

    public AddItemWindow()
    {
        InitializeComponent();
    }

    private void SaveButton_Click(object? sender, RoutedEventArgs e)
    {
        ProcessFormSubmission();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ProcessFormSubmission()
    {
        if (!ValidateInputs(out string title, out int year, out double rating))
        {
            return;
        }

        SaveAndClose(title, year, rating);
    }

    private bool ValidateInputs(out string title, out int year, out double rating)
    {
        year = 0;
        rating = 0;

        if (!ValidateTitle(out title))
        {
            return false;
        }

        if (!ValidateYear(out year))
        {
            return false;
        }

        return ValidateRating(out rating);
    }

    private bool ValidateTitle(out string title)
    {
        title = TitleTextBox.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(title))
        {
            SetErrorMessage("Proszę podać tytuł pozycji.");
            return false;
        }

        return true;
    }

    private bool ValidateYear(out int year)
    {
        string rawYear = YearTextBox.Text?.Trim() ?? string.Empty;
        if (!int.TryParse(rawYear, out year) || year < 1800 || year > DateTime.Now.Year + 10)
        {
            SetErrorMessage($"Proszę podać poprawny rok (1800-{DateTime.Now.Year + 10}).");
            return false;
        }

        return true;
    }

    private bool ValidateRating(out double rating)
    {
        string rawRating = RatingTextBox.Text?.Trim().Replace(',', '.') ?? string.Empty;
        if (!double.TryParse(rawRating, CultureInfo.InvariantCulture, out rating) || rating < 1 || rating > 10)
        {
            SetErrorMessage("Proszę podać poprawną ocenę w przedziale od 1 do 10.");
            return false;
        }

        return true;
    }

    private void SaveAndClose(string title, int year, double rating)
    {
        AddedItem = new CatalogItem
        {
            Title = title,
            Year = year,
            Rating = rating
        };

        Close();
    }

    private void SetErrorMessage(string message)
    {
        ErrorMessageTextBlock.Text = message;
    }
}

