using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using HamzaGamesData.DTOs;

namespace HamzaGamesData
{
    public class clsPackagesData
    {
        public   async Task<List<PackageDTO>> GetAllAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Packages ORDER BY PackageName";
                var result = await con.QueryAsync<PackageDTO>(query);
                return result.ToList();
            }
        }
        
        public   async Task<PackageDTO> GetPackageByPackageIDAsync(int PackageID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Packages 
                    WHERE PackageID = @PackageID";

                return  await con.QueryFirstOrDefaultAsync<PackageDTO>(query, new { PackageID = PackageID });
                
            }
        }

        public async Task<List<PackageDTO>> GetByGameIdAsync(int gameId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Packages 
                    WHERE GameID = @GameID
                    ORDER BY PackagePrice";

                var result = await con.QueryAsync<PackageDTO>(query, new { GameID = gameId });
                return result.ToList();
            }
        }

       
        public async Task<PackageDTO> GetByPackageIDAsync(int PackageID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Packages WHERE PackageID = @PackageID";
                return await con.QueryFirstOrDefaultAsync<PackageDTO>(query, new { PackageID = PackageID });
            }
        }

        public async Task<int> AddAsync(PackageDTO package)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    INSERT INTO Packages (PackageName, PackagePrice, GameID, PackageAmount) 
                    VALUES (@PackageName, @PackagePrice, @GameID, @PackageAmount)";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    PackageName = package.PackageName,
                    PackagePrice = package.PackagePrice,
                    GameID = package.GameID,
                    PackageAmount = package.PackageAmount
                });

                return rowsAffected ;
            }
        }
        
        public async Task<bool> UpdateAsync(int packageId, UpdatePackageDTO package)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Packages 
                    SET   PackagePrice = @PackagePrice, 
                        PackageAmount = @PackageAmount
                    WHERE PackageID = @PackageID";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    PackageID = packageId,
                    PackagePrice = package.PackagePrice,
                     PackageAmount = package.PackageAmount
                });

                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int packageId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "DELETE FROM Packages WHERE PackageID = @PackageID";
                var rowsAffected = await con.ExecuteAsync(query, new { PackageID = packageId });
                return rowsAffected > 0;
            }
        }

        public async Task<List<PackageDTO>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    SELECT * FROM Packages 
                    WHERE PackagePrice BETWEEN @MinPrice AND @MaxPrice
                    ORDER BY PackagePrice";

                var result = await con.QueryAsync<PackageDTO>(query, new
                {
                    MinPrice = minPrice,
                    MaxPrice = maxPrice
                });
                return result.ToList();
            }
        }

        public async Task<bool> CheckPackageExistsAsync(int PackageID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(1) FROM Packages WHERE PackageID = @PackageID";
                var count = await con.ExecuteScalarAsync<int>(query, new { PackageID = PackageID });
                return count > 0;
            }
        }

        public async Task<decimal> GetPackagePriceAsync(int packageId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT PackagePrice FROM Packages WHERE PackageID = @PackageID";
                return await con.ExecuteScalarAsync<decimal>(query, new { PackageID = packageId });
            }
        }
    }
}