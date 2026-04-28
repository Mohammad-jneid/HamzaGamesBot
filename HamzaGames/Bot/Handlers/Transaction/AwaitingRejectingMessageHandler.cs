using HamzaGames.Bot;
using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingRejectingMessageHandler : IStateHandler
{
    private readonly TransactionsBotService _transactionsService;

    public AwaitingRejectingMessageHandler(TransactionsBotService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingRejectingMessage;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        long userTelegramId = session.UserIDToSendByAdmin;
        await _transactionsService.RejectingTransactionMessage(context.ChatId,context,userTelegramId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}