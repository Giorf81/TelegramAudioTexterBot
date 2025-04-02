using MyTelegramBot.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MyTelegramBot.Controllers
{
    internal class InlineKeyboardController
    {
        private readonly IStorage _memoryStorage;
        private readonly ITelegramBotClient _telegramBotClient;

        public InlineKeyboardController(ITelegramBotClient telegramBotClient, IStorage storage)
        {
            _telegramBotClient = telegramBotClient;
            _memoryStorage = storage;
        }
        public async Task Handle(CallbackQuery? callback, CancellationToken ct)
        {
            if (callback.Data == null) return;
            _memoryStorage.GetSession(callback.From.Id).LanguageCode = callback.Data;

            string languageText = callback.Data switch { 
            "ru" => "Русский",
            "en" => "Английский",
            "fr" => " Французский",
            _ => String.Empty
            };
            await _telegramBotClient.SendMessage(callback.From.Id, $"<b>Язык аудио - {languageText}.{Environment.NewLine}</b>" +
                $"{Environment.NewLine}Можно поменять в главном меню.", cancellationToken: ct, parseMode: ParseMode.Html);
        }
    }
}
