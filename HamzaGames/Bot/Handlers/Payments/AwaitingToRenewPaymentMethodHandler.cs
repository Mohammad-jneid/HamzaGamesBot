using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingToRenewPaymentMethodHandler : IStateHandler
{
    private readonly PaymentBotService _paymentService;

    public AwaitingToRenewPaymentMethodHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToRenewPaymentMethod;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        int paymentMethodId = session.PaymentMethodID;
        await _paymentService.EditPaymentPrice(context.ChatId, context.BotClient, paymentMethodId, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}