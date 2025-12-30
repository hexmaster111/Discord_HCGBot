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

public static class Helpers
{
    public static string DiscordFullTimeNow() => $"<t:{((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds()}:F>";
    public static string DiscordDateOnlyRelative(DateTime t) => $"<t:{((DateTimeOffset)t).ToUnixTimeSeconds()}:R>";
}

public class HighControlGroupCommands : ApplicationCommandModule<ApplicationCommandContext>
{
    public static RestClient? GetRestClient(Message msg)
    {
        var cli = msg.GetType();
        var mi = cli.GetMember("_client",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (mi.Length == 0) throw new Exception("Could not get _client member info from Message");
        return (mi[0] as System.Reflection.FieldInfo)?.GetValue(msg) as RestClient;
    }

    public static RestClient? GetRestClient(User msg)
    {
        var cli = msg.GetType();
        var mi = cli.GetMember("_client",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (mi.Length == 0) throw new Exception("Could not get _client member info from Message");
        return (mi[0] as System.Reflection.FieldInfo)?.GetValue(msg) as RestClient;
    }

    const ulong guildId = 1445492355284336740;

    public async Task<RestGuild> GetHCGGuild(User user)
    {
        var client = GetRestClient(user);
        if (client == null) return null;
        return await client.GetGuildAsync(guildId);
    }

    public async Task<TextChannel?> GetFileCabinetChannel(User user)
    {
        bool ChannelNameMatchesGuildCh(IGuildChannel x)
        {
            var split = x.Name.Split("-");
            if (split.Length != 2) return false;
            return split[1] == user.Id.ToString();
        }

        GuildChannelProperties NewChProp(string name) => new(name, ChannelType.TextGuildChannel)
        {
            ParentId = 1446197988404760597,
            Topic = $"A place to discuss {user} behaviour and integration progress",
        };

        var chName = $"{user.Username}-{user.Id}";


        Guild? g = null;
        if (Context.Guild != null && Context.Guild.Id == guildId) g = Context.Guild;
        else
        {
            var client = GetRestClient(user);
            if (client == null) return null;
            var gld = await client.GetGuildAsync(guildId);
            var gchs = await gld.GetChannelsAsync();
            var gch = gchs.FirstOrDefault(ChannelNameMatchesGuildCh);
            if (gch != null) return (TextChannel)gch;
            var newGCh = await gld.CreateChannelAsync(NewChProp(chName));
            return (TextChannel)newGCh;
        }

        if (g == null) return null;
        var ch = g.Channels.Values.FirstOrDefault(ChannelNameMatchesGuildCh);
        if (ch != null) return (TextChannel)ch;
        var newCh = await g.CreateChannelAsync(NewChProp(chName));
        return (TextChannel)newCh;
    }

    [SlashCommand("verify_18_plus", "For check off that a user has completed ID verification",
        Contexts =
            [InteractionContextType.DMChannel, InteractionContextType.Guild, InteractionContextType.BotDMChannel])]
    public async Task<string> Verify(
        User who,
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

        var gld = await GetHCGGuild(Context.User);

        await gld.AddUserRoleAsync(who.Id, 1445493974218576044);

        return $"{who} has been verified";
    }


    [SlashCommand("breach_of_discipline", "report an entity for breaching discipline (adds it to there file)",
        Contexts =
        [
            InteractionContextType.DMChannel, InteractionContextType.Guild, InteractionContextType.BotDMChannel
        ])]
    public async Task<string> BreachOfDiscipline(User who, string why)
    {
        var ch = await GetFileCabinetChannel(who);
        if (ch == null) return "`ERROR:` No channel for user and creating one resulted in a null";

        await ch.SendMessageAsync(new MessageProperties()
        {
            Flags = MessageFlags.SuppressNotifications,
            Content = $"`WHAT:`Breach Of Discipline\n" +
                      $"`WHEN:` {Helpers.DiscordFullTimeNow()}\n" +
                      $"`WHY:`{why}\n" +
                      $"`REPORT BY:` {Context.User}"
        });

        return $"This **Breach Of Discipline** as been saved.";
    }


    [SlashCommand("interview_start", "Adds a user to the interview channel", Contexts = [InteractionContextType.Guild])]
    public async Task<string> InterviewStart(User who, string why)
    {
        const ulong interviewChannel = 1455615811392901190;
        const ulong interviewRoll = 1455616066859434026;

        var guild = await GetHCGGuild(Context.User);
        var guildUser = await guild.GetUserAsync(who.Id);
        await guildUser.AddRoleAsync(interviewRoll);

        var fileCabinetChannel = await GetFileCabinetChannel(who);

        if (fileCabinetChannel != null)
        {
            await fileCabinetChannel.SendMessageAsync(new MessageProperties()
            {
                Content = "`WHAT:`Started Interview\n" +
                          $"`WHEN:` {Helpers.DiscordFullTimeNow()}\n" +
                          $"`WHY:` {why}\n" +
                          $"`STARTED BY:` {Context.User}"
            });
        }

        return "It shall be done";
    }


    [SlashCommand("interview_end", "Removes a user to the interview channel", Contexts = [InteractionContextType.Guild])]
    public async Task<string> InterviewEnd(User who, string why)
    {
        const ulong interviewChannel = 1455615811392901190;
        const ulong interviewRoll = 1455616066859434026;

        var guild = await GetHCGGuild(Context.User);
        var guildUser = await guild.GetUserAsync(who.Id);
        await guildUser.RemoveRoleAsync(interviewRoll);
        
        
        var fc = await GetFileCabinetChannel(who);
        if (fc != null)
        {
            await fc.SendMessageAsync(new MessageProperties()
            {
                Content = "`WHAT:`Ended Interview\n" +
                          $"`WHEN:` {Helpers.DiscordFullTimeNow()}\n" +
                          $"`WHY:` {why}\n" +
                          $"`ENDED BY:` {Context.User}"
            });
        }
        
        return "It shall be done";
    }
}