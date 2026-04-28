using HamzaGames;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot.Core_.Messages;
using HamzaGames.Bot.Handlers.Admin;
using HamzaGamesBot.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.AspNetCore;
using HamzaGamesData;



var builder = WebApplication.CreateBuilder(args);

var token = builder.Configuration["TelegramBot:Token"] ??throw new InvalidOperationException("Token missing.");

clsSettings.Initialize(builder.Configuration);


builder.Services.Scan(scan => scan
    .FromAssemblies(
        typeof(Program).Assembly,                    
        typeof(HamzaGamesBusiness.clsUsers).Assembly,
        typeof(HamzaGamesData.clsUsersData).Assembly 
    )
    .AddClasses(classes => classes.Where(c =>
        c.Name.EndsWith("Service") ||
        c.Name.EndsWith("BotService") ||
        c.Name.StartsWith("cls") ||
        c.Name.EndsWith("Data") // زيادة تأكيد
    ))
    .AsSelf()
    .WithScopedLifetime());

builder.Services.Scan(scan => scan
    .FromAssemblyOf<IBotCallbackHandler>() // Or any type in your assembly
    .AddClasses(classes => classes.AssignableToAny(
        typeof(IBotCallbackHandler),
        typeof(IMessageHandler),
        typeof(IStateHandler)
    ))
    .AsImplementedInterfaces()
    .WithScopedLifetime());


builder.Services.AddScoped<BotStateManager>();       
builder.Services.AddScoped<CallbackRouter>();        
builder.Services.AddScoped<MessageRouter>();          
builder.Services.AddScoped<StateRouter>();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});


builder.Services.ConfigureTelegramBotMvc();


builder.Services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(token));

 builder.Services.AddControllers().AddNewtonsoftJson();

builder.Services.AddDistributedMemoryCache();
 
 
 builder.Services.AddScoped<UserService>();  
builder.Services.AddOpenApi();

var app = builder.Build();  

 if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
} 

using (var scope = app.Services.CreateScope())
{
    var botClient = scope.ServiceProvider.GetRequiredService<ITelegramBotClient>();

   string Secret = builder.Configuration["TelegramBot:WebhookSecret"] ??
            throw new InvalidOperationException("WebhookSecret not correct.");

     string BaseURL = builder.Configuration["TelegramBot:BaseUrl"];

    var webhookUrl = $"{BaseURL}/api/bot/webhook";
    await botClient.SetWebhook(
       url: webhookUrl,
       secretToken: Secret
   );

}
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        // This catches EVERY error in your Bot, even if you forgot!
        Console.WriteLine($"--- CRITICAL ERROR --- \n{ex.Message}\n{ex.StackTrace}");

        // On SmarterASP, this usually goes to the 'Log' folder
        context.Response.StatusCode = 200; // Keep Telegram happy
        await context.Response.WriteAsync("Error handled globally.");
    }
});
app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();