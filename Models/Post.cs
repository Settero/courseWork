namespace CourseWork.Models;

public class Post : BaseModel
{
    public required string Title { get; set; }

    public List<Comment> Comments { get; set; } = new();
    public User? Author { get; set; }
}