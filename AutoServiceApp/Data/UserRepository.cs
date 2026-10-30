using System.Collections.Generic;
using System.Data.SqlClient;
using AutoServiceApp.Models;
using AutoServiceApp.Services;

namespace AutoServiceApp.Data
{
    public class UserRepository
    {
        private const string SelectUsers =
            "SELECT u.UserID, u.Login, u.RoleID, r.RoleName, u.ClientID, c.FullName, u.IsActive " +
            "FROM Users u JOIN Roles r ON u.RoleID = r.RoleID " +
            "LEFT JOIN Clients c ON u.ClientID = c.ClientID ";

        public User Authenticate(string login, string password)
        {
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(SelectUsers + "WHERE u.Login = @Login AND u.PasswordHash = @Hash", con))
                {
                    cmd.Parameters.AddWithValue("@Login", login.Trim());
                    cmd.Parameters.AddWithValue("@Hash", PasswordHasher.Hash(password));
                    using (var r = cmd.ExecuteReader())
                        return r.Read() ? Read(r) : null;
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        public bool LoginExists(string login)
        {
            return Exists("SELECT COUNT(*) FROM Users WHERE Login = @Value", login.Trim());
        }

        public bool PhoneExists(string phone)
        {
            return Exists("SELECT COUNT(*) FROM Clients WHERE Phone = @Value", phone.Trim());
        }

        /// <summary>Регистрация: создаётся клиент и связанная с ним учётная запись в одной транзакции.</summary>
        public void RegisterClient(string login, string password, string fullName, string phone, string email)
        {
            try
            {
                using (var con = Db.Open())
                using (var tr = con.BeginTransaction())
                {
                    try
                    {
                        var cmdClient = new SqlCommand(
                            "INSERT INTO Clients (FullName, Phone, Email, TypeID) OUTPUT INSERTED.ClientID " +
                            "VALUES (@FullName, @Phone, @Email, 1)", con, tr);
                        cmdClient.Parameters.AddWithValue("@FullName", fullName.Trim());
                        cmdClient.Parameters.AddWithValue("@Phone", phone.Trim());
                        cmdClient.Parameters.AddWithValue("@Email", Db.ToDb(email));
                        int clientId = (int)cmdClient.ExecuteScalar();

                        var cmdUser = new SqlCommand(
                            "INSERT INTO Users (Login, PasswordHash, RoleID, ClientID) " +
                            "VALUES (@Login, @Hash, @RoleID, @ClientID)", con, tr);
                        cmdUser.Parameters.AddWithValue("@Login", login.Trim());
                        cmdUser.Parameters.AddWithValue("@Hash", PasswordHasher.Hash(password));
                        cmdUser.Parameters.AddWithValue("@RoleID", (int)UserRole.Client);
                        cmdUser.Parameters.AddWithValue("@ClientID", clientId);
                        cmdUser.ExecuteNonQuery();

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(SelectUsers + "ORDER BY u.UserID", con))
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Read(r));
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
            return list;
        }

        public List<Role> GetRoles()
        {
            var list = new List<Role>();
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand("SELECT RoleID, RoleName FROM Roles ORDER BY RoleID", con))
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(new Role { RoleID = r.GetInt32(0), RoleName = r.GetString(1) });
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
            return list;
        }

        public void Update(int userId, int roleId, bool isActive)
        {
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(
                    "UPDATE Users SET RoleID = @RoleID, IsActive = @IsActive WHERE UserID = @UserID", con))
                {
                    cmd.Parameters.AddWithValue("@RoleID", roleId);
                    cmd.Parameters.AddWithValue("@IsActive", isActive);
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        private static bool Exists(string sql, string value)
        {
            try
            {
                using (var con = Db.Open())
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Value", value);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
            catch (SqlException ex) { throw AppDataException.From(ex); }
        }

        private static User Read(SqlDataReader r)
        {
            return new User
            {
                UserID = r.GetInt32(0),
                Login = r.GetString(1),
                RoleID = r.GetInt32(2),
                RoleName = r.GetString(3),
                ClientID = r.IsDBNull(4) ? (int?)null : r.GetInt32(4),
                ClientName = r.IsDBNull(5) ? "" : r.GetString(5),
                IsActive = r.GetBoolean(6)
            };
        }
    }
}
