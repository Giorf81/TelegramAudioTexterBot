using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using MyTelegramBot.Configuration;
using MyTelegramBot.Services;

namespace MyTelegramBot.Controllers
{
    internal class VoiceMessageController
    {
        private readonly ITelegramBotClient _telegramBotClient;
        private readonly IStorage _memoryStorage;
        private readonly IFileHandler _fileHandler;
        public VoiceMessageController( ITelegramBotClient telegramBotClient, IFileHandler fileHandler, IStorage storage)
        {
            _telegramBotClient = telegramBotClient;
            _memoryStorage = storage;
            _fileHandler = fileHandler;
        }
        public async Task Handle(Message message, CancellationToken ct)
        {
            var fileId = message.Voice?.FileId;
            if (fileId == null) return;

            await _fileHandler.Download(fileId, ct);
            

            string userLannguageCode = _memoryStorage.GetSession(message.Chat.Id).LanguageCode;

            var result = _fileHandler.Process(userLannguageCode);

            await _telegramBotClient.SendMessage(message.Chat.Id, result, cancellationToken: ct);
        }
    }
}
