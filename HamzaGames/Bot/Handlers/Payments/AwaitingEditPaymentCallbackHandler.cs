using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Microsoft.AspNetCore.Hosting.Infrastructure;

public class AwaitingEditPaymentMethodHandler : IStateHandler
{
    private readonly PaymentBotService _paymentService;

    public AwaitingEditPaymentMethodHandler(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }
    
    public bool CanHandle(UserState state) => state == UserState.AwaitingEditInfoMethods;


    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
         int paymentMethodId = session.PaymentMethodID;

        await _paymentService.EditInfoPayment(context, paymentMethodId);   
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }

}
 