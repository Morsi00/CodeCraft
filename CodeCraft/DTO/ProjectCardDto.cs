namespace CodeCraft.DTO
{
    // 2. بيانات كارت المشروع الواحد
    public class ProjectCardDto
    {
        public int Id { get; set; }
        public string Slug { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? BadgeText { get; set; }
        public string ShortDescription { get; set; } = null!;
        public string? MainImagePath { get; set; }
        public int? Year { get; set; }
        public string? ServiceTitle { get; set; }
        public string? IndustryTitle { get; set; }
    }
}
