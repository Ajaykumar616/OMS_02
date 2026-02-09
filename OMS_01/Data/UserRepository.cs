using Microsoft.Data.SqlClient;
using OMS_01.Data.Interface;
using OMS_01.Models;

namespace OMS_01.Data
{
    public class UserRepository:IUserRepository
    {
        private readonly DbHelper _db;
        public UserRepository(DbHelper db)
        {
            _db = db;
        }
        public void CreateUser(User user) 
        { 
            string query = @"INSERT INTO Users (Username, Email, PasswordHash, IsActive) VALUES (@Username, @Email, @PasswordHash, @IsActive)"; 
            var parameters = new[] 
            {
                new SqlParameter("@Username", user.Username), 
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PasswordHash", user.PasswordHash), 
                new SqlParameter("@IsActive", user.IsActive) }; 
            _db.ExecuteNonQuery(query, parameters);
        }
        public User GetUserById(long userId)
        { 
            string query = "SELECT UserId, Username, Email, PasswordHash, CreatedDate, IsActive FROM Users WHERE UserId=@UserId"; 
            var parameters = new[]
            { 
                new SqlParameter("@UserId", userId) };
            using var reader = _db.ExecuteReader(query, parameters);
            if (reader.Read()) 
            { 
                return new User 
                {
                    UserId = reader.GetInt64(0),
                    Username = reader.GetString(1),
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    CreatedDate = reader.GetDateTime(4), 
                    IsActive = reader.GetBoolean(5) };
            } 
            return null;
        }
        public User GetUserByUsername(string username) 
        { 
            string query = "SELECT UserId, Username, Email, PasswordHash, CreatedDate, IsActive FROM Users WHERE Username=@Username";
            var parameters = new[] 
            { 
                new SqlParameter("@Username", username) };
            using var reader = _db.ExecuteReader(query, parameters);
            if (reader.Read()) 
            {
                return new User 
                { 
                    UserId = reader.GetInt64(0),
                    Username = reader.GetString(1), 
                    Email = reader.GetString(2),
                    PasswordHash = reader.GetString(3),
                    CreatedDate = reader.GetDateTime(4),
                    IsActive = reader.GetBoolean(5) }; 
            } 
            return null;
        
        }
        public List<string> GetUserRoles(long userId)
        {
            string query = @"SELECT r.RoleName
                     FROM UserRoles ur
                     INNER JOIN Roles r ON ur.RoleId = r.RoleId
                     WHERE ur.UserId = @UserId";

            var parameters = new[] { new SqlParameter("@UserId", userId) };
            var roles = new List<string>();

            using var reader = _db.ExecuteReader(query, parameters);
            while (reader.Read())
            {
                roles.Add(reader.GetString(0));
            }
            return roles;
        }




    }
}
