using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;
public class RejectDepositWithNoteHandler : IBotCallbackHandler
{
    private readonly TransactionsBotService _transactionsService;

    public RejectDepositWithNoteHandler(TransactionsBotService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("RejectDepositWithNote_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string data = context.CallbackData.Replace("RejectDepositWithNote_", "");
        string[] mess = data.Split('_');

        string userId = mess[0];
        string transactionId = mess[1];

        if (!long.TryParse(userId, out long userTelegramId) || userTelegramId <= 0)
        {
            await context.BotClient.SendMessage(context.ChatId, $"❌ Invalid user ID: {userId}");
            return;
        }

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingRejectingMessage;
        session.UserIDToSendByAdmin = userTelegramId;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _transactionsService.RejectDeposit(context.ChatId, context, context.BotClient, userTelegramId, transactionId, true);
    }
}