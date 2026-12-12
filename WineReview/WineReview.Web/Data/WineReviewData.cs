using WineReview.Web.Models;

namespace WineReview.Web.Data;

public sealed class WineReviewData
{
    public List<Reviewer> Reviewers { get; set; } = [];
    public List<Wine> Wines { get; set; } = [];
    public List<EventPlace> Events { get; set; } = [];
    public List<Tasting> Tastings { get; set; } = [];
}
