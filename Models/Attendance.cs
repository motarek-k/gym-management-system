namespace GymManagementSystem.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }
        public int MemberId { get; set; }
        public DateTime CheckInTime { get; set; }
        public string Status { get; set; } = "Allowed";

        // خصائص مساعدة للعرض
        public string? MemberCode { get; set; }
        public string? MemberName { get; set; }
    }
}