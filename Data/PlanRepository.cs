using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace GymManagementSystem.Data
{
    public class PlanRepository
    {
        public List<MembershipPlan> GetAll(bool onlyActive = false)
        {
            var list = new List<MembershipPlan>();

            string query = @"
                SELECT PlanId, PlanName, DurationDays, Price, IsActive
                FROM MembershipPlans";

            if (onlyActive)
                query += " WHERE IsActive = 1";

            query += " ORDER BY PlanId DESC;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new MembershipPlan
                {
                    PlanId = reader.GetInt32(reader.GetOrdinal("PlanId")),
                    PlanName = reader.GetString(reader.GetOrdinal("PlanName")),
                    DurationDays = reader.GetInt32(reader.GetOrdinal("DurationDays")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price")),
                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                });
            }

            return list;
        }

        public bool Add(MembershipPlan plan)
        {
            const string query = @"
                INSERT INTO MembershipPlans (PlanName, DurationDays, Price, IsActive)
                VALUES (@PlanName, @DurationDays, @Price, @IsActive);";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlanName", plan.PlanName.Trim());
            command.Parameters.AddWithValue("@DurationDays", plan.DurationDays);
            command.Parameters.AddWithValue("@Price", plan.Price);
            command.Parameters.AddWithValue("@IsActive", plan.IsActive);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }

        public bool Update(MembershipPlan plan)
        {
            const string query = @"
                UPDATE MembershipPlans
                SET PlanName = @PlanName,
                    DurationDays = @DurationDays,
                    Price = @Price,
                    IsActive = @IsActive
                WHERE PlanId = @PlanId;";

            using var connection = DbHelper.GetConnection();
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PlanId", plan.PlanId);
            command.Parameters.AddWithValue("@PlanName", plan.PlanName.Trim());
            command.Parameters.AddWithValue("@DurationDays", plan.DurationDays);
            command.Parameters.AddWithValue("@Price", plan.Price);
            command.Parameters.AddWithValue("@IsActive", plan.IsActive);

            connection.Open();
            return command.ExecuteNonQuery() > 0;
        }
    }
}