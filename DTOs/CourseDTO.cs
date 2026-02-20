namespace TechcareerWebApi.DTOs
{
    public class CourseDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public Guid CreatedUserId { get; set; }
    }
}