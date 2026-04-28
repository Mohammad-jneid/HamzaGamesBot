using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBusiness;
using HamzaGamesData;
using HamzaGamesData.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using nerderies.TelegramBotApi.DTOS;
using System;
using System.Threading.Tasks;
using System.Transactions;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGamesBot.Services
{ 
    public class UserService
    {
         clsUsers _User;
         clsTransactions _Transaction;
         clsPaymentMethods _Paymentmethod;
        public UserService(clsUsers user, clsTransactions Transaction ,clsPaymentMethods Paymentmethod)
        {
            _Paymentmethod = Paymentmethod;
            _Transaction = Transaction;
            _User = user;
        }
        public async Task ShowStartMenuAsync(BotContext botContext, ITelegramBotClient botClient)
        {
                long chatId = botContext.Message.Chat.Id;
             
            try
            {


                bool isAdmin = await _User.IsAdminAsync(chatId);
 
                // 1. Register user if not exists
                bool userExists = await _User.IsUserExistsAsync(chatId);
                if (!userExists)
                {


                    var newUser = new UserCreateDTO
                    {
                        TelegramId = chatId,
                        Username = botContext.Message.Chat.Username ?? string.Empty,
                    };

                    await _User.AddAsync(newUser);
                }

                // 2. Send menu with inline keyboard
                string menuText = "مرحباً في بوت Hamza GamePay! 🎮\nاختر خيار:";

                var inlineKeyboard = new InlineKeyboardMarkup(new[]
                {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("🎮 الألعاب المتوفرة", "Available_Game"),
                InlineKeyboardButton.WithCallbackData("💰 شحن رصيد", "ListPaymentMethodsToCharge")
            },
            new[]
            {
                InlineKeyboardButton.WithCallbackData("👤 الملف الشخصي", "profile")
            }
        });

                if (isAdmin)
                {
                    inlineKeyboard = new InlineKeyboardMarkup(
                        inlineKeyboard.InlineKeyboard.Append(new[]
                        {
                    InlineKeyboardButton.WithCallbackData("🛡️ لوحة المشرفين", "admin_panel")
                        })
                    );
                }

                await botClient.SendMessage(
                    chatId: chatId,
                    text: menuText,
                    replyMarkup: inlineKeyboard
                );
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(
                  chatId: botContext.GroupID,
                  text: ex.Message
              );
            }
        }

        public async Task SeeUsersAsync(long chatId, ITelegramBotClient botClient)
        {
            bool isAdmin = await _User.IsAdminAsync(chatId);
            if (!isAdmin)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            try
            {
                var users = await _User.GetAllAsync();
                if (users == null || !users.Any())
                {
                    await botClient.SendMessage(chatId, "لم يتم العثور على مستخدمين مسجلين.");
                    return;
                }

                int count = 0;
                string userList = "📋 *المستخدمون المسجلون:*\n\n";

                foreach (var user in users)
                {
                    count++;
                    string roleText = user.Role == 1 ? "🛡 مشرف" : "👤 مستخدم";
                    string username = string.IsNullOrWhiteSpace(user.Username) ? "—" : clsGlobal.EscapeMarkdownV2(user.Username);

                    userList += $"🔹 *معرف المستخدم:* `{user.UserId}`\n";
                    userList += $"   *معرف تيليجرام:* `{user.TelegramId}`\n";
                    userList += $"   *اسم المستخدم:* {username}\n";
                    userList += $"   *الدور:* {roleText}\n\n";
                }

                userList += $"\n  إجمالي العدد : {count}";

                await botClient.SendMessage(
                    chatId: chatId,
                    text: userList,
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.MarkdownV2
                );
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"SeeUsers error: {ex.Message}");
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ حدث خطأ أثناء جلب قائمة المستخدمين."
                );
            }
        }

        
        public async Task SendToAllUsers(BotContext Context)
        {
            bool isAdmin = await _User.IsAdminAsync(Context.ChatId);
            if (!isAdmin)
            {
                await Context.BotClient.SendMessage(
                    chatId: Context.ChatId,
                    text: $"Not allowd"
                );
                return;
            }

            var users = await _User.GetAllAsync();
            foreach (var user in users)
            {
                try
                {
                    await Context.BotClient.SendMessage(
                        chatId: user.TelegramId,
                        text:  Context.MessageText
                    );
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error sending to user {user.TelegramId}: {ex.Message}");
                }
            }
        }

        public async Task ShowUserManagementMenuAsync(long chatId, ITelegramBotClient botClient)
        {
            bool isAdmin = await _User.IsAdminAsync(chatId);
            if (!isAdmin)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            string menuText = "👥 *لوحة إدارة المستخدمين*\nاختر خياراً:";

            var inlineKeyboard = new InlineKeyboardMarkup(new[]
            {
        new[]
        {
            InlineKeyboardButton.WithCallbackData("📋 عرض جميع المستخدمين", "see_users"),
            InlineKeyboardButton.WithCallbackData("🔼 ترقية إلى مشرف", "Update_To_admin")
        },
        new[]
        {
            InlineKeyboardButton.WithCallbackData("🛡️ عرض المشرفين", "see_admins"),
            InlineKeyboardButton.WithCallbackData("🔍 البحث برقم تيليجرام", "get_user_by_telegramid")
        },
        new[]
        {
            InlineKeyboardButton.WithCallbackData("🔙 رجوع", "admin_panel")
        }
    });

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown,
                replyMarkup: inlineKeyboard
            );
        }
    
        public async Task SeeAdminAsync(long chatId, ITelegramBotClient botClient)
        {
            bool isAdmin = await _User.IsAdminAsync(chatId);
            if (!isAdmin)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            try
            {
                var admins = await _User.GetUsersByRoleAsync(true);

                if (admins == null || !admins.Any())
                {
                    await botClient.SendMessage(chatId, "❌ لا يوجد مشرفون مسجلون بعد.");
                    return;
                }

                string messageText = "📋 قائمة المستخدمين المشرفين:\n\n";

                foreach (var admin in admins)
                {
                    string username = string.IsNullOrWhiteSpace(admin.Username) ? "—" : admin.Username;

                    messageText += $"🆔 معرف المستخدم: {admin.UserId}\n";
                    messageText += $"💬 معرف تيليجرام: {admin.TelegramId}\n";
                    messageText += $"👤 اسم المستخدم: {username}\n";
                    messageText += $"🛡 الدور: مشرف\n";
                    messageText += "────────────────────\n";
                }

                await botClient.SendMessage(
                    chatId: chatId,
                    text: messageText
                );
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"SeeAdmin error: {ex.Message}");
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ حدث خطأ أثناء جلب قائمة المشرفين."
                );
            }
        }
    
        public async Task UpdateToAdminAsync(long chatId, ITelegramBotClient botClient, long telegramId)
        {
            bool isAdmin = await _User.IsAdminAsync(chatId);
            if (!isAdmin)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );
                return;
            }
            await botClient.SendMessage(
                chatId: chatId,
                text: "هذه الميزة غير متاحة حالياً"
            );
        }
   
        public async Task ShowUserProfileAsync(long chatId, long telegramUserId, ITelegramBotClient botClient)
        {
            try
            {
                UserDTO userDTO = await _User.GetUserByTelegramIdAsync(telegramUserId);

                if (userDTO == null)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ المستخدم غير موجود. الرجاء التسجيل أولاً."
                    );
                    return;
                }

                string message = $"<b>💼 معلومات الملف الشخصي:</b>\n\n" +
                                $"🔹 <b>معرف المستخدم:</b> <code>{userDTO.UserId}</code>\n" +
                                $"🔹 <b>معرف تيليجرام:</b> {userDTO.TelegramId}\n" +
                                $"🔹 <b>اسم المستخدم:</b> {userDTO.Username}\n" +
                                $"🔹 <b>الرصيد:</b> {userDTO.Balance.ToString() ?? "غير محدد"}\n" +
                                $"🔹 <b>الدور:</b> {(userDTO.Role == 1 ? "🛡 مشرف" : "👤 مستخدم")}";

                await botClient.SendMessage(
                    chatId: chatId,
                    text: message,
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Html
                );
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"User profile error: {ex.Message}");
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ حدث خطأ أثناء جلب معلومات الملف الشخصي."
                );
            }
        }
      
        public async Task HandlePhotoMessage(BotContext botContext, int PaymentMethodID, int TransactionID)
        {
            try
            {
                var photo = botContext.Message.Photo.Last();

                var keyboard = new InlineKeyboardMarkup(new[]
                {
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData("✅ تأكيد", $"ConfirmDeposit_{botContext.ChatId}_{TransactionID}"),
                        InlineKeyboardButton.WithCallbackData("❌ رفض", $"RejectDeposit_{botContext.ChatId}_{TransactionID}")
                    },
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData("📝 رفض مع ملاحظة", $"RejectDepositWithNote_{botContext.ChatId}_{TransactionID}")
                    }
                });


                TransactionDTO TransactionDetails = await _Transaction.GetByIdAsync(TransactionID);

                PaymentMethodDTO PaymentMethod = await _Paymentmethod.GetByIdAsync(TransactionDetails.PaymentMethodID);

                decimal AmountToDollar;
                if (PaymentMethod.Price > 1)
                {
                    AmountToDollar = TransactionDetails.Amount / PaymentMethod.Price;
                }
                else
                {
                    AmountToDollar = TransactionDetails.Amount * PaymentMethod.Price;
                }

                string Caption = $"📸 لقطة شاشة من المستخدم: <code>{botContext.ChatId}</code>\n" +
                 $"🕒 وقت اللقطة: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                 $"💰 المبلغ: {TransactionDetails.Amount:F2} {PaymentMethod.Name}\n" +
                 $"💵 المبلغ بالدولار: ${AmountToDollar:F2}\n" +
                 $"📊 الحالة: {(TransactionDetails.Status == 0 ? "⏳ قيد الانتظار" : TransactionDetails.Status == 1 ? "✅ مكتمل" : "❌ فشل")}\n" +
                 $"🔄 النوع: {(TransactionDetails.TransactionType ? "إيداع" : "سحب")}\n" +
                 $"📅 وقت إنشاء المعاملة: {TransactionDetails.CreatedAt:yyyy-MM-dd HH:mm:ss}";


                await botContext. BotClient.SendPhoto(
                  chatId: botContext.GroupID,
                  photo: InputFile.FromFileId(photo.FileId),  // ← You forgot this!
                  caption: Caption,
                  parseMode: ParseMode.Html,
                  replyMarkup: keyboard
              );


                await botContext.BotClient.SendMessage(
                    chatId: botContext.ChatId,
                    text: "✅ تم استلام لقطة الشاشة بنجاح!\nسيتم مراجعة التحويل من قبل المسؤول."
                );


            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Photo handling error: {ex.Message}");
            }
        }
      
        public async Task Get_UserByTelegramID(long chatId, ITelegramBotClient botClient, long telegramId)
        {
            bool isAdmin = await _User.IsAdminAsync(chatId);
            if (!isAdmin)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"Not allowd"
                );return;
            }
            var user = await _User.GetUserByTelegramIdAsync(telegramId);

            if (user == null)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"❌ لم يتم العثور على مستخدم بالمعرف: {telegramId}"
                );
                return;
            }

            string username = string.IsNullOrWhiteSpace(user.Username) ? "—" : user.Username;
            string roleText = user.Role == 1 ? "🛡 مشرف" : "👤 مستخدم";

            string messageText = $"📋 *تفاصيل المستخدم:*\n\n" +
                                 $"🔹 *معرف المستخدم:* {user.UserId}\n" +
                                 $"🔹 *معرف تيليجرام:* {user.TelegramId}\n" +
                                 $"🔹 *اسم المستخدم:* {username}\n" +
                                 $"🔹 *الدور:* {roleText}\n";

            await botClient.SendMessage(
                chatId: chatId,
                text: messageText
            );
        }

        public async Task ShowAdminPanel(long chatId, ITelegramBotClient botClient)
        {
            string menuText = "🛡️ *لوحة المشرفين*\nاختر خياراً:";
            var inlineKeyboard = new InlineKeyboardMarkup(new[]
            {
                new[] { InlineKeyboardButton.WithCallbackData("👥 إدارة المستخدمين", "user_management") ,
                        InlineKeyboardButton.WithCallbackData("ارسال للكل", "SendToAllUser") },

                new[] {
                    InlineKeyboardButton.WithCallbackData("🎮 إعدادات الألعاب", "game_settings"),
                    InlineKeyboardButton.WithCallbackData("💰 إعدادات الدفع", "Payment_settings")
                },

                new[] {
                    InlineKeyboardButton.WithCallbackData("📊 تجديد الأسعار", "RenewPrices"),
                    InlineKeyboardButton.WithCallbackData("⚙️ آخر العمليات", "LastTransaction")
                },
            });

            await botClient.SendMessage(
                chatId: chatId,
                text: menuText,
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown,
                replyMarkup: inlineKeyboard
            );
        }
      
        public static async Task PaymentMethodsToDiposit(long chatId, ITelegramBotClient botClient, long telegramId)
        {
            await botClient.SendMessage(
             chatId: chatId,
             text: "هذه الميزة غير متاحة حالياً"
          );

        }

    }
}

