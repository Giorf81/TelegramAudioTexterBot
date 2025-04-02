using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using MyTelegramBot.Controllers;
using MyTelegramBot.Services;
using MyTelegramBot.Configuration;

namespace MyTelegramBot
{
    internal class Program
    {
        public static async Task Main()
        {
            Console.OutputEncoding = Encoding.Unicode;

            var host = new HostBuilder().ConfigureServices((hostContext, services) => ConfigureServices(services)).UseConsoleLifetime().Build();

            Console.WriteLine("Сервис запущен!");

            await host.RunAsync();
            Console.WriteLine("Сервис остановлен!");
        }

        static void ConfigureServices(IServiceCollection services)
        {
            AppSettings appSettings = BuildAppSettings();
            services.AddSingleton(appSettings);
            services.AddSingleton<IStorage, MemoryStorage>();
            services.AddSingleton<IFileHandler, AudioFileHandler>();
            services.AddTransient<DefaultMessageController>();
            services.AddTransient<VoiceMessageController>();
            services.AddTransient<TextMessageController>();
            services.AddTransient<InlineKeyboardController>();
            
            services.AddSingleton<ITelegramBotClient>(provider => new TelegramBotClient("7574853244:AAF0-Eouyr2TQJQn5Cvw-TsYWToc3OJwid4"));
            services.AddHostedService<Bot>();
        }
        static AppSettings BuildAppSettings()
        {
            return new AppSettings()
            {
                DownloadFolder = "C:\\Users\\yuzer\\Downloads",
                BotToken = "7574853244:AAF0-Eouyr2TQJQn5Cvw-TsYWToc3OJwid4",
                AudioFileName = "audio",
                OutputAudioFormat = "wav",
                InputAudioFormat = "ogg",
                InputAudioBitrate = 48000,
            };
        }
    }
}
