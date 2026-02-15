using HamzaGames.Bot;

public class StateRouter
{
    private readonly IReadOnlyList<IStateHandler> _handlers;

    public StateRouter(IEnumerable<IStateHandler> handlers)
    {
        _handlers = handlers.ToList();
    }

    public async Task RouteAsync(BotContext context, UserSession session, string messageText)
    {
        var handler = _handlers.FirstOrDefault(h => h.CanHandle(session.CurrentState));

        if (handler != null)
        {
            await handler.HandleAsync(context, session, messageText);
        }
    }
}