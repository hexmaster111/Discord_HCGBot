using System;
using NetCord;
using NetCord.Gateway;
using NetCord.Rest;

public static class Helpers
{
    public static string DiscordFullTimeNow() => $"<t:{((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds()}:F>";
    public static string DiscordDateOnlyRelative(DateTime t) => $"<t:{((DateTimeOffset)t).ToUnixTimeSeconds()}:R>";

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
}