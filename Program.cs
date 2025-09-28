using DiscordRPC;
using DiscordRPC.Logging;

class Program
{
    static void Main()
    {
        var client = new DiscordRpcClient("1421583728999665698");

        client.Logger = new ConsoleLogger() { Level = LogLevel.Warning };

        client.Initialize();

         client.SetPresence(new RichPresence()
        {
            StatusDisplay = StatusDisplayType.State,
            Details = "Perdido em algum ponto. Sem volta.",
            State = "Viajando Pelo Pálido",
            Assets = new Assets
            {
                LargeImageText = "o pálido",
                LargeImageKey = "pale",
                SmallImageKey = "icondisco",
            },
            Buttons = [
                new Button(){ Label = "Repositório", Url = "https://github.com/RuanSousa25/RichPresenceNet"},
                new Button(){ Label="Jogar Disco Elysium", Url = "https://store.steampowered.com/app/632470/Disco_Elysium__The_Final_Cut/"}
            ]
        });


        Console.WriteLine("RP ativo. Enter para fechar");
        Console.ReadLine();

        client.Dispose();
    }
}