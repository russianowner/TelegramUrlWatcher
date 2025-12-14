namespace TelegramUrlWatcher
{
    class Program
    {
        static async Task Main()
        {
            Console.Write("Введите Telegram Bot Token: ");
            string? token = Console.ReadLine();
            var telegram = new TelegramService(token);
            await telegram.StartListeningAsync();
        }
    }
}
