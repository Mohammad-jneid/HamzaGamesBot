using HamzaGames.Bot;
using HamzaGamesBusiness;
using HamzaGamesData;
using Microsoft.AspNetCore.Mvc;
using nerderies.TelegramBotApi.DTOS;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Services
{ 
    public class PaymentBotService
    {
        clsPaymentMethods _PaymentMethod;
        clsUsers _User;
        public PaymentBotService(clsPaymentMethods paymentMethods, clsUsers user    )
        {
            _PaymentMethod = paymentMethods;
            _User = user;
        }
        public   async Task EditPaymentPrice(long chatId, ITelegramBotClient botClient, int PaymentMethodID, string NewPrice)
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
            if (!decimal.TryParse(NewPrice, out var newPrice))
            {

                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ تنسيق غير صحيح"
                );
            }

            if (await _PaymentMethod.RenewPrice(PaymentMethodID, newPrice))
            {



                var method = await _PaymentMethod.GetByIdAsync(PaymentMethodID);
                string messageText = "تم بنجاح !\n\n" +
                    "💰 طريقة الدفع:\n\n";


                string status = method.IsActive ? "✅ نشط" : "❌ غير نشط";
                string accountInfo = string.IsNullOrWhiteSpace(method.AccountInfo) ?
                    "لا توجد معلومات حساب" : method.AccountInfo;

                messageText += $"   🆔 المعرف: {method.paymentmethodid}\n";
                messageText += $"   📛 الاسم: {method.Name}\n";
                messageText += $"   💳 معلومات الحساب: {accountInfo}\n";
                messageText += $"   📊 الحالة: {status}\n\n";
                messageText += $"   💰 السعر: {method.Price}\n\n";
                await botClient.SendMessage(
                    chatId: chatId,
                    messageText
                );
            }


        }


        public   async Task ShowPaymentMethodPriceToRenew_(long chatId, ITelegramBotClient botClient, int PaymentMethodID)
        {

            var method = await _PaymentMethod.GetByIdAsync(PaymentMethodID);
            string messageText = "💰 طريقة الدفع:\n\n";

            if (method == null)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ لم يتم العثور على طرق دفع. أضف واحدة أولاً!"
                );
            }
            else
            {

                string status = method.IsActive ? "✅ نشط" : "❌ غير نشط";
                string accountInfo = string.IsNullOrWhiteSpace(method.AccountInfo) ?
                    "لا توجد معلومات حساب" : method.AccountInfo;

                messageText += $"   🆔 المعرف: {method.paymentmethodid}\n";
                messageText += $"   📛 الاسم: {method.Name}\n";
                messageText += $"   💳 معلومات الحساب: {accountInfo}\n";
                messageText += $"   📊 الحالة: {status}\n\n";
                messageText += $"   💰 السعر: {method.Price}\n\n";

                messageText += $"📊 أدخل السعر الجديد";
            }


            await botClient.SendMessage(
                chatId: chatId,
                messageText
            );

            return;

        }


        public   async Task ListPaymentMethodsToRenew(long chatId, ITelegramBotClient botClient)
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
                var methods = await _PaymentMethod.GetAllAsync();

                if (methods == null || !methods.Any())
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ لم يتم العثور على طرق دفع. أضف واحدة أولاً!"
                    );
                    return;
                }

                // Check if any methods are active
                var activeMethods = methods.Where(m => m.IsActive).ToList();
                if (!activeMethods.Any())
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ لا توجد طرق دفع نشطة متاحة."
                    );
                    return;
                }

                // Create inline buttons for each payment method
                var buttons = activeMethods
                    .Select(m => new[]
                    {
                InlineKeyboardButton.WithCallbackData(
                    $"💳 {m.Name}",
                    $"ShowPaymentMethodPriceToRenew_{m.paymentmethodid}"
                )
                    })
                    .ToArray();

                var keyboard = new InlineKeyboardMarkup(buttons);

                await botClient.SendMessage(
                    chatId: chatId,
                    text: "💰 *اختر طريقة لتجديد سعرها*",
                    parseMode: ParseMode.Markdown,
                    replyMarkup: keyboard
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in ListPaymentMethodsToRenew: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Try to send error message to user
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ حدث خطأ أثناء تحميل طرق الدفع."
                );
            }
        }

        public   async Task See_Payment_Methods(long chatId, ITelegramBotClient botClient, bool WantToChoose = false)
        {
            
            var methods = await _PaymentMethod.GetAllAsync();

            if (methods == null || !methods.Any())
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ لم يتم العثور على طرق دفع. أضف واحدة أولاً!"
                );
                return;
            }

            if (WantToChoose)
            {
                var buttons = methods
                    .Where(m => m.IsActive)
                    .Select(m => new[]
                    {
                InlineKeyboardButton.WithCallbackData(
                    $"💳 {m.Name}",
                    $"ShowInstructionToSendMoney_{m.paymentmethodid}"
                )
                    })
                    .ToArray();

                var keyboard = new InlineKeyboardMarkup(buttons);

                await botClient.SendMessage(
                    chatId: chatId,
                    text: "💰 *اختر طريقة الدفع:*",
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown,
                    replyMarkup: keyboard
                );
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("💰 طرق الدفع:\n");

                int count = 0;
                foreach (var method in methods)
                {
                    count++;

                    // 1. Format the header: 🔹 1. Name
                    sb.AppendLine($"🔹 {method.paymentmethodid}. {method.Name}");

                    // 2. Format the account info (indented for clean look)
                    string info = string.IsNullOrWhiteSpace(method.AccountInfo) ? "لا توجد معلومات" : method.AccountInfo;
                    sb.AppendLine($"   💳 {info}");

                    // 3. Add ID and Status in a smaller, secondary line
                    string statusIcon = method.IsActive ? "✅" : "❌";
                    sb.AppendLine($"   🆔 {statusIcon}");

                    // Add a small space between items
                    sb.AppendLine();
                }

                sb.AppendLine($"📊 إجمالي الطرق: {count}");

                await botClient.SendMessage(
                    chatId: chatId,
                    text: sb.ToString()
                );
            }
        }

        public   async Task See_Active_Methods(long chatId, ITelegramBotClient botClient)
        {
            var methods = await _PaymentMethod.GetActiveMethodsAsync();

            if (methods == null || !methods.Any())
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ لم يتم العثور على طرق دفع نشطة."
                );
                return;
            }

            string messageText = "✅ طرق الدفع النشطة:\n\n";
            int count = 0;

            foreach (var method in methods)
            {
                count++;
                messageText += $"🔹 {count}. {method.Name}\n";
                messageText += $"   💳 {method.AccountInfo}\n\n";
            }

            await botClient.SendMessage(
                chatId: chatId,
                text: messageText
            );
        }
         
        public   async Task AddPaymentMethod(long chatId, ITelegramBotClient botClient, string commandText)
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
                var parts = commandText.Split('\n', 2);
                if (parts.Length != 2)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ تنسيق غير صحيح. استخدم: `الاسم|معلومات الحساب`");
                    return;
                }

                string name = parts[0].Trim();
                string accountInfo = parts[1].Trim();

                if (string.IsNullOrWhiteSpace(name))
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ لا يمكن أن يكون اسم طريقة الدفع فارغاً."
                    );
                    return;
                }


                int methodId = await _PaymentMethod.AddAsync(name, accountInfo, true);

                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"✅ تمت إضافة طريقة الدفع بنجاح!\n\n" +
                          $"🆔 المعرف: {methodId}\n" +
                          $"📛 الاسم: {name}\n" +
                          $"💳 معلومات الحساب: {accountInfo}\n" +
                          $"📊 الحالة: ✅ نشط"
                );
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"❌ خطأ في إضافة طريقة الدفع: {ex.Message}"
                );
            }
        }

        public   async Task ShowAddPaymentMethodInstructions(long chatId, ITelegramBotClient botClient)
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
              text: "لإضافة طريقة دفع جديدة، أرسل:\n\n" +
                    "الاسم\nمعلومات الحساب\n\n" +
                    "<b>مثال:</b>\n" +
                    "Syriatel\n0985.....\n\n" +
                    "ستتم إضافة الطريقة كـ ✅ نشط.",
              parseMode: Telegram.Bot.Types.Enums.ParseMode.Html
                );
        }

        public async Task EditInfoPayment(BotContext context, int MethodID)
        {
            bool isAdmin = await _User.IsAdminAsync(context.ChatId);
            if (!isAdmin)
            {
                await context.BotClient.SendMessage(
                    chatId: context.ChatId,
                    text: $"Not allowd"
                );
                return;
            }
            try
            {
                if (!int.TryParse(context.MessageText?.Trim(), out int newAccountInfo))
                {
                    await context.BotClient.SendMessage(
                        chatId: context.ChatId,
                        text: "❌ معلومات الحساب غير صحيحة. الرجاء إدخال رقم صحيح."
                    );
                    return;
                }
                 

                var existingMethod = await _PaymentMethod.GetByIdAsync(MethodID);
                if (existingMethod == null)
                {
                    await context.BotClient.SendMessage(
                        chatId: context.ChatId,
                        text: $"❌ طريقة الدفع بالمعرف {MethodID} غير موجودة."
                    );
                    return;
                }

                bool success = await _PaymentMethod.EditInfoPayment(MethodID, newAccountInfo.ToString());

                if (success)
                {
                    await context.BotClient.SendMessage(
                        chatId: context.ChatId,
                        text: $"✅ تم تحديث طريقة الدفع بنجاح!\n\n" +
                              $"🆔 المعرف: {MethodID}\n" +
                              $"📛 الاسم: {existingMethod.Name}\n" +
                              $"💳 معلومات الحساب الجديدة: {newAccountInfo}\n" +
                              $"📊 الحالة: {(existingMethod.IsActive ? "✅ نشط" : "❌ غير نشط")}"
                    );
                }
                else
                {
                    await context.BotClient.SendMessage(
                        chatId: context.ChatId,
                        text: "❌ فشل تحديث طريقة الدفع."
                    );
                }
            }
            catch (Exception ex)
            {
                await context.BotClient.SendMessage(
                    chatId: context.ChatId,
                    text: $"❌ خطأ في تحديث طريقة الدفع: {ex.Message}"
                );
            }
        }
       
        public async Task Edit_Info_Payment(long chatId, ITelegramBotClient botClient)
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
            var methods = await _PaymentMethod.GetAllAsync();

            if (methods == null || !methods.Any())
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ لا توجد طرق دفع متاحة للتعديل."
                );
                return;
            }

            var buttons = methods
                .Select(m => new[]
                {
            InlineKeyboardButton.WithCallbackData(
                $"{m.Name}",
                $"EnterNewPaymentInfo_{m.paymentmethodid}"
                )
                })
                .ToArray();

            var keyboard = new InlineKeyboardMarkup(buttons);

            await botClient.SendMessage(
                chatId: chatId,
                text: "✏️ *طرق الدفع المتوفرة للتعديل:*\n\nانقر على الطريقة التي تريد تعديلها:",
                parseMode: ParseMode.Markdown,
                replyMarkup: keyboard
            );
        }

        public async Task Toggle_Active(long chatId, ITelegramBotClient botClient)
        {
            var methods = await _PaymentMethod.GetAllAsync();

            if (methods == null || !methods.Any())
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: "❌ لا توجد طرق دفع متاحة حالياً."
                );
                return;
            }

            var buttons = methods
                .Select(m => new[]
                {
            InlineKeyboardButton.WithCallbackData(
                $"{(m.IsActive ? "✅" : "❌")} {m.Name}",
                $"toggle_method_{m.paymentmethodid}"   // unique identifier
            )
                })
                .ToArray();

            var keyboard = new InlineKeyboardMarkup(buttons);

            await botClient.SendMessage(
                chatId: chatId,
                text: "💰 *طرق الدفع المتوفرة:*\n\nانقر على أي طريقة لتغيير حالتها ✅/❌",
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown,
                replyMarkup: keyboard
            );
        }
      
        public   async Task TogglePaymentMethod(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                if (!int.TryParse(commandText.Trim(), out int methodId))
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ معرف الطريقة غير صحيح. الرجاء إدخال رقم صحيح."
                    );
                    return;
                }

                // Get current method
                var method = await _PaymentMethod.GetByIdAsync(methodId);
                if (method == null)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"❌ طريقة الدفع بالمعرف {methodId} غير موجودة."
                    );
                    return;
                }

                // Toggle status
                bool newStatus = !method.IsActive;
                bool success = await _PaymentMethod.ToggleActiveStatusAsync(methodId, newStatus);

                if (success)
                {
                    string statusText = newStatus ? "✅ مفعّل" : "❌ معطّل";
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"🔄 تم تغيير حالة طريقة الدفع!\n\n" +
                              $"📛 الاسم: {method.Name}\n" +
                              $"📊 الحالة الجديدة: {statusText}"
                    );
                }
                else
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: "❌ فشل تغيير حالة طريقة الدفع."
                    );
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"❌ خطأ في تغيير حالة طريقة الدفع: {ex.Message}"
                );
            }
        }

        private   string EscapeMarkdownV2(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";

            return text.Replace(@"\", @"\\")
                       .Replace("_", @"\_")
                       .Replace("*", @"\*")
                       .Replace("[", @"\[")
                       .Replace("]", @"\]")
                       .Replace("(", @"\(")
                       .Replace(")", @"\)")
                       .Replace("~", @"\~")
                       .Replace("`", @"\`")
                       .Replace(">", @"\>")
                       .Replace("#", @"\#")
                       .Replace("+", @"\+")
                       .Replace("-", @"\-")
                       .Replace("=", @"\=")
                       .Replace("|", @"\|")
                       .Replace("{", @"\{")
                       .Replace("}", @"\}")
                       .Replace(".", @"\.")
                       .Replace("!", @"\!");
        }
    }
}