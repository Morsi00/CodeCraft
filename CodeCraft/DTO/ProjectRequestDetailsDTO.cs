namespace CodeCraft.DTO
{
    public class ProjectRequestDetailsDTO
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string? Email { get; set; }
        public string ProjectName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string? ReferenceLink { get; set; }
        public string? Budget { get; set; }
        public string? Duration { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
