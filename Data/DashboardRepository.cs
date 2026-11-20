using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public class DashboardStats
    {
        public int TotalMembers { get; set; }
        public int ActiveSubscriptions { get; set; }
        public int ExpiringOrExpiredSubscriptions { get; set; }
        public int TodayAttendance { get; set; }
    }

    public class ExpiringSubscriptionRow
    {
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
        public int DaysLeft { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class DashboardRepository
    {
        public DashboardStats GetStats()
        {
            var stats = new DashboardStats();

            const string query = @"
                WITH LatestSub AS (
                    SELECT
                        s.MemberId,
                        s.EndDate,
                        ROW_NUMBER() OVER (PARTITION BY s.MemberId ORDER BY s.EndDate DESC, s.SubscriptionId DESC) AS rn
                    FROM Subscriptions s
                    INNER JOIN Members m ON s.MemberId = m.MemberId
                    WHERE m.IsActive = 1
                )
                SELECT
                    (SELECT COUNT(*) FROM Members WHERE IsActive = 1) AS TotalMembers,
                    (SELECT COUNT(*) FROM LatestSub WHERE rn = 1 AND EndDate >= CAST(GETDATE() AS DATE)) AS ActiveSubscriptions,
                    (SELECT COUNT(*) FROM LatestSub WHERE rn = 1 AND EndDate <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))) AS ExpiringOrExpiredSubscriptions,
                    (SELECT COUNT(*) FROM Attendance WHERE CAST(CheckInTime AS DATE) = CAST(GETDATE() AS DATE)) AS TodayAttendance;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            if (reader.Read())
            {
                stats.TotalMembers = reader.GetInt32(0);
                stats.ActiveSubscriptions = reader.GetInt32(1);
                stats.ExpiringOrExpiredSubscriptions = reader.GetInt32(2);
                stats.TodayAttendance = reader.GetInt32(3);
            }

            return stats;
        }

        public List<ExpiringSubscriptionRow> GetExpiringOrExpiredAlerts()
        {
            var list = new List<ExpiringSubscriptionRow>();

            const string query = @"
                WITH LatestSub AS (
                    SELECT
                        m.MemberCode,
                        m.FullName,
                        m.Phone,
                        p.PlanName,
                        s.EndDate,
                        DATEDIFF(DAY, CAST(GETDATE() AS DATE), s.EndDate) AS DaysLeft,
                        ROW_NUMBER() OVER (PARTITION BY s.MemberId ORDER BY s.EndDate DESC, s.SubscriptionId DESC) AS rn
                    FROM Subscriptions s
                    INNER JOIN Members m ON s.MemberId = m.MemberId
                    INNER JOIN MembershipPlans p ON s.PlanId = p.PlanId
                    WHERE m.IsActive = 1
                )
                SELECT
                    MemberCode,
                    FullName,
                    Phone,
                    PlanName,
                    EndDate,
                    DaysLeft
                FROM LatestSub
                WHERE rn = 1 AND EndDate <= DATEADD(DAY, 7, CAST(GETDATE() AS DATE))
                ORDER BY EndDate ASC;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                int daysLeft = reader.GetInt32(5);
                list.Add(new ExpiringSubscriptionRow
                {
                    MemberCode = reader.GetString(0),
                    FullName = reader.GetString(1),
                    Phone = reader.GetString(2),
                    PlanName = reader.GetString(3),
                    EndDate = reader.GetDateTime(4),
                    DaysLeft = daysLeft,
                    Status = daysLeft < 0 ? "منتهٍ" : (daysLeft == 0 ? "ينتهي اليوم" : $"ينتهي خلال {daysLeft} يوم")
                });
            }

            return list;
        }
    }
}