using HamzaGames.Bot;
using HamzaGames.Controllers;
using HamzaGamesBot;
using HamzaGamesBusiness;
using HamzaGamesData;
using HamzaGamesData.DTOs;
using Microsoft.AspNetCore.Mvc;
using nerderies.TelegramBotApi.DTOS;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace HamzaGames
{

     public class PackageBotService : ControllerBase
    {
        clsPackages _PackagesData;

        clsGames _Games;
        public PackageBotService(clsPackages Package, clsGames games    )
        {
            _PackagesData = Package;
            _Games = games;
        }


        public   async Task See_All_Packages(long chatId, ITelegramBotClient botClient)
        {
            var packages = await _PackagesData.GetAllAsync();

            if (packages == null || !packages.Any())
            {
                await botClient.SendMessage(chatId, "❌ لم يتم العثور على باقات. أضف واحدة أولاً!");
                return;
            }

            string messageText = "📦 *جميع الباقات:*\n\n";
            int count = 0;

            foreach (var package in packages)
            {
                count++;
                messageText += $"🔹 الباقة #{count}:\n";
                messageText += $"   🆔 المعرف: {package.PackageID}\n";
                messageText += $"   📦 الاسم: {package.PackageName}\n";
                messageText += $"   💰 السعر: ${package.PackagePrice}\n";
                messageText += $"   🎮 معرف اللعبة: {package.GameID}\n";
                messageText += $"   ⚡ الكمية: {package.PackageAmount}\n\n";
            }

            messageText += $"📊 إجمالي الباقات: {count}";

            await botClient.SendMessage(
                chatId: chatId,
                text: messageText
            );
        }


        public   async Task Packages_By_GameID(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لعرض باقات لعبة معينة، أرسل:\n\n" +
                      "معرف اللعبة\n\n" +
                      "مثال:\n" +
                      "1"
            );
        }


        public   async Task PackagesByGameID(BotContext botContext, ITelegramBotClient botClient, string commandText, bool AddOrder = false)
        {
            try
            {
                if (!int.TryParse(commandText.Trim(), out int gameId))
                {
                    await botClient.SendMessage(botContext.ChatId, "❌ معرف اللعبة غير صحيح.");
                    return;
                }

                //var packages = await _PackagesData.getbygame(gameId);
                
                var packages = await _PackagesData.GetByGameIdAsync(gameId);

                var GameName = await _Games.GetGameNameByGameID(gameId);

                if (packages == null || !packages.Any())
                {
                    await botClient.SendMessage(botContext.ChatId, $"❌ لم يتم العثور على باقات للعبة برقم: {gameId}");
                    return;
                }

                string messageText = $"🎮 *الباقات المتوفرة للعبة#{GameName}:*\n\n";
                int count = 0;
              /*  foreach (var package in packages)
                {
                    if (AddOrder)
                    {
                        string botUsername = "davidkolabot"; // استبدل باسم البوت الفعلي
                        string orderLink = $"https://t.me/davidkolabot?start=AddOrderWithPackageID_{package.PackageID}";

                        messageText += $"🔗 [انقر هنا للطلب]({orderLink})\n";
                    }

                    count++;
                    messageText += $"  🔹 {count}. {package.PackageAmount} : {package.PackageName}\n";
                    messageText += $"   💰 السعر: ${package.PackagePrice}\n";
                    messageText += $"   ⚡ الكمية: {package.PackageAmount} {package.PackageName}\n\n";
                }*/
                foreach (var package in packages)
                {
                    // Package header with count
                    messageText += $"**Package {count + 1} \n";// {package.PackagePrice} {package.PackageName}**\n";

                    // Package details
                    messageText += $"   ⚡ **الكمية:** {package.PackageAmount} {package.PackageName}\n";
                    messageText += $"   💰 **السعر:** ${package.PackagePrice}\n";

                    // Order link (if applicable)
                    if (AddOrder)
                    {
                        string botUsername = botContext.BotUserName;
                        //string orderLink = $"https://t.me/{botUsername}?start=order_{package.PackageID}";

                        string orderLink = $"https://t.me/{botUsername}?start=AddOrderWithPackageID_{package.PackageID}";

                        messageText += $"   🔗 [اطلب الآن]({orderLink})\n";
                        messageText += $"__________\n";

                    }

                    messageText += "\n"; 
                    count++;
                }


                messageText += $"📦 عدد الباقات: {count}";
                await botClient.SendMessage(
                    chatId: botContext.ChatId,
                    text: messageText, linkPreviewOptions: new LinkPreviewOptions
                    {
                        IsDisabled = true 
                    },
                    parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown
                );
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(botContext.ChatId, $"❌ خطأ: {ex.Message}");
            }
        }


        public   async Task Add_Package(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لإضافة باقة جديدة، أرسل:\n\n" +
                      "اسم الباقة|السعر|معرف اللعبة|الكمية\n\n" +
                      "مثال:\n" +
                      "100 ماسة|10.99|1|100\n" +
                      "500 جوهرة|49.99|2|500"
            );
        }


        public   async Task AddPackage(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                var parts = commandText.Split('|', 4);
                if (parts.Length != 4)
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق غير صحيح. استخدم: الاسم|السعر|معرف اللعبة|الكمية");
                    return;
                }

                string packageName = parts[0].Trim();

                if (!decimal.TryParse(parts[1].Trim(), out decimal price))
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق السعر غير صحيح.");
                    return;
                }

                if (!int.TryParse(parts[2].Trim(), out int gameId))
                {
                    await botClient.SendMessage(chatId, "❌ معرف اللعبة غير صحيح.");
                    return;
                }

                if (!decimal.TryParse(parts[3].Trim(), out decimal amount))
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق الكمية غير صحيح.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(packageName))
                {
                    await botClient.SendMessage(chatId, "❌ لا يمكن أن يكون اسم الباقة فارغاً.");
                    return;
                }

                var package = new PackageDTO
                {
                    PackageName = packageName,
                    PackagePrice = price,
                    GameID = gameId,
                    PackageAmount = amount
                };

                bool IsGameExist = await _Games.CheckGameExistsAsyncByID(gameId);
                if (!IsGameExist)
                {
                    await botClient.SendMessage(chatId, "❌ لا توجد لعبة بالمعرف: " + gameId);
                    return;
                }

                int packageId = await _PackagesData.AddAsync(package);

                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"✅ تمت إضافة الباقة بنجاح!\n\n" +
                          $"🆔 المعرف: {packageId}\n" +
                          $"📦 الاسم: {packageName}\n" +
                          $"💰 السعر: ${price}\n" +
                          $"🎮 معرف اللعبة: {gameId}\n" +
                          $"⚡ الكمية: {amount}"
                );
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في إضافة الباقة: {ex.Message}");
            }
        }


        public  async Task Edit_Package(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لتعديل سعر/كمية الباقة، أرسل:\n\n" +
                      "معرف الباقة|السعر الجديد|الكمية الجديدة\n\n" +
                      "مثال:\n" +
                      "1|9.99|150\n" +
                      "ملاحظة: لا يمكن تغيير اسم الباقة."
            );
        }


        public   async Task EditPackage(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                var parts = commandText.Split('|', 3);
                if (parts.Length != 3)
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق غير صحيح. استخدم: معرف الباقة|السعر|الكمية");
                    return;
                }

                if (!int.TryParse(parts[0].Trim(), out int packageId))
                {
                    await botClient.SendMessage(chatId, "❌ معرف الباقة غير صحيح.");
                    return;
                }

                if (!decimal.TryParse(parts[1].Trim(), out decimal newPrice))
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق السعر غير صحيح.");
                    return;
                }

                if (!decimal.TryParse(parts[2].Trim(), out decimal newAmount))
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق الكمية غير صحيح.");
                    return;
                }

                // Check if package exists
                var existingPackage = await _PackagesData.GetByIDAsync(packageId);
                if (existingPackage == null)
                {
                    await botClient.SendMessage(chatId, $"❌ الباقة بالمعرف {packageId} غير موجودة.");
                    return;
                }

                var updatePackage = new UpdatePackageDTO
                {
                    PackagePrice = newPrice,
                    PackageAmount = newAmount
                };

                bool success = await _PackagesData.UpdateAsync(packageId, updatePackage);

                if (success)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"✅ تم تحديث الباقة بنجاح!\n\n" +
                              $"🆔 المعرف: {packageId}\n" +
                              $"📦 الاسم: {existingPackage.PackageName}\n" +
                              $"💰 السعر القديم: ${existingPackage.PackagePrice}\n" +
                              $"💰 السعر الجديد: ${newPrice}\n" +
                              $"⚡ الكمية القديمة: {existingPackage.PackageAmount}\n" +
                              $"⚡ الكمية الجديدة: {newAmount}"
                    );
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل تحديث الباقة.");
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في تحديث الباقة: {ex.Message}");
            }
        }


        public async Task Delete_Package(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لحذف باقة، أرسل:\n\n" +
                      "معرف الباقة\n\n" +
                      "مثال:\n" +
                      "1\n\n" +
                      "⚠️ تحذير: لا يمكن التراجع عن هذا الإجراء!"
            );
        }


        public async Task DeletePackage(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                if (!int.TryParse(commandText.Trim(), out int packageId))
                {
                    await botClient.SendMessage(chatId, "❌ معرف الباقة غير صحيح.");
                    return;
                }

                // Get package info before deleting
                var package = await _PackagesData.GetByIDAsync(packageId);
                if (package == null)
                {
                    await botClient.SendMessage(chatId, $"❌ الباقة بالمعرف {packageId} غير موجودة.");
                    return;
                }

                bool success = await _PackagesData.DeleteAsync(packageId);

                if (success)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"🗑️ تم حذف الباقة بنجاح!\n\n" +
                              $"🆔 المعرف: {packageId}\n" +
                              $"📦 الاسم: {package.PackageName}\n" +
                              $"💰 السعر: ${package.PackagePrice}"
                    );
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل حذف الباقة.");
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في حذف الباقة: {ex.Message}");
            }
        }
    }
}