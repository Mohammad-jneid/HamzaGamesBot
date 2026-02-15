using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using HamzaGamesData.DTOs;

namespace HamzaGamesData
{
    public class clsOrdersData
    {
        public   async Task<List<OrderDTO>> GetAllAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Orders ORDER BY CreatedAt DESC";
                var result = await con.QueryAsync<OrderDTO>(query);
                return result.ToList();
            }
        }

        public async Task<OrderDTO> GetByIdAsync(int orderId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Orders WHERE OrderId = @OrderId";
                return await con.QueryFirstOrDefaultAsync<OrderDTO>(query, new { OrderId = orderId });
            }
        } 


        public async Task<OrderDTO> GetLastOrderByUserID(int userId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Orders 
                    WHERE UserId = @UserId
                    ORDER BY CreatedAt DESC";

                return await con.QueryFirstOrDefaultAsync<OrderDTO>(query, new { UserId = userId });
                
            }
        }

        public async Task<List<OrderDTO>> GetByStatusAsync(byte status)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Orders 
                    WHERE Status = @Status
                    ORDER BY CreatedAt";

                var result = await con.QueryAsync<OrderDTO>(query, new { Status = status });
                return result.ToList();
            }
        }

        public async Task<List<OrderDTO>> GetByPackageIdAsync(int packageId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Orders 
                    WHERE PackageID = @PackageID
                    ORDER BY CreatedAt DESC";

                var result = await con.QueryAsync<OrderDTO>(query, new { PackageID = packageId });
                return result.ToList();
            }
        }

        public async Task<int> AddAsync(OrderCreateDTO dto)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    INSERT INTO Orders (UserId, AdminNotes, Status, PackageID) 
                    VALUES (@UserId, @AdminNotes, @status, @PackageID);
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

                return await con.ExecuteScalarAsync<int>(query, dto);
            }
        }

        public async Task<bool> UpdateAsync(OrderUpdateDTO dto)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Orders 
                    SET AdminNotes = @AdminNotes, 
                        Status = @Status,
                        DoneAt = @DoneAt,
                        OrderDetails = @OrderDetails
                    WHERE orderid = @orderid";
                //OrderDetails
                var rowsAffected = await con.ExecuteAsync(query, dto);
                return rowsAffected > 0;
            }
        }

        public async Task<bool> UpdateStatusAsync(int orderId, byte status)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Orders 
                    SET Status = @Status,
                        DoneAt = GETDATE()
                    WHERE OrderId = @OrderId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    OrderId = orderId,
                    Status = status
                });
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int orderId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "DELETE FROM Orders WHERE OrderId = @OrderId";
                var rowsAffected = await con.ExecuteAsync(query, new { OrderId = orderId });
                return rowsAffected > 0;
            }
        }

        public async Task<int> GetCountByStatusAsync(byte status)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Orders WHERE Status = @Status";
                return await con.ExecuteScalarAsync<int>(query, new { Status = status });
            }
        }

        public async Task<int> GetUserOrderCountAsync(int userId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(*) FROM Orders WHERE UserId = @UserId";
                return await con.ExecuteScalarAsync<int>(query, new { UserId = userId });
            }
        }
    }
}