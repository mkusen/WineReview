namespace WineReview.Web.Models;

public sealed class EventPlace
{
    public int Id { get; set; }
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PlaceName { get; set; } = string.Empty;
    public string EventName { get; set; } = string.Empty;
    public DateTime? EventDate { get; set; }
}
