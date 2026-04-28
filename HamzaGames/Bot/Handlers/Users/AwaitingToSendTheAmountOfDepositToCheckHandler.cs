using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBot.Services;
using System.Transactions;
using Telegram.Bot.Types;

public class AwaitingToSendTheAmountOfDepositToCheckHandler : IStateHandler
{
    private readonly TransactionsBotService _transaction;

    public AwaitingToSendTheAmountOfDepositToCheckHandler(TransactionsBotService transaction)
    {
        _transaction = transaction;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToSendTheAmountOfDepositToCheck;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    { 
        session.CurrentState = UserState.AwaitingToSendAmountOfDepositToTransfer;
        int paymentMethodId = session.PaymentMethodID;

        int transactionId = await _transaction.Deposit(context.ChatId, context.BotClient, paymentMethodId, messageText);

        if (transactionId != -1)
        {
            session.TransactionID = transactionId;
        }
        else return;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);
    }
}