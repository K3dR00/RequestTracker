namespace RequestTracker.Models;

public class RequestCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Priority { get; set; } = "Medium";
}
