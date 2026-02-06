using System;
using System.Linq;
using System.Threading.Tasks;
using NetCord;
using NetCord.Gateway;
using NetCord.Rest;
using NetCord.Services.ApplicationCommands;

public class HighControlGroupCommands : ApplicationCommandModule<ApplicationCommandContext>
{
    public const ulong INTERVIEW_CHANNEL = 1455615811392901190;
    public const ulong INTERVIEW_ROLL = 1455616066859434026;
    public const ulong GUILD_ID = 1445492355284336740;
    public const ulong FILE_CABINET_CATAGORY = 1446197988404760597;
    public const ulong SUBJECT_ROLL = 1445493974218576044;


    public async Task<RestGuild> GetHCGGuild(User user)
    {
        var client = Helpers.GetRestClient(user);
        if (client == null) return null;
        return await client.GetGuildAsync(GUILD_ID);
    }

    public async Task<TextChannel?> GetFileCabinetChannel(User user)
    {
        bool ChannelNameMatchesGuildCh(IGuildChannel x)
        {
            var split = x.Name.Split("-");
            if (split.Length != 2) return false;
            return split[1] == user.Id.ToString();
        }

        GuildChannelProperties NewFileCabinetChannel(string name) => new(name, ChannelType.TextGuildChannel)
        {
            ParentId = FILE_CABINET_CATAGORY,
            Topic = $"A place to discuss {user} behaviour and integration progress",
        };

        var chName = $"{user.Username}-{user.Id}";


        Guild? g = null;
        if (Context.Guild != null && Context.Guild.Id == GUILD_ID) g = Context.Guild;
        else
        {
            var client = Helpers.GetRestClient(user);
            if (client == null) return null;
            var gld = await client.GetGuildAsync(GUILD_ID);
            var gchs = await gld.GetChannelsAsync();
            var gch = gchs.FirstOrDefault(ChannelNameMatchesGuildCh);
            if (gch != null) return (TextChannel)gch;
            var newGCh = await gld.CreateChannelAsync(NewFileCabinetChannel(chName));
            return (TextChannel)newGCh;
        }

        if (g == null) return null;
        var ch = g.Channels.Values.FirstOrDefault(ChannelNameMatchesGuildCh);
        if (ch != null) return (TextChannel)ch;
        var newCh = await g.CreateChannelAsync(NewFileCabinetChannel(chName));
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

        await gld.AddUserRoleAsync(who.Id, SUBJECT_ROLL);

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
        var guild = await GetHCGGuild(Context.User);
        var guildUser = await guild.GetUserAsync(who.Id);
        await guildUser.AddRoleAsync(INTERVIEW_ROLL);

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
    


    [SlashCommand("interview_end", "Removes a user to the interview channel",
        Contexts = [InteractionContextType.Guild])]
    public async Task<string> InterviewEnd(User who, string why)
    {
        var guild = await GetHCGGuild(Context.User);
        var guildUser = await guild.GetUserAsync(who.Id);
        await guildUser.RemoveRoleAsync(INTERVIEW_ROLL);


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