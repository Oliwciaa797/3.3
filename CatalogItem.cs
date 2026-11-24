namespace katalog;

public class CatalogItem
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public double Rating { get; set; }

    public string DisplayText => $"{Title} ({Year})";
}

