namespace CourseWork.Models;

public abstract class BaseModel
{
    public int Id { get; set; }
    public required string Text { get; set; }
    public string? AuthorId { get; set; }
    public DateTime PubDate { get; set; }
}
