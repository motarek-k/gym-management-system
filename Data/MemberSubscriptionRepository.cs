using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public class MemberOverviewRow
    {
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Gender { get; set; }
        public string? Notes { get; set; }
        public DateTime JoinDate { get; set; }
        public string? CurrentPlan { get; set; }
        public DateTime? EndDate { get; set; }
        public string SubscriptionStatus { get; set; } = "بدون اشتراك";
    }

    public class MemberSubscriptionRepository
    {
        public List<MemberOverviewRow> GetMembersWithStatus(string searchTerm = "")
        {
            var rows = new List<MemberOverviewRow>();

            const string query = @"
                WITH LatestSub AS (
                    SELECT
                        s.MemberId,
                        s.EndDate,
                        p.PlanName,
                        ROW_NUMBER() OVER (PARTITION BY s.MemberId ORDER BY s.EndDate DESC, s.SubscriptionId DESC) AS rn
                    FROM Subscriptions s
                    INNER JOIN MembershipPlans p ON s.PlanId = p.PlanId
                )
                SELECT
                    m.MemberId,
                    m.MemberCode,
                    m.FullName,
                    m.Phone,
                    m.Gender,
                    m.Notes,
                    m.JoinDate,
                    ls.PlanName,
                    ls.EndDate,
                    CASE
                        WHEN ls.EndDate IS NULL THEN N'بدون اشتراك'
                        WHEN ls.EndDate >= CAST(GETDATE() AS DATE) THEN N'نشط'
                        ELSE N'منتهٍ'
                    END AS SubscriptionStatus
                FROM Members m
                LEFT JOIN LatestSub ls ON m.MemberId = ls.MemberId AND ls.rn = 1
                WHERE m.IsActive = 1
                  AND (
                        @Search = ''
                        OR m.MemberCode LIKE '%' + @Search + '%'
                        OR m.FullName LIKE '%' + @Search + '%'
                        OR m.Phone LIKE '%' + @Search + '%'
                      )
                ORDER BY m.MemberId DESC;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Search", searchTerm.Trim());

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                rows.Add(new MemberOverviewRow
                {
                    MemberId = reader.GetInt32(0),
                    MemberCode = reader.GetString(1),
                    FullName = reader.GetString(2),
                    Phone = reader.GetString(3),
                    Gender = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Notes = reader.IsDBNull(5) ? null : reader.GetString(5),
                    JoinDate = reader.GetDateTime(6),
                    CurrentPlan = reader.IsDBNull(7) ? "-" : reader.GetString(7),
                    EndDate = reader.IsDBNull(8) ? null : reader.GetDateTime(8),
                    SubscriptionStatus = reader.GetString(9)
                });
            }

            return rows;
        }

        public bool IsMemberCodeExists(string memberCode, int excludeMemberId = 0)
        {
            const string query = @"
                SELECT COUNT(1)
                FROM Members
                WHERE MemberCode = @MemberCode AND MemberId <> @ExcludeId;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MemberCode", memberCode.Trim());
            command.Parameters.AddWithValue("@ExcludeId", excludeMemberId);

            connection.Open();
            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        public int AddMember(Member member)
        {
            const string query = @"
                INSERT INTO Members (MemberCode, FullName, Phone, Gender, JoinDate, Notes, IsActive)
                VALUES (@MemberCode, @FullName, @Phone, @Gender, @JoinDate, @Notes, @IsActive);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MemberCode", member.MemberCode.Trim());
            command.Parameters.AddWithValue("@FullName", member.FullName.Trim());
            command.Parameters.AddWithValue("@Phone", member.Phone.Trim());
            command.Parameters.AddWithValue("@Gender", (object?)member.Gender ?? DBNull.Value);
            command.Parameters.AddWithValue("@JoinDate", member.JoinDate.Date);
            command.Parameters.AddWithValue("@Notes", (object?)member.Notes ?? DBNull.Value);
            command.Parameters.AddWithValue("@IsActive", member.IsActive);

            connection.Open();
            return (int)command.ExecuteScalar()!;
        }

        public bool UpdateMember(Member member)
        {
            const string query = @"
                UPDATE Members
                SET MemberCode = @MemberCode,
                    FullName = @FullName,
                    Phone = @Phone,
                    Gender = @Gender,
                    Notes = @Notes
                WHERE MemberId = @MemberId;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MemberId", member.MemberId);
            command.Parameters.AddWithValue("@MemberCode", member.MemberCode.Trim());
            command.Parameters.AddWithValue("@FullName", member.FullName.Trim());
            command.Parameters.AddWithValue("@Phone", member.Phone.Trim());
            command.Parameters.AddWithValue("@Gender", (object?)member.Gender ?? DBNull.Value);
            command.Parameters.AddWithValue("@Notes", (object?)member.Notes ?? DBNull.Value);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }

        public bool DeactivateMember(int memberId)
        {
            const string query = @"
                UPDATE Members
                SET IsActive = 0
                WHERE MemberId = @MemberId;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MemberId", memberId);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }

        public bool AddSubscription(Subscription sub)
        {
            const string query = @"
                INSERT INTO Subscriptions (MemberId, PlanId, StartDate, EndDate, PaidAmount, PaymentStatus)
                VALUES (@MemberId, @PlanId, @StartDate, @EndDate, @PaidAmount, @PaymentStatus);";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@MemberId", sub.MemberId);
            command.Parameters.AddWithValue("@PlanId", sub.PlanId);
            command.Parameters.AddWithValue("@StartDate", sub.StartDate.Date);
            command.Parameters.AddWithValue("@EndDate", sub.EndDate.Date);
            command.Parameters.AddWithValue("@PaidAmount", sub.PaidAmount);
            command.Parameters.AddWithValue("@PaymentStatus", sub.PaymentStatus);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
    }
}