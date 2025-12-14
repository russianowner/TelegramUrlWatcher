#nullable disable
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Polling;

namespace TelegramUrlWatcher
{
    public class TelegramService
    {
        private readonly TelegramBotClient _botClient;
        private readonly HttpClient _httpClient;

        public TelegramService(string token)
        {
            _botClient = new TelegramBotClient(token);
            _httpClient = new HttpClient();
        }
        public async Task StartListeningAsync()
        {
            using var cts = new System.Threading.CancellationTokenSource();
            var receiverOptions = new ReceiverOptions
            {
                AllowedUpdates = { } 
            };
            _botClient.StartReceiving(
                HandleUpdateAsync,
                HandleErrorAsync,
                receiverOptions,
                cts.Token
            );
            var me = await _botClient.GetMe();
            Console.WriteLine($"@{me.Username} запущен, жду URL...");
            Console.ReadLine(); 
            cts.Cancel();
        }
        private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, System.Threading.CancellationToken token)
        {
            if (update.Type != UpdateType.Message) return;
            if (update.Message.Type != MessageType.Text) return;
            string url = update.Message.Text;
            string chatId = update.Message.Chat.Id.ToString();
            await botClient.SendMessage(chatId, $"Проверяю URL: {url}");
            try
            {
                var response = await _httpClient.GetAsync(url);
                await botClient.SendMessage(chatId, $"URL {url} доступен. Статус: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                await botClient.SendMessage(chatId, $"{url}: {ex.Message}");
            }
        }
        private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, System.Threading.CancellationToken token)
        {
            return Task.CompletedTask;
        }
    }
}
