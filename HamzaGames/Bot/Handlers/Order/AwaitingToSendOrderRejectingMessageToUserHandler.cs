using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingToSendOrderRejectingMessageToUserHandler : IStateHandler
{
    private readonly OrdersService _ordersService;

    public AwaitingToSendOrderRejectingMessageToUserHandler(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToSendOrderRejectingMessageToUser;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        long userTelegramId = session.UserIDToSendByAdmin;
        await _ordersService.OrderMessageRejection(context.ChatId, context.BotClient, userTelegramId, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}