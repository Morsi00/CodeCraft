namespace CodeCraft.DTO
{
    // 1. البيانات اللي الفرونت هيبعتها للبحث والفلترة والصفحات
    public class ProjectFilterDto
    {
        public int? ServiceId { get; set; }
        public string? Search { get; set; }
        public string SortBy { get; set; } = "newest"; // newest أو oldest
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 9; // حسب التصميم: 9 أعمال بارزة
    }
}
