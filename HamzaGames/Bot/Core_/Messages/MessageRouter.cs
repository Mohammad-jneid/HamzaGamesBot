using Telegram.Bot;

namespace HamzaGames.Bot.Core_.Messages;

public class MessageRouter 
{
    private readonly IReadOnlyList<IMessageHandler> _handlers;
    private readonly StateRouter _stateRouter;   

    public MessageRouter(IEnumerable<IMessageHandler> handlers, StateRouter stateRouter)
    {
        _handlers = handlers.ToList();
        _stateRouter = stateRouter; 
    }

    public async Task RouteAsync(BotContext context)
    {
        if (context.Update?.Message == null) return;

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);

        // Handle the /start command separately to ensure it takes precedence 
        if (!string.IsNullOrEmpty(context.MessageText) &&
            context.MessageText.StartsWith("/start", StringComparison.OrdinalIgnoreCase))
        {
            
            var startHandler = _handlers.FirstOrDefault(h =>
                h.CanHandle(context.MessageText));

            if (startHandler != null)
            {
                
                await startHandler.HandleAsync(context);
                return;
            }
        }
        // Handle photo messages with a dedicated handler
        if (context.Update.Message.Photo != null)
        {
            var handler = _handlers.FirstOrDefault(h => h is IPhotoHandler);
            if (handler != null)
            {
                await handler.HandleAsync(context);
            }
            return;
        }

        // If the user has an active state, route the message to the state router
        if (session.CurrentState != UserState.None)
        {
            await _stateRouter.RouteAsync(context, session, context.MessageText);
            return;
        }

        // Handle text messages with the appropriate handler
        if (!string.IsNullOrEmpty(context.MessageText))
        {
            var handler = _handlers.FirstOrDefault(h => h.CanHandle(context.MessageText));

            if (handler != null)
            {
                await handler.HandleAsync(context);
            } return;
        }

      

    }
}
