using DSharpPlus.SlashCommands;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Threading;

namespace JosephSeedBot
{
    public static class StringExtensions
    {
        private static readonly uint[] _lookup32 = CreateLookup32();

        private static uint[] CreateLookup32()
        {
            var result = new uint[256];
            for (int i = 0; i < 256; i++)
            {
                string s = i.ToString("X2");
                result[i] = ((uint)s[0]) + ((uint)s[1] << 16);
            }
            return result;
        }

        public static string ByteArrayToHexViaLookup32(this byte[] bytes)
        {
            var lookup32 = _lookup32;
            var result = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                var val = lookup32[bytes[i]];
                result[2 * i] = (char)val;
                result[2 * i + 1] = (char)(val >> 16);
            }
            return new string(result);
        }

        public static byte[] StringToByteArray(this string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }

        public static IEnumerable<string> SplitLen(this string str, int maxChunkSize)
        {
            for (int i = 0; i < str.Length; i += maxChunkSize)
                yield return str.Substring(i, Math.Min(maxChunkSize, str.Length - i));
        }

        public static bool Contains(this string text, List<string> strings, bool detectUppercaseLowercase = false)
        {
            foreach (string str in strings)
            {
                if (detectUppercaseLowercase)
                {
                    if (text.ToLowerInvariant().Contains(str.ToLowerInvariant()))
                        return true;
                }
                else
                {
                    if (text.Contains(str))
                        return true;
                }
            }

            return false;
        }
    }

    public static class TimeSpanExtension
    {
        public static string ToReadableAgeString(this TimeSpan span)
        {
            return string.Format("{0:0}", span.Days / 365.25);
        }

        public static string ToReadableString(this TimeSpan span)
        {
            string formatted = string.Format("{0}{1}{2}{3}",
                span.Duration().Days > 0 ? string.Format("{0:0} day{1}, ", span.Days, span.Days == 1 ? string.Empty : "s") : string.Empty,
                span.Duration().Hours > 0 ? string.Format("{0:0} hour{1}, ", span.Hours, span.Hours == 1 ? string.Empty : "s") : string.Empty,
                span.Duration().Minutes > 0 ? string.Format("{0:0} minute{1}, ", span.Minutes, span.Minutes == 1 ? string.Empty : "s") : string.Empty,
                span.Duration().Seconds > 0 ? string.Format("{0:0} second{1}", span.Seconds, span.Seconds == 1 ? string.Empty : "s") : string.Empty);

            if (formatted.EndsWith(", ")) formatted = formatted.Substring(0, formatted.Length - 2);

            if (string.IsNullOrEmpty(formatted)) formatted = "0 seconds";

            return formatted;
        }

        public static TimeSpan StringToTimespan(this string dateTime)
        {
            dateTime = dateTime.Replace(" ", "");

            DateTime dt = DateTime.Now;

            string tmp = "";

            for (int i = 0; i < dateTime.Length; i++)
            {
                if (dateTime[i] == 'y') { dt = dt.AddYears(int.Parse(tmp)); tmp = ""; }
                else if (dateTime[i] == 'o') { dt = dt.AddMonths(int.Parse(tmp)); tmp = ""; }
                else if (dateTime[i] == 'd') { dt = dt.AddDays(int.Parse(tmp)); tmp = ""; }
                else if (dateTime[i] == 'h') { dt = dt.AddHours(int.Parse(tmp)); tmp = ""; }
                else if (dateTime[i] == 'm') { dt = dt.AddMinutes(int.Parse(tmp)); tmp = ""; }
                else if (dateTime[i] == 's') { dt = dt.AddSeconds(int.Parse(tmp)); tmp = ""; }
                else tmp += dateTime[i];
            }

            TimeSpan timeSpan = new(dt.Ticks - DateTime.Now.Ticks);

            return timeSpan;
        }

        /*public static TimeSpan StringToTimespan(this string dateTime)
        {
            dateTime = dateTime.Replace(" ", "");

            TimeSpan timeSpan = new(0, 0, 0, 0, 0);

            string tmp = "";

            for (int i = 0; i < dateTime.Length; i++)
            {
                if (dateTime[i] == 'd') { timeSpan = timeSpan.Add(new(int.Parse(tmp), 0, 0, 0)); tmp = ""; }
                else if (dateTime[i] == 'h') { timeSpan = timeSpan.Add(new(0, int.Parse(tmp), 0, 0)); tmp = ""; }
                else if (dateTime[i] == 'm') { timeSpan = timeSpan.Add(new(0, 0, int.Parse(tmp), 0)); tmp = ""; }
                else if (dateTime[i] == 's') { timeSpan = timeSpan.Add(new(0, 0, 0, int.Parse(tmp))); tmp = ""; }
                else tmp += dateTime[i];
            }

            return timeSpan;
        }*/
    }

    public struct DateTimeSpan
    {
        public int Years { get; }
        public int Months { get; }
        public int Days { get; }
        public int Hours { get; }
        public int Minutes { get; }
        public int Seconds { get; }
        public int Milliseconds { get; }

        public DateTimeSpan(int years, int months, int days, int hours, int minutes, int seconds, int milliseconds)
        {
            Years = years;
            Months = months;
            Days = days;
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
            Milliseconds = milliseconds;
        }

        enum Phase { Years, Months, Days, Done }

        public static DateTimeSpan CompareDates(DateTime date1, DateTime date2)
        {
            if (date2 < date1)
            {
                var sub = date1;
                date1 = date2;
                date2 = sub;
            }

            DateTime current = date1;
            int years = 0;
            int months = 0;
            int days = 0;

            Phase phase = Phase.Years;
            DateTimeSpan span = new DateTimeSpan();
            int officialDay = current.Day;

            while (phase != Phase.Done)
            {
                switch (phase)
                {
                    case Phase.Years:
                        if (current.AddYears(years + 1) > date2)
                        {
                            phase = Phase.Months;
                            current = current.AddYears(years);
                        }
                        else
                        {
                            years++;
                        }
                        break;
                    case Phase.Months:
                        if (current.AddMonths(months + 1) > date2)
                        {
                            phase = Phase.Days;
                            current = current.AddMonths(months);
                            if (current.Day < officialDay && officialDay <= DateTime.DaysInMonth(current.Year, current.Month))
                                current = current.AddDays(officialDay - current.Day);
                        }
                        else
                        {
                            months++;
                        }
                        break;
                    case Phase.Days:
                        if (current.AddDays(days + 1) > date2)
                        {
                            current = current.AddDays(days);
                            var timespan = date2 - current;
                            span = new DateTimeSpan(years, months, days, timespan.Hours, timespan.Minutes, timespan.Seconds, timespan.Milliseconds);
                            phase = Phase.Done;
                        }
                        else
                        {
                            days++;
                        }
                        break;
                }
            }

            return span;
        }
    }

    public static class DateTimeSpanExtension
    {
        public static string ToFormattedString(this DateTimeSpan dateSpan, bool includeHoursMinutes = true, bool includeHours = false)
        {
            string time = "";

            if (dateSpan.Years > 0) time += dateSpan.Years + " year" + (dateSpan.Years == 1 ? "" : "s") + " ";
            if (dateSpan.Months > 0) time += dateSpan.Months + " month" + (dateSpan.Months == 1 ? "" : "s") + " ";
            if (dateSpan.Days > 0) time += dateSpan.Days + " day" + (dateSpan.Days == 1 ? "" : "s") + " ";

            if (dateSpan.Years == 0 && dateSpan.Months == 0 && dateSpan.Days == 0 && !includeHoursMinutes)
                time += "0 days ";

            if (dateSpan.Years == 0 && dateSpan.Months == 0 && (includeHoursMinutes || includeHours))
            {
                if (dateSpan.Hours > 0) time += dateSpan.Hours + " hour" + (dateSpan.Hours == 1 ? "" : "s") + " ";

                if (dateSpan.Days == 0 && !includeHours)
                {
                    if (dateSpan.Minutes > 0) time += dateSpan.Minutes + " minute" + (dateSpan.Minutes == 1 ? "" : "s") + " ";
                    if (dateSpan.Seconds > 0) time += dateSpan.Seconds + " second" + (dateSpan.Seconds == 1 ? "" : "s") + " ";
                }
            }

            return time;
        }
    }

    public static class ShellHelper
    {
        public static string Bash(this string cmd)
        {
            var escapedArgs = cmd.Replace("\"", "\\\"");

            var process = new Process()
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"-c \"{escapedArgs}\"",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                }
            };
            process.Start();
            string result = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return result;
        }
    }

    public static class LongExtension
    {
        public static DateTime UnixTimeStampToDateTime(this long unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }
    }

    public static class AsyncEnumerableExtensions
    {
        public static async Task<List<T>> ToListAsync<T>(this IAsyncEnumerable<T> items,
            CancellationToken cancellationToken = default)
        {
            var results = new List<T>();
            await foreach (var item in items.WithCancellation(cancellationToken)
                                            .ConfigureAwait(false))
                results.Add(item);
            return results;
        }
    }

    public enum TypesEnum
    {
        [ChoiceName("UInt8")]
        UInt8,
        [ChoiceName("Int8")]
        Int8,
        [ChoiceName("UInt16")]
        UInt16,
        [ChoiceName("Int16")]
        Int16,
        [ChoiceName("UInt32")]
        UInt32,
        [ChoiceName("Int32")]
        Int32,
        [ChoiceName("UInt64")]
        UInt64,
        [ChoiceName("Int64")]
        Int64,
        [ChoiceName("Float32")]
        Float32,
        [ChoiceName("Float64")]
        Float64,
        [ChoiceName("Vector2")]
        Vector2,
        [ChoiceName("Vector3")]
        Vector3,
        [ChoiceName("Vector4")]
        Vector4,
        [ChoiceName("String")]
        String,
        [ChoiceName("Enum")]
        Enum,
        [ChoiceName("Hash32")]
        Hash32,
        [ChoiceName("Hash64")]
        Hash64,
        [ChoiceName("Id32")]
        Id32,
        [ChoiceName("Id64")]
        Id64,
        [ChoiceName("ComputeHash32")]
        ComputeHash32,
        [ChoiceName("ComputeHash64")]
        ComputeHash64
    }

    struct ModInfo
    {
        public string name { set; get; }

        public string summary { set; get; }

        public string version { set; get; }

        public string status { set; get; }

        public string picture_url { set; get; }

        public string author { set; get; }

        public string uploaded_by { set; get; }

        public int mod_id { set; get; }

        public long created_timestamp { set; get; }

        public long updated_timestamp { set; get; }

        public bool contains_adult_content { set; get; }
    }

    class WarnMessage
    {
        public string Message { set; get; }

        public int Minutes { set; get; }

        public int Length { set; get; }

        public long LastTicks { set; get; }

        public int Messages { set; get; }

        public int MaxMessages { set; get; }

        public bool Mention { set; get; }

        public bool Reply { set; get; }

        public bool EditMsg { set; get; }
    }

    class Member
    {
        public int AllMessages { set; get; }

        public Dictionary<ulong, long> Messages { set; get; }
    }

    class Ban
    {
        public long UnbanTicks { set; get; }

        public long BannedTicks { set; get; }

        public bool Banned { set; get; }
    }

    class Mute
    {
        public long UnmuteTicks { set; get; }

        public long MuttedTicks { set; get; }

        public bool Mutted { set; get; }

        public string MuttedReason { set; get; }
    }

    class Infraction
    {
        public List<InfractionEntry> ListOfInfractions { set; get; }
    }

    class InfractionEntry
    {
        public string Message { set; get; }

        public long Ticks { set; get; }

        public ulong ChannelID { set; get; }

        public ulong MessageID { set; get; }
    }

    class OwnCommand
    {
        public bool Respond { set; get; }

        public bool Embed { set; get; }

        public string EmbedTitle { set; get; }

        public string EmbedDesc { set; get; }

        public string EmbedThumb { set; get; }

        public string EmbedPic { set; get; }

        public string EmbedFooter { set; get; }

        public string EmbedUrl { set; get; }

        public long EmbedTimestamp { set; get; }

        public string EmbedColor { set; get; }

        public string Val { set; get; }

        public List<KeyValuePair<string, string>> Fields { set; get; }

        public List<string> Files { set; get; }

        public List<string> SelectRandom { set; get; }

        public bool Timed { set; get; }

        public int TimedWait { set; get; }

        public int TimedHow { set; get; }

        public int TimedHowCurrent { set; get; }

        public long TimedLastTicks { set; get; }

        public List<string> Words { set; get; }

        public bool ByReply { set; get; }

        public bool ByPlain { set; get; }

        public bool ByMention { set; get; }

        public bool ByCommand { set; get; }

        public bool DeleteCommand { set; get; }

        public bool ReplyToMessage { set; get; }
    }

    class Starboard
    {
        public ulong StarboardID { set; get; }

        public ulong AuthorID { set; get; }

        public ulong ChannelID { set; get; }

        public long Ticks { set; get; }

        public int ReactsCount { set; get; }

        public string Author { set; get; }

        public List<ulong> UsersReacted { set; get; }
    }

    struct Roles
    {
        public ulong GameEmoji { set; get; }

        public string FactionIcon { set; get; }

        public string EmoteStr { set; get; }

        public string Description { set; get; }

        public string Game { set; get; }

        public string URL { set; get; }

        public string InternalName { set; get; }

        public ulong RoleID { set; get; }
    }

    struct Music
    {
        public List<string> Files { set; get; }

        public List<int> Played { set; get; }
    }

    class StickyMessage
    {
        public ulong ChannelID { set; get; }

        public ulong MessageID { set; get; }

        public int WaitBetween { set; get; }

        public bool WaitTimer { set; get; }

        public string Message { set; get; }
    }

    class ChannelPermissions
    {
        public List<ulong> Channels { set; get; }

        public List<ChannelPermissionsUser> Users { get; set; }

        public List<ChannelPermissionsRole> Roles { get; set; }
    }

    class ChannelPermissionsUser
    {
        public List<ulong> IDs { set; get; }

        public List<string> Permissions { set; get; }
    }

    class ChannelPermissionsRole
    {
        public List<ulong> IDs { set; get; }

        public List<string> Permissions { set; get; }
    }
}
