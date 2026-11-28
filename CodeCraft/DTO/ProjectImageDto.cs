namespace CodeCraft.DTO
{
    public class ProjectImageDto
    {
        public int Id { get; set; }
        public string ImagePath { get; set; } = null!;
        public string? Title { get; set; }
        public string? Description { get; set; }
    }
}
