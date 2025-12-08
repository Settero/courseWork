namespace CourseWork.Dtos
{
    public class CreateCommentDto
    {
        public required string Text { get; set; }
    }

    public class UpdateCommentDto
    {
        public required string Text { get; set; }
    }

    public class GetCommentDto
    {
        public required string Text { get; set; }
        public string? Author { get; set; }
        public DateTime PubDate { get; set; }
    }
}
