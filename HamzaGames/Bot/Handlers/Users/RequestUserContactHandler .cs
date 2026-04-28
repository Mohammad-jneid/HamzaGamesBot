using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using HamzaGamesBot;
using HamzaGamesBot.Services;
using HamzaGamesBusiness;
using HamzaGamesData;
using nerderies.TelegramBotApi.DTOS;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Bot.Handlers.UserManagement;


public class RequestUserContactHandler : IStateHandler
{
    private readonly MenuService _menuService;
    private readonly clsUsers _User;
    private readonly BotStateManager _stateManager;

    public RequestUserContactHandler(clsUsers User, BotStateManager stateManager, MenuService menuService   )
    {
        _User = User;
        _stateManager = stateManager;
        _menuService = menuService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToVerifyNumber ;


    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
         if (context.Message?.Contact?.UserId != context?.Message?.From?.Id) return;
        
        var newUser = new UserCreateDTO
        {
            TelegramId = context.ChatId,
            Username = context.Message.Chat.Username ?? string.Empty,
        };

        if (await _User.AddAsync(newUser) != -1)
        {
            await context.BotClient.SendMessage(
            chatId: context.ChatId,
            text: "تم التحقق !",
            replyMarkup: new ReplyKeyboardRemove()
            );
            await _menuService.ShowStartTheBotMenue(context.Message, context.BotClient);
        }
        else
        {
            context.BotClient.SendMessage(context.ChatId, "خطأ");
        }
    }
} 