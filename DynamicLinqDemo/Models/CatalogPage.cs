namespace DynamicLinqDemo.Models;

public sealed record Product(string Name, string Category, int Price, bool InStock);

public sealed class CatalogFilter
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public int? MaxPrice { get; set; }
    public bool OnlyInStock { get; set; }
    public string Sort { get; set; } = "name";
}

public sealed record CatalogPage(
    CatalogFilter Filter,
    IReadOnlyList<Product> Products,
    IReadOnlyList<string> Categories,
    IReadOnlyList<string> Steps,
    string? Error);
