using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using MyTelegramBot.Controllers;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace MyTelegramBot
{
    internal class Bot : BackgroundService
    {
        private ITelegramBotClient _telegramClient;

        private InlineKeyboardController _keyboardController;
        private VoiceMessageController _voiceMessageController; 
        private DefaultMessageController _defaultMessageController;
        private TextMessageController _textMessageController;

        public Bot(ITelegramBotClient telegramClient, VoiceMessageController voiceMessageController, DefaultMessageController defaultMessageController, TextMessageController textMessageController, InlineKeyboardController inlineKeyboardController)
        {
            _telegramClient = telegramClient;
            _voiceMessageController = voiceMessageController;
            _defaultMessageController = defaultMessageController;
            _textMessageController = textMessageController;
            _keyboardController = inlineKeyboardController;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _telegramClient.StartReceiving(HandleUpdateAsync, HandleErrorAsync, new ReceiverOptions() { AllowedUpdates = { } }, cancellationToken: stoppingToken);

            Console.WriteLine("Бот запущен");
        }
        async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
        {
            if (update.Type == UpdateType.CallbackQuery)
            {
                await _keyboardController.Handle(update.CallbackQuery, cancellationToken);
                return;
            }

            if (update.Type == UpdateType.Message)
            {
                switch (update.Message!.Type)
                {
                    case MessageType.Voice:
                        await _voiceMessageController.Handle(update.Message, cancellationToken);
                        return;
                    case MessageType.Text:
                        await _textMessageController.Handle(update.Message, cancellationToken); 
                        return;
                    default:
                        await _defaultMessageController.Handle(update.Message, cancellationToken); 
                        return;
                }
         
            }
        }

        Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
        {
            var errorMessage = exception switch
            {
                ApiRequestException apiRequestException => $"Telegram API Error: \n[{apiRequestException.ErrorCode}]\n{apiRequestException.Message}",
                _ => exception.ToString()
            };
            Console.WriteLine(errorMessage);
            Console.WriteLine("Ожидаем 10 секунд перед повторным подключением.");
            Thread.Sleep(1000);
            return Task.CompletedTask;
        }
    }
}
