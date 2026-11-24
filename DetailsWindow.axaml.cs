using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class DetailsWindow : Window
{
    public DetailsWindow()
    {
        InitializeComponent();
    }

    public DetailsWindow(CatalogItem item) : this()
    {
        DisplayItem(item);
    }

    public void DisplayItem(CatalogItem item)
    {
        TitleTextBlock.Text = item.Title;
        YearTextBlock.Text = item.Year.ToString();
        RatingTextBlock.Text = $"{item.Rating} / 10";
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}

