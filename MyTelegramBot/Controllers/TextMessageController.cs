using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace MyTelegramBot.Controllers
{
    public class TextMessageController
    {
        private readonly ITelegramBotClient _telegramBotClient;

        public TextMessageController(ITelegramBotClient telegramBotClient)
        {
            _telegramBotClient = telegramBotClient;
        }
        public async Task Handle(Message message, CancellationToken ct)
        {
             switch (message.Text)
             {
                case "/start":
                    var buttons = new List<InlineKeyboardButton[]>();
                    buttons.Add(new[] {
                        InlineKeyboardButton.WithCallbackData($" Русский", "ru"),
                        InlineKeyboardButton.WithCallbackData($" English", "en"),
                        InlineKeyboardButton.WithCallbackData($" Français" , $"fr")
                    });
                    Console.WriteLine($"Контроллер {GetType().Name} получил сообщение: {message.Text}");
                    await _telegramBotClient.SendMessage(message.Chat.Id, $"<b> Данный бот может расшифровать голосовое сообщение в текст. </b> {Environment.NewLine}"
                        + $"{Environment.NewLine}Вы можете записать голосовое сообщение в этот чат, и переслать расшифровку другу, если вам лень печатать)", cancellationToken: ct, parseMode: ParseMode.Html, 
                        replyMarkup: new InlineKeyboardMarkup(buttons));
                    break;
                default:
                    await _telegramBotClient.SendMessage(message.Chat.Id, "Отправьте голосовое сообщение для его расшифровки", cancellationToken: ct);
                    break;

            } 
            
         /*   Console.WriteLine($"Контроллер {GetType().Name} получил сообщение: {message.Text}");
            string atvet = Console.ReadLine();
            await _telegramBotClient.SendMessage(message.Chat.Id, atvet, cancellationToken: ct);
         */
        }
    }
}
