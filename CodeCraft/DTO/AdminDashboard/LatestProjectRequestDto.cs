namespace CodeCraft.DTO.AdminDashboard
{
    public class LatestProjectRequestDto
    {
        public int Id { get; set; }
        public string ClientName { get; set; }       // اسم العميل (مثال: د. طارق المنشاوي)
        public string CompanyName { get; set; }      // اسم الشركة/المجموعة تحت اسم العميل (مثال: Menshawy Medical Group)
        public string ProjectName { get; set; }      // اسم المشروع (مثال: نظام إدارة المستشفيات السحابي ERP)
        public string ServiceRequested { get; set; } // الخدمة المطلوبة (مثال: منصات وحلول ERP)
        public DateTime CreatedAt { get; set; }      // تاريخ التقديم (مثال: 22 مارس 2025)
        public string Status { get; set; }           // حالة الطلب (جديد / قيد المراجعة / تم التواصل / معتمد)
    }
}
