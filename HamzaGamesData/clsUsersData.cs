using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;

namespace HamzaGamesData
{
    public class clsUsersData
    {

        public  async Task<List<UserDTO>> GetAllAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Users ORDER BY UserId";
                var result = await con.QueryAsync<UserDTO>(query);
                return result.ToList();
            }
        }
        public static async Task<long[]> Get_AdminsIDs()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "select TelegramId from users where role = 1";
                var result = await con.QueryAsync<long>(query);
                return result.ToArray();
            }
        }
        
        public  async Task<bool> IsUserExistsAsync(long telegramId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                const string query = "SELECT COUNT(1) FROM Users WHERE TelegramId = @TelegramId";

                int count = await con.ExecuteScalarAsync<int>(query, new
                {
                    TelegramId = telegramId
                });

                return count > 0;
            }
        }


        public  async Task<UserDTO?> GetUserByTelegramIdAsync(long telegramId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                const string query = "SELECT * FROM Users WHERE TelegramId = @TelegramId";

                return await con.QueryFirstOrDefaultAsync<UserDTO>(
                    query,
                    new { TelegramId = telegramId }
                );
            }
        }
        

        public  async Task<bool> LoginAsync(long telegramId, string password)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT count(1) FROM Users WHERE TelegramId = @TelegramId AND Password = @Password";
                int result = await con.ExecuteScalarAsync<int>(query, new
                {
                    TelegramId = telegramId,
                    Password = password
                });
                return result > 0;
            }
        }


        public  async Task<int> AddAsync(UserCreateDTO dto)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    INSERT INTO Users (TelegramId, Username) 
                    VALUES (@TelegramId, @Username );
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

                return await con.ExecuteScalarAsync<int>(query, new
                {
                    TelegramId = dto.TelegramId,
                    Username = (object)dto.Username ?? DBNull.Value,
                    Role = 0
                });
            }
        }


        public async Task<bool> UpdateAsync(UserUpdateDTO dto)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Users 
                    SET Username = @Username, 
                        Password = @Password,
                        Role = @Role,
                        Balance = @Balance,
                        UpdatedAt = GETDATE()
                    WHERE TelegramId = @TelegramId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TelegramId = dto.TelegramId,
                    Username = (object)dto.Username ?? DBNull.Value,
                    Password = (object)dto.Password ?? DBNull.Value,
                    Role = dto.Role, // bool to bit conversion is automatic
                    Balance = (object)dto.Balance ?? DBNull.Value
                });
                return rowsAffected > 0;
            }
        }


        public async Task<bool> DeleteAsync(long TelegramId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "DELETE FROM Users WHERE TelegramId = @TelegramId";
                var rowsAffected = await con.ExecuteAsync(query, new { TelegramId = TelegramId });
                return rowsAffected > 0;
            }
        }


        public async Task<bool> UpdateUsernameAsync(long TelegramId, string username)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Users 
                    SET Username = @Username, 
                        UpdatedAt = GETDATE()
                    WHERE TelegramId = @TelegramId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TelegramId = TelegramId,
                    Username = (object)username ?? DBNull.Value
                });
                return rowsAffected > 0;
            }
        }


        public async Task<bool> UpdatePasswordAsync(long TelegramId, string password)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Users 
                    SET Password = @Password, 
                        UpdatedAt = GETDATE()
                    WHERE TelegramId = @TelegramId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TelegramId = TelegramId,
                    Password = (object)password ?? DBNull.Value
                });
                return rowsAffected > 0;
            }
        }
        

        public async Task<bool> UpdateRoleAsync(long TelegramId, bool isAdmin)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Users 
                    SET Role = @Role, 
                        UpdatedAt = GETDATE()
                    WHERE TelegramId = @TelegramId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TelegramId = TelegramId,
                    Role = isAdmin
                });
                return rowsAffected > 0;
            }
        }


        public async Task<bool> RenewBalance(long TelegramId, decimal Balance)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Users 
                    SET Balance = @Balance,
                         UpdatedAt = GETDATE()
                    WHERE TelegramId = @TelegramId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TelegramId = TelegramId,
                    Balance = Balance
                });
                return rowsAffected > 0;
            }
        }
         


        public async Task<bool> UpdateBalanceIDAsync(long TelegramId, decimal? Balance)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Users 
                    SET Balance = @Balance, 
                        UpdatedAt = GETDATE()
                    WHERE TelegramId = @TelegramId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TelegramId = TelegramId,
                    Balance = (object)Balance ?? DBNull.Value
                });
                return rowsAffected > 0;
            }
            
        }


        public async Task<List<UserDTO>> FindUserByTelegramIdOrSearchUsername(string searchTerm)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Users 
                    WHERE CAST(TelegramId AS NVARCHAR) LIKE @SearchTerm
                       OR Username LIKE @SearchTerm
                    ORDER BY UserId";

                var result = await con.QueryAsync<UserDTO>(query, new
                {
                    SearchTerm = $"%{searchTerm}%"
                });
                return result.ToList();
            }
        }

        
        public async Task<int> GetUserCountAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Users";
                return await con.ExecuteScalarAsync<int>(query);
            }
        }


        public async Task<decimal> GetBalance(long TelegramID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT Balance FROM Users where TelegramID = @TelegramID";
                return await con.ExecuteScalarAsync<decimal>(query,new {TelegramID});
            }
        }
        

        public async Task<int> GetUserIdBuTelegramID(long TelegramID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT UserID FROM Users where TelegramID = @TelegramID";
                return await con.ExecuteScalarAsync<int>(query, new { TelegramID });
            }
        }


        public async Task<List<UserDTO>> GetUsersDataByRoleAsync(bool isAdmin)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Users 
                    WHERE Role = @Role
                    ORDER BY UserId";

                var result = await con.QueryAsync<UserDTO>(query, new { Role = isAdmin });
                return result.ToList();
            }
        }
    }
}