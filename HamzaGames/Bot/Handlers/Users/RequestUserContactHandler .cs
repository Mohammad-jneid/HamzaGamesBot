using HamzaGames.Bot.Core_.Callback;
using HamzaGamesBot.Services;
using Telegram.Bot;
using HamzaGamesBot;
using Telegram.Bot.Types.ReplyMarkups;
using HamzaGamesData;
using Telegram.Bot.Types;
using HamzaGamesBusiness;

namespace HamzaGames.Bot.Handlers.UserManagement;

public class RequestUserContactHandler : IBotCallbackHandler
{
    private readonly clsUsers _User;
    private readonly BotStateManager _stateManager;

    public RequestUserContactHandler(clsUsers User, BotStateManager stateManager)
    {
        _User= User;
        _stateManager = stateManager;
    }

    public bool CanHandle(string callbackData) => callbackData == "request_contact";

    public async Task HandleAsync(BotContext context)
    {
        var newUser = new UserCreateDTO
        {
            TelegramId = context.ChatId,
            Username = context.Message.Chat.Username ?? string.Empty,
        };

        await _User.AddAsync(newUser);

    }
}