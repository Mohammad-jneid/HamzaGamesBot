using HamzaGames.Bot.Core_.Callback;
using HamzaGamesBusiness;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using HamzaGames.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class SeePaymentMethodsHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "See_Payment_Methods";
    private readonly PaymentBotService _paymentService;

    public SeePaymentMethodsHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public async Task HandleAsync(BotContext context)
    {
        // await context.StateManager.ClearAsync(context.TelegramUserId);
        await _paymentService. See_Payment_Methods(context.ChatId, context.BotClient);
    }
      
}