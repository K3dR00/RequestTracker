using System.Text.Json.Serialization;

namespace RequestTracker.Models;

public class UserRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public RequestStatus Status { get; set; } = RequestStatus.New;
    public string Priority { get; set; } = "Medium";

    [JsonIgnore]
    public string ShortId => Id.ToString().Substring(0, 8);
}
