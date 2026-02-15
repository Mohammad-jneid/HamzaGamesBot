using Dapper;
using HamzaGamesData.DTOs;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace HamzaGamesData
{
    public class clsTransactionsData
    {
        

        public   async Task<List<TransactionDTO>> GetAllAsync(int? lastDays = null)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Transactions";

                if (lastDays.HasValue && lastDays > 0)
                {
                    query += " WHERE CreatedAt >= DATEADD(day, -@LastDays, GETDATE())";
                }

                query += " ORDER BY CreatedAt DESC";

                var parameters = new { LastDays = lastDays };
                var result = await con.QueryAsync<TransactionDTO>(query, parameters);
                return result.ToList();
            }
        }

        public   async Task<TransactionDTO> GetByIdAsync(int transactionId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Transactions WHERE TransactionID = @TransactionID";
                return await con.QueryFirstOrDefaultAsync<TransactionDTO>(query, new { TransactionID = transactionId });
            }
        }

        public   async Task<List<TransactionDTO>> GetByUserIdAsync(int userId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Transactions 
                    WHERE UserId = @UserId
                    ORDER BY CreatedAt DESC";

                var result = await con.QueryAsync<TransactionDTO>(query, new { UserId = userId });
                return result.ToList();
            }
        }

        public   async Task<List<TransactionDTO>> GetByStatusAsync(byte status)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Transactions 
                    WHERE Status = @Status
                    ORDER BY CreatedAt DESC";

                var result = await con.QueryAsync<TransactionDTO>(query, new { Status = status });
                return result.ToList();
            }
        }

        public  async Task<List<TransactionDTO>> GetByPaymentMethodAsync(int paymentMethodId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Transactions 
                    WHERE PaymentMethods = @PaymentMethods
                    ORDER BY CreatedAt DESC";

                var result = await con.QueryAsync<TransactionDTO>(query, new { PaymentMethods = paymentMethodId });
                return result.ToList();
            }
        }

        public  async Task<int> AddAsync(TransactionCreateDTO dto)
        { 
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    INSERT INTO Transactions (UserId, Amount, Status, PaymentMethodID, TransactionType,transactionPrice) 
                    VALUES (@UserId, @Amount, @Status, @PaymentMethodID, @TransactionType,@transactionPrice);
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";
                 


                return await con.ExecuteScalarAsync<int>(query, dto);
            }
        }

        public async Task<bool> UpdateAsync(TransactionUpdateDTO dto)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Transactions 
                    SET Status = @Status
                    WHERE TransactionID = @TransactionID";

                var rowsAffected = await con.ExecuteAsync(query, dto);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> UpdateStatusAsync(int transactionId, byte status)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Transactions 
                    SET Status = @Status
                     WHERE TransactionID = @TransactionID";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    TransactionID = transactionId,
                    Status = status
                });
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int transactionId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "DELETE FROM Transactions WHERE TransactionID = @TransactionID";
                var rowsAffected = await con.ExecuteAsync(query, new { TransactionID = transactionId });
                return rowsAffected > 0;
            }
        }

        public async Task<decimal> GetUserTotalDepositsAsync(int userId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT SUM(Amount) 
                    FROM Transactions 
                    WHERE UserId = @UserId 
                    AND TransactionType = 1 
                    AND Status = 1";

                var result = await con.ExecuteScalarAsync<decimal?>(query, new { UserId = userId });
                return result ?? 0;
            }
        }

        public async Task<decimal> GetUserTotalWithdrawalsAsync(int userId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT SUM(Amount) 
                    FROM Transactions 
                    WHERE UserId = @UserId 
                    AND TransactionType = 0 
                    AND Status = 1";

                var result = await con.ExecuteScalarAsync<decimal?>(query, new { UserId = userId });
                return result ?? 0;
            }
        }

        public async Task<decimal> GetUserTotalByPaymentMethodAsync(int userId, int paymentMethodId, bool? transactionType = null)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT SUM(Amount) 
                    FROM Transactions 
                    WHERE UserId = @UserId 
                    AND PaymentMethods = @PaymentMethods";

                if (transactionType.HasValue)
                {
                    query += " AND TransactionType = @TransactionType";
                }

                query += " AND Status = 1";

                var parameters = new
                {
                    UserId = userId,
                    PaymentMethods = paymentMethodId,
                    TransactionType = transactionType
                };

                var result = await con.ExecuteScalarAsync<decimal?>(query, parameters);
                return result ?? 0;
            }
        }

        public  async Task<int> GetPendingCountAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Transactions WHERE Status = 0";
                return await con.ExecuteScalarAsync<int>(query);
            }
        }


        public async Task<byte> CheckTransactonComfirm(int TransactionID )
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT status FROM Transactions WHERE TransactionID = @TransactionID";
                return await con.ExecuteScalarAsync<byte>(query , new {TransactionID});
            }
        }

        
        public async Task<int> GetPendingCountByUserAsync(int userId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Transactions WHERE UserId = @UserId AND Status = 0";
                return await con.ExecuteScalarAsync<int>(query, new { UserId = userId });
            }
        }

        public   async Task<List<TransactionDTO>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Transactions 
                    WHERE CreatedAt BETWEEN @StartDate AND @EndDate
                    ORDER BY CreatedAt DESC";

                var result = await con.QueryAsync<TransactionDTO>(query, new
                {
                    StartDate = startDate,
                    EndDate = endDate
                });
                return result.ToList();
            }
        }
    }
}