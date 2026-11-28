namespace CodeCraft.DTO
{
    // 3. الرد النهائي لـ Endpoint المشاريع (الكروت + عداد زرار تحميل المزيد)
    public class PagedProjectsDto
    {
        public IEnumerable<ProjectCardDto> Items { get; set; } = new List<ProjectCardDto>();
        public int TotalCount { get; set; }
        public int RemainingCount { get; set; }
    }
}
