using System.Collections.Generic;
using System.Threading.Tasks;
using HamzaGamesData;
using HamzaGamesData.DTOs;

namespace HamzaGamesBusiness
{
    public class clsGames
    {
        clsGamesData _Games;
        public clsGames(clsGamesData games)
        {
            _Games = games;
        }

        public async Task<List<GameDTO>> GetAllAsync()
        {
            return await _Games.GetAllAsync();
        }

        public async Task<List<GameDTO>> GetActiveAsync()
        {
            return await _Games.GetActiveAsync();
        }
        public async Task<string> GetGameNameByGameID(int Gameid)
        {
            return await _Games.GetGameNameByGameID(Gameid);
        }
        
        public async Task<GameDTO> GetByIdAsync(int gameId)
        {
            return await _Games.GetByIdAsync(gameId);
        }

        public async Task<GameDTO> GetByNameAsync(string gameName)
        {
            return await _Games.GetByNameAsync(gameName);
        }

        public async Task<int> AddAsync(string gameName)
        {
            return await _Games.AddAsync(gameName);
        }

        public async Task<bool> UpdateAsync(int gameId, string gameName)
        {
            return await _Games.UpdateAsync(gameId, gameName);
        }

        public async Task<bool> DeleteAsync(int gameId)
        {
            return await _Games.DeleteAsync(gameId);
        }

        public async Task<bool> ToggleActiveAsync(int gameId, bool isActive)
        {
            return await _Games.ToggleActiveAsync(gameId);
        }

        public async Task<bool> CheckGameExistsAsync(string gameName)
        {
            return await _Games.CheckGameExistsAsync(gameName);
        }


        public async Task<bool> CheckGameExistsAsyncByID(int GameID)
        {
            return await _Games.CheckGameExistsAsyncByID(GameID);
        }
    }
}