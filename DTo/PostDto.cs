namespace CourseWork.Dtos
{
    public class CreatePostDto
    {
        public required string Title { get; set; }
        public required string Text { get; set; }
    }

    public class UpdatePostDto
    {
        public string? Title { get; set; }
        public string? Text { get; set; }
    }

    public class GetPostDto
    {
        public required string Title { get; set; }
        public required string Text { get; set; }
        public string? Author { get; set; }
        public DateTime PubDate { get; set; }
    }
}