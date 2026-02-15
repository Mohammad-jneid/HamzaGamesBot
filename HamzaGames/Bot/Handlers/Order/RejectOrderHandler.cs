using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers.Orders;

public class RejectOrderHandler : IBotCallbackHandler
{
    private readonly OrdersService _ordersService;

    public RejectOrderHandler(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("RejectOrder_") ?? false &&
        !callbackData.StartsWith("RejectOrderWithoutNote_");

    public async Task HandleAsync(BotContext context)
    {
        string data = context.CallbackData.Replace("RejectOrder_", "");
        string[] mess = data.Split('_');

        if (!int.TryParse(mess[0], out int orderId) ||
            !long.TryParse(mess[1], out long userTelegramId))
        {
            await context.BotClient.SendMessage(context.ChatId, "❌ Order data is invalid.");
            return;
        }

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToSendOrderRejectingMessageToUser;
        session.UserIDToSendByAdmin = userTelegramId;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _ordersService.RejectOrder(context.ChatId, context.BotClient, orderId, userTelegramId);
    }
}