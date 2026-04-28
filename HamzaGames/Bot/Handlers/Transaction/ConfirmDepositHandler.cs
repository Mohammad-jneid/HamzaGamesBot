using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class ConfirmDepositHandler : IBotCallbackHandler
{
    private readonly TransactionsBotService _transactionsService;

    public ConfirmDepositHandler(TransactionsBotService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("ConfirmDeposit_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string data = context.CallbackData.Replace("ConfirmDeposit_", "");
        string[] mess = data.Split('_');

        string userId = mess[0];
        string transactionId = mess[1];

        await _transactionsService.ConfirmDeposit(context.ChatId,context, context.BotClient, userId, transactionId);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}