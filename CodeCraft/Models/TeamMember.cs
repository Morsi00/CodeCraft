namespace CodeCraft.Models
{

// أعضاء الفريق (مستقلين تمامًا)
public class TeamMember
{
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string JobTitle { get; set; } = null!;
        public string? ImagePath { get; set; }

        // الأعمدة الجديدة الخاصة بتفاصيل الكارت
        public string? Specialty { get; set; }     // فوق يمين (ذكاء اصطناعي)
        public string? RoleBadge { get; set; }     // فوق شمال (Lead)
        public string? PrimaryTech { get; set; }   // تحت يمين (AI & LLMs)
        public string? Seniority { get; set; }     // تحت شمال (Senior+)
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
