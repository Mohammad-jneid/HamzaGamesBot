using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using System.Reflection.Metadata.Ecma335;
using Telegram.Bot;

public class EnterNewPaymentInfo : IBotCallbackHandler
{
    private readonly PaymentBotService _paymentService;

    public EnterNewPaymentInfo(PaymentBotService paymentService)
    {
        _paymentService = paymentService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("EnterNewPaymentInfo_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string methodId = context.CallbackData.Replace("EnterNewPaymentInfo_", "");

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingEditInfoMethods;


        if (!int.TryParse(methodId.Trim(), out int id))
        {
            await context.BotClient.SendMessage(
                chatId: context.ChatId,
                text: "❌ معرف الطريقة غير صحيح."
            );
            return;
        }

        session.PaymentMethodID = id;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);
        context.BotClient?.SendMessage(context.ChatId, "ادخل عنوان الحساب الجديد") ;
    }
}
 