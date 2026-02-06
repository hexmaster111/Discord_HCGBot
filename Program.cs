using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Services;


var token = File.ReadAllText("DISCORD_TOKEN.txt");

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddDiscordGateway(opt =>
    {
        opt.Token = token;
        opt.Intents = GatewayIntents.AllNonPrivileged |
                      GatewayIntents.MessageContent |
                      GatewayIntents.GuildUsers |
                      GatewayIntents.DirectMessages |
                      GatewayIntents.All;
    })
    .AddGatewayHandlers(typeof(Program).Assembly)
    .AddApplicationCommands();

// builder.Services.AddSingleton<>()

var host = builder.Build();


// // Add commands using minimal APIs
// host.AddSlashCommand("ping", "Ping!", (User usr) => $"Pong! {usr.Username}");
// host.AddUserCommand("Username", (User user) => user.Username);
// host.AddMessageCommand("Length", (RestMessage message) => message.Content.Length.ToString());


// Add commands from modules
host.AddModules(typeof(Program).Assembly);

await host.RunAsync();


return;

public class MessageUpdateHandler(ILogger<MessageCreateHandler> logger) : IMessageUpdateGatewayHandler
{
    public ValueTask HandleAsync(Message editMsg)
    {
        if (editMsg.Guild == null) return default;


        return default;
    }
}

public class MessageCreateHandler(ILogger<MessageCreateHandler> logger) : IMessageCreateGatewayHandler
{
    public ValueTask HandleAsync(Message message)
    {
        if (message.Author.Username == "HighControlGroupBot") return default;

        return default;
    }
}