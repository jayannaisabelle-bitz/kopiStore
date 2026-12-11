using Microsoft.Data.SqlClient;
using System.Data;

namespace kopiStore.Service
{
    public class UserInfo
    {
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public int RoleID { get; set; }
        public string RoleName { get; set; } = "";
    }

    /// <summary>Holds the logged-in user for the whole app.</summary>
    public static class Session
    {
        public static UserInfo? CurrentUser { get; set; }

        public static bool IsInRole(params string[] roles) =>
            CurrentUser != null &&
            roles.Any(r => string.Equals(r, CurrentUser.RoleName, StringComparison.OrdinalIgnoreCase));

        public static void Logout() => CurrentUser = null;
    }

    public static class UserRoleService
    {
        private const int AdminRoleId = 1;

        // ------------------------------------------------------------------
        //  Queries
        // ------------------------------------------------------------------

        public static DataTable GetRoles()
        {
            using var con = DatabaseService.GetConnection();
            using var da = new SqlDataAdapter("SELECT RoleID, RoleName FROM dbo.Roles ORDER BY RoleID", con);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static DataTable GetUsers(string search = "")
        {
            const string sql = @"
                SELECT u.UserID, u.Username,
                       u.FirstName + N' ' + u.LastName AS FullName,
                       u.Email, u.RoleID, r.RoleName, u.IsActive
                FROM dbo.Users u
                JOIN dbo.Roles r ON r.RoleID = u.RoleID
                WHERE @s = N'' OR u.Username LIKE @like OR u.Email LIKE @like
                      OR u.FirstName LIKE @like OR u.LastName LIKE @like
                ORDER BY u.UserID";

            using var con = DatabaseService.GetConnection();
            using var da = new SqlDataAdapter(sql, con);
            da.SelectCommand.Parameters.AddWithValue("@s", search ?? "");
            da.SelectCommand.Parameters.AddWithValue("@like", "%" + search + "%");
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        /// <summary>Call after the password is verified, then store it in Session.CurrentUser.
        /// Returns null if the user does not exist OR is inactive.</summary>
        public static UserInfo? GetUserByUsername(string username)
        {
            const string sql = @"
                SELECT u.UserID, u.Username, u.FirstName + N' ' + u.LastName AS FullName,
                       u.Email, u.RoleID, r.RoleName
                FROM dbo.Users u
                JOIN dbo.Roles r ON r.RoleID = u.RoleID
                WHERE u.Username = @u AND u.IsActive = 1";

            using var con = DatabaseService.GetConnection();
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@u", username);
            con.Open();
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new UserInfo
            {
                UserID = rd.GetInt32(0),
                Username = rd.GetString(1),
                FullName = rd.GetString(2),
                Email = rd.GetString(3),
                RoleID = rd.GetInt32(4),
                RoleName = rd.GetString(5)
            };
        }

        // ------------------------------------------------------------------
        //  Commands (each runs in a transaction together with its audit row)
        // ------------------------------------------------------------------

        /// <summary>Change a user's role. Returns an error message, or null on success.</summary>
        public static string? UpdateRole(int userId, int newRoleId, int actingUserId)
        {
            if (userId == actingUserId)
                return "You cannot change your own role.";

            using var con = DatabaseService.GetConnection();
            con.Open();
            using var tx = con.BeginTransaction();

            int? oldRoleId = GetRoleId(con, tx, userId);
            if (oldRoleId == null) return "User not found.";
            if (oldRoleId == newRoleId) return "That user already has this role.";

            // Never remove the last active Admin
            if (oldRoleId == AdminRoleId && newRoleId != AdminRoleId
                && CountOtherActiveAdmins(con, tx, userId) == 0)
                return "You can't change the role of the last Admin.";

            using (var cmd = new SqlCommand(
                "UPDATE dbo.Users SET RoleID = @r WHERE UserID = @id", con, tx))
            {
                cmd.Parameters.AddWithValue("@r", newRoleId);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }

            WriteAudit(con, tx, actingUserId, "CHANGE_ROLE", "Users",
                       userId.ToString(), oldRoleId.ToString(), newRoleId.ToString());

            tx.Commit();
            return null;
        }

        /// <summary>Activate or deactivate a user. Returns an error message, or null on success.</summary>
        public static string? SetActive(int userId, bool isActive, int actingUserId)
        {
            if (!isActive && userId == actingUserId)
                return "You cannot deactivate your own account.";

            using var con = DatabaseService.GetConnection();
            con.Open();
            using var tx = con.BeginTransaction();

            int roleId;
            bool currentlyActive;

            using (var q = new SqlCommand(
                "SELECT RoleID, IsActive FROM dbo.Users WHERE UserID = @id", con, tx))
            {
                q.Parameters.AddWithValue("@id", userId);
                using var rd = q.ExecuteReader();
                if (!rd.Read()) return "User not found.";
                roleId = rd.GetInt32(0);
                currentlyActive = rd.GetBoolean(1);
            }   // reader closed here

            if (currentlyActive == isActive)
                return isActive ? "User is already active." : "User is already inactive.";

            // Never deactivate the last active Admin
            if (!isActive && roleId == AdminRoleId
                && CountOtherActiveAdmins(con, tx, userId) == 0)
                return "At least one active Admin must remain.";

            using (var cmd = new SqlCommand(
                "UPDATE dbo.Users SET IsActive = @a WHERE UserID = @id", con, tx))
            {
                cmd.Parameters.AddWithValue("@a", isActive);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }

            WriteAudit(con, tx, actingUserId,
                       isActive ? "REACTIVATE_USER" : "DEACTIVATE_USER", "Users",
                       userId.ToString(), (!isActive).ToString(), isActive.ToString());

            tx.Commit();
            return null;
        }

        // ------------------------------------------------------------------
        //  Helpers
        // ------------------------------------------------------------------

        private static int? GetRoleId(SqlConnection con, SqlTransaction tx, int userId)
        {
            using var cmd = new SqlCommand("SELECT RoleID FROM dbo.Users WHERE UserID = @id", con, tx);
            cmd.Parameters.AddWithValue("@id", userId);
            var o = cmd.ExecuteScalar();
            return o == null || o == DBNull.Value ? null : Convert.ToInt32(o);
        }

        private static int CountOtherActiveAdmins(SqlConnection con, SqlTransaction tx, int excludeUserId)
        {
            using var cmd = new SqlCommand(@"
                SELECT COUNT(*) FROM dbo.Users
                WHERE RoleID = @admin AND IsActive = 1 AND UserID <> @id", con, tx);
            cmd.Parameters.AddWithValue("@admin", AdminRoleId);
            cmd.Parameters.AddWithValue("@id", excludeUserId);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>Writes one audit row inside the caller's transaction.</summary>
        public static void WriteAudit(SqlConnection con, SqlTransaction tx, int actingUserId,
            string action, string entity, string? entityId, string? oldValue, string? newValue)
        {
            using var cmd = new SqlCommand(@"
                INSERT INTO dbo.AuditLogs (UserID, Action, EntityName, EntityID, OldValue, NewValue)
                VALUES (@u, @a, @e, @eid, @o, @n)", con, tx);
            cmd.Parameters.AddWithValue("@u", actingUserId);
            cmd.Parameters.AddWithValue("@a", action);
            cmd.Parameters.AddWithValue("@e", entity);
            cmd.Parameters.AddWithValue("@eid", (object?)entityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@o", (object?)oldValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@n", (object?)newValue ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }
    }
}