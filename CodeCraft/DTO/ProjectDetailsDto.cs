namespace CodeCraft.DTO
{
    public class ProjectDetailsDto
    {
        public int Id { get; set; }
        public string Slug { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? BadgeText { get; set; }
        public string ShortDescription { get; set; } = null!;
        public string? MainImagePath { get; set; }
        public string? ProjectUrl { get; set; }
        public int? Year { get; set; }

        // بيانات الخدمة والقطاع
        public int? ServiceId { get; set; }
        public string? ServiceTitle { get; set; }
        public string? IndustryTitle { get; set; }

        // بيانات جدول ProjectDetail
        public string? CaseCode { get; set; }
        public string? ProjectType { get; set; }
        public string? ClientName { get; set; }
        public string? ServiceSummary { get; set; }
        public string? ChallengeText { get; set; }
        public string? SolutionText { get; set; }

        // القوائم المرتبطة بالمشروع
        public List<string> Skills { get; set; } = new();
        public List<ProjectImageDto> Images { get; set; } = new();
        public List<ProjectFeatureItemDto> Highlights { get; set; } = new();
        public List<ProjectFeatureItemDto> Capabilities { get; set; } = new();
        public List<ProjectFeatureItemDto> ClientBenefits { get; set; } = new();

        // سيكشن "مشاريع أخرى" في آخر الصفحة
        public List<ProjectCardDto> RelatedProjects { get; set; } = new();
    }
}
