namespace GymManagementSystem.Models
{
    public class Subscription
    {
        public int SubscriptionId { get; set; }
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string PaymentStatus { get; set; } = "Paid";
        public DateTime CreatedAt { get; set; }

        // خصائص مساعدة للعرض في الجداول (مثل اسم العضو واسم الباقة عند عمل JOIN)
        public string? MemberName { get; set; }
        public string? PlanName { get; set; }
    }
}