using HamzaGames.Bot;
using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingToAddOrderToPendingHandler : IStateHandler
{
    private readonly OrdersService _ordersService;

    public AwaitingToAddOrderToPendingHandler(OrdersService ordersService)
    {
        _ordersService = ordersService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToAddOrderToPedding;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _ordersService.AddOrderDetails(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}