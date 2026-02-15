using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace HamzaGamesData
{
    public class clsPaymentMethodsData
    {
        public  async Task<List<PaymentMethodDTO>> GetAllAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM PaymentMethods ORDER BY Name";
                var result = await con.QueryAsync<PaymentMethodDTO>(query);
                return result.ToList();
            }
        }
                   
        public  async Task<PaymentMethodDTO> GetByIdAsync(int PaymentMethodID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                                                                    
                string query = "SELECT * FROM PaymentMethods WHERE PaymentMethodID = @PaymentMethodID";
                return await con.QueryFirstOrDefaultAsync<PaymentMethodDTO>(query, new { PaymentMethodID = PaymentMethodID });
            }
        }

        public async Task<PaymentMethodDTO> GetByNameAsync(string name)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM PaymentMethods WHERE Name = @Name";
                return await con.QueryFirstOrDefaultAsync<PaymentMethodDTO>(query, new { Name = name });
            }
        }

        public async Task<int> AddAsync(string name, string accountInfo)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    INSERT INTO PaymentMethods (Name, AccountInfo ) 
                    VALUES (@Name, @AccountInfo );
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

                return await con.ExecuteScalarAsync<int>(query, new
                {
                    Name = name,
                    AccountInfo = accountInfo,
                 });
            }
        }
/*
        public static async Task<bool> UpdateInfoAsync(int methodId,string accountInfo)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE PaymentMethods 
                         AccountInfo = @AccountInfo
                     WHERE MethodId = @MethodId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    MethodId = methodId,
                     AccountInfo = accountInfo
                 });

                return rowsAffected > 0;
            }
        }
*/
        public async Task<bool> DeleteAsync(int PaymentMethodID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "DELETE FROM PaymentMethods WHERE PaymentMethodID = @PaymentMethodID";
                var rowsAffected = await con.ExecuteAsync(query, new { PaymentMethodID = PaymentMethodID });
                return rowsAffected > 0;
            }
        }

        public async Task<bool> ToggleActiveStatusAsync(int PaymentMethodID, bool isActive)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE PaymentMethods 
                    SET IsActive = CASE 
                    WHEN IsActive = 1 THEN 0 
                    ELSE 1  END
                    WHERE PaymentMethodID = @PaymentMethodID
";

                var rowsAffected = await con.ExecuteAsync(query, new { PaymentMethodID = PaymentMethodID, IsActive = isActive });
                return rowsAffected > 0;
            }
        }


        public async Task<List<PaymentMethodDTO>> GetActiveMethodsAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM PaymentMethods WHERE IsActive = 1 ORDER BY Name";
                var result = await con.QueryAsync<PaymentMethodDTO>(query);
                return result.ToList();
            }
        }

        
         
        public async Task<bool> RenewPrice(int PaymentMethodID, decimal Price)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE PaymentMethods 
                    SET Price = @Price
                    WHERE PaymentMethodID = @PaymentMethodID";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    PaymentMethodID = PaymentMethodID,
                    Price = Price
                });
                return rowsAffected > 0;
            }
        }
     
public   async Task<bool> UpdateAccountInfoAsync(int PaymentMethodID, string accountInfo)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE PaymentMethods 
                    SET AccountInfo = @AccountInfo
                    WHERE PaymentMethodID = @PaymentMethodID";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    PaymentMethodID = PaymentMethodID,
                    AccountInfo = accountInfo
                });
                return rowsAffected > 0;
            }
        }
    }
}