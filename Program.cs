using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NetCord;
using NetCord.Gateway;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
using NetCord.Rest;
using NetCord.Services;
using NetCord.Services.ApplicationCommands;


var token = File.ReadAllText("DISCORD_TOKEN.txt");

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddDiscordGateway(opt =>
    {
        opt.Token = token;
        opt.Intents = GatewayIntents.AllNonPrivileged | GatewayIntents.MessageContent | GatewayIntents.GuildUsers|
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

public static class Helpers
{
    public static string DiscordFullTimeNow() => $"<t:{((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds()}:F>";
    public static string DiscordDateOnlyRelative(DateTime t) => $"<t:{((DateTimeOffset)t).ToUnixTimeSeconds()}:R>";
}

public class HighControlGroupCommands : ApplicationCommandModule<ApplicationCommandContext>
{
    public async Task<TextChannel?> GetFileCabinetChannel(User user)
    {
        if (Context.Guild == null) return null;

        var ch = Context.Guild.Channels.Values.FirstOrDefault(x =>
        {
            var split = x.Name.Split("-");
            if (split.Length != 2) return false;
            return split[1] == user.Id.ToString();
        });

        if (ch != null) return (TextChannel)ch;

        var chName = $"{user.Username}-{user.Id}";

        var newCh = await Context.Guild.CreateChannelAsync(
            new GuildChannelProperties(chName, ChannelType.TextGuildChannel)
            {
                ParentId = 1446197988404760597,
                Topic = $"A place to discuss {user} behaviour and integration progress",
            });

        return (TextChannel)newCh;
    }

    [SlashCommand("verify_18_plus", "For check off that a user has completed ID verification",
        Contexts = [InteractionContextType.Guild])]
    public async Task<string> Verify(
        GuildUser who,
        int birthYear, int birthMonth, int birthDay,
        string verificationMethod)
    {
        var birth = new DateTime(birthYear, birthMonth, birthDay);
        var age = DateTime.Now - birth;
        if (6570 > age.TotalDays) return "To young, GTFO";

        var ch = await GetFileCabinetChannel(who);
        if (ch == null) return "`ERROR:` No channel for user and creating one resulted in a null";

        await ch.SendMessageAsync(new MessageProperties()
        {
            Flags = MessageFlags.SuppressNotifications,
            Content = $"`WHAT:` User Verified\n" +
                      $"`BIRTH:` {Helpers.DiscordDateOnlyRelative(birth)}\n" +
                      $"`VERIFIED BY:` {Context.User}\n" +
                      $"`WHEN:` {Helpers.DiscordFullTimeNow()}\n" +
                      $"`HOW:` {verificationMethod}",
        });

        await who.AddRoleAsync(1445493974218576044);

        return $"{who} has been verified";
    }


    [SlashCommand("breach_of_discipline", "report an entity for breaching discipline (adds it to there file)",
        Contexts = [InteractionContextType.Guild])]
    public async Task<string> BreachOfDiscipline(GuildUser who, string why)
    {
        var ch = await GetFileCabinetChannel(who);
        if (ch == null) return "`ERROR:` No channel for user and creating one resulted in a null";

        await ch.SendMessageAsync(new MessageProperties()
        {
            Flags = MessageFlags.SuppressNotifications,
            Content = $"`WHAT:`Breach Of Discipline\n" +
                      $"`WHEN:` {Helpers.DiscordFullTimeNow()}\n" +
                      $"`WHY`:{why}\n" +
                      $"`REPORT BY`: {Context.User}"
        });

        return $"This **Breach Of Discipline** as been saved.";
    }
}