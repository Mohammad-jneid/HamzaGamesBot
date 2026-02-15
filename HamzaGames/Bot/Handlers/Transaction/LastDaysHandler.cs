using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;

public class LastDaysHandler : IBotCallbackHandler
{
    private readonly TransactionsBotService _transactionsService;

    public LastDaysHandler(TransactionsBotService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("LastDays_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string days = context.CallbackData.Replace("LastDays_", "");

        if (!int.TryParse(days, out int lastDays))
        {
            await context.BotClient.SendMessage(context.ChatId, $"❌ Invalid days: {days}");
             return;
        }

        await _transactionsService.ListOfTransaction(context.ChatId, context.BotClient, lastDays);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}