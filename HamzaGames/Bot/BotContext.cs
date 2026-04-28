using HamzaGamesBot;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace HamzaGames.Bot;
 
public sealed class BotContext
{
    public CallbackQuery Callbackquery { get; set; }
    public long GroupID { get; set; }
    public string BotUserName { get; set; }
    public required ITelegramBotClient BotClient { get; init; }
    public required BotStateManager StateManager { get; init; }
    public required long ChatId { get; init; }
    public required long TelegramUserId { get; init; }
    public string? CallbackData { get; init; }
    public string? MessageText { get; init; }  
    public Message? Message { get; init; }
    public Update? Update { get; init; } 
}