using HamzaGamesBusiness;
using HamzaGamesData.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Runtime;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Services
{
    public class GameBotService : ControllerBase
    {
        clsGames _Games;
        public GameBotService(clsGames games)
        {
            _Games = games;
        }
        public  async Task See_All_Games(long chatId, ITelegramBotClient botClient)
        {
            var games = await _Games.GetAllAsync();

            if (games == null || !games.Any())
            {
                await botClient.SendMessage(chatId, "❌ لم يتم العثور على ألعاب. أضف واحدة أولاً!");
                return;
            }

            string messageText = "🎮 *جميع الألعاب:*\n\n";
            int count = 0;

            foreach (var game in games)
            {
                count++;
                string status = game.IsActive ? "✅ نشط" : "❌ غير نشط";

                messageText += $"🔹 اللعبة #{count}:\n";
                messageText += $"   🆔 المعرف: {game.GameId}\n";
                messageText += $"   🎮 الاسم: {game.GameName}\n";
                messageText += $"   📊 الحالة: {status}\n\n";
            }

            messageText += $"📊 إجمالي الألعاب: {count}";

            await botClient.SendMessage(
                chatId: chatId,
                text: messageText
            );
        }


        public  async Task See_Active_Games(long chatId, ITelegramBotClient botClient)
        {
            var games = await _Games.GetActiveAsync();

            if (games == null || !games.Any())
            {
                await botClient.SendMessage(chatId, "❌ لم يتم العثور على ألعاب نشطة.");
                return;
            }

            string messageText = "✅ *الألعاب النشطة:*\n\n";
            int count = 0;

            foreach (var game in games)
            {
                count++;
                messageText += $"🔹 {count}. {game.GameName}\n";
            }

            await botClient.SendMessage(
                chatId: chatId,
                text: messageText
            );
        }


        public  async Task Add_Game(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لإضافة لعبة جديدة، أرسل:\n\n" +
                      "اسم اللعبة\n\n" +
                      "مثال:\n" +
                      "فورتنايت\n"
            );
        }


        public  async Task AddGame(long chatId, ITelegramBotClient botClient, string gameName)
        {
            try
            {
                gameName = gameName.Trim();

                if (string.IsNullOrWhiteSpace(gameName))
                {
                    await botClient.SendMessage(chatId, "❌ لا يمكن أن يكون اسم اللعبة فارغاً.");
                    return;
                }

                // Check if game already exists
                bool gameExists = await _Games.CheckGameExistsAsync(gameName);
                if (gameExists)
                {
                    await botClient.SendMessage(chatId, $"❌ اللعبة '{gameName}' موجودة بالفعل.");
                    return;
                }

                // Add game
                int gameId = await _Games.AddAsync(gameName);

                await botClient.SendMessage(
                    chatId: chatId,
                    text: $"✅ تمت إضافة اللعبة بنجاح!\n\n" +
                          $"🆔 المعرف: {gameId}\n" +
                          $"🎮 الاسم: {gameName}\n" +
                          $"📊 الحالة: ✅ نشط"
                );
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في إضافة اللعبة: {ex.Message}");
            }
        }


        public  async Task Edit_Game(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لتعديل اسم اللعبة، أرسل:\n\n" +
                      "معرف اللعبة|الاسم الجديد\n\n" +
                      "مثال:\n" +
                      "1|فورتنايت المحدثة"
            );
        }


        public  async Task EditGame(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                var parts = commandText.Split('|', 2);
                if (parts.Length != 2)
                {
                    await botClient.SendMessage(chatId, "❌ تنسيق غير صحيح. استخدم: معرف اللعبة|الاسم الجديد");
                    return;
                }

                if (!int.TryParse(parts[0].Trim(), out int gameId))
                {
                    await botClient.SendMessage(chatId, "❌ معرف اللعبة غير صحيح.");
                    return;
                }

                string newName = parts[1].Trim();

                if (string.IsNullOrWhiteSpace(newName))
                {
                    await botClient.SendMessage(chatId, "❌ لا يمكن أن يكون اسم اللعبة فارغاً.");
                    return;
                }

                // Check if game exists
                var existingGame = await _Games.GetByIdAsync(gameId);
                if (existingGame == null)
                {
                    await botClient.SendMessage(chatId, $"❌ اللعبة بالمعرف {gameId} غير موجودة.");
                    return;
                }

                // Update game
                bool success = await _Games.UpdateAsync(gameId, newName);

                if (success)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"✅ تم تحديث اللعبة بنجاح!\n\n" +
                              $"🆔 المعرف: {gameId}\n" +
                              $"🎮 الاسم القديم: {existingGame.GameName}\n" +
                              $"🎮 الاسم الجديد: {newName}"
                    );
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل تحديث اللعبة.");
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في تحديث اللعبة: {ex.Message}");
            }
        }


        public  async Task Toggle_Game_Active(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لتغيير حالة نشاط اللعبة، أرسل:\n\n" +
                      "معرف اللعبة\n\n" +
                      "مثال:\n" +
                      "1"
            );
        }


        public  async Task ToggleGameActive(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                if (!int.TryParse(commandText.Trim(), out int gameId))
                {
                    await botClient.SendMessage(chatId, "❌ معرف اللعبة غير صحيح.");
                    return;
                }

                // Get current game
                var game = await _Games.GetByIdAsync(gameId);
                if (game == null)
                {
                    await botClient.SendMessage(chatId, $"❌ اللعبة بالمعرف {gameId} غير موجودة.");
                    return;
                }

                // Toggle status
                bool success = await _Games.ToggleActiveAsync(gameId, !game.IsActive);

                if (success)
                {
                    string newStatus = !game.IsActive ? "✅ مفعّل" : "❌ معطّل";
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"🔄 تم تغيير حالة اللعبة!\n\n" +
                              $"🎮 الاسم: {game.GameName}\n" +
                              $"📊 الحالة الجديدة: {newStatus}"
                    );
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل تغيير حالة اللعبة.");
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في تغيير حالة اللعبة: {ex.Message}");
            }
        }


        public  async Task Delete_Game(long chatId, ITelegramBotClient botClient)
        {
            await botClient.SendMessage(
                chatId: chatId,
                text: "لحذف لعبة، أرسل:\n\n" +
                      "معرف اللعبة\n\n" +
                      "مثال:\n" +
                      "1\n\n" +
                      "⚠️ تحذير: لا يمكن التراجع عن هذا الإجراء!"
            );
        }


        public  async Task DeleteGame(long chatId, ITelegramBotClient botClient, string commandText)
        {
            try
            {
                if (!int.TryParse(commandText.Trim(), out int gameId))
                {
                    await botClient.SendMessage(chatId, "❌ معرف اللعبة غير صحيح.");
                    return;
                }

                // Get game info before deleting
                var game = await _Games.GetByIdAsync(gameId);
                if (game == null)
                {
                    await botClient.SendMessage(chatId, $"❌ اللعبة بالمعرف {gameId} غير موجودة.");
                    return;
                }

                // Delete game
                bool success = await _Games.DeleteAsync(gameId);

                if (success)
                {
                    await botClient.SendMessage(
                        chatId: chatId,
                        text: $"🗑️ تم حذف اللعبة بنجاح!\n\n" +
                              $"🎮 الاسم: {game.GameName}\n" +
                              $"🆔 المعرف: {gameId}"
                    );
                }
                else
                {
                    await botClient.SendMessage(chatId, "❌ فشل حذف اللعبة.");
                }
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"❌ خطأ في حذف اللعبة: {ex.Message}");
            }
        }


        public  async Task ListGameAndChooseOneToCharge(long chatId, ITelegramBotClient botClient)
        {
            List<GameDTO> games = await _Games.GetActiveAsync();

            if (games == null || !games.Any())
            {
                await botClient.SendMessage(chatId, "❌ لم يتم العثور على ألعاب نشطة.");
                return;
            }

            var buttons = games
                .Select(g => new[]
                {
            InlineKeyboardButton.WithCallbackData(
                g.GameName,
                $"PackagesOfGameWithID_{g.GameId}"   // unique identifier
            )
                })
                .ToArray();

            var keyboard = new InlineKeyboardMarkup(buttons);

            await botClient.SendMessage(
                chatId: chatId,
                text: "✅ *الألعاب المتوفرة:*",
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Markdown,
                replyMarkup: keyboard

            );
        }
    }
}