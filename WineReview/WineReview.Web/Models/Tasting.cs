namespace WineReview.Web.Models;

public sealed class Tasting
{
    public int Id { get; set; }
    public int ReviewerId { get; set; }
    public int WineId { get; set; }
    public int EventPlaceId { get; set; }
    public int Rating { get; set; }
    public string Review { get; set; } = string.Empty;
    public DateTime EventDate { get; set; } = DateTime.UtcNow;
}
