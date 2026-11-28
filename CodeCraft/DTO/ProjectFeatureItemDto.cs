namespace CodeCraft.DTO
{
    public class ProjectFeatureItemDto
    {
        public int Id { get; set; }
        public string? Icon { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
    }
}
