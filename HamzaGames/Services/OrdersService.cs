using HamzaGames.Bot;
using HamzaGamesBot;
using HamzaGamesBusiness;
using HamzaGamesData;
using HamzaGamesData.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.OpenApi;
using System.Security.Cryptography;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using static System.Net.Mime.MediaTypeNames;

namespace HamzaGames.Services
{
    public class OrdersService : Controller
    {
        clsOrders _Order;
        clsUsers _User;
        clsPackages _Package;
        public OrdersService(clsOrders Order, clsUsers user ,clsPackages Packages)
        {
            _Package = Packages;
            _Order = Order;
            _User = user;
        }
        public  async Task OrderMessageRejection(long chatId, ITelegramBotClient botClient, long UserTelID, string message)
        {
            try
            {
                if (UserTelID <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ معرف المستخدم غير صالح");
                    return;
                }

                if (string.IsNullOrWhiteSpace(message))
                {
                    await botClient.SendMessage(chatId, "❌ رسالة الرفض فارغة");
                    return;
                }

                await botClient.SendMessage(UserTelID, message);

                // 3. Optional: Confirm to admin that message was sent
                await botClient.SendMessage(chatId, $"✅ تم إرسال رسالة الرفض إلى المستخدم");
            }
            catch (Exception ex) when (ex.Message.Contains("chat not found") || ex.Message.Contains("Forbidden"))
            {
                // User blocked the bot or chat doesn't exist
                await botClient.SendMessage(chatId, "❌ تعذر إرسال الرسالة. المستخدم قد حظر البوت");
            }
            catch (Exception ex)
            {
                // Log the error
                Console.Error.WriteLine($"خطأ في إرسال رسالة الرفض: {ex.Message}");

                await botClient.SendMessage(chatId, "❌ حدث خطأ أثناء إرسال رسالة الرفض");
            }
        }

