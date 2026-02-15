using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using HamzaGamesData.DTOs;

namespace HamzaGamesData
{
    public class clsGamesData
    {
        public   async Task<List<GameDTO>> GetAllAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Games ORDER BY GameName";
                var result = await con.QueryAsync<GameDTO>(query);
                return result.ToList();
            }
        }

        public   async Task<List<GameDTO>> GetActiveAsync()
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Games WHERE IsActive = 1 ORDER BY GameName";
                var result = await con.QueryAsync<GameDTO>(query);
                return result.ToList();
            }
        }

        public   async Task<GameDTO> GetByIdAsync(int gameId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Games WHERE GameId = @GameId";
                return await con.QueryFirstOrDefaultAsync<GameDTO>(query, new { GameId = gameId });
            }
        }
        public async Task<string> GetGameNameByGameID(int gameId)  // PascalCase parameter
        {
            using var con = new SqlConnection(clsSettings.ConnectionString);

            string query = @"SELECT GameName FROM Games WHERE GameID = @gameId";

            return await con.QueryFirstOrDefaultAsync<string>(query, new { gameId });
        }
        public async Task<GameDTO> GetByNameAsync(string gameName)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT * FROM Games WHERE GameName = @GameName";
                return await con.QueryFirstOrDefaultAsync<GameDTO>(query, new { GameName = gameName });
            }
        }

        public async Task<int> AddAsync(string gameName)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    INSERT INTO Games (GameName) 
                    VALUES (@GameName);
                    SELECT CAST(SCOPE_IDENTITY() AS INT)";

                return await con.ExecuteScalarAsync<int>(query, new { GameName = gameName });
            }
        }

        public async Task<bool> UpdateAsync(int gameId, string gameName)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = @"
                    UPDATE Games 
                    SET GameName = @GameName
                    WHERE GameId = @GameId";

                var rowsAffected = await con.ExecuteAsync(query, new
                {
                    GameId = gameId,
                    GameName = gameName
                });
                return rowsAffected > 0;
            }
        }

        public async Task<bool> DeleteAsync(int gameId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "DELETE FROM Games WHERE GameId = @GameId";
                var rowsAffected = await con.ExecuteAsync(query, new { GameId = gameId });
                return rowsAffected > 0;
            }
        }

        public async Task<bool> ToggleActiveAsync(int gameId)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "UPDATE Games SET IsActive = IsActive ^ 1 WHERE GameId = @GameId";
                var rowsAffected = await con.ExecuteAsync(query, new { GameId = gameId});
                return rowsAffected > 0;
            }
        }
        

        public async Task<bool> CheckGameExistsAsyncByID(int GameID)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(1) FROM Games WHERE GameID = @GameID";
                var count = await con.ExecuteScalarAsync<int>(query, new { GameID = GameID });
                return count > 0;
            }
        }
         
        public async Task<bool> CheckGameExistsAsync(string gameName)
        {
            using (SqlConnection con = new SqlConnection(clsSettings.ConnectionString))
            {
                string query = "SELECT COUNT(1) FROM Games WHERE GameName = @GameName";
                var count = await con.ExecuteScalarAsync<int>(query, new { GameName = gameName });
                return count > 0;
            }
        }
    }
}