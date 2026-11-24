using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<CatalogItem> _items = new();

    public MainWindow()
    {
        InitializeComponent();
        ConfigureItemsList();
        LoadCatalogData();
    }

    private void ConfigureItemsList()
    {
        ItemsListBox.ItemsSource = _items;
    }

    private void LoadCatalogData()
    {
        string filePath = GetDataFilePath();
        if (!File.Exists(filePath))
        {
            StatusTextBlock.Text = $"Nie znaleziono pliku: {filePath}";
            return;
        }

        List<CatalogItem> loaded = LoadItemsFromFile(filePath);
        PopulateItems(loaded);
    }

    private string GetDataFilePath()
    {
        string relativePath = Path.Combine("dane", "pozycje.txt");
        if (File.Exists(relativePath))
        {
            return relativePath;
        }

        string fromBase = Path.Combine(AppContext.BaseDirectory, "dane", "pozycje.txt");
        if (File.Exists(fromBase))
        {
            return fromBase;
        }

        return FindDataFileInParentDirectories();
    }

    private string FindDataFileInParentDirectories()
    {
        string current = AppContext.BaseDirectory;
        for (int i = 0; i < 5; i++)
        {
            string candidate = Path.Combine(current, "dane", "pozycje.txt");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            var parent = Directory.GetParent(current);
            if (parent == null)
            {
                break;
            }
            current = parent.FullName;
        }

        return Path.Combine("dane", "pozycje.txt");
    }

    private List<CatalogItem> LoadItemsFromFile(string filePath)
    {
        var items = new List<CatalogItem>();
        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

        foreach (string line in lines)
        {
            CatalogItem? item = ParseLine(line);
            if (item != null)
            {
                items.Add(item);
            }
        }

        return items;
    }

    private CatalogItem? ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        string[] parts = line.Split(';');
        if (parts.Length < 3)
        {
            return null;
        }

        return CreateItemFromParts(parts);
    }

    private CatalogItem CreateItemFromParts(string[] parts)
    {
        string title = parts[0].Trim();
        int.TryParse(parts[1].Trim(), out int year);
        double.TryParse(parts[2].Trim(), System.Globalization.CultureInfo.InvariantCulture, out double rating);

        return new CatalogItem
        {
            Title = title,
            Year = year,
            Rating = rating
        };
    }

    private void PopulateItems(List<CatalogItem> items)
    {
        _items.Clear();
        foreach (var item in items)
        {
            _items.Add(item);
        }

        StatusTextBlock.Text = $"Wczytano {items.Count} pozycji.";
    }

    private void ItemsListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        DetailsButton.IsEnabled = ItemsListBox.SelectedItem != null;
    }

    private void ItemsListBox_DoubleTapped(object? sender, TappedEventArgs e)
    {
        OpenDetails();
    }

    private void DetailsButton_Click(object? sender, RoutedEventArgs e)
    {
        OpenDetails();
    }

    private void OpenDetails()
    {
        if (ItemsListBox.SelectedItem is not CatalogItem selectedItem)
        {
            StatusTextBlock.Text = "Wybierz pozycję z listy, aby zobaczyć szczegóły.";
            return;
        }

        ShowDetailsWindow(selectedItem);
    }

    private async void ShowDetailsWindow(CatalogItem item)
    {
        var detailsWindow = new DetailsWindow(item);
        await detailsWindow.ShowDialog(this);
    }
}
