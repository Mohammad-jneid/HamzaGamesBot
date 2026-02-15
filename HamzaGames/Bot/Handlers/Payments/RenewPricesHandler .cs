using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using HamzaGamesBusiness;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Bot.Handlers.Admin;

public class RenewPricesHandler : IBotCallbackHandler
{
    public RenewPricesHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    public bool CanHandle(string callbackData) => callbackData == "RenewPrices";
    private readonly PaymentBotService _paymentService;

    public async Task HandleAsync(BotContext context)
    {
        await _paymentService. ListPaymentMethodsToRenew(context.ChatId, context.BotClient);
    }
     
}