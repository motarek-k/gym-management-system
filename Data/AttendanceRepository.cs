using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public class CheckInResult
    {
        public bool MemberFound { get; set; }
        public bool IsAllowed { get; set; }
        public bool AlreadyCheckedInToday { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string PlanName { get; set; } = "-";
        public DateTime? EndDate { get; set; }
        public int RemainingDays { get; set; }
        public DateTime? PreviousCheckInTime { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class AttendanceRepository
    {
        public CheckInResult RecordCheckInByCode(string memberCode)
        {
            var result = new CheckInResult { MemberCode = memberCode.Trim() };

            const string memberQuery = @"
                SELECT TOP 1 MemberId, MemberCode, FullName
                FROM Members
                WHERE MemberCode = @MemberCode AND IsActive = 1;";

            using var connection = DbHelper.GetConnection();
            connection.Open();

            int memberId = 0;

            using (var memberCmd = new SqlCommand(memberQuery, connection))
            {
                memberCmd.Parameters.AddWithValue("@MemberCode", result.MemberCode);
                using var reader = memberCmd.ExecuteReader();

                if (!reader.Read())
                {
                    result.MemberFound = false;
                    result.Message = "لم يتم العثور على عضو نشط بهذا الكود.";
                    return result;
                }

                memberId = reader.GetInt32(0);
                result.MemberFound = true;
                result.MemberCode = reader.GetString(1);
                result.MemberName = reader.GetString(2);
            }

            // التحقق مما إذا كان العضو قد سجل حضوراً اليوم بالفعل
            const string existingCheckInQuery = @"
                SELECT TOP 1 CheckInTime
                FROM Attendance
                WHERE MemberId = @MemberId
                  AND CAST(CheckInTime AS DATE) = CAST(GETDATE() AS DATE)
                ORDER BY CheckInTime DESC;";

            using (var existingCmd = new SqlCommand(existingCheckInQuery, connection))
            {
                existingCmd.Parameters.AddWithValue("@MemberId", memberId);
                object? existingObj = existingCmd.ExecuteScalar();

                if (existingObj != null && existingObj != DBNull.Value)
                {
                    result.AlreadyCheckedInToday = true;
                    result.PreviousCheckInTime = Convert.ToDateTime(existingObj);
                }
            }

            const string latestSubQuery = @"
                SELECT TOP 1 p.PlanName, s.EndDate
                FROM Subscriptions s
                INNER JOIN MembershipPlans p ON s.PlanId = p.PlanId
                WHERE s.MemberId = @MemberId
                ORDER BY s.EndDate DESC, s.SubscriptionId DESC;";

            using (var subCmd = new SqlCommand(latestSubQuery, connection))
            {
                subCmd.Parameters.AddWithValue("@MemberId", memberId);
                using var subReader = subCmd.ExecuteReader();

                if (subReader.Read())
                {
                    result.PlanName = subReader.IsDBNull(0) ? "لا يوجد" : subReader.GetString(0);
                    result.EndDate = subReader.IsDBNull(1) ? null : subReader.GetDateTime(1);
                }
                else
                {
                    result.PlanName = "لا يوجد";
                    result.EndDate = null;
                }
            }

            DateTime today = DateTime.Today;
            bool isSubActive = result.EndDate.HasValue && result.EndDate.Value.Date >= today;

            if (result.AlreadyCheckedInToday)
            {
                result.IsAllowed = isSubActive;
                string timeFormatted = result.PreviousCheckInTime?.ToString("hh:mm tt") ?? "";
                result.Message = $"تم تسجيل حضور هذا العضو مسبقاً اليوم في تمام الساعة {timeFormatted}.";
                return result;
            }

            if (isSubActive)
            {
                result.IsAllowed = true;
                result.RemainingDays = (result.EndDate!.Value.Date - today).Days;
                result.Message = $"مسموح بالدخول — متبقٍ {result.RemainingDays} يوم على انتهاء الاشتراك.";
            }
            else
            {
                result.IsAllowed = false;
                result.RemainingDays = 0;
                result.Message = result.EndDate.HasValue
                    ? $"الاشتراك منتهٍ منذ {result.EndDate.Value:yyyy-MM-dd} — يرجى التجديد."
                    : "لا يوجد اشتراك مسجل لهذا العضو.";
            }

            const string insertAttendance = @"
                INSERT INTO Attendance (MemberId, CheckInTime, Status)
                VALUES (@MemberId, GETDATE(), @Status);";

            using (var insertCmd = new SqlCommand(insertAttendance, connection))
            {
                insertCmd.Parameters.AddWithValue("@MemberId", memberId);
                insertCmd.Parameters.AddWithValue("@Status", result.IsAllowed ? "Allowed" : "Expired");
                insertCmd.ExecuteNonQuery();
            }

            return result;
        }

        public List<Attendance> GetAttendanceByDate(DateTime date)
        {
            var list = new List<Attendance>();

            const string query = @"
                SELECT
                    a.AttendanceId,
                    a.MemberId,
                    m.MemberCode,
                    m.FullName,
                    a.CheckInTime,
                    a.Status
                FROM Attendance a
                INNER JOIN Members m ON a.MemberId = m.MemberId
                WHERE CAST(a.CheckInTime AS DATE) = @TargetDate
                ORDER BY a.CheckInTime DESC;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TargetDate", date.Date);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Attendance
                {
                    AttendanceId = reader.GetInt32(0),
                    MemberId = reader.GetInt32(1),
                    MemberCode = reader.GetString(2),
                    MemberName = reader.GetString(3),
                    CheckInTime = reader.GetDateTime(4),
                    Status = reader.GetString(5) == "Allowed" ? "مسموح" : "منتهٍ"
                });
            }

            return list;
        }
    }
}