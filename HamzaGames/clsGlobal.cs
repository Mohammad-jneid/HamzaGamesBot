using HamzaGamesBusiness;
using HamzaGamesData;
using Microsoft.Extensions.Configuration;
using System;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace HamzaGamesBot
{
    public static class clsGlobal
    {

        public static string EscapeMarkdownV2(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            // Escape all MarkdownV2 special characters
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

        //public static Task<long[]> Admins_IDs = clsUsers.Get_AdminsIDs();
         
} 
}