using HamzaGames.Bot;

public interface IMessageHandler
{
    bool CanHandle(string messageText);
    Task HandleAsync(BotContext context);
}

public interface IPhotoHandler : IMessageHandler
{ 
}