        public async Task RejectOrder(long chatId, ITelegramBotClient botClient, int OrderID, long UserTelID, bool WithNote = true)
        {
            try
            {
                // 1. Validate input parameters
                if (OrderID <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ رقم الطلب غير صالح");
                    return;
                }

                // 2. Check if order exists FIRST (this was the main bug!)
                OrderDTO orderDTO = await _Order.GetByIdAsync(OrderID);
                if (orderDTO == null)
                {
                    await botClient.SendMessage(chatId, "❌ الطلب غير موجود");
                    return;
                }

                // 3. Check order status
                if (orderDTO.Status == (byte)enOrdersStatus.Canceled)
                {
                    await botClient.SendMessage(chatId, "❌ هذا الطلب تم إلغاؤه مسبقاً");
                    return;
                }

                if (orderDTO.Status == (byte)enOrdersStatus.Done)
                {
                    await botClient.SendMessage(chatId, "❌ هذا الطلب تم تأكيده مسبقاً");
                    return;
                }

                // 4. Process rejection
                bool isRejected = await _Order.MarkAsRejectAsync(OrderID);

                if (isRejected)
                {
                    //await botClient.SendMessage(chatId, "✅ تم رفض الطلب بنجاح");

                    // Notify user if WithNote is false
                    if (WithNote)
                    {
                        await botClient.SendMessage(
                            chatId,
                            $"❌ تم رفض الطلب رقم {OrderID}\n" +
                            $"ارسل رسالة لإعادة توجيهها للمستخدم");
                    }

                    // Optional: Send notification with reason if WithNote is true
                    if (!WithNote)
                    {
                        await botClient.SendMessage(
                            chatId,
                            $"❌ تم رفض الطلب رقم {OrderID}");

                        await botClient.SendMessage(
                            UserTelID,
                            $"❌ تم رفض طلبك رقم {OrderID}\n");
                    }
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل في رفض الطلب");
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.Error.WriteLine($"خطأ في رفض الطلب {OrderID}: {ex.Message}");

                // Send error message
                await botClient.SendMessage(chatId, "❌ حدث خطأ غير متوقع أثناء رفض الطلب");

                // Optionally notify admin
                await botClient.SendMessage(
                    chatId,
                    $"🚨 خطأ في رفض الطلب {OrderID}: {ex.Message}");
            }
        }

        public  async Task ConfirmOrder(long chatId, ITelegramBotClient botClient, int OrderID, long UserTelID)
        {
            try
            {
                // 1. Validate input parameters
                if (OrderID <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ رقم الطلب غير صالح");
                    return;
                }

                // 2. Check if order exists FIRST
                OrderDTO orderDTO = await _Order.GetByIdAsync(OrderID);
                if (orderDTO == null)
                {
                    await botClient.SendMessage(chatId, "❌ الطلب غير موجود");
                    return;
                }

                // 3. Check order status
                if (orderDTO.Status == (byte)enOrdersStatus.Canceled)
                {
                    await botClient.SendMessage(chatId, "❌ هذا الطلب تم إلغاؤه");
                    return;
                }

                if (orderDTO.Status == (byte)enOrdersStatus.Done)
                {
                    await botClient.SendMessage(chatId, "❌ هذا الطلب تم تأكيده مسبقاً");
                    return;
                }

                // 4. Get package information
                PackageDTO package = await _Package.GetPackageByPackageIDAsync(orderDTO.PackageID);
                if (package == null)
                {
                    await botClient.SendMessage(chatId, "❌ الحزمة المرتبطة بالطلب غير موجودة");
                    return;
                }

                // 5. Check if user exists (optional but recommended)
                var user = await _User.GetUserByTelegramIdAsync(UserTelID);
                if (user == null)
                {
                    await botClient.SendMessage(chatId, "❌ المستخدم غير موجود");
                    return;
                }

                // 6. Process the confirmation
                bool isCompleted = await _Order.MarkAsCompletedAsync(OrderID);

                if (isCompleted)
                {
                    // 7. Process withdrawal
                    bool withdrawalSuccess = await _User.Withdraw(UserTelID, package.PackagePrice);

                    if (withdrawalSuccess)
                    {
                        // Notify admin
                        await botClient.SendMessage(chatId, "✅ تم تأكيد الطلب وسحب المبلغ بنجاح");

                        // Notify user (optional)
                        await botClient.SendMessage(
                            UserTelID,
                            $"✅ تم تأكيد طلبك رقم {OrderID} وتم خصم ${package.PackagePrice} من رصيدك");
                    }
                    else
                    {
                        // Withdrawal failed - you might want to rollback the order status
                        await botClient.SendMessage(
                            chatId,
                            "⚠️ تم تأكيد الطلب ولكن فشل سحب المبلغ. الرجاء مراجعة الدعم الفني");
                    }
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل في تأكيد الطلب");
                }
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.Error.WriteLine($"خطأ في تأكيد الطلب {OrderID}: {ex.Message}");

                // Send error message
                await botClient.SendMessage(chatId, "❌ حدث خطأ غير متوقع أثناء معالجة الطلب");

                // Optionally send error to admin
                await botClient.SendMessage(
                    chatId,
                    $"🚨 خطأ في تأكيد الطلب {OrderID}: {ex.Message}");
            }
        }

        public  async Task AddOrder(long chatId, ITelegramBotClient botClient, string Text)
        {
            try
            {
                // 1. Validate input parameters
                if (string.IsNullOrWhiteSpace(Text))
                {
                    await botClient.SendMessage(chatId, "❌ نص الطلب غير صالح");
                    return;
                }

                string idString = Text.Replace("AddOrderWithPackageID_", "");

                // 2. Validate that we extracted a valid ID string
                if (string.IsNullOrWhiteSpace(idString))
                {
                    await botClient.SendMessage(chatId, "❌ معرّف الحزمة غير موجود");
                    return;
                }

                int _UserID = await _User.GetUserIdBuTelegramID(chatId);

                // 3. Validate user exists
                if (_UserID <= 0)
                {
                    await botClient.SendMessage(chatId, "❌ المستخدم غير موجود. الرجاء التسجيل أولاً");
                    return;
                }

                if (int.TryParse(idString, out int packageId))
                {
                    // 4. Validate package ID
                    if (packageId <= 0)
                    {
                        await botClient.SendMessage(chatId, "❌ رقم الحزمة غير صالح");
                        return;
                    }

                    var package = await _Package.GetByIDAsync(packageId);

                    // 5. Validate package exists
                    if (package == null)
                    {
                        await botClient.SendMessage(chatId, "❌ الحزمة غير موجودة");
                        return;
                    }

                    // 6. Validate package is active/available (if you have such a property)
                    // Example: if (package.IsActive == false) { ... return; }

                    decimal userBalance = await _User.GetBalance(chatId);

                    // 7. Validate user balance
                    if (userBalance < package.PackagePrice)
                    {
                        await botClient.SendMessage(chatId, "❌ يجب شحن حسابك بالكمية المطلوبة أولاً");
                        return;
                    }

                    OrderCreateDTO order = new OrderCreateDTO
                    {
                        PackageID = package.PackageID,
                        UserId = _UserID,
                        status = (int)enOrdersStatus.BeforePending
                    };

                    // 8. Try to add order and handle result
                    int orderAdded = await _Order.AddAsync(order);

                    if (orderAdded > 0)
                    {
                        await botClient.SendMessage(chatId,
                        $"<b>📝 تأكيد الطلب</b>\n\n" +
                        $"<b>📦 الباقة:</b> {package.PackageName}\n" +
                        $"<b>💰 السعر:</b> ${package.PackagePrice} مقابل {package.PackageAmount} {package.PackageName}\n\n" +
                        $"<b>📋 الرجاء إدخال معرف اللعبة:</b>\n" +
                        $"<b>📝 مثال:</b>\n" +
                        $"المعرف: 043777\n",
                        parseMode: ParseMode.Html);
                    }
                    else
                    {
                        await botClient.SendMessage(chatId, "❌ فشل إنشاء الطلب. الرجاء المحاولة مرة أخرى");
                    }
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ عذراً، هذه الباقة لم تعد متاحة.");
                }
            }
            catch (Exception ex)
            {
                // Log the error
                Console.Error.WriteLine($"خطأ في إضافة طلب: {ex.Message}");

                await botClient.SendMessage(chatId, "❌ حدث خطأ غير متوقع أثناء إنشاء الطلب");
            }
        }

        public  async Task AddOrderDetails(BotContext botContext, ITelegramBotClient botClient, string orderDetailsText)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(orderDetailsText))
                {
                    await botClient.SendMessage(botContext.ChatId, "❌ تفاصيل الطلب لا يمكن أن تكون فارغة.");
                    return;
                }

                // Get user ID by Telegram ID
                var User = await _User.GetUserByTelegramIdAsync(botContext.ChatId);

                // Check if user was found
                if (User == null || User.UserId <= 0)
                {
                    await botClient.SendMessage(botContext.ChatId, "❌ المستخدم غير موجود. الرجاء التأكد من التسجيل في النظام.");
                    return;
                }

                // Get last order for this user
                OrderDTO order = await _Order.GetLastOrderByUserID(User.UserId);

                // Check if order exists
                if (order == null)
                {
                    await botClient.SendMessage(botContext.ChatId, "❌ لا يوجد طلب موجود للتحديث.");
                    return;
                }

                var orderDto = new OrderUpdateDTO
                {
                    OrderId = order.OrderId,
                    UserID = User.UserId,
                    Status = (int)enOrdersStatus.Pending,
                    OrderDetails = orderDetailsText.Trim()
                };

                // Try to update the order
                var result = await _Order.UpdateAsync(orderDto);

                // Get package information
                PackageDTO package = null;
                if (order.PackageID > 0)
                {
                    package = await _Package.GetPackageByPackageIDAsync(order.PackageID);
                }

                if (result)
                {
                    string text =
                        $"✅ تم إرسال الطلب للمسؤول، سيتم إعلامك عند الانتهاء\n\n" +
                         $"🆔 <b>رقم الطلب:</b><code> {order.OrderId}</code>\n" +
                        $"📦 <b>الباقة:</b> {(package != null ? package.PackageAmount + " × " + package.PackageName : "غير محدد")}\n" +
                        $"💰 <b>السعر:</b> ${package?.PackagePrice ?? 0}";

                    await botClient.SendMessage(
                        botContext.ChatId, text,
                        parseMode: ParseMode.Html);

                    decimal Balance = await _User.GetBalance(botContext.ChatId);

                    string adminMessage =
                    $"<b>📦 تم تحديث الطلب 📦</b>\n\n" +
                    $"🆔 <b>رقم الطلب:</b> <code>{EscapeHtml(order.OrderId.ToString())}</code>\n" +
                    $"👤 <b>معرف المستخدم:</b> {EscapeHtml(User.UserId.ToString())}\n" +
                    $"👤 <b>الرصيد:</b> {Balance}\n" +
                    $"👤 <b>اسم المستخدم:</b> {EscapeHtml(User.Username)}\n" +
                    $"📊 <b>المعرف:</b><code>{EscapeHtml(orderDetailsText)}</code>\n" +
                    $"📦 <b>الباقة:</b> {EscapeHtml(package?.PackageName ?? "غير متاح")}\n" +
                    $"📊 <b>الحالة:</b> {EscapeHtml(enOrdersStatus.Pending.ToString())}\n" +
                    $"🕒 <b>وقت التحديث:</b> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC\n" +
                    $"🌐 <b>رقـم الدردشة:</b> <code>{EscapeHtml(botContext.ChatId.ToString())}</code>";


                    await botClient.SendMessage(
                        botContext.GroupID, // Hardcoded admin ID
                        adminMessage,
                        parseMode: ParseMode.Html);

                    // Send confirmation with button
                    string menuText = "<b>عند الانتهاء بنجاح</b>\nاضغط 'تم' للتأكيد:";

                    var inlineKeyboard = new Telegram.Bot.Types.ReplyMarkups.InlineKeyboardMarkup(new[]
                    {
                    new[]
                    {
                        Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("✅ تأكيد",$"ConfirmOrder_{order.OrderId}_{botContext.ChatId}"),
                        Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("رفض",$"RejectOrder_{order.OrderId}_{botContext.ChatId}")
                    },
                    new[]
                    {
                         Telegram.Bot.Types.ReplyMarkups.InlineKeyboardButton.WithCallbackData("رفض بدون ملاحظة",$"RejectOrderWithoutNote_{order.OrderId}_{botContext.ChatId}")
                    }
                    });

                    await botClient.SendMessage(
                         botContext.GroupID,
                        menuText,
                        replyMarkup: inlineKeyboard,
                        parseMode: ParseMode.Html);
                }
                else
                {
                    await botClient.SendMessage(botContext.ChatId, "❌ فشل تحديث الطلب. الرجاء المحاولة مرة أخرى.");
                }
            }
            catch (Exception ex)
            {
                // Log the error
                Console.Error.WriteLine($"خطأ في تحديث الطلب: {ex.Message}");
                Console.Error.WriteLine($"مسار الخطأ: {ex.StackTrace}");

                await botClient.SendMessage(
                    botContext.ChatId,
                    "❌ حدث خطأ أثناء تحديث طلبك. الرجاء الاتصال بالدعم إذا استمرت المشكلة.");
            }
        }

        static string EscapeHtml(string text) => System.Net.WebUtility.HtmlEncode(text ?? "غير متاح");
    }
}