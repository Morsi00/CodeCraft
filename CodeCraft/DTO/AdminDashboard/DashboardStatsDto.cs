public class DashboardStatsDto
{
    public int TotalProjects { get; set; }     // من جدول Projects (إجمالي المشاريع)
    public int TotalCrewMembers { get; set; }  // من جدول TeamMembers (أعضاء الفريق)
    public int TotalPartners { get; set; }     // عدد الشركاء (أو حقل ثوابت)
    public int TotalServices { get; set; }     // من جدول Services (الخدمات الأساسية)
    public int TotalSectors { get; set; }      // من جدول Industries (القطاعات المخدومة)
}