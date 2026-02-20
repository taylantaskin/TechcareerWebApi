namespace TechcareerWebApi.DTOs
{
    public class LessonDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public Guid CourseId { get; set; }
    }
}