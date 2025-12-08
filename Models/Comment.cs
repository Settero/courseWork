namespace CourseWork.Models;

public class Comment : BaseModel
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public User? Author { get; set; }
}