namespace CodeCraft.DTO
{
    // 5. الرد النهائي لـ Endpoint الخدمات + رقم (+32) إجمالي المشاريع
    public class ServicesSummaryDto
    {
        public int TotalProjectsCount { get; set; }
        public IEnumerable<ServiceDto> Services { get; set; } = new List<ServiceDto>();
    }
}
