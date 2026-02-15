using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;
public class ShowInstructionToSendMoneyHandler : IBotCallbackHandler
{
    private readonly TransactionsBotService _transactionsService;

    public ShowInstructionToSendMoneyHandler(TransactionsBotService transactionsService)
    {
        _transactionsService = transactionsService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("ShowInstructionToSendMoney_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string methodId = context.CallbackData.Replace("ShowInstructionToSendMoney_", "");

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToSendTheAmountOfDepositToCheck;

        if (!int.TryParse(methodId, out int paymentId))
        {
            await context.BotClient.SendMessage(context.ChatId, "❌ طريقة دفع غير صالحة.");
            return;
        }

        session.PaymentMethodID = paymentId;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _transactionsService.ShowInstructionToSendMoney(context.ChatId, context.BotClient, paymentId);
    }
}