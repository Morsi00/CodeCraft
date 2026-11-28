namespace CodeCraft.DTO
{
    // 4. بيانات الخدمة الواحدة (لتابات الفلترة والـ Navbar والـ Footer)
    public class ServiceDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? IconPath { get; set; }
    }
}
