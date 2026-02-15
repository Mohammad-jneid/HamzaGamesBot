namespace HamzaGamesData.DTOs
{
        public class GameDTO
        {
            public int GameId { get; set; }
            public string GameName { get; set; }
            public bool IsActive { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
