namespace WineReview.Web.Models;

public sealed class Wine
{
    public int Id { get; set; }
    public string Maker { get; set; } = string.Empty;
    public string WineName { get; set; } = string.Empty;
    public string YearOfHarvest { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
