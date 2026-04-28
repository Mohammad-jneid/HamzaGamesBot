using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBusiness;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

public class StartHandler : IMessageHandler
{
    private readonly MenuService _menuService;
    clsUsers _User;

    public StartHandler(MenuService menuService,clsUsers clsUsers)
    {
        _User = clsUsers;
        _menuService = menuService;
    }

    public bool CanHandle(string messageText)
        => messageText?.Equals("/start", StringComparison.OrdinalIgnoreCase) ?? false;

    public async Task HandleAsync(BotContext context)
    {


        bool userExists = await _User.IsUserExistsAsync(context.ChatId);
        if (!userExists)
        {
            var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
            session.CurrentState = UserState.AwaitingToVerifyNumber;
            await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);
            var keyboard = new ReplyKeyboardMarkup(new[]
            {
                new KeyboardButton("✅ Verify (Share Contact)")
                {
                    RequestContact = true
                }
           })
            {
                ResizeKeyboard = true,
                OneTimeKeyboard = true
            };

            await context.BotClient.SendMessage(
                chatId: context.Message.Chat.Id,
                text: "Please verify you are human by sharing your contact:",
                replyMarkup: keyboard
            );

            return; // stop processing until verified
        }

            await _menuService.ShowStartTheBotMenue(context.Message, context.BotClient);
    }
}