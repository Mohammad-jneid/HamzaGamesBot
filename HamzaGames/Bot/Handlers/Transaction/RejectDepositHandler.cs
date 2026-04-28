using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;

public class RejectDepositHandler : IBotCallbackHandler
{
    private readonly TransactionsBotService _transactionsService;

    public RejectDepositHandler(TransactionsBotService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("RejectDeposit_") ?? false &&
        !callbackData.StartsWith("RejectDepositWithNote_");

    public async Task HandleAsync(BotContext context)
    {
        string data = context.CallbackData.Replace("RejectDeposit_", "");
        string[] mess = data.Split('_');

        string userId = mess[0];
        string transactionId = mess[1];

        if (!long.TryParse(userId, out long userTelegramId) || userTelegramId <= 0)
        {
            await context.BotClient.SendMessage(context.ChatId, $"❌ Invalid user ID: {userId}");
            return;
        }

        await _transactionsService.RejectDeposit(context.ChatId,context, context.BotClient, userTelegramId, transactionId);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}