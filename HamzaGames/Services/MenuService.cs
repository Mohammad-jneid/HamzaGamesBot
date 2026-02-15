using HamzaGames.Controllers;
using HamzaGamesBusiness;
using HamzaGamesData;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Services
{
    public class MenuService
    {

        clsUsers _User;
        public MenuService(clsUsers user)
        {
            _User = user;
        }   
        public  async Task PackageSettings(long chatId, ITelegramBotClient botClient)
        {
            string menuText = "📦 *إعدادات الباقات*\nاختر خياراً:";

            var inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]
            {
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("📋 جميع الباقات", "See_All_Packages"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("➕ إضافة باقة", "Add_Package")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("✏️ تعديل باقة", "Edit_Package"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🗑️ حذف باقة", "Delete_Package")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🎮 الباقات حسب معرف اللعبة", "Packages_By_GameID")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🔙 رجوع", "game_settings")
        }
    });

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                replyMarkup: inlineKeyboard
            );
        }


        public  async Task ShowGameSettingsMenue(long chatId, ITelegramBotClient botClient)
        {
            string menuText = "🎮 *إعدادات الألعاب*\nاختر خياراً:";

            var inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]
            {
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("➕ إضافة لعبة", "Add_Game"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("📋 جميع الألعاب", "See_All_Games")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("✅ الألعاب النشطة", "See_Active_Games"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("✏️ تعديل لعبة", "Edit_Game")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🔄 تفعيل/تعطيل", "Toggle_Game_Active"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🗑️ حذف لعبة", "Delete_Game")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("📋 الباقات", "Packages"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🔙 رجوع", "admin_panel")
        }
    });

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                replyMarkup: inlineKeyboard
            );
        }


        private static Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup howAdminPannelMenue()
        {
            return new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(
                new[]
                {
            new[]
            {
                Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🛡️ لوحة المشرفين", "admin_panel")
            }
                }
            );
        }




        public async Task ShowStartTheBotMenue(Message message, ITelegramBotClient botClient)
        {
            long chatId = message.Chat.Id;

            bool IsAdmin = await _User.IsAdminAsync(chatId);

             bool userExists = await _User.IsUserExistsAsync(chatId);
            if (!userExists)
            {
                // Show ONLY verification button, NO menu
                await botClient.SendMessage(
                    chatId,
                    "🔐 **التحقق مطلوب**\n" +
                    "📱 يرجى مشاركة جهة اتصالك للتحقق انك لست روبوت",
                    replyMarkup: new InlineKeyboardMarkup(
                        InlineKeyboardButton.WithCallbackData(
                            "🔐 التحقق برقم الهاتف",
                            "request_contact")));

                return; // ⭐ STOP HERE - don't show menu!
            }

            // 2. Send menu with inline keyboard
            string menuText = "مرحباً في بوت Hamza GamePay! 🎮\nاختر خيار:";

            var inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup
            (new[]
                {
            new[]
            {
                Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🎮 الألعاب المتوفرة", "Available_Game"),
                Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("💰 شحن رصيد", "ListPaymentMethodsToCharge")
            },
            new[]
            {
                Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("👤 الملف الشخصي", "profile")
            }
                }
            );

            if (IsAdmin)
            {
                var adminKeyboard = howAdminPannelMenue();
                // COMBINE not replace
                inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(
                    inlineKeyboard.InlineKeyboard.Concat(adminKeyboard.InlineKeyboard)
                );
            }

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                replyMarkup: inlineKeyboard
            );
        }


        public  async Task ChooseHowManyDaysToListLastTransactions(long chatId, ITelegramBotClient botClient)
        {
            string menuText = "🛡️ *اختر عدد الأيام لعرض آخر العمليات*";

            var inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]
            {
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("1 يوم", $"LastDays_{1}"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("3 أيام", $"LastDays_{3}"),
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("أسبوع", $"LastDays_{7}"),
        },
    });

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                replyMarkup: inlineKeyboard
            );
        }


        public static async Task ShowAdminPannelMenue(long chatId, ITelegramBotClient botClient)
        {
            string menuText = "🛡️ *لوحة المشرفين*\nاختر خياراً:";

            var inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]
            {
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("👥 إدارة المستخدمين", "user_management"),
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("🎮 إعدادات الألعاب", "game_settings"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("💰 إعدادات الدفع", "Payment_settings")
        },
        new[]
        {
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("📊 تجديد الأسعار", "RenewPrices"),
            Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("⚙️ آخر العمليات", "LastTransaction")
        },
    });

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                replyMarkup: inlineKeyboard
            );
        }

    }
}
