using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using HamzaGamesBusiness;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers.Admin;

public class ShowPaymentMethodPriceToRenewHandler : IBotCallbackHandler
{
    public ShowPaymentMethodPriceToRenewHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("ShowPaymentMethodPriceToRenew_") ?? false;
    private readonly PaymentBotService _paymentService;

    public async Task HandleAsync(BotContext context)
    {
        string paymentId = context.CallbackData.Replace("ShowPaymentMethodPriceToRenew_", "");

        if (!int.TryParse(paymentId, out int paymentMethodId))
        {
            await context.BotClient.SendMessage(context.ChatId, $"❌ Invalid payment ID: {paymentId}");
            return;
        }

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToRenewPaymentMethod;
        session.PaymentMethodID = paymentMethodId;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _paymentService. ShowPaymentMethodPriceToRenew_(context.ChatId, context.BotClient, paymentMethodId);
    }
     
}