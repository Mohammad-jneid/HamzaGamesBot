using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Bot.Handlers.Admin;

public class PaymentSettingsHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "Payment_settings";
 
    public async Task HandleAsync(BotContext context)
    { 
        await  ShowPaymentSettingsMenu(context.ChatId, context.BotClient);
    }

    private async Task ShowPaymentSettingsMenu(long chatId, ITelegramBotClient botClient)
    {

        string menuText = "💰 إعدادات طرق الدفع:\nاختر خياراً:";

        var inlineKeyboard = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("➕ إضافة طريقة دفع", "Add_Methods"),
                InlineKeyboardButton.WithCallbackData("📋 عرض طرق الدفع", "See_Payment_Methods"),
                //InlineKeyboardButton.WithCallbackData("📋 عرض الطرق النشطة", "See_Active_Methods"),
            },
            new[]
            {
                InlineKeyboardButton.WithCallbackData("✏️ تعديل الطريقة", "ListPaymentMethodToEdit"),
                InlineKeyboardButton.WithCallbackData("🔄 تغيير الحالة", "Toggle_Active")
            },
            new[]
            {
                InlineKeyboardButton.WithCallbackData("🔙 العودة للوحة التحكم", "admin_panel")
            }
        });

        await botClient.SendMessage(
            chatId: chatId,
            text: menuText,
            replyMarkup: inlineKeyboard
        );
    }
}