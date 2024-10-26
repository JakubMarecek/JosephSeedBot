using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ArgumentModifiers;
using DSharpPlus.Entities;
using DSharpPlus.EventArgs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SkiaSharp;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Xml.Linq;

namespace JosephSeedBot
{
    class Program
    {
        public EventId BotEventId;
        public static string m_Path = Path.GetDirectoryName(AppContext.BaseDirectory);

        private const bool runningAsTest = false;
        public const string version = "20230716-2200";
        string token = "";
        string nexusModsApiKey = "";

        public static ulong cultEmote = 0;
        public static ulong boostEmote = 0;
        ulong fc3Emote = 0;
        ulong fc4Emote = 0;
        ulong fc5Emote = 0;
        ulong fcndEmote = 0;
        ulong fc6Emote = 0;
        /*public const ulong HighwaymenEmote = 864442497970995202;
        public const ulong ScavengersEmote = 864434993941053452;
        public const ulong ResistanceEmote = 864450915673964554;
        public const ulong PagansRoyalArmyEmote = 864833364536066129;
        public const ulong GoldenPathEmote = 864443010619670558;
        public const ulong PiratesEmote = 864443453348642836;
        public const ulong PrivateersEmote = 864438016427556874;
        public const ulong RakyatEmote = 864436081746640906;
        public const ulong UFLLEmote = 864425597106913281;
        public const ulong APREmote = 864425544464465920;
        public const ulong KriegerCorpEmote = 864560862579654697;*/
        ulong outof10Emote = 0;
        static public ulong starEmote = 0;

        public static ulong channelWelcome = 0;
        ulong channelGoodbye = 0;
        public static ulong channelRules = 0;
        public static ulong channelRoles = 0;
        ulong channelNexusMods = 0;
        ulong channelStarboard = 0;
        ulong channelReadRules = 0;
        ulong channelPMs = 0;
        ulong channelMessagesHistory = 0;

        ulong channelInfoMembers = 0;
        ulong channelInfoEmojis = 0;
        ulong channelInfoHeralds = 0;
        ulong channelInfoModders = 0;
        ulong channelInfoBoostTier = 0;
        ulong channelInfoStickers = 0;

        //const ulong rolesMessageID = 864459260587278336;

        public static ulong ownerRole = 0;
        public static ulong adminRole = 0;
        public static ulong moderatorRole = 0;
        static ulong boostRole = 0;
        ulong modderRole = 0;
        public static ulong mutedRole = 0;
        private ulong memberRole = 0;
        private static ulong readRulesRole = 0;

        /*const ulong facHighwaymenRole = 864478080219086868;
        const ulong facScavengersRole = 864477924367269916;
        const ulong facEdensGateRole = 864478800329572373;
        const ulong facResistanceRole = 864478710027517972;
        const ulong facPagansRoyalArmyRole = 864479846512066571;
        const ulong facGoldenPathRole = 864479739031977985;
        const ulong facPiratesRole = 864480127466209281;
        const ulong facPrivateersRole = 864480238008664075;
        const ulong facRakyatRole = 864479996709437470;
        const ulong facUFLLRole = 864480442975256588;
        const ulong facAPRRole = 864480536843780116;
        const ulong facKriegerCorpRole = 864584849423990822;
        const ulong nsfwRole = 847024393280290846;*/

        //readonly string[] piratedKeywords = new string[] { "cracked game", "cracked version", "pirated game", "pirated version", "pirated copy", "cracked copy", "crack game", "crack link" };

        static int statusCnt = 0;
        bool dailyText = true;
        const string nexusModsFile = "a_nexusmods.txt";
        long nexusModsLastTick = 0;
        public const string starboardFile = "a_starboard.xml";
        int starboardEmoteLimit = 5;
        int mentionsCountBlock = 5;
        Dictionary<ulong, WarnMessage> warnMessages = new();
        static string dailyTextDate = "";
        static int dailyTextSpace = 0;
        static ulong dailyTextChannelID = 0;
        public static Dictionary<ulong, Member> members = new();
        public static Dictionary<ulong, Ban> bans = new();
        public static Dictionary<ulong, Mute> mutes = new();
        public static Dictionary<ulong, Infraction> infractions = new();
        const string membersFile = "a_members.xml";
        public const string commandsPrefix = "!";
        public static readonly Dictionary<string, OwnCommand> ownCommands = new();
        readonly List<ulong> starboardDisabledChannels = new();
        public static readonly ConcurrentDictionary<ulong, Starboard> starboardData = new();
        bool starboardAllowOwnReacts = true;
        List<string> nexusModsDisabled = new();
        public static string starboardSince = "";
        public static string topTalkersSince = "";
        private Dictionary<ulong, int> countdownCnt = new();
        public static List<Roles> factionRoles = new();
        private ulong loggerChannelID = 0;
        private List<ulong> messageEditsDisabled = new();
        private List<ulong> messageCounterDisabled = new();
        ulong boostChangedChannelID = 0;
        //static private Music musics = new();
        //bool runningMusic = false;
        //private ulong musicChannelID = 0;
        //Process ffmpeg;
        private List<string> statusStrings = new();
        private int statusUpdate = 0;
        private int wordsBlockCount = 0;
        private int wordsBlockLen = 0;
        public static bool msgDelBan = false;
        public static bool msgDelUnBan = false;
        public static bool msgDelBanInfo = false;
        public static bool msgDelMute = false;
        public static bool msgDelUnMute = false;
        public static bool msgDelMuteInfo = false;
        public static bool msgDelInfr = false;
        public static bool msgDelInfrInfo = false;
        private const string bansFile = "a_bans.xml";
        private const string mutesFile = "a_mutes.xml";
        private const string infractionsFile = "a_infractions.xml";
        public static List<StickyMessage> stickyMessages = new();
        public static ulong staffChannelID = 0;
        private List<string> unallowedWords = new();
        private string unallowedWordsPM = "";
        private bool unallowedWordsDelete = false;
        private bool unallowedMention = false;
        private ulong rulesMessageID = 0;
        private string askMsg = "";
        private string replyMsg = "";
        private string DMReplyMsg = "";
        public static bool banSendPM = false;
        private static Dictionary<ulong, long> readRulesUsers = new();
        private static int readRulesTime = 0;
        private Dictionary<ulong, List<string>> lastSameMessages = new();
        private int lastSameMessagesCount = 0;
        private bool saveMessagesHistory = false;
        private bool saveMessagesHistoryFile = false;
        readonly List<ulong> spamMessageDisabledChannels = new();
        static string warrantDefMsg = "";
        readonly List<ulong> onlyWithAttachmentChannels = new();
        static string onlyWithAttachmentMsg = "";
        static List<string> onlyWithAttachmentExcept = new();
        static List<ChannelPermissions> channelsPermissions = new();
        public static string menuCtxDupl = "";
        public static string menuCtxLang = "";
        public static string menuCtxRules = "";

        private DiscordClient _client;
        private CommandsNextExtension _commands;
        public static SlashCommandsExtension _slash;
        System.Timers.Timer aTimer;
        System.Timers.Timer bTimer;
        System.Timers.Timer cTimer;
        System.Timers.Timer dTimer;
        System.Timers.Timer eTimer;
        System.Timers.Timer fTimer;
        System.Timers.Timer gTimer;
        bool firstTimer = true;

        // right click > warn user
        // after XX (settings) warns > mute
        // after XX mutes > ban

        // right click ban

        static void Main(string[] args)
        {
            var ostrm = new FileStream(m_Path + $"/a_log.{DateTime.Now:yyyy-MM-dd}.txt", FileMode.Append, FileAccess.Write);
            var writer = new StreamWriter(ostrm);
            writer.AutoFlush = true;
            Console.SetOut(writer);

            try
            {
                new Program().MainAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async Task MainAsync()
        {
            if (File.Exists(m_Path + @"/" + nexusModsFile))
                nexusModsLastTick = long.Parse(File.ReadAllLines(m_Path + @"/" + nexusModsFile)[0]);

            LoadMainSettings();

            DiscordClientBuilder builder = DiscordClientBuilder.CreateDefault(token, DiscordIntents.AllUnprivileged | DiscordIntents.MessageContents);
            builder.ConfigureEventHandlers(
                b => { 
                    b.HandleMessageCreated(Client_MessageCreated);
                    b.HandleGuildAvailable(Client_GuildAvailable);
                }
            );
            await builder.ConnectAsync();

            _client = new DiscordClient(new DiscordConfiguration
            {
                MinimumLogLevel = LogLevel.Information,

                AutoReconnect = true,
                Token = token,
                TokenType = TokenType.Bot,

                Intents =
                DiscordIntents.All |
                DiscordIntents.Guilds |
                DiscordIntents.GuildMembers |
                DiscordIntents.GuildMessageReactions |
                DiscordIntents.GuildMessages |
                DiscordIntents.GuildVoiceStates,

                ShardCount = 1,
                MessageCacheSize = 2048,
                AlwaysCacheMembers = true,
            });

            _commands = _client.UseCommandsNext(new CommandsNextConfiguration
            {
                StringPrefixes = new[] { commandsPrefix },
                EnableDms = false,
                EnableMentionPrefix = false
            });
            _commands.UnregisterCommands(_commands.RegisteredCommands.Values.Where(c => c.Name == "help").Single());
            _commands.CommandErrored += _commands_CommandErrored;

            BotEventId = new EventId(41, "Bot-Ex01");

            _commands.RegisterCommands<InfoModule>();

            /*_client.UseVoiceNext(new VoiceNextConfiguration
            {
                PacketQueueSize = 2000
            });*/

            _client.GuildAvailable += Client_GuildAvailable;
            _client.ClientErrored += Client_ClientError;

            if (!runningAsTest)
            {
                _slash = _client.UseSlashCommands();
                _slash.RegisterCommands<SlashCommands>();

                _slash.SlashCommandErrored += _slash_SlashCommandErrored;
                _slash.ContextMenuErrored += _slash_ContextMenuErrored;
                _client.ComponentInteractionCreated += Client_ComponentInteractionCreated;
                //_client.VoiceStateUpdated += _client_VoiceStateUpdated;
                _client.InviteCreated += _client_InviteCreated;
                _client.InviteDeleted += _client_InviteDeleted;
                _client.GuildMemberAdded += Client_GuildMemberAdded;
                _client.GuildMemberRemoved += Client_GuildMemberRemoved;
                _client.MessageUpdated += Client_MessageUpdated;
                _client.MessageReactionAdded += Client_MessageReactionAdded;
                _client.MessageReactionRemoved += Client_MessageReactionRemoved;
                _client.MessageCreated += Client_MessageCreated;
                _client.MessageDeleted += Client_MessageDeleted;
                _client.GuildBanAdded += Client_GuildBanAdded;
                _client.GuildBanRemoved += Client_GuildBanRemoved;
                _client.GuildMemberUpdated += Client_GuildMemberUpdated;
                _client.SessionCreated += Client_Ready;
            }
            /*if (runningAsTest)
            {
                LoadMainSettings();
                _client.MessageCreated += Client_MessageCreated;
            }*/

            /*_client.ChannelCreated += _client_ChannelCreated;
            _client.ChannelDeleted += _client_ChannelDeleted;
            _client.ChannelPinsUpdated += _client_ChannelPinsUpdated;
            _client.ChannelUpdated += _client_ChannelUpdated;
            _client.GuildEmojisUpdated += _client_GuildEmojisUpdated;
            _client.GuildRoleCreated += _client_GuildRoleCreated;
            _client.GuildRoleDeleted += _client_GuildRoleDeleted;
            _client.GuildRoleUpdated += _client_GuildRoleUpdated;
            _client.UserUpdated += _client_UserUpdated;
            _client.UserSettingsUpdated += _client_UserSettingsUpdated;*/

            await _client.ConnectAsync();

            await Task.Delay(Timeout.Infinite);
        }




        /*
        private async Task _client_UserSettingsUpdated(DiscordClient sender, UserSettingsUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"User settings changed");
                builder.AddField("Name", e.User.Mention + " " + e.User.Username + "#" + e.User.Discriminator, false);
                builder.WithColor(DiscordColor.Yellow);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_UserUpdated(DiscordClient sender, UserUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"User updated");
                builder.AddField("Old username", e.UserBefore.Username, true);
                builder.AddField("New username", e.UserAfter.Username, true);
                builder.AddField("Old discriminator", e.UserBefore.Discriminator, true);
                builder.AddField("New discriminator", e.UserAfter.Discriminator, true);
                if (e.UserBefore.AvatarUrl != e.UserAfter.AvatarUrl)
                {
                    builder.AddField("Old avatar", e.UserBefore.AvatarUrl, true);
                    builder.AddField("New avatar", e.UserAfter.AvatarUrl, true);
                }
                builder.WithColor(DiscordColor.Yellow);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_GuildRoleUpdated(DiscordClient sender, GuildRoleUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Role updated");
                builder.AddField("Old name", e.RoleBefore.Name, true);
                builder.AddField("New name", e.RoleAfter.Name, true);
                builder.AddField("Old position", e.RoleBefore.Position.ToString(), true);
                builder.AddField("New position", e.RoleAfter.Position.ToString(), true);
                builder.AddField("Old color", e.RoleBefore.Color.ToString(), true);
                builder.AddField("New color", e.RoleAfter.Color.ToString(), true);
                builder.WithColor(DiscordColor.Yellow);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_GuildRoleDeleted(DiscordClient sender, GuildRoleDeleteEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Role deleted");
                builder.AddField("Name", e.Role.Name, false);
                builder.WithColor(DiscordColor.Red);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_GuildRoleCreated(DiscordClient sender, GuildRoleCreateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Role created");
                builder.AddField("Name", e.Role.Name, false);
                builder.WithColor(DiscordColor.Green);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_GuildEmojisUpdated(DiscordClient sender, GuildEmojisUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                foreach (KeyValuePair<ulong, DiscordEmoji> de in e.EmojisAfter)
                {
                    DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                    builder.WithTitle($"Emoji updated");
                    builder.AddField("Name", de.Value.Name, false);
                    builder.WithColor(DiscordColor.Yellow);
                    var channel = await _client.GetChannelAsync(loggerChannelID);
                    await channel.SendMessageAsync("", builder.Build());
                }
            });

            await Task.CompletedTask;
        }

        private async Task _client_ChannelUpdated(DiscordClient sender, ChannelUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Channel updated");
                builder.AddField("Old name", e.ChannelBefore.Name, false);
                builder.AddField("New name", e.ChannelAfter.Name, false);
                builder.WithColor(DiscordColor.Yellow);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_ChannelPinsUpdated(DiscordClient sender, ChannelPinsUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Channel pinned messages changed");
                builder.AddField("Name", e.Channel.Name, false);
                builder.WithColor(DiscordColor.Green);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_ChannelDeleted(DiscordClient sender, ChannelDeleteEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Channel deleted");
                builder.AddField("Name", e.Channel.Name, false);
                builder.WithColor(DiscordColor.Red);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_ChannelCreated(DiscordClient sender, ChannelCreateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Channel created");
                builder.AddField("Name", e.Channel.Name, false);
                builder.WithColor(DiscordColor.Green);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }
        */




        /*private void Ffmpeg_Exited(object sender, EventArgs e)
        {
            if (runningMusic)
            {
                PlayMusic();
            }
        }*/
        /*
        private async Task _client_VoiceStateUpdated(DiscordClient sender, VoiceStateUpdateEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordChannel channel = e.Channel;
                if (channel == null) channel = e.Before.Channel;

                if (channel.Id == musicChannelID)
                {
                    bool allMuted = true;
                    foreach (DiscordUser user in channel.Users)
                    {
                        var vstat = (e.User as DiscordMember)?.VoiceState;
                        if (vstat?.IsSelfDeafened == false)
                            allMuted = false;
                    }

                    if (channel.Users.Count > 0 && !runningMusic && !allMuted)
                    {
                        runningMusic = true;

                        try
                        {
                            await channel.ConnectAsync();
                        }
                        catch (Exception)
                        {
                        }

                        await Task.Delay(1000);

                        PlayMusic();
                    }
                    if ((channel.Users.Count == 1 || allMuted) && runningMusic)
                    {
                        runningMusic = false;

                        //ffmpeg.Kill();

                        var vnext = _client.GetVoiceNext();
                        var connection = vnext.GetConnection(e.Guild);

                        connection.Disconnect();
                    }
                }
            });

            await Task.CompletedTask;
        }
        private async void PlayMusic()
        {
            var channel = await _client.GetChannelAsync(musicChannelID);

            var vnext = _client.GetVoiceNext();
            var connection = vnext.GetConnection(channel.Guild);
            var transmit = connection.GetTransmitSink();

            if (musics.Played.Count == musics.Files.Count)
                musics.Played = new();
            Random rnd = new();
            int sel = rnd.Next(0, musics.Files.Count);
            while (musics.Played.Contains(sel))
            {
                sel = rnd.Next(0, musics.Files.Count);
            }
            musics.Played.Add(sel);
            string file = musics.Files[sel];
            //file = "Far Cry 5 Presents Into the Flames (2018)/09 Oh the Bliss (feat. Jenny Owen Youngs).mp3";

            /*ffmpeg = Process.Start(new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $@"-i ""{file}"" -ac 2 -f s16le -ar 48000 pipe:1",
                RedirectStandardOutput = true,
                UseShellExecute = false
            });
            ffmpeg.EnableRaisingEvents = true;
            ffmpeg.Exited += Ffmpeg_Exited;

            Stream pcm = ffmpeg.StandardOutput.BaseStream;*

            Stream pcm = File.OpenRead(m_Path + "/" + file);

            await pcm.CopyToAsync(transmit);
            await pcm.DisposeAsync();

            if (runningMusic)
            {
                PlayMusic();
            }
        }
        public static bool LoadMusic(string sel)
        {
            XDocument doc2 = XDocument.Load(m_Path + @"/a_musics.xml");
            XElement type = doc2.Element("Musics").Elements("Type").Where(e => e.Attribute("Name").Value == sel).SingleOrDefault();

            if (type == null)
                return false;

            IEnumerable<XElement> root2 = type.Elements("Music");
            musics = new();
            musics.Played = new();
            musics.Files = new();
            foreach (XElement musicXml in root2)
            {
                musics.Files.Add(musicXml.Value);
            }

            return true;
        }
        */

        private async Task _client_InviteDeleted(DiscordClient sender, InviteDeletedEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Invite deleted");
                builder.AddField("Code", e.Invite.Code, false);
                builder.WithColor(DiscordColor.Red);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task _client_InviteCreated(DiscordClient sender, InviteCreatedEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                TimeSpan ts = TimeSpan.FromSeconds(e.Invite.MaxAge);

                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"Invite created");
                if (e.Invite.ApproximateMemberCount != null) builder.AddField("Approximate Member Count", e.Invite.ApproximateMemberCount.ToString(), true);
                if (e.Invite.ApproximatePresenceCount != null) builder.AddField("Approximate Presence Count", e.Invite.ApproximatePresenceCount.ToString(), true);
                if (e.Invite.Channel != null) builder.AddField("Channel", e.Invite.Channel.Name, true);
                builder.AddField("Code", e.Invite.Code, true);
                builder.AddField("Created At", e.Invite.CreatedAt.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), true);
                if (e.Invite.ExpiresAt != null) builder.AddField("Expires At", e.Invite.ExpiresAt?.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")) ?? "-", true);
                if (e.Invite.Inviter != null) builder.AddField("Inviter", e.Invite.Inviter.Mention + " " + e.Invite.Inviter.Username + "#" + e.Invite.Inviter.Discriminator, true);
                builder.AddField("Is Revoked", e.Invite.IsRevoked.ToString(), true);
                builder.AddField("Is Temporary", e.Invite.IsTemporary.ToString(), true);
                builder.AddField("Max Age", ts.ToString(@"hh\:mm\:ss"), true);
                builder.AddField("Max Uses", e.Invite.MaxUses.ToString(), true);
                builder.AddField("Uses", e.Invite.Uses.ToString(), true);
                builder.WithColor(DiscordColor.Green);
                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }




        private Task _commands_CommandErrored(CommandsNextExtension sender, CommandErrorEventArgs e)
        {
            sender.Client.Logger.LogError(BotEventId, e.Exception, "Exception occured");
            return Task.CompletedTask;
        }

        private Task _slash_ContextMenuErrored(SlashCommandsExtension sender, DSharpPlus.SlashCommands.EventArgs.ContextMenuErrorEventArgs e)
        {
            sender.Client.Logger.LogError(BotEventId, e.Exception, "Exception occured");
            return Task.CompletedTask;
        }

        private Task _slash_SlashCommandErrored(SlashCommandsExtension sender, DSharpPlus.SlashCommands.EventArgs.SlashCommandErrorEventArgs e)
        {
            sender.Client.Logger.LogError(BotEventId, e.Exception, "Exception occured");
            return Task.CompletedTask;
        }

        private async Task Client_MessageUpdated(DiscordClient sender, MessageUpdatedEventArgs e)
        {
            if (e.Message == null) return;

            if (messageEditsDisabled.Contains(e.Channel.Id)) return;

            if (e.Message.Author.Id == _client.CurrentUser.Id || e.Message.Author.IsBot) return;
            if (e.MessageBefore.Content == e.Message.Content) return;

            _ = Task.Run(async () =>
            {
                if (await SavePMSentMessages(null, e))
                    return;

                OnlyWithAttachment(null, e);

                SameMessage(null, e);

                await CheckMentions(e.Message, e.Guild);
                await MessageWarn(e.Message, true);

                string msg = e.MessageBefore.Content;
                if (msg.Length > 500)
                    msg = e.MessageBefore.Content[..500];

                string msgn = e.Message.Content;
                if (msgn.Length > 500)
                    msgn = e.Message.Content[..500];

                DiscordEmbedBuilder builder = new();

                builder.WithTitle($"Message {e.Message.Id} updated");
                builder.AddField("Author", $"{e.Message.Author.Mention} {e.Message.Author.Username}#{e.Message.Author.Discriminator}");
                builder.AddField("Channel", $"{e.Message.Channel.Mention}");
                builder.AddField("Original", Formatter.MaskedUrl("Jump to Message", e.Message.JumpLink));
                builder.AddField("Old content", msg);
                builder.AddField("New content", msgn);
                builder.WithColor(DiscordColor.Yellow);

                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task Client_MessageDeleted(DiscordClient sender, MessageDeletedEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                if (e.Message == null) return;
                if (messageEditsDisabled.Contains(e.Channel.Id)) return;

                if (e.Message.Author != null && !messageCounterDisabled.Contains(e.Channel.Id))
                    MemberMessage(false, e.Message.Author.Id, e.Message.Id);

                DiscordEmbedBuilder builder = new();

                if (e.Message.Author == null)
                {
                    builder.WithTitle($"Message {e.Message.Id} was deleted");
                }
                else
                {
                    string msg = e.Message.Content;
                    if (msg.Length > 500)
                        msg = e.Message.Content[..500];

                    //if (e.Message.Author.Id == _client.CurrentUser.Id || e.Message.Author.IsBot) return;
                    builder.WithTitle($"Message {e.Message.Id} was deleted");
                    builder.AddField("Author", $"{e.Message.Author.Mention} {e.Message.Author.Username}#{e.Message.Author.Discriminator}");
                    builder.AddField("Channel", $"{e.Message.Channel.Mention}");
                    builder.AddField("Content", msg ?? "-");
                    builder.WithColor(DiscordColor.Red);
                }

                var channel = await _client.GetChannelAsync(loggerChannelID);
                await channel.SendMessageAsync("", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task Client_MessageCreated(DiscordClient sender, MessageCreatedEventArgs e)
        {
            if (e.Message == null) return;

            if (e.Author.Id == _client.CurrentUser.Id || e.Author.IsBot) return;

            _ = Task.Run(async () =>
            {
                if (await SavePMSentMessages(e, null))
                    return;

                OnlyWithAttachment(e, null);

                SameMessage(e, null);

                /*string msgL = e.Message.Content.ToLower();
                if (piratedKeywords.Any(msgL.Contains))
                {
                    await e.Channel.SendMessageAsync($"\u2620");
                    await e.Channel.SendMessageAsync($"https://youtu.be/i8ju_10NkGY");
                }*/

                await CheckMentions(e.Message, e.Guild);
                await MessageWarn(e.Message, false);
                StickyMessagesProcess(e.Channel);

                if (!messageCounterDisabled.Contains(e.Channel.Id))
                    MemberMessage(true, e.Author.Id, e.Message.Id);

                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(_client, cultEmote);

                int pos = e.Message.GetMentionPrefixLength(_client.CurrentUser);
                if (pos >= 0) // e.Message.MentionedUsers.Any(u => u.Id == _client.CurrentUser.Id)
                {
                    string message = e.Message.Content[pos..].ToLower().Trim();

                    bool mex = await OwnMessagePost(message, e, true, false);

                    if (!mex)
                        if (message == "help")
                            await Help(_client, _client.CurrentUser, e.Channel);
                        else
                            if (askMsg != "")
                            await e.Message.RespondAsync(askMsg); //{e.Author.Mention}
                                                                  //await e.Message.RespondAsync($"{cultEmoteI} I can't tell you more, ask any admin here."); //{e.Author.Mention}

                    return;
                }

                if (e.Message.MentionedUsers.Any(u => u.Id == _client.CurrentUser.Id)) // another way e.Message.Content.Trim() == _client.CurrentUser.Mention
                {
                    bool mex = await OwnMessagePost(e.Message.Content, e, false, true);

                    if (!mex)
                        if (replyMsg != "")
                            await e.Message.RespondAsync(replyMsg); //{e.Author.Mention} 
                                                                    //await e.Message.RespondAsync($"{cultEmoteI} How can I help you? Ask me {Formatter.InlineCode("help")}."); //{e.Author.Mention} 

                    return;
                }

                if (ownCommands.Count > 0) // && e.Message.Content.StartsWith(commandsPrefix)
                {
                    await OwnMessagePost(e.Message.Content, e, false, false);
                }

                /*if (e.Message.Content == $"{commandsPrefix}loadsettings")
                {
                    Settings_Tick(null, null);
                    await e.Channel.SendMessageAsync($"{cultEmoteI} Settings loaded!");
                }*/
            });

            await Task.CompletedTask;
        }

        private async Task<bool> OwnMessagePost(string message, MessageCreatedEventArgs e, bool mention, bool reply)
        {
            message = message.ToLower();

            string[] msgParts = null;
            bool process = false;
            OwnCommand c = null;
            string messageClean = message.Replace(commandsPrefix, "");

            if (messageClean.Contains(' ') && message.StartsWith(commandsPrefix))
            {
                msgParts = messageClean.Split(' ');
                messageClean = msgParts[0];
            }

            foreach (KeyValuePair<string, OwnCommand> oc in ownCommands)
            {
                if (mention && !oc.Value.ByMention)
                    continue;

                if (reply && !oc.Value.ByReply)
                    continue;

                if (message.StartsWith(commandsPrefix) && !oc.Value.ByCommand)
                    continue;

                if (!mention && !reply && !message.StartsWith(commandsPrefix) && !oc.Value.ByPlain)
                    continue;


                if (oc.Key == messageClean && oc.Value.Words.Count == 0)
                {
                    process = true;
                    c = ownCommands[messageClean];
                    break;
                }

                if (
                    (oc.Value.Words.Any(w => messageClean.Contains(w)) && !oc.Value.ByCommand) ||
                    (oc.Value.Words.Any(w => messageClean.StartsWith(w)) && oc.Value.ByCommand)
                    )
                {
                    process = true;
                    c = oc.Value;
                    break;
                }

                /*if (oc.Value.ViaMention && message.StartsWith(commandsPrefix))
                    continue;

                if (oc.Value.ViaMention && !mention)
                    continue;

                if (!oc.Value.ViaMention && mention)
                    continue;

                if (oc.Value.Words.Any(w => message.Contains(w)) && !oc.Value.ViaMention && !mention)
                {
                    process = true;
                    c = oc.Value;
                    break;
                }

                if (!mention && !message.StartsWith(commandsPrefix))
                    continue;

                if (oc.Key == messageClean && oc.Value.Words.Count == 0)
                {
                    process = true;
                    c = ownCommands[messageClean];
                    break;
                }

                if (oc.Value.Words.Any(w => message.Contains(w)))
                {
                    process = true;
                    c = oc.Value;
                    break;
                }*/
            }

            if (process && c != null)
            {
                if (c.Timed)
                {
                    TimeSpan minsTicks = TimeSpan.FromMinutes(c.TimedWait);
                    long nowTicks = DateTime.Now.Ticks;

                    if (nowTicks - c.TimedLastTicks < minsTicks.Ticks && c.TimedHowCurrent >= c.TimedHow)
                        return false;

                    if (nowTicks - c.TimedLastTicks > minsTicks.Ticks)
                        c.TimedHowCurrent = 0;

                    c.TimedHowCurrent++;

                    c.TimedLastTicks = DateTime.Now.Ticks;

                    if (c.TimedHowCurrent < c.TimedHow)
                        return false;
                }

                DiscordMessageBuilder dmb = new();

                if (c.SelectRandom.Any())
                {
                    Random random = new();
                    int rnd = random.Next(0, c.SelectRandom.Count + 1);
                    dmb.Content = c.Val + c.SelectRandom[rnd];
                }
                else
                    dmb.Content = c.Val;

                if (c.Embed)
                {
                    dmb = BuildEmbed(dmb, c);
                }
                else
                {
                    if (c.Files.Any())
                    {
                        foreach (string file in c.Files)
                        {
                            dmb.AddFile(file, File.Open(m_Path + @"/" + file, FileMode.Open));
                        }
                    }
                }

                if (c.Respond)
                    await e.Message.RespondAsync(dmb);
                else if (c.ReplyToMessage && msgParts != null)
                {
                    if (e.Author is DiscordMember callerUser)
                    {
                        if (callerUser.Roles.Any(r => r.Id == ownerRole || r.Id == adminRole || r.Id == moderatorRole))
                        {
                            var chn = await e.Channel.GetMessageAsync(ulong.Parse(msgParts[1]));

                            if (!c.Embed)
                                dmb.Content = chn.Author.Mention + " " + dmb.Content;

                            await chn.RespondAsync(dmb);
                        }
                    }
                }
                else
                    await e.Channel.SendMessageAsync(dmb);

                if (c.DeleteCommand)
                    await e.Channel.DeleteMessageAsync(e.Message);

                return true;
            }

            return false;
        }

        public static DiscordMessageBuilder BuildEmbed(DiscordMessageBuilder dmb, OwnCommand c)
        {
            DiscordEmbedBuilder builder = new();
            if (c.EmbedTitle != "") builder.WithTitle(c.EmbedTitle);
            if (c.EmbedDesc != "") builder.WithDescription(c.EmbedDesc);
            if (c.EmbedThumb != "") builder.WithThumbnail(c.EmbedThumb);
            if (c.EmbedPic != "") builder.WithImageUrl(c.EmbedPic);
            if (c.EmbedFooter != "") builder.WithFooter(c.EmbedFooter);
            if (c.EmbedUrl != "") builder.WithUrl(c.EmbedUrl);
            if (c.EmbedTimestamp != 0) builder.WithTimestamp(new DateTime(c.EmbedTimestamp));
            if (c.EmbedColor != "") builder.Color = new DiscordColor(c.EmbedColor);

            foreach (KeyValuePair<string, string> fil in c.Fields)
                builder.AddField(fil.Key, fil.Value);

            dmb.AddEmbed(builder.Build());

            if (c.Files.Any())
            {
                foreach (string file in c.Files)
                {
                    dmb.AddFile(file, File.Open(m_Path + @"/" + file, FileMode.Open));
                }
            }

            return dmb;
        }

        private async Task Client_GuildMemberAdded(DiscordClient s, GuildMemberAddedEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                var channel = await _client.GetChannelAsync(channelWelcome);
                DiscordEmbed em = UserJoinedMsg(s, e.Member, true);
                await channel.SendMessageAsync("My Children, new member came to us.", em);

                DiscordChannel channelRules = await s.GetChannelAsync(Program.channelRules);
                DiscordChannel channelRoles = await s.GetChannelAsync(Program.channelRoles);
                await SendDM(e.Member, channelRules, channelRoles);

                if (mutes.Count > 0)
                    if (mutes.ContainsKey(e.Member.Id))
                        await e.Member.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == mutedRole).Single());
            });

            await Task.CompletedTask;
        }

        private async Task Client_GuildMemberRemoved(DiscordClient s, GuildMemberRemovedEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                if (e.Member.IsBot) return;
                var channel = await _client.GetChannelAsync(channelGoodbye);

                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(s, cultEmote);

                DateTimeSpan dateSpan = DateTimeSpan.CompareDates(e.Member.JoinedAt.DateTime, DateTime.Now);
                string time = "";
                if (dateSpan.Years < 3) time = dateSpan.ToFormattedString();

                DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                builder.WithTitle($"{cultEmoteI} Member left Eden's Gate");
                builder.AddField("Name", e.Member.Mention + " " + e.Member.Username + "#" + e.Member.Discriminator, false);
                builder.AddField("Info", "He / she was member for " + time, false);
                builder.WithThumbnail(e.Member.GetAvatarUrl(ImageFormat.Auto));
                builder.WithColor(DiscordColor.Red);
                await channel.SendMessageAsync("My Children, a seal has been opened.", builder.Build());
            });

            await Task.CompletedTask;
        }

        private async Task Client_GuildBanRemoved(DiscordClient sender, GuildBanRemovedEventArgs e)
        {
            _ = Task.Run(() =>
            {
                if (bans.ContainsKey(e.Member.Id))
                {
                    bans[e.Member.Id].Banned = false;
                    bans[e.Member.Id].BannedTicks = 0;
                    bans[e.Member.Id].UnbanTicks = 0;

                    SaveBans();
                }
            });

            /*if (botType == 0 || botType == 1)
            {
                _ = Task.Run(async () =>
                {
                    DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                    builder.WithTitle($"User's ban removed");
                    builder.AddField("Name", e.Member.Mention + " " + e.Member.Username + "#" + e.Member.Discriminator, false);
                    builder.WithColor(DiscordColor.Green);
                    var channel = await _client.GetChannelAsync(loggerChannelID);
                    await channel.SendMessageAsync("", builder.Build());
                });
            }*/

            await Task.CompletedTask;
        }

        private async Task Client_GuildBanAdded(DiscordClient sender, GuildBanAddedEventArgs e)
        {
            _ = Task.Run(() =>
            {
                if (bans.ContainsKey(e.Member.Id))
                {
                    bans[e.Member.Id].Banned = true;
                    bans[e.Member.Id].BannedTicks = DateTime.Now.Ticks;
                }
                else
                {
                    bans.Add(e.Member.Id, new Ban() { Banned = true, BannedTicks = DateTime.Now.Ticks });
                }

                SaveBans();
            });

            /*if (botType == 0 || botType == 1)
            {
                _ = Task.Run(async () =>
                {
                    DiscordEmbedBuilder builder = new DiscordEmbedBuilder();
                    builder.WithTitle($"User banned");
                    builder.AddField("Name", e.Member.Mention + " " + e.Member.Username + "#" + e.Member.Discriminator, false);
                    builder.WithColor(DiscordColor.Red);
                    var channel = await _client.GetChannelAsync(loggerChannelID);
                    await channel.SendMessageAsync("", builder.Build());
                });
            }*/

            await Task.CompletedTask;
        }

        private async Task Client_Ready(DiscordClient sender, SessionReadyEventArgs e)
        {
            sender.Logger.LogInformation(BotEventId, "Client is ready to process events.");

            if (firstTimer)
            {
                firstTimer = false;
                System.Timers.Timer aTimer = new System.Timers.Timer();
                aTimer.Elapsed += new ElapsedEventHandler(First_Tick);
                aTimer.Interval = 1000;
                aTimer.Enabled = true;
                aTimer.AutoReset = false;
            }

            await Task.CompletedTask;
        }

        private void First_Tick(object source, ElapsedEventArgs e)
        {
            if (runningAsTest)
                return;

            LoadMembers();

            if (File.Exists(m_Path + @"/" + starboardFile))
            {
                XDocument xmlStarboard = XDocument.Load(m_Path + @"/" + starboardFile);
                IEnumerable<XElement> xmlMessages = xmlStarboard.Element("Starboard").Elements("Message");
                foreach (XElement xmlMessage in xmlMessages)
                {
                    Starboard st = new();
                    st.StarboardID = ulong.Parse(xmlMessage.Attribute("StarboardID").Value);
                    st.AuthorID = ulong.Parse(xmlMessage.Attribute("AuthorID").Value);
                    st.Ticks = long.Parse(xmlMessage.Attribute("Ticks").Value);
                    st.ReactsCount = int.Parse(xmlMessage.Attribute("ReactsCount").Value);
                    st.Author = xmlMessage.Attribute("Author").Value;
                    st.UsersReacted = new();

                    IEnumerable<XElement> urs = xmlMessage.Elements("ReactedUser");
                    foreach (XElement ur in urs)
                        st.UsersReacted.Add(ulong.Parse(ur.Value));

                    st.ChannelID = ulong.Parse(xmlMessage.Attribute("ChannelID").Value);

                    starboardData.TryAdd(ulong.Parse(xmlMessage.Attribute("ID").Value), st);
                }
            }

            //return;

            gTimer = new System.Timers.Timer();
            gTimer.Elapsed += new ElapsedEventHandler(ReadRules_Tick);
            gTimer.Interval = 60000 * 1; // tick every 1min
            gTimer.Enabled = true;

            eTimer = new System.Timers.Timer();
            eTimer.Elapsed += new ElapsedEventHandler(Settings_Tick);
            eTimer.Interval = 60000 * 5; // tick every 5mins
            eTimer.Enabled = true;
            Settings_Tick(null, null);

            //new Timer(_ => Status_Tick(), null, 0, 1000 * 30);
            aTimer = new System.Timers.Timer();
            aTimer.Elapsed += new ElapsedEventHandler(Status_Tick);
            aTimer.Interval = 60000 * statusUpdate; // tick every 30mins
            aTimer.Enabled = true;
            Status_Tick(null, null);

            bTimer = new System.Timers.Timer();
            bTimer.Elapsed += new ElapsedEventHandler(StatusCountdown_Tick);
            bTimer.Interval = 60000 * 60 * 1; // tick every 1h
            bTimer.Enabled = true;
            StatusCountdown_Tick(null, null);

            cTimer = new System.Timers.Timer();
            cTimer.Elapsed += new ElapsedEventHandler(StatusServer_Tick);
            cTimer.Interval = 60000 * 10; // tick every 10mins
            cTimer.Enabled = true;
            StatusServer_Tick(null, null);

            if (nexusModsApiKey != "")
            {
                dTimer = new System.Timers.Timer();
                dTimer.Elapsed += new ElapsedEventHandler(NexusMods_Tick);
                dTimer.Interval = 30000; // tick every 30sec
                dTimer.Enabled = true;
                NexusMods_Tick(null, null);
            }

            fTimer = new System.Timers.Timer();
            fTimer.Elapsed += new ElapsedEventHandler(DailyText_Tick);
            fTimer.Interval = 60000 * 10; // tick every 10mins
            fTimer.Enabled = true;
            DailyText_Tick(null, null);

            //LoadMusic("john");
        }

        private async void DailyText_Tick(object source, ElapsedEventArgs e)
        {
            if (DateTime.UtcNow.Hour == 12 && dailyText)
            {
                var chChat = await _client.GetChannelAsync(dailyTextChannelID);
                await DailyText(_client, chChat);
                dailyText = false;
            }
            if (DateTime.UtcNow.Hour != 12 && !dailyText)
                dailyText = true;
        }

        private async void Status_Tick(object source, ElapsedEventArgs e)
        {
            try
            {
                _client.Logger.LogInformation(BotEventId, "Status timer update.");

                string status = statusStrings[statusCnt];

                statusCnt++;

                if (statusCnt >= statusStrings.Count)
                    statusCnt = 0;

                DiscordActivity discordActivity = new();
                discordActivity.ActivityType = ActivityType.Watching;
                discordActivity.Name = status;

                await _client.UpdateStatusAsync(discordActivity);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async void StatusCountdown_Tick(object source, ElapsedEventArgs e)
        {
            try
            {
                _client.Logger.LogInformation(BotEventId, "Status countdown update.");

                //if (countdownMessageID == 0)
                //    return;

                XDocument doc = XDocument.Load(m_Path + @"/a_countdowns.xml");
                IEnumerable<XElement> countdowns = doc.Element("Countdowns").Elements("Countdown");

                foreach (XElement countdown in countdowns)
                {
                    ulong msgID = ulong.Parse(countdown.Attribute("MessageID").Value);

                    var channel = await _client.GetChannelAsync(ulong.Parse(countdown.Attribute("ChannelID").Value));

                    var msg = await channel.GetMessageAsync(msgID);

                    DateTime dt = DateTime.Parse(countdown.Attribute("Date").Value);
                    TimeSpan leftTS = dt - DateTime.UtcNow;
                    int left = leftTS.Days;

                    if (leftTS.TotalHours < 0)
                    {
                        await msg.ModifyAsync($"{countdown.Attribute("EndMessage").Value}");
                    }
                    else
                    {
                        if (countdownCnt.ContainsKey(msgID))
                        {
                            countdownCnt[msgID]++;
                            if (countdownCnt[msgID] > 11)
                                countdownCnt[msgID] = 0;
                        }
                        else
                            countdownCnt.Add(msgID, 0);

                        var dateSpan = DateTimeSpan.CompareDates(dt, DateTime.UtcNow);
                        string time = dateSpan.ToFormattedString(false, dateSpan.Months == 0 && dateSpan.Days > 0);

                        string leftStr = left == 1 ? " day" : " days";
                        if (dateSpan.Months == 0)
                        {
                            left = (int)leftTS.TotalHours;
                            leftStr = left == 1 ? " hour" : " hours";
                        }

                        if (dateSpan.Months >= 1 && countdownCnt[msgID] > 0)
                            continue;

                        string message = countdown.Attribute("Message").Value;
                        message = string.Format(message, Formatter.Bold(dt.ToString("dddd, dd MMMM yyyy", new CultureInfo("en"))), Formatter.Bold(time), Formatter.Bold(left.ToString() + leftStr));

                        await msg.ModifyAsync($"{message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async void StatusServer_Tick(object source, ElapsedEventArgs e)
        {
            try
            {
                _client.Logger.LogInformation(BotEventId, "Status server update.");

                var chMembers = await _client.GetChannelAsync(channelInfoMembers);
                Thread.Sleep(1000);
                var chEmojis = await _client.GetChannelAsync(channelInfoEmojis);
                Thread.Sleep(1000);
                var chHeralds = await _client.GetChannelAsync(channelInfoHeralds);
                Thread.Sleep(1000);
                var chModders = await _client.GetChannelAsync(channelInfoModders);
                Thread.Sleep(1000);
                var chBoostTier = await _client.GetChannelAsync(channelInfoBoostTier);
                Thread.Sleep(1000);
                var chStickers = await _client.GetChannelAsync(channelInfoStickers);
                Thread.Sleep(1000);

                var guild = chMembers.Guild;

                var members = await guild.GetAllMembersAsync().ToListAsync();

                Thread.Sleep(1000);

                string membersCnt = members.Where(u => !u.IsBot).Count().ToString();
                string emojisCnt = guild.Emojis.Count.ToString();
                string heraldsCnt = members.Where(u => u.Roles.Any(r => r.Id == boostRole)).Count().ToString();
                string moddersCnt = members.Where(u => u.Roles.Any(r => r.Id == modderRole)).Count().ToString();
                string stickersCnt = guild.Stickers.Count.ToString();
                string boostTierCnt = "";
                if (guild.PremiumTier == PremiumTier.None) boostTierCnt = "0";
                if (guild.PremiumTier == PremiumTier.Tier_1) boostTierCnt = "1";
                if (guild.PremiumTier == PremiumTier.Tier_2) boostTierCnt = "2";
                if (guild.PremiumTier == PremiumTier.Tier_3) boostTierCnt = "3";

                /*string members = $"\uD83D\uDE0E Peggies: {membersCnt}";
                string emojis = $"\uD83D\uDCAF Emojis: {emojisCnt}";
                string heralds = $"\uD83D\uDC8E Heralds: {heraldsCnt}";
                string modders = $"\uD83D\uDD29 Modders: {moddersCnt}";*/

                if (chMembers.Name.Split(':')[1].Trim() != membersCnt)
                {
                    await chMembers.ModifyAsync(prop => prop.Name = $"{chMembers.Name.Split(':')[0]}: {membersCnt}");
                    Thread.Sleep(1000);
                }
                if (chEmojis.Name.Split(':')[1].Trim() != emojisCnt)
                {
                    await chEmojis.ModifyAsync(prop => prop.Name = $"{chEmojis.Name.Split(':')[0]}: {emojisCnt}");
                    Thread.Sleep(1000);
                }
                if (chHeralds.Name.Split(':')[1].Trim() != heraldsCnt)
                {
                    await chHeralds.ModifyAsync(prop => prop.Name = $"{chHeralds.Name.Split(':')[0]}: {heraldsCnt}");
                    Thread.Sleep(1000);
                }
                if (chModders.Name.Split(':')[1].Trim() != moddersCnt)
                {
                    await chModders.ModifyAsync(prop => prop.Name = $"{chModders.Name.Split(':')[0]}: {moddersCnt}");
                    Thread.Sleep(1000);
                }
                if (chBoostTier.Name.Split(':')[1].Trim() != boostTierCnt)
                {
                    await chBoostTier.ModifyAsync(prop => prop.Name = $"{chBoostTier.Name.Split(':')[0]}: {boostTierCnt}");
                    Thread.Sleep(1000);
                }
                if (chStickers.Name.Split(':')[1].Trim() != stickersCnt)
                {
                    await chStickers.ModifyAsync(prop => prop.Name = $"{chStickers.Name.Split(':')[0]}: {stickersCnt}");
                    Thread.Sleep(1000);
                }
                lastSameMessages.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            // booster message
            /*string[] boosterSplit = chHeralds.Name.Split(':');
            if (boosterSplit.Length > 0)
            {
                int oldBoosterCnt = int.Parse(boosterSplit[1].Trim());
                if (oldBoosterCnt != heraldsCnt)
                {
                    var channel = _client.GetChannel(channelChat) as ISocketMessageChannel;
                    Emote.TryParse(cultEmote, out var cultEmoteI);

                    if (oldBoosterCnt < heraldsCnt)
                        await channel.SendMessageAsync($"{cultEmoteI} My Children, our kind member keeps our Garden green. He / she become our next herald.");

                    if (oldBoosterCnt > heraldsCnt)
                        await channel.SendMessageAsync($"{cultEmoteI} My Children, we lost our herald, join together and prepare for The Collapse.");
                }
            }*/
        }

        private async void NexusMods_Tick(object source, ElapsedEventArgs e)
        {
            try
            {
                TimeSpan hrTicks = TimeSpan.FromHours(1);
                long nowTicks = DateTime.Now.Ticks;

                if (nowTicks - nexusModsLastTick < hrTicks.Ticks)
                    return;

                _client.Logger.LogInformation(BotEventId, "NexusMods timer update.");

                var chNexusMods = await _client.GetChannelAsync(channelNexusMods);

                await GetNexusModsAsync(chNexusMods, false, "farcry2", "Far Cry 2", new DiscordColor(218, 142, 53));
                await GetNexusModsAsync(chNexusMods, true, "farcry2", "Far Cry 2", new DiscordColor(218, 142, 53));

                await GetNexusModsAsync(chNexusMods, false, "farcry3", "Far Cry 3", new DiscordColor(255, 0, 0));
                await GetNexusModsAsync(chNexusMods, true, "farcry3", "Far Cry 3", new DiscordColor(255, 0, 0));

                await GetNexusModsAsync(chNexusMods, false, "farcry4", "Far Cry 4", new DiscordColor(0, 162, 255));
                await GetNexusModsAsync(chNexusMods, true, "farcry4", "Far Cry 4", new DiscordColor(0, 162, 255));

                await GetNexusModsAsync(chNexusMods, false, "farcry5", "Far Cry 5", new DiscordColor(218, 142, 53));
                await GetNexusModsAsync(chNexusMods, true, "farcry5", "Far Cry 5", new DiscordColor(218, 142, 53));

                await GetNexusModsAsync(chNexusMods, false, "farcrynewdawn", "Far Cry New Dawn", new DiscordColor(252, 3, 252));
                await GetNexusModsAsync(chNexusMods, true, "farcrynewdawn", "Far Cry New Dawn", new DiscordColor(252, 3, 252));

                await GetNexusModsAsync(chNexusMods, false, "farcry6", "Far Cry 6", new DiscordColor(218, 142, 53));
                await GetNexusModsAsync(chNexusMods, true, "farcry6", "Far Cry 6", new DiscordColor(218, 142, 53));

                File.WriteAllText(m_Path + @"/" + nexusModsFile, DateTime.Now.Ticks.ToString());
                nexusModsLastTick = DateTime.Now.Ticks;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void Settings_Tick(object source, ElapsedEventArgs e)
        {
            try
            {
                _client.Logger.LogInformation(BotEventId, "Processing unbans.");
                foreach (KeyValuePair<ulong, Ban> kvp in bans)
                {
                    if (kvp.Value.UnbanTicks > 0 && kvp.Value.UnbanTicks < DateTime.Now.Ticks)
                    {
                        kvp.Value.UnbanTicks = 0;
                        kvp.Value.Banned = false;
                        try
                        {
                            var guild = _client.GetChannelAsync(channelInfoMembers).Result.Guild;
                            guild.UnbanMemberAsync(kvp.Key, "Ban duration has ended.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }

                        SaveBans();
                    }
                }

                _client.Logger.LogInformation(BotEventId, "Processing unmutes.");
                foreach (KeyValuePair<ulong, Mute> kvp in mutes)
                {
                    if (kvp.Value.UnmuteTicks > 0 && kvp.Value.UnmuteTicks < DateTime.Now.Ticks)
                    {
                        kvp.Value.UnmuteTicks = 0;
                        kvp.Value.Mutted = false;
                        try
                        {
                            var guild = _client.GetChannelAsync(channelInfoMembers).Result.Guild;
                            DiscordMember member = guild.GetMemberAsync(kvp.Key).Result;
                            member.RevokeRoleAsync(guild.Roles.Values.Where(r => r.Id == mutedRole).Single());
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }

                        SaveMutes();
                    }
                }

                // *****************************************

                _client.Logger.LogInformation(BotEventId, "Settings timer update.");

                // *****************************************

                LoadMainSettings();

                // *****************************************

                XDocument doc2 = XDocument.Load(m_Path + @"/a_warnmessages.xml");
                IEnumerable<XElement> root2 = doc2.Element("WarnMessages").Elements("WarnMessage");
                List<ulong> actualChannels = new();
                foreach (XElement warnMessageXml in root2)
                {
                    ulong chID = ulong.Parse(warnMessageXml.Attribute("ChannelID").Value);
                    int length = int.Parse(warnMessageXml.Attribute("Length").Value);
                    string message = warnMessageXml.Attribute("Message").Value;
                    int minutes = int.Parse(warnMessageXml.Attribute("Minutes").Value);
                    int maxMessages = int.Parse(warnMessageXml.Attribute("MaxMessages").Value);
                    bool mention = warnMessageXml.Attribute("Mention").Value == "true";
                    bool reply = warnMessageXml.Attribute("Reply").Value == "true";
                    bool editMsg = warnMessageXml.Attribute("EditMsg").Value == "true";

                    if (warnMessages.ContainsKey(chID))
                    {
                        warnMessages[chID].Length = length;
                        warnMessages[chID].Message = message;
                        warnMessages[chID].Minutes = minutes;
                        warnMessages[chID].MaxMessages = maxMessages;
                        warnMessages[chID].Mention = mention;
                        warnMessages[chID].Reply = reply;
                        warnMessages[chID].EditMsg = editMsg;
                    }
                    else
                    {
                        WarnMessage warnMessage = new();
                        warnMessage.LastTicks = 0;
                        warnMessage.Length = length;
                        warnMessage.Message = message;
                        warnMessage.Minutes = minutes;
                        warnMessage.Messages = 0;
                        warnMessage.MaxMessages = maxMessages;
                        warnMessage.Mention = mention;
                        warnMessage.Reply = reply;
                        warnMessage.EditMsg = editMsg;
                        warnMessages.Add(chID, warnMessage);
                    }

                    actualChannels.Add(chID);
                }

                var keysToRemove = warnMessages.Keys.Except(actualChannels).ToList();
                foreach (var key in keysToRemove)
                    warnMessages.Remove(key);

                // *****************************************

                long week = DateTime.Now.Ticks - TimeSpan.FromDays(7).Ticks;

                if (members.Any())
                {
                    XDocument doc3 = new();
                    XElement root3 = new("Members");
                    foreach (KeyValuePair<ulong, Member> mem in members)
                    {
                        bool cond = /*!mem.Value.Banned && !mem.Value.Mutted && */(mem.Value.Messages == null || mem.Value.Messages.Count == 0) && mem.Value.AllMessages == 0;
                        if (cond) continue;

                        XElement member = new("Member");
                        member.Add(
                            new XAttribute("ID", mem.Key.ToString()),
                            new XAttribute("AllMessages", mem.Value.AllMessages.ToString())
                            );

                        if (mem.Value.Messages != null)
                        {
                            foreach (KeyValuePair<ulong, long> kvp in mem.Value.Messages)
                            {
                                if (kvp.Value > week)
                                    member.Add(new XElement("Message", new XAttribute("ID", kvp.Key), new XAttribute("Ticks", kvp.Value)));
                            }
                        }

                        root3.Add(member);
                    }
                    doc3.Add(root3);
                    doc3.Save(m_Path + @"/" + membersFile);
                }

                /*SaveBans();
                SaveMutes();
                SaveInfractions();*/

                // *****************************************

                LoadMembers();

                // *****************************************

                XDocument doc4 = XDocument.Load(m_Path + @"/a_commands.xml");
                IEnumerable<XElement> root4 = doc4.Element("Commands").Elements("Command");
                List<string> actualCommands = new();
                foreach (XElement command in root4)
                {
                    string commandName = command.Attribute("Name").Value;

                    OwnCommand c = new();

                    if (ownCommands.ContainsKey(commandName))
                        c = ownCommands[commandName];

                    c.Val = command.Attribute("Value").Value.Replace("|-|", Environment.NewLine);
                    c.ByMention = command.Attribute("ByMention").Value == "1";
                    c.Respond = command.Attribute("Respond").Value == "1";
                    c.ByReply = command.Attribute("ByReply").Value == "1";
                    c.ByPlain = command.Attribute("ByPlain").Value == "1";
                    c.ByCommand = command.Attribute("ByCommand").Value == "1";
                    c.DeleteCommand = command.Attribute("DeleteCommand").Value == "1";
                    c.ReplyToMessage = command.Attribute("ReplyToMessage").Value == "1";
                    c.Files = new();
                    c.SelectRandom = new();
                    c.Words = new();

                    bool embed = command.Attribute("Embed")?.Value == "1";
                    c.Embed = false;
                    if (embed)
                    {
                        c.Embed = true;
                        c.EmbedTitle = command.Attribute("EmbedTitle").Value;
                        c.EmbedDesc = command.Attribute("EmbedDesc").Value;
                        c.EmbedThumb = command.Attribute("EmbedThumb").Value;
                        c.EmbedPic = command.Attribute("EmbedPic").Value;
                        c.EmbedFooter = command.Attribute("EmbedFooter").Value;
                        c.EmbedUrl = command.Attribute("EmbedUrl").Value;
                        c.EmbedTimestamp = long.Parse(command.Attribute("EmbedTimestamp").Value); // - 621355968000000000L) / 1000000000;
                        c.EmbedColor = command.Attribute("EmbedColor").Value;
                        c.Fields = new();

                        foreach (XElement fil in command.Elements("Field"))
                            c.Fields.Add(new(fil.Attribute("Name").Value, fil.Attribute("Value").Value));
                    }

                    bool timed = command.Attribute("Timed")?.Value == "1";
                    c.Timed = false;
                    if (timed)
                    {
                        c.Timed = true;
                        c.TimedHow = int.Parse(command.Attribute("TimedHow").Value);
                        c.TimedWait = int.Parse(command.Attribute("TimedWait").Value);

                        if (!ownCommands.ContainsKey(commandName))
                        {
                            c.TimedHowCurrent = 0;
                            c.TimedLastTicks = 0;
                        }
                    }

                    foreach (XElement fil in command.Elements("Word"))
                        c.Words.Add(fil.Value);

                    foreach (XElement fil in command.Elements("File"))
                        c.Files.Add(fil.Value);

                    foreach (XElement rnd in command.Elements("Rnd"))
                        c.SelectRandom.Add(rnd.Value);

                    if (ownCommands.ContainsKey(commandName))
                        ownCommands[commandName] = c;
                    else
                        ownCommands.Add(commandName, c);

                    actualCommands.Add(commandName);
                }

                var keysToRemove2 = ownCommands.Keys.Except(actualCommands).ToList();
                foreach (var key in keysToRemove2)
                    ownCommands.Remove(key);

                // *****************************************

                if (starboardData.Any())
                {
                    XDocument xmlStarboard = new();
                    XElement xmlMessages = new("Starboard");
                    foreach (KeyValuePair<ulong, Starboard> stData in starboardData)
                    {
                        XElement xmlStData = new("Message");
                        xmlStData.Add(
                            new XAttribute("ID", stData.Key.ToString()),
                            new XAttribute("ChannelID", stData.Value.ChannelID.ToString()),
                            new XAttribute("StarboardID", stData.Value.StarboardID.ToString()),
                            new XAttribute("AuthorID", stData.Value.AuthorID.ToString()),
                            new XAttribute("Ticks", stData.Value.Ticks.ToString()),
                            new XAttribute("ReactsCount", stData.Value.ReactsCount.ToString()),
                            new XAttribute("Author", stData.Value.Author)
                            );

                        foreach (ulong userReacted in stData.Value.UsersReacted)
                            xmlStData.Add(new XElement("ReactedUser", userReacted.ToString()));

                        xmlMessages.Add(xmlStData);
                    }
                    xmlStarboard.Add(xmlMessages);
                    xmlStarboard.Save(m_Path + @"/" + starboardFile);
                }

                factionRoles.Clear();
                XDocument docRoles = XDocument.Load(m_Path + @"/a_roles.xml");
                IEnumerable<XElement> rootRoles = docRoles.Element("Roles").Elements("Role");
                foreach (XElement rootRole in rootRoles)
                {
                    Roles fr = new();
                    fr.InternalName = rootRole.Attribute("InternalName").Value;
                    fr.Description = rootRole.Attribute("Description").Value;
                    fr.Game = rootRole.Attribute("Game").Value;
                    fr.URL = rootRole.Attribute("URL").Value;
                    fr.FactionIcon = rootRole.Attribute("FactionIcon").Value;
                    fr.GameEmoji = ulong.Parse(rootRole.Attribute("GameEmoji").Value);
                    fr.EmoteStr = rootRole.Attribute("EmoteStr").Value;
                    fr.RoleID = ulong.Parse(rootRole.Attribute("RoleID").Value);
                    factionRoles.Add(fr);
                }

                SaveSticky();

                stickyMessages.Clear();
                XDocument docStMsgs = XDocument.Load(m_Path + @"/a_sticky.xml");
                IEnumerable<XElement> rootStMsgs = docStMsgs.Element("StickyMessages").Elements("StickyMessage");
                foreach (XElement rootStMsg in rootStMsgs)
                {
                    StickyMessage stickyMessage = new();
                    stickyMessage.ChannelID = ulong.Parse(rootStMsg.Attribute("ChannelID").Value);
                    stickyMessage.MessageID = 0;
                    stickyMessage.WaitBetween = int.Parse(rootStMsg.Attribute("WaitBetween").Value);
                    stickyMessage.Message = rootStMsg.Attribute("Message").Value.Replace("|-|", Environment.NewLine);
                    stickyMessage.WaitTimer = false;
                    stickyMessages.Add(stickyMessage);
                }

                XDocument docStMsgsSaved = XDocument.Load(m_Path + @"/a_stickysaved.xml");
                IEnumerable<XElement> rootStMsgsSaved = docStMsgsSaved.Element("StickyMessages").Elements("StickyMessage");
                foreach (XElement rootStMsgSaved in rootStMsgsSaved)
                {
                    ulong channelID = ulong.Parse(rootStMsgSaved.Attribute("ChannelID").Value);
                    ulong messageID = ulong.Parse(rootStMsgSaved.Attribute("MessageID").Value);
                    foreach (StickyMessage stMsg in stickyMessages)
                    {
                        if (stMsg.ChannelID == channelID)
                            stMsg.MessageID = messageID;
                    }
                }

                // *****************************************

                statusStrings.Clear();
                XDocument docStatusStrings = XDocument.Load(m_Path + @"/a_status.xml");
                IEnumerable<XElement> rootStatusStrings = docStatusStrings.Element("Statuses").Elements("Status");
                foreach (XElement rootStatus in rootStatusStrings)
                {
                    statusStrings.Add(rootStatus.Value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void ReadRules_Tick(object source, ElapsedEventArgs e)
        {
            try
            {
                _client.Logger.LogInformation(BotEventId, "Processing read rules.");
                foreach (KeyValuePair<ulong, long> rru in readRulesUsers)
                {
                    if (rru.Value < DateTime.Now.Ticks - TimeSpan.FromMinutes(readRulesTime).Ticks)
                    {
                        readRulesUsers.Remove(rru.Key);
                        try
                        {
                            var channel = _client.GetChannelAsync(channelReadRules).Result;
                            var guild = channel.Guild;

                            DiscordMember member = guild.GetMemberAsync(rru.Key).Result;
                            member.RevokeRoleAsync(guild.Roles.Values.Where(r => r.Id == readRulesRole).Single());

                            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(_client, cultEmote);

                            channel.SendMessageAsync($"{cultEmoteI} {member.Mention} Now you're free.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static void SaveBans()
        {
            if (bans.Any())
            {
                XDocument docBans = new();
                XElement rootBans = new("Bans");
                foreach (KeyValuePair<ulong, Ban> mem in bans)
                {
                    if (!mem.Value.Banned) continue;

                    XElement member = new("Ban");
                    member.Add(
                        new XAttribute("ID", mem.Key.ToString()),
                        new XAttribute("Banned", mem.Value.Banned ? "1" : "0"),
                        new XAttribute("BannedTicks", mem.Value.BannedTicks.ToString() ?? ""),
                        new XAttribute("UnbanTicks", mem.Value.UnbanTicks.ToString() ?? "")
                        );

                    rootBans.Add(member);
                }
                docBans.Add(rootBans);
                docBans.Save(m_Path + @"/" + bansFile);
            }
        }

        public static void SaveMutes()
        {
            if (mutes.Any())
            {
                XDocument docMutes = new();
                XElement rootMutes = new("Mutes");
                foreach (KeyValuePair<ulong, Mute> mem in mutes)
                {
                    if (!mem.Value.Mutted) continue;

                    XElement member = new("Mute");
                    member.Add(
                        new XAttribute("ID", mem.Key.ToString()),
                        new XAttribute("Mutted", mem.Value.Mutted ? "1" : "0"),
                        new XAttribute("MuttedTicks", mem.Value.MuttedTicks.ToString() ?? ""),
                        new XAttribute("UnmuteTicks", mem.Value.UnmuteTicks.ToString() ?? ""),
                        new XAttribute("MuttedReason", mem.Value.MuttedReason ?? "")
                        );

                    rootMutes.Add(member);
                }
                docMutes.Add(rootMutes);
                docMutes.Save(m_Path + @"/" + mutesFile);
            }
        }

        public static void SaveInfractions()
        {
            if (infractions.Any())
            {
                XDocument docInfractions = new();
                XElement rootInfractions = new("Infractions");
                foreach (KeyValuePair<ulong, Infraction> mem in infractions)
                {
                    if (mem.Value.ListOfInfractions.Count == 0) continue;

                    XElement member = new("Member");
                    member.Add(new XAttribute("ID", mem.Key.ToString()));
                    foreach (InfractionEntry ie in mem.Value.ListOfInfractions)
                    {
                        member.Add(new XElement("Infraction", new XAttribute("Ticks", ie.Ticks.ToString() ?? ""), new XAttribute("Message", ie.Message ?? ""), new XAttribute("ChannelID", ie.ChannelID), new XAttribute("MessageID", ie.MessageID)));
                    }
                    rootInfractions.Add(member);
                }
                docInfractions.Add(rootInfractions);
                docInfractions.Save(m_Path + @"/" + infractionsFile);
            }
        }

        private void SaveSticky()
        {
            if (stickyMessages.Any())
            {
                XDocument docStMsgsSave = new();
                XElement rootStMsgsSave = new("StickyMessages");
                foreach (StickyMessage stMsg in stickyMessages)
                {
                    if (stMsg.MessageID != 0)
                    {
                        XElement stMsgXml = new("StickyMessage");
                        stMsgXml.Add(
                            new XAttribute("ChannelID", stMsg.ChannelID.ToString()),
                            new XAttribute("MessageID", stMsg.MessageID.ToString())
                            );

                        rootStMsgsSave.Add(stMsgXml);
                    }
                }
                docStMsgsSave.Add(rootStMsgsSave);
                docStMsgsSave.Save(m_Path + @"/a_stickysaved.xml");
            }
        }

        private void LoadMainSettings()
        {
            XDocument doc = XDocument.Load(m_Path + @"/a_settings.xml");
            XElement root = doc.Element("Settings");

            starboardEmoteLimit = int.Parse(root.Element("StarboardEmoteLimit").Value);
            mentionsCountBlock = int.Parse(root.Element("MentionsCountBlock").Value);

            dailyTextChannelID = ulong.Parse(root.Element("DailyTextChannelID").Value);
            dailyTextDate = root.Element("DailyTextDate").Value;
            dailyTextSpace = int.Parse(root.Element("DailyTextSpace").Value);

            starboardDisabledChannels.Clear();
            IEnumerable<XElement> starboardDisabled = root.Element("StarboardDisabled").Elements("Channel");
            foreach (XElement chnl in starboardDisabled)
                starboardDisabledChannels.Add(ulong.Parse(chnl.Value));

            starboardAllowOwnReacts = root.Element("StarboardAllowOwnReacts").Value == "1";

            nexusModsDisabled.Clear();
            IEnumerable<XElement> nexusModsDisabledX = root.Element("NexusModsDisabled").Elements("Mod");
            foreach (XElement chnl in nexusModsDisabledX)
                nexusModsDisabled.Add(chnl.Value);

            starboardSince = root.Element("StarboardSince").Value;
            topTalkersSince = root.Element("TopTalkersSince").Value;

            loggerChannelID = ulong.Parse(root.Element("LoggerChannelID").Value);

            messageEditsDisabled.Clear();
            IEnumerable<XElement> messageEditsDisabledX = root.Element("LoggerDisabled").Elements("Channel");
            foreach (XElement chnl in messageEditsDisabledX)
                messageEditsDisabled.Add(ulong.Parse(chnl.Value));

            messageCounterDisabled.Clear();
            IEnumerable<XElement> messageCounterDisabledX = root.Element("MessageCounterDisabled").Elements("Channel");
            foreach (XElement chnl in messageCounterDisabledX)
                messageCounterDisabled.Add(ulong.Parse(chnl.Value));

            boostChangedChannelID = ulong.Parse(root.Element("BoostChangedChannelID").Value);

            //musicChannelID = ulong.Parse(root.Element("MusicChannelID").Value);

            statusUpdate = int.Parse(root.Element("StatusUpdate").Value);

            wordsBlockCount = int.Parse(root.Element("WordsBlockCount").Value);
            wordsBlockLen = int.Parse(root.Element("WordsBlockLen").Value);

            unallowedWords.Clear();
            IEnumerable<XElement> unallowedWordsX = root.Element("UnallowedWords").Elements("Word");
            foreach (XElement uaw in unallowedWordsX)
                unallowedWords.Add(uaw.Value);

            unallowedWordsDelete = root.Element("UnallowedWordsDelete").Value == "true";
            unallowedWordsPM = root.Element("UnallowedWordsPM").Value;
            unallowedMention = root.Element("UnallowedMention").Value == "true";

            rulesMessageID = ulong.Parse(root.Element("RulesMessageID").Value);

            readRulesTime = int.Parse(root.Element("ReadRulesTime").Value);

            lastSameMessagesCount = int.Parse(root.Element("LastSameMessagesCount").Value);

            saveMessagesHistory = root.Element("SaveMessagesHistory").Value == "true";
            saveMessagesHistoryFile = root.Element("SaveMessagesHistoryFile").Value == "true";

            spamMessageDisabledChannels.Clear();
            IEnumerable<XElement> spamDisabled = root.Element("SpamMessageDisabled").Elements("Channel");
            foreach (XElement chnl in spamDisabled)
                spamMessageDisabledChannels.Add(ulong.Parse(chnl.Value));

            warrantDefMsg = root.Element("WarrantDefMsg").Value;

            onlyWithAttachmentChannels.Clear();
            IEnumerable<XElement> onlyWithAttachment = root.Element("OnlyWithAttachment").Elements("Channel");
            foreach (XElement chnl in onlyWithAttachment)
                onlyWithAttachmentChannels.Add(ulong.Parse(chnl.Value));

            onlyWithAttachmentMsg = root.Element("OnlyWithAttachmentMsg").Value;

            onlyWithAttachmentExcept.Clear();
            IEnumerable<XElement> onlyWithAttachmentExceptC = root.Element("OnlyWithAttachmentExcept").Elements("Text");
            foreach (XElement txt in onlyWithAttachmentExceptC)
                onlyWithAttachmentExcept.Add(txt.Value);

            channelsPermissions.Clear();
            IEnumerable<XElement> channelPermissionsC = root.Element("ChannelsPermissions").Elements("ChannelPermissions");
            foreach (XElement chP in channelPermissionsC)
            {
                ChannelPermissions channelPermissions = new();
                channelPermissions.Channels = new();
                channelPermissions.Users = new();
                channelPermissions.Roles = new();

                foreach (var channel in chP.Element("Channels").Elements("Channel"))
                    channelPermissions.Channels.Add(ulong.Parse(channel.Value));

                foreach (var role in chP.Element("Roles").Elements("Role"))
                {
                    ChannelPermissionsRole r = new();
                    r.IDs = new();
                    r.Permissions = new();

                    foreach (var id in role.Elements("ID"))
                        r.IDs.Add(ulong.Parse(id.Value));

                    foreach (var perm in role.Elements("Permission"))
                        r.Permissions.Add(perm.Value);

                    channelPermissions.Roles.Add(r);
                }

                foreach (var member in chP.Element("Users").Elements("User"))
                {
                    ChannelPermissionsUser r = new();
                    r.IDs = new();
                    r.Permissions = new();

                    foreach (var id in member.Elements("ID"))
                        r.IDs.Add(ulong.Parse(id.Value));

                    foreach (var perm in member.Elements("Permission"))
                        r.Permissions.Add(perm.Value);

                    channelPermissions.Users.Add(r);
                }

                channelsPermissions.Add(channelPermissions);
            }

            menuCtxDupl = root.Element("MenuCtxDupl").Value;
            menuCtxLang = root.Element("MenuCtxLang").Value;
            menuCtxRules = root.Element("MenuCtxRules").Value;

            askMsg = root.Element("AskMsg").Value;
            replyMsg = root.Element("ReplyMsg").Value;
            DMReplyMsg = root.Element("DMReplyMsg").Value;

            msgDelBan = root.Element("MsgDelBan").Value == "true";
            msgDelUnBan = root.Element("MsgDelUnBan").Value == "true";
            msgDelBanInfo = root.Element("MsgDelBanInfo").Value == "true";
            msgDelMute = root.Element("MsgDelMute").Value == "true";
            msgDelUnMute = root.Element("MsgDelUnMute").Value == "true";
            msgDelMuteInfo = root.Element("MsgDelMuteInfo").Value == "true";
            msgDelInfr = root.Element("MsgDelInfr").Value == "true";
            msgDelInfrInfo = root.Element("MsgDelInfrInfo").Value == "true";

            cultEmote = ulong.Parse(root.Element("CultEmote").Value);
            boostEmote = ulong.Parse(root.Element("BoostEmote").Value);
            fc3Emote = ulong.Parse(root.Element("FC3Emote").Value);
            fc4Emote = ulong.Parse(root.Element("FC4Emote").Value);
            fc5Emote = ulong.Parse(root.Element("FC5Emote").Value);
            fcndEmote = ulong.Parse(root.Element("FCNDEmote").Value);
            fc6Emote = ulong.Parse(root.Element("FC6Emote").Value);
            outof10Emote = ulong.Parse(root.Element("OutOf10Emote").Value);
            starEmote = ulong.Parse(root.Element("StarEmote").Value);

            channelWelcome = ulong.Parse(root.Element("ChannelWelcome").Value);
            channelGoodbye = ulong.Parse(root.Element("ChannelGoodbye").Value);
            channelRules = ulong.Parse(root.Element("ChannelRules").Value);
            channelRoles = ulong.Parse(root.Element("ChannelRoles").Value);
            channelNexusMods = ulong.Parse(root.Element("ChannelNexusMods").Value);
            channelStarboard = ulong.Parse(root.Element("ChannelStarboard").Value);
            staffChannelID = ulong.Parse(root.Element("ChannelStaff").Value);
            channelReadRules = ulong.Parse(root.Element("ChannelReadRules").Value);
            channelPMs = ulong.Parse(root.Element("ChannelPMs").Value);
            channelMessagesHistory = ulong.Parse(root.Element("ChannelMessagesHistory").Value);

            channelInfoMembers = ulong.Parse(root.Element("ChannelInfoMembers").Value);
            channelInfoEmojis = ulong.Parse(root.Element("ChannelInfoEmojis").Value);
            channelInfoHeralds = ulong.Parse(root.Element("ChannelInfoHeralds").Value);
            channelInfoModders = ulong.Parse(root.Element("ChannelInfoModders").Value);
            channelInfoBoostTier = ulong.Parse(root.Element("ChannelInfoBoostTier").Value);
            channelInfoStickers = ulong.Parse(root.Element("ChannelInfoStickers").Value);

            ownerRole = ulong.Parse(root.Element("OwnerRole").Value);
            adminRole = ulong.Parse(root.Element("AdminRole").Value);
            moderatorRole = ulong.Parse(root.Element("ModeratorRole").Value);
            boostRole = ulong.Parse(root.Element("BoostRole").Value);
            modderRole = ulong.Parse(root.Element("ModderRole").Value);
            mutedRole = ulong.Parse(root.Element("MutedRole").Value);
            memberRole = ulong.Parse(root.Element("MemberRole").Value);
            readRulesRole = ulong.Parse(root.Element("ReadRulesRole").Value);

            banSendPM = root.Element("BanSendPM").Value == "true";

            token = root.Element("Token").Value;
            nexusModsApiKey = root.Element("NexusModsApiKey").Value;
        }

        private void LoadMembers()
        {
            members.Clear();

            if (File.Exists(m_Path + @"/" + membersFile))
            {
                XDocument doc3 = XDocument.Load(m_Path + @"/" + membersFile);
                IEnumerable<XElement> root3 = doc3.Element("Members").Elements("Member");
                foreach (XElement mem in root3)
                {
                    Member member = new();
                    member.Messages = new();

                    foreach (XElement message in mem.Elements("Message"))
                    {
                        long ticks = long.Parse(message.Attribute("Ticks").Value);
                        member.Messages.Add(ulong.Parse(message.Attribute("ID").Value), ticks);
                    }

                    member.AllMessages = int.Parse(mem.Attribute("AllMessages").Value);

                    members.Add(ulong.Parse(mem.Attribute("ID").Value), member);
                }
            }

            bans.Clear();

            if (File.Exists(m_Path + @"/" + bansFile))
            {
                XDocument docBans = XDocument.Load(m_Path + @"/" + bansFile);
                IEnumerable<XElement> rootBans = docBans.Element("Bans").Elements("Ban");
                foreach (XElement mem in rootBans)
                {
                    ulong memberID = ulong.Parse(mem.Attribute("ID").Value);
                    long unbanTicks = long.Parse(mem.Attribute("UnbanTicks").Value);
                    long bannedTicks = long.Parse(mem.Attribute("BannedTicks").Value);
                    bool banned = mem.Attribute("Banned").Value == "1";

                    if (bans.ContainsKey(memberID))
                    {
                        bans[memberID].UnbanTicks = unbanTicks;
                        bans[memberID].BannedTicks = bannedTicks;
                        bans[memberID].Banned = banned;
                    }
                    else
                    {
                        Ban member = new();
                        member.UnbanTicks = unbanTicks;
                        member.BannedTicks = bannedTicks;
                        member.Banned = banned;
                        bans.Add(memberID, member);
                    }
                }
            }

            mutes.Clear();

            if (File.Exists(m_Path + @"/" + mutesFile))
            {
                XDocument docMutes = XDocument.Load(m_Path + @"/" + mutesFile);
                IEnumerable<XElement> rootMutes = docMutes.Element("Mutes").Elements("Mute");
                foreach (XElement mem in rootMutes)
                {
                    ulong memberID = ulong.Parse(mem.Attribute("ID").Value);
                    long unmuteTicks = long.Parse(mem.Attribute("UnmuteTicks").Value);
                    long muttedTicks = long.Parse(mem.Attribute("MuttedTicks").Value);
                    string muttedReason = mem.Attribute("MuttedReason").Value;
                    bool mutted = mem.Attribute("Mutted").Value == "1";

                    if (mutes.ContainsKey(memberID))
                    {
                        mutes[memberID].UnmuteTicks = unmuteTicks;
                        mutes[memberID].MuttedTicks = muttedTicks;
                        mutes[memberID].Mutted = mutted;
                        mutes[memberID].MuttedReason = muttedReason;
                    }
                    else
                    {
                        Mute member = new();
                        member.UnmuteTicks = unmuteTicks;
                        member.MuttedTicks = muttedTicks;
                        member.Mutted = mutted;
                        member.MuttedReason = muttedReason;
                        mutes.Add(memberID, member);
                    }
                }
            }

            infractions.Clear();

            if (File.Exists(m_Path + @"/" + infractionsFile))
            {
                XDocument docInfractions = XDocument.Load(m_Path + @"/" + infractionsFile);
                IEnumerable<XElement> rootInfractions = docInfractions.Element("Infractions").Elements("Member");
                foreach (XElement mem in rootInfractions)
                {
                    ulong memberID = ulong.Parse(mem.Attribute("ID").Value);
                    IEnumerable<XElement> infrs = mem.Elements("Infraction");

                    List<InfractionEntry> infrEntryArray = new();
                    foreach (XElement infr in infrs)
                    {
                        InfractionEntry ie = new();
                        ie.Message = infr.Attribute("Message").Value;
                        ie.Ticks = long.Parse(infr.Attribute("Ticks").Value);
                        ie.ChannelID = ulong.Parse(infr.Attribute("ChannelID")?.Value ?? "0");
                        ie.MessageID = ulong.Parse(infr.Attribute("MessageID")?.Value ?? "0");
                        infrEntryArray.Add(ie);
                    }

                    if (infractions.ContainsKey(memberID))
                    {
                        //infractions[memberID].ListOfInfractions = new();
                        infractions[memberID].ListOfInfractions.AddRange(infrEntryArray);
                    }
                    else
                    {
                        Infraction member = new();
                        member.ListOfInfractions = new();
                        member.ListOfInfractions.AddRange(infrEntryArray);
                        infractions.Add(memberID, member);
                    }
                }
            }
        }

        private async Task Client_GuildMemberUpdated(DiscordClient s, GuildMemberUpdatedEventArgs e)
        {
            _ = Task.Run(async () =>
            {
                bool oldHasRole = e.RolesBefore.Any(r => r.Id == boostRole);
                bool newHasRole = e.RolesAfter.Any(r => r.Id == boostRole);

                if (!oldHasRole && newHasRole)
                {
                    var channel = await _client.GetChannelAsync(boostChangedChannelID);

                    DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(s, cultEmote);
                    DiscordEmoji boostEmoteI = DiscordEmoji.FromGuildEmote(s, boostEmote);

                    await channel.SendMessageAsync($"{cultEmoteI} My Children, this kind member {e.Member.Mention} keeps our Garden green. {e.Member.Mention} become our next herald {boostEmoteI}.");
                }

                if (oldHasRole && !newHasRole)
                {
                    var channel = await _client.GetChannelAsync(boostChangedChannelID);

                    DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(s, cultEmote);
                    await channel.SendMessageAsync($"{cultEmoteI} My Children, we lost our herald {e.Member.Mention}, join together and prepare for The Collapse.");
                }

                oldHasRole = e.RolesBefore.Any(r => r.Id == readRulesRole);
                newHasRole = e.RolesAfter.Any(r => r.Id == readRulesRole);

                if (!oldHasRole && newHasRole)
                {
                    var channel = await _client.GetChannelAsync(channelReadRules);

                    await e.Member.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == memberRole).Single());

                    DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(s, cultEmote);

                    await channel.SendMessageAsync($"{cultEmoteI} {e.Member.Mention} Whoops, looks like you didn't read rules. Here is some time for you to read them again. Enjoy.{Environment.NewLine}Server will be back in {readRulesTime} minutes.");

                    if (!readRulesUsers.ContainsKey(e.Member.Id))
                        readRulesUsers.Add(e.Member.Id, DateTime.Now.Ticks);

                    MakeWarrantPicture(e.Member, channel, "Did not behave according to the server rules.");
                }

                // mute auto add
                bool oldHasMuteRole = e.RolesBefore.Any(r => r.Id == mutedRole);
                bool newHasMuteRole = e.RolesAfter.Any(r => r.Id == mutedRole);

                if (!oldHasMuteRole && newHasMuteRole)
                {
                    if (mutes.ContainsKey(e.Member.Id))
                    {
                        mutes[e.Member.Id].Mutted = true;
                        mutes[e.Member.Id].MuttedTicks = DateTime.Now.Ticks;
                    }
                    else
                    {
                        mutes.Add(e.Member.Id, new Mute() { Mutted = true, MuttedTicks = DateTime.Now.Ticks });
                    }

                    SaveMutes();
                }

                if (oldHasMuteRole && !newHasMuteRole)
                {
                    if (mutes.ContainsKey(e.Member.Id))
                    {
                        mutes[e.Member.Id].Mutted = false;
                        mutes[e.Member.Id].MuttedTicks = 0;
                        mutes[e.Member.Id].UnmuteTicks = 0;

                        SaveMutes();
                    }
                }
            });

            await Task.CompletedTask;
        }

        private async Task Client_MessageReactionAdded(DiscordClient s, MessageReactionAddedEventArgs e)
        {
            /*_ = Task.Run(async () =>
            {
                if (e.Message.Id == rolesMessageID)
                {
                    var user = e.User as DiscordMember;

                    if (e.Emoji.Name == "\uD83D\uDE0F") await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == nsfwRole).Single());
                    if (e.Emoji.Id == HighwaymenEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facHighwaymenRole).Single());
                    if (e.Emoji.Id == ScavengersEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facScavengersRole).Single());
                    if (e.Emoji.Id == cultEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facEdensGateRole).Single());
                    if (e.Emoji.Id == ResistanceEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facResistanceRole).Single());
                    if (e.Emoji.Id == PagansRoyalArmyEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facPagansRoyalArmyRole).Single());
                    if (e.Emoji.Id == GoldenPathEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facGoldenPathRole).Single());
                    if (e.Emoji.Id == PiratesEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facPiratesRole).Single());
                    if (e.Emoji.Id == PrivateersEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facPrivateersRole).Single());
                    if (e.Emoji.Id == RakyatEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facRakyatRole).Single());
                    if (e.Emoji.Id == UFLLEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facUFLLRole).Single());
                    if (e.Emoji.Id == APREmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facAPRRole).Single());
                    if (e.Emoji.Id == KriegerCorpEmote) await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facKriegerCorpRole).Single());
                }
            });*/

            _ = Task.Run(async () =>
            {
                if (e.Message.Id == rulesMessageID)
                {
                    //var user = e.User as DiscordMember;

                    var user = await e.Guild.GetMemberAsync(e.User.Id);

                    if (user.Roles.Any(r => r.Id == readRulesRole)) return;

                    if (e.Emoji.Name == "✅") await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == memberRole).Single());
                }
            });

            _ = Task.Run(async () =>
            {
                await Starboard(e.Channel, e.Message.Id);
            });

            await Task.CompletedTask;
        }

        private async Task Client_MessageReactionRemoved(DiscordClient s, MessageReactionRemovedEventArgs e)
        {
            /*_ = Task.Run(async () =>
            {
                if (e.Message.Id == rolesMessageID)
                {
                    var user = e.User as DiscordMember;

                    if (e.Emoji.Name == "\uD83D\uDE0F") await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == nsfwRole).Single());
                    if (e.Emoji.Id == HighwaymenEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facHighwaymenRole).Single());
                    if (e.Emoji.Id == ScavengersEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facScavengersRole).Single());
                    if (e.Emoji.Id == cultEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facEdensGateRole).Single());
                    if (e.Emoji.Id == ResistanceEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facResistanceRole).Single());
                    if (e.Emoji.Id == PagansRoyalArmyEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facPagansRoyalArmyRole).Single());
                    if (e.Emoji.Id == GoldenPathEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facGoldenPathRole).Single());
                    if (e.Emoji.Id == PiratesEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facPiratesRole).Single());
                    if (e.Emoji.Id == PrivateersEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facPrivateersRole).Single());
                    if (e.Emoji.Id == RakyatEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facRakyatRole).Single());
                    if (e.Emoji.Id == UFLLEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facUFLLRole).Single());
                    if (e.Emoji.Id == APREmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facAPRRole).Single());
                    if (e.Emoji.Id == KriegerCorpEmote) await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == facKriegerCorpRole).Single());
                }
            });*/

            _ = Task.Run(async () =>
            {
                await Starboard(e.Channel, e.Message.Id);
            });

            await Task.CompletedTask;
        }

        private async Task Client_ComponentInteractionCreated(DiscordClient sender, ComponentInteractionCreatedEventArgs e)
        {
            if (e.Id == "btnShowFactions")
            {
                await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);

                string roles = "";
                foreach (DiscordRole discordRole in ((DiscordMember)e.User).Roles)
                {
                    if (factionRoles.Any(r => r.RoleID == discordRole.Id))
                        roles += (roles == "" ? "" : ", ") + discordRole.Name;
                }

                DiscordFollowupMessageBuilder builder = new();
                builder.AsEphemeral(true);
                builder.WithContent($"These are your currently selected roles: {Formatter.Bold(roles)}");
                await e.Interaction.CreateFollowupMessageAsync(builder);
            }

            if (e.Id == "btnRemoveFactions")
            {
                await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);

                var user = e.User as DiscordMember;

                foreach (DiscordRole discordRole in user.Roles)
                {
                    if (factionRoles.Any(f => f.RoleID == discordRole.Id))
                    {
                        await user.RevokeRoleAsync(discordRole);
                    }
                }

                //await ((DiscordMember)e.Interaction.User).SendMessageAsync("All your faction roles were removed.");
                await e.Interaction.CreateFollowupMessageAsync(new DiscordFollowupMessageBuilder().AsEphemeral(true).WithContent("All your faction roles were removed."));
            }

            foreach (Roles fr in factionRoles)
            {
                if (e.Id == "btnAddFaction" + fr.InternalName)
                {
                    await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);

                    var user = e.User as DiscordMember;
                    await user.GrantRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == fr.RoleID).Single());

                    DiscordRole role = e.Guild.GetRole(fr.RoleID);
                    string msg;
                    if (fr.Game == "")
                        msg = $"The role {Formatter.Bold(role.Name)} was added.";
                    else
                        msg = $"The faction role {Formatter.Bold(role.Name)} from {Formatter.Bold(fr.Game)} was added.";
                    //await ((DiscordMember)e.Interaction.User).SendMessageAsync(msg);
                    await e.Interaction.CreateFollowupMessageAsync(new DiscordFollowupMessageBuilder().AsEphemeral(true).WithContent(msg));
                }
                if (e.Id == "btnRemoveFaction" + fr.InternalName)
                {
                    await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);

                    var user = e.User as DiscordMember;
                    await user.RevokeRoleAsync(e.Guild.Roles.Values.Where(r => r.Id == fr.RoleID).Single());

                    DiscordRole role = e.Guild.GetRole(fr.RoleID);
                    string msg;
                    if (fr.Game == "")
                        msg = $"The role {Formatter.Bold(role.Name)} was removed.";
                    else
                        msg = $"The faction role {Formatter.Bold(role.Name)} from {Formatter.Bold(fr.Game)} was removed.";
                    //await ((DiscordMember)e.Interaction.User).SendMessageAsync(msg);
                    await e.Interaction.CreateFollowupMessageAsync(new DiscordFollowupMessageBuilder().AsEphemeral(true).WithContent(msg));
                }
            }

            await Task.CompletedTask;

            /*if (e.Id == "dsc")
            {
                await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);

                string reply = "";

                if (e.Values.Contains("fc5")) reply = "Good selection. Main fractions are Eden's Gate and the Resistance.";
                if (e.Values.Contains("fcnd")) reply = "Awesome selection. Main fractions are Highwaymen and the Scavengers.";

                await ((DiscordMember)e.Interaction.User).SendMessageAsync(reply);
            }
            if (e.Id == "dsc2")
            {
                await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);

                string reply = "So, you want these roles: " + string.Join(", ", e.Values);
                await ((DiscordMember)e.Interaction.User).SendMessageAsync(reply);
            }
            if (e.Id == "btn")
            {
                //await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);
                //await ((DiscordMember)e.Interaction.User).SendMessageAsync("This will remove all roles.");
               
                DiscordFollowupMessageBuilder builder = new();
                builder.AsEphemeral(true);
                builder.WithContent("This will remove all roles.");
                await e.Interaction.CreateFollowupMessageAsync(builder);
            }
            if (e.Id == "btn2")
            {
                await e.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate);
                await ((DiscordMember)e.Interaction.User).SendMessageAsync($"Hi, thank you for trying it!");
            }

            await Task.CompletedTask;*/
        }

        private Task Client_GuildAvailable(DiscordClient sender, GuildCreatedEventArgs e)
        {
            // let's log the name of the guild that was just
            // sent to our client
            sender.Logger.LogInformation(BotEventId, $"Guild available: {e.Guild.Name}");

            // since this method is not async, let's return
            // a completed task, so that no additional work
            // is done
            return Task.CompletedTask;
        }

        private Task Client_ClientError(DiscordClient sender, ClientErrorEventArgs e)
        {
            // let's log the details of the error that just 
            // occured in our client
            sender.Logger.LogError(BotEventId, e.Exception, "Exception occured");

            // since this method is not async, let's return
            // a completed task, so that no additional work
            // is done
            return Task.CompletedTask;
        }

        private async Task GetNexusModsAsync(DiscordChannel channel, bool updated, string game, string gameName, DiscordColor color)
        {
            try
            {
                HttpClient client = new HttpClient();
                client.DefaultRequestHeaders.Add("accept", "application/json");
                client.DefaultRequestHeaders.Add("apikey", nexusModsApiKey);

                DiscordEmoji gmEmote = null;

                if (game == "farcry3") gmEmote = DiscordEmoji.FromGuildEmote(_client, fc3Emote);
                if (game == "farcry4") gmEmote = DiscordEmoji.FromGuildEmote(_client, fc4Emote);
                if (game == "farcry5") gmEmote = DiscordEmoji.FromGuildEmote(_client, fc5Emote);
                if (game == "farcrynewdawn") gmEmote = DiscordEmoji.FromGuildEmote(_client, fcndEmote);
                if (game == "farcry6") gmEmote = DiscordEmoji.FromGuildEmote(_client, fc6Emote);

                string url = $"https://api.nexusmods.com/v1/games/{game}/mods/latest_added.json";

                if (updated)
                    url = $"https://api.nexusmods.com/v1/games/{game}/mods/latest_updated.json";

                HttpResponseMessage modListResponse = await client.GetAsync(url);
                string modList = await modListResponse.Content.ReadAsStringAsync();
                //string modList = File.ReadAllText("a.json");

                var modListParsed = JsonConvert.DeserializeObject<List<ModInfo>>(modList);

                foreach (ModInfo modItem in modListParsed)
                {
                    if (nexusModsDisabled.Contains($"{game}-{modItem.mod_id}")) continue;
                    if (modItem.contains_adult_content) continue;

                    DateTime timestampDT = modItem.created_timestamp.UnixTimeStampToDateTime();

                    if (updated)
                        timestampDT = modItem.updated_timestamp.UnixTimeStampToDateTime();

                    TimeSpan diff = DateTime.Now - timestampDT;

                    if (diff.Days == 0 && diff.Hours <= 0 && modItem.status == "published")
                    {
                        string changelogVer = "";
                        string changelogStr = "";

                        if (updated)
                        {
                            HttpResponseMessage changelogResponse = await client.GetAsync($"https://api.nexusmods.com/v1/games/{game}/mods/{modItem.mod_id}/changelogs.json");
                            string changelog = await changelogResponse.Content.ReadAsStringAsync();
                            var changelogParsed = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(changelog);
                            if (changelogParsed.Count > 0)
                            {
                                var logLast = changelogParsed.Last();
                                changelogVer = logLast.Key;
                                foreach (string line in logLast.Value)
                                    changelogStr += line + Environment.NewLine;
                            }
                        }

                        DiscordEmbedBuilder builder = new();
                        builder.WithTitle($"{modItem.name} {(updated ? "updated!" : "added!")}");
                        if (modItem.summary != null && modItem.summary != "") builder.WithDescription(modItem.summary.Replace("<br />", Environment.NewLine) ?? "-");
                        builder.WithUrl($"https://www.nexusmods.com/{game}/mods/{modItem.mod_id}");
                        builder.WithAuthor(gameName, "", gmEmote.Url);
                        if (modItem.picture_url != null && modItem.picture_url != "") builder.WithImageUrl(modItem.picture_url);
                        if (changelogVer != "") builder.AddField("Changelog for " + changelogVer, changelogStr, false);
                        builder.AddField("New version", modItem.version ?? "-", true);
                        builder.AddField("Author", modItem.author ?? "-", true);
                        builder.AddField("Uploaded by", modItem.uploaded_by ?? "-", true);
                        builder.AddField("Added", modItem.created_timestamp.UnixTimeStampToDateTime().ToString(), true);
                        builder.AddField("Updated", modItem.updated_timestamp.UnixTimeStampToDateTime().ToString(), true);
                        if (modItem.picture_url != null && modItem.picture_url != "") builder.WithThumbnail(modItem.picture_url);
                        builder.WithColor(color);
                        builder.WithFooter($"This mod is for {gameName}");
                        await channel.SendMessageAsync("", builder.Build());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async Task Starboard(DiscordChannel channelMessage, ulong messageID)
        {
            try
            {
                DiscordMessage message = await channelMessage.GetMessageAsync(messageID);

                if (starboardDisabledChannels.Contains(channelMessage.Id)) return;
                if (message.Author.Id == _client.CurrentUser.Id || message.Author.IsBot) return;

                DiscordEmoji em = null;
                int reacts = 0;
                List<ulong> usersReactedIDs = new();
                foreach (DiscordReaction reaction in message.Reactions)
                {
                    if (
                        reaction.Emoji.Id != outof10Emote &&
                        reaction.Emoji.Name != "👍" && //thumbsup
                        reaction.Emoji.Name != "💯" && //100
                        reaction.Emoji.Name != "⭐" && //star
                        reaction.Emoji.Name != "❤️" //heart, weird, it can't accept unicode code
                        ) continue;

                    var usersReacted = (await message.GetReactionsAsync(reaction.Emoji)).ToList();

                    if (!starboardAllowOwnReacts)
                        usersReacted.RemoveAll(a => a.Id == message.Author.Id);

                    if (usersReacted.Count >= starboardEmoteLimit && reacts < usersReacted.Count)
                    {
                        em = reaction.Emoji;
                        reacts = usersReacted.Count;
                    }
                    foreach (DiscordUser user in usersReacted)
                        if (!usersReactedIDs.Contains(user.Id))
                            usersReactedIDs.Add(user.Id);
                }

                if (em != null)
                {
                    var rnd = new Random();
                    Thread.Sleep(rnd.Next(1000, 10000)); // wait due to await funcs, caused double starboard posts

                    var channel = await _client.GetChannelAsync(channelStarboard);

                    string attsNames = "";
                    string firstAttUrl = "";
                    IReadOnlyList<DiscordAttachment> atts = message.Attachments;
                    foreach (var att in atts)
                    {
                        attsNames += (attsNames != "" ? Environment.NewLine : "") + att.FileName;
                        if (firstAttUrl == "") firstAttUrl = att.Url;
                    }

                    DiscordEmbedBuilder builder = new();
                    builder.WithAuthor($"{message.Author.Username}#{message.Author.Discriminator}", "", message.Author.AvatarUrl);
                    builder.WithDescription(message.Content ?? "-");
                    builder.AddField("Original", Formatter.MaskedUrl("Jump to Message", message.JumpLink));
                    if (attsNames != "") builder.AddField("Attachments", attsNames, true);
                    if (firstAttUrl != "") builder.WithImageUrl(firstAttUrl);
                    builder.AddField("Author", message.Author.Mention, true);
                    builder.WithColor(DiscordColor.Gold);
                    builder.WithFooter("ID: " + message.Id.ToString());

                    DiscordMessageBuilder dmb = new();
                    dmb.AddEmbed(builder.Build());
                    dmb.Content = $"The message got {Formatter.Bold(reacts + "x")} {em} | Posted in {channelMessage.Mention}";

                    if (starboardData.ContainsKey(message.Id))
                    {
                        try
                        {
                            starboardData[message.Id].ReactsCount = reacts;
                            starboardData[message.Id].UsersReacted = usersReactedIDs;

                            var origMess = await channel.GetMessageAsync(starboardData[message.Id].StarboardID);
                            await origMess.ModifyAsync(dmb);
                        }
                        catch (Exception)
                        {
                            //starboardData.Remove(message.Id, out Starboard a);
                        }
                    }
                    else
                    {
                        DiscordMessage starboardMessage = await channel.SendMessageAsync(dmb);

                        Starboard st = new();
                        st.ChannelID = message.ChannelId;
                        st.StarboardID = starboardMessage.Id;
                        st.AuthorID = message.Author.Id;
                        st.Ticks = DateTime.Now.Ticks;
                        st.ReactsCount = reacts;
                        st.Author = $"{message.Author.Username}#{message.Author.Discriminator}";
                        st.UsersReacted = usersReactedIDs;
                        starboardData.TryAdd(message.Id, st);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async Task CheckMentions(DiscordMessage message, DiscordGuild guild)
        {
            try
            {
                if (spamMessageDisabledChannels.Contains(message.ChannelId))
                    return;

                int highestWordCount = 0;
                var Value = message.Content.Split(' ');
                Dictionary<string, int> RepeatedWordCount = new();

                for (int i = 0; i < Value.Length; i++)
                {
                    if (Value[i].Length >= wordsBlockLen)
                    {
                        if (RepeatedWordCount.ContainsKey(Value[i]))
                            RepeatedWordCount[Value[i]]++;
                        else
                            RepeatedWordCount.Add(Value[i], 1);
                    }
                }
                foreach (KeyValuePair<string, int> pair in RepeatedWordCount)
                    if (highestWordCount < pair.Value)
                        highestWordCount = pair.Value;


                int mentionedUsers = message.MentionedUsers.Count;
                int mentionedRoles = message.MentionedRoles.Count;

                bool isEveryone = message.Content.Contains("@everyone");
                bool isHere = message.Content.Contains("@here");

                //bool containsUnallowed = false;
                //foreach (string uaw in unallowedWords)
                //    if (message.Content.ToLowerInvariant().Contains(uaw.ToLowerInvariant()))
                //        containsUnallowed = true;

                bool containsUnallowed = message.Content.Contains(unallowedWords, true);

                bool sameMessages = false;
                if (lastSameMessages.ContainsKey(message.Author.Id))
                {
                    lastSameMessages[message.Author.Id].Add(message.Content);

                    if (lastSameMessages[message.Author.Id].Count(a => a == message.Content) >= lastSameMessagesCount)
                    {
                        sameMessages = true;
                    }
                }
                else
                    lastSameMessages.Add(message.Author.Id, new() { message.Content });

                if (highestWordCount >= wordsBlockCount || mentionedRoles >= mentionsCountBlock || mentionedUsers >= mentionsCountBlock || isEveryone || isHere || containsUnallowed || sameMessages)
                {
                    var author = message.Author as DiscordMember;
                    await author.RevokeRoleAsync(guild.Roles.Values.Where(r => r.Id == modderRole).Single());
                    await author.RevokeRoleAsync(guild.Roles.Values.Where(r => r.Id == memberRole).Single());
                    await author.GrantRoleAsync(guild.Roles.Values.Where(r => r.Id == mutedRole).Single());

                    string msgText = $"Wow, spamming and posting scams is not allowed here. You got muted, wait for review from <@&{ownerRole}> <@&{adminRole}> <@&{moderatorRole}>.{Environment.NewLine}In case of false detect, you'll be unmuted without any harm.";

                    if (unallowedMention)
                        await message.Channel.SendMessageAsync(author.Mention + " " + msgText);
                    else
                        await message.RespondAsync(msgText);

                    if (unallowedWordsPM != "")
                    {
                        await (message.Author as DiscordMember).SendMessageAsync(unallowedWordsPM);
                        await (message.Author as DiscordMember).SendMessageAsync("Here is your message: " + message.Content);
                    }

                    if (unallowedWordsDelete)
                        await message.DeleteAsync();

                    /*new Task(async () =>
                    {
                        Thread.Sleep(1000);
                        var ch = guild.GetChannel(staffChannelID);
                        await ch.SendMessageAsync($"Spam warning in {ch.Mention} by {author.Mention}");
                    });*/
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async Task MessageWarn(DiscordMessage message, bool editMsg)
        {
            try
            {
                if (message.Author.Id == _client.CurrentUser.Id || message.Author.IsBot) return;

                ulong mChID = message.ChannelId;

                if (warnMessages.ContainsKey(mChID))
                {
                    if (warnMessages[mChID].EditMsg && editMsg)
                        return;

                    if (
                        message.Content.Length > warnMessages[mChID].Length &&
                        message.Attachments.Count == 0 &&
                        message.Embeds.Count == 0 &&
                        !message.Content.Contains("http://") &&
                        !message.Content.Contains("https://")
                        )
                    {
                        TimeSpan hrTicks = TimeSpan.FromMinutes(warnMessages[mChID].Minutes);
                        long nowTicks = DateTime.Now.Ticks;

                        if (nowTicks - warnMessages[mChID].LastTicks < hrTicks.Ticks && warnMessages[mChID].Messages >= warnMessages[mChID].MaxMessages)
                            return;

                        if (nowTicks - warnMessages[mChID].LastTicks > hrTicks.Ticks)
                            warnMessages[mChID].Messages = 0;

                        warnMessages[mChID].Messages++;

                        if (warnMessages[mChID].Messages >= warnMessages[mChID].MaxMessages)
                        {
                            if (warnMessages[mChID].Mention)
                                await message.Channel.SendMessageAsync($"{message.Author.Mention} {warnMessages[mChID].Message}");
                            else if (warnMessages[mChID].Reply)
                                await message.RespondAsync(warnMessages[mChID].Message);
                            else
                                await message.Channel.SendMessageAsync(warnMessages[mChID].Message);
                        }

                        warnMessages[mChID].LastTicks = DateTime.Now.Ticks;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void MemberMessage(bool add, ulong userID, ulong messageID)
        {
            if (members.ContainsKey(userID))
            {
                if (members[userID].Messages == null)
                    members[userID].Messages = new();
            }
            else
            {
                members.Add(userID, new Member() { Messages = new(), AllMessages = 0 });
            }

            if (add)
            {
                members[userID].Messages.Add(messageID, DateTime.Now.Ticks);
                members[userID].AllMessages++;
            }
            else
            {
                members[userID].Messages.Remove(messageID);
                members[userID].AllMessages--;
            }
        }

        private void StickyMessagesProcess(DiscordChannel channel)
        {
            foreach (StickyMessage stMsg in stickyMessages)
            {
                if (stMsg.ChannelID == channel.Id)
                {
                    if (!stMsg.WaitTimer)
                    {
                        stMsg.WaitTimer = true;

                        System.Timers.Timer aTimer = new System.Timers.Timer();
                        aTimer.Interval = stMsg.WaitBetween * 1000;
                        aTimer.Enabled = true;
                        aTimer.AutoReset = false;
                        aTimer.Elapsed += async (object source, ElapsedEventArgs e) =>
                        {
                            if (stMsg.MessageID != 0)
                            {
                                try
                                {
                                    DiscordMessage msg = await channel.GetMessageAsync(stMsg.MessageID);
                                    await channel.DeleteMessageAsync(msg);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.ToString());
                                }
                            }

                            DiscordMessage newMsg = await channel.SendMessageAsync(stMsg.Message);
                            stMsg.MessageID = newMsg.Id;

                            stMsg.WaitTimer = false;

                            SaveSticky();
                        };
                    }
                }
            }
        }

        private async Task<bool> SavePMSentMessages(MessageCreatedEventArgs e, MessageUpdatedEventArgs ee)
        {
            if ((e != null && e.Guild == null) || (ee != null && ee.Guild == null))
            {
                if (DMReplyMsg != "")
                {
                    await e.Message.RespondAsync(DMReplyMsg);
                }

                string author = "";
                string msg = "";
                string edited = "";
                IEnumerable<DiscordAttachment> atts = null;
                IEnumerable<DiscordMessageSticker> sticks = null;

                if (e != null)
                {
                    author = e.Message.Author.Username + "#" + e.Message.Author.Discriminator + " (ID: " + e.Message.Author.Id + ")";
                    msg = e.Message.Content;
                    atts = e.Message.Attachments;
                    sticks = e.Message.Stickers;
                }
                if (ee != null)
                {
                    author = ee.Message.Author.Username + "#" + ee.Message.Author.Discriminator + " (ID: " + ee.Message.Author.Id + ")";
                    msg = ee.Message.Content;
                    atts = ee.Message.Attachments;
                    sticks = ee.Message.Stickers;

                    edited = "EDITED, ";
                }

                string attsUrls = "";
                foreach (var att in atts)
                {
                    attsUrls += att.Url + ", ";
                }

                string sticksUrls = "";
                foreach (var sticker in sticks)
                {
                    sticksUrls += sticker.StickerUrl + ", ";
                }

                string a = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {edited}Author: {author}, Message: {msg}, Atts: {attsUrls}, Stickers: {sticksUrls}{Environment.NewLine}";

                await File.AppendAllTextAsync(m_Path + @"/a_pm.txt", a);

                var channel = await _client.GetChannelAsync(channelPMs);
                await channel.SendMessageAsync(a);

                return true;
            }

            return false;
        }

        private async void SameMessage(MessageCreatedEventArgs e, MessageUpdatedEventArgs ee)
        {
            if (!saveMessagesHistoryFile)
                return;

            string author = "";
            string msg = "";
            string edited = "";
            string chn = "";
            string link = "";
            IEnumerable<DiscordAttachment> atts = null;
            IEnumerable<DiscordMessageSticker> sticks = null;

            if (e != null)
            {
                author = e.Message.Author.Username + "#" + e.Message.Author.Discriminator + " (ID: " + e.Message.Author.Id + ")";
                msg = e.Message.Content;
                atts = e.Message.Attachments;
                sticks = e.Message.Stickers;
                chn = e.Message.Channel.Mention;
                link = e.Message.JumpLink.ToString();
            }
            if (ee != null)
            {
                author = ee.Message.Author.Username + "#" + ee.Message.Author.Discriminator + " (ID: " + ee.Message.Author.Id + ")";
                msg = ee.Message.Content;
                atts = ee.Message.Attachments;
                sticks = ee.Message.Stickers;
                chn = ee.Message.Channel.Mention;
                link = ee.Message.JumpLink.ToString();

                edited = "EDITED, ";
            }

            string attsUrls = "";
            foreach (var att in atts)
            {
                attsUrls += att.Url + ", ";
            }

            string sticksUrls = "";
            foreach (var sticker in sticks)
            {
                sticksUrls += sticker.StickerUrl + ", ";
            }

            string a = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {link} - {edited}Channel: {chn}, Author: {author}, Message: {msg}, Atts: {attsUrls}, Stickers: {sticksUrls}{Environment.NewLine}";

            await File.AppendAllTextAsync(m_Path + @"/a_messages.txt", a);

            if ((e != null && messageEditsDisabled.Contains(e.Channel.Id)) || (ee != null && messageEditsDisabled.Contains(ee.Channel.Id))) return;

            if (saveMessagesHistory)
            {
                var channel = await _client.GetChannelAsync(channelMessagesHistory);
                await channel.SendMessageAsync(a.Length > 1000 ? a[..1000] : a);
            }
        }

        public static async void MakeWarrantPicture(DiscordUser user, DiscordChannel channel, string text = "")
        {
            try
            {
                var stream = new MemoryStream(File.ReadAllBytes(m_Path + @"/a_warrant.png"));
                var signatureBitmap = SKBitmap.Decode(stream);
                var canvas = new SKCanvas(signatureBitmap);

                stream = new MemoryStream(File.ReadAllBytes(m_Path + @"/a_OpenSans-Regular.ttf"));
                var typeface = SKTypeface.FromStream(stream);

                /*paint.Typeface = SKTypeface.FromFamilyName(
                    "Arial",
                    SKFontStyleWeight.Bold,
                    SKFontStyleWidth.Normal,
                    SKFontStyleSlant.Upright
                    );*/

                var paint = new SKPaint
                {
                    TextSize = 20,
                    IsAntialias = true,
                    Color = SKColors.Black,
                    IsStroke = false,
                    TextAlign = SKTextAlign.Center,
                    Typeface = typeface
                };
                canvas.DrawText(user.Username, 270, 430, paint);

                if (text == "")
                    text = warrantDefMsg;

                paint = new SKPaint
                {
                    TextSize = 15,
                    IsAntialias = true,
                    Color = SKColors.Black,
                    IsStroke = false,
                    TextAlign = SKTextAlign.Left,
                    Typeface = typeface
                };

                if (text.Length > 70)
                {
                    var parts = text.SplitLen(70);
                    int la = 0;

                    foreach (var part in parts)
                    {
                        canvas.DrawText(part, 30, 460 + la, paint);
                        la += 17;
                    }
                }
                else
                    canvas.DrawText(text, 30, 460, paint);

                canvas.Flush();
                var resultImage = SKImage.FromBitmap(signatureBitmap);
                var data = resultImage.Encode(SKEncodedImageFormat.Png, 100);
                var outStream = new MemoryStream(data.ToArray());

                DiscordMessageBuilder dmb = new();
                dmb.AddFile("warrant.png", outStream);

                await channel.SendMessageAsync(dmb);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private async void OnlyWithAttachment(MessageCreatedEventArgs e, MessageUpdatedEventArgs ee)
        {
            try
            {
                IEnumerable<DiscordAttachment> atts = null;
                DiscordMessage msg = null;

                if (e != null)
                {
                    if (onlyWithAttachmentChannels.Contains(e.Channel.Id))
                    {
                        atts = e.Message.Attachments;
                        msg = e.Message;
                    }
                }

                if (ee != null)
                {
                    if (onlyWithAttachmentChannels.Contains(ee.Channel.Id))
                    {
                        atts = ee.Message.Attachments;
                        msg = ee.Message;
                    }
                }

                if (atts != null && atts.Count() == 0 && !msg.Content.Contains(onlyWithAttachmentExcept))
                {
                    if (onlyWithAttachmentMsg != "")
                    {
                        await (msg.Author as DiscordMember).SendMessageAsync(onlyWithAttachmentMsg);
                        await (msg.Author as DiscordMember).SendMessageAsync("Here is your message: " + msg.Content);
                    }

                    await msg.DeleteAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static async void SetChannelPermissions(CommandContext ctx)
        {
            try
            {
                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, cultEmote);
                var mid = await ctx.Channel.SendMessageAsync($"{cultEmoteI} *Setting permissions, please wait...*");

                var lEveryoneRoleOfYourServer = ctx.Guild.GetRole(ctx.Guild.Id);

                foreach (var chP in channelsPermissions)
                {
                    List<DiscordOverwriteBuilder> permsBuilder = new();

                    foreach (var member in chP.Users)
                    {
                        foreach (var id in member.IDs)
                        {
                            var mem = await ctx.Guild.GetMemberAsync(id);

                            var pb = new DiscordOverwriteBuilder(mem);
                            pb.Deny(Permissions.All);

                            foreach (var perm in member.Permissions)
                                pb.Allow(ParsePermission(perm));

                            permsBuilder.Add(pb);
                        }
                    }

                    foreach (var role in chP.Roles)
                    {
                        foreach (var id in role.IDs)
                        {
                            var rl = ctx.Guild.GetRole(id);

                            var pb = new DiscordOverwriteBuilder(rl);
                            pb.Deny(Permissions.All);

                            foreach (var perm in role.Permissions)
                                pb.Allow(ParsePermission(perm));

                            permsBuilder.Add(pb);
                        }
                    }

                    Thread.Sleep(1000);

                    foreach (var chn in chP.Channels)
                    {
                        DiscordChannel channel = ctx.Guild.GetChannel(chn);
                        await channel.ModifyAsync(x => x.PermissionOverwrites = permsBuilder);

                        Thread.Sleep(500);
                    }

                    Thread.Sleep(2000);
                }

                await mid.ModifyAsync($"{cultEmoteI} Permissions were set!");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private static DiscordPermissions ParsePermission(string inputStr)
        {
            Permissions prm = Permissions.None;
            if (inputStr == "AccessChannels") prm = Permissions.AccessChannels;
            if (inputStr == "AddReactions") prm = Permissions.AddReactions;
            if (inputStr == "Administrator") prm = Permissions.Administrator;
            if (inputStr == "All") prm = Permissions.All;
            if (inputStr == "AttachFiles") prm = Permissions.AttachFiles;
            if (inputStr == "BanMembers") prm = Permissions.BanMembers;
            if (inputStr == "ChangeNickname") prm = Permissions.ChangeNickname;
            if (inputStr == "CreateInstantInvite") prm = Permissions.CreateInstantInvite;
            if (inputStr == "CreatePrivateThreads") prm = Permissions.CreatePrivateThreads;
            if (inputStr == "CreatePublicThreads") prm = Permissions.CreatePublicThreads;
            if (inputStr == "DeafenMembers") prm = Permissions.DeafenMembers;
            if (inputStr == "EmbedLinks") prm = Permissions.EmbedLinks;
            if (inputStr == "KickMembers") prm = Permissions.KickMembers;
            if (inputStr == "ManageChannels") prm = Permissions.ManageChannels;
            if (inputStr == "ManageEmojis") prm = Permissions.ManageEmojis;
            if (inputStr == "ManageEvents") prm = Permissions.ManageEvents;
            if (inputStr == "ManageGuild") prm = Permissions.ManageGuild;
            if (inputStr == "ManageMessages") prm = Permissions.ManageMessages;
            if (inputStr == "ManageNicknames") prm = Permissions.ManageNicknames;
            if (inputStr == "ManageRoles") prm = Permissions.ManageRoles;
            if (inputStr == "ManageThreads") prm = Permissions.ManageThreads;
            if (inputStr == "ManageWebhooks") prm = Permissions.ManageWebhooks;
            if (inputStr == "MentionEveryone") prm = Permissions.MentionEveryone;
            if (inputStr == "ModerateMembers") prm = Permissions.ModerateMembers;
            if (inputStr == "MoveMembers") prm = Permissions.MoveMembers;
            if (inputStr == "MuteMembers") prm = Permissions.MuteMembers;
            if (inputStr == "None") prm = Permissions.None;
            if (inputStr == "PrioritySpeaker") prm = Permissions.PrioritySpeaker;
            if (inputStr == "ReadMessageHistory") prm = Permissions.ReadMessageHistory;
            if (inputStr == "RequestToSpeak") prm = Permissions.RequestToSpeak;
            if (inputStr == "SendMessages") prm = Permissions.SendMessages;
            if (inputStr == "SendMessagesInThreads") prm = Permissions.SendMessagesInThreads;
            if (inputStr == "SendTtsMessages") prm = Permissions.SendTtsMessages;
            if (inputStr == "Speak") prm = Permissions.Speak;
            if (inputStr == "StartEmbeddedActivities") prm = Permissions.StartEmbeddedActivities;
            if (inputStr == "Stream") prm = Permissions.Stream;
            if (inputStr == "UseApplicationCommands") prm = Permissions.UseApplicationCommands;
            if (inputStr == "UseExternalEmojis") prm = Permissions.UseExternalEmojis;
            if (inputStr == "UseExternalStickers") prm = Permissions.UseExternalStickers;
            //if (inputStr == "UsePrivateThreads") prm = Permissions.UsePrivateThreads;
            //if (inputStr == "UsePublicThreads") prm = Permissions.UsePublicThreads;
            //if (inputStr == "UseSlashCommands") prm = Permissions.UseSlashCommands;
            if (inputStr == "UseVoice") prm = Permissions.UseVoice;
            if (inputStr == "UseVoiceDetection") prm = Permissions.UseVoiceDetection;
            if (inputStr == "ViewAuditLog") prm = Permissions.ViewAuditLog;
            return prm;
        }



        public static DiscordEmbed UserJoinedMsg(DiscordClient client, DiscordMember user, bool welcome)
        {
            if (user.IsBot && welcome) return null;

            var dateSpan = DateTimeSpan.CompareDates(user.CreationTimestamp.DateTime, DateTime.UtcNow);
            string time = dateSpan.ToFormattedString();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} {(welcome ? "New member" : "Member")} of Eden's Gate");
            builder.AddField("Name", user.Mention + " " + user.Username + "#" + user.Discriminator, false);
            builder.AddField("Account age", time, !welcome);
            builder.AddField("Created on", user.CreationTimestamp.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), !welcome);

            if (!welcome)
            {
                dateSpan = DateTimeSpan.CompareDates(user.JoinedAt.DateTime, DateTime.Now);
                time = dateSpan.ToFormattedString();

                builder.AddField("Member for", time, true);
                builder.AddField("Joined at", user.JoinedAt.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), true);

                var boostSince = user.PremiumSince;
                if (boostSince != null)
                    builder.AddField("Booster since", user.PremiumSince?.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), true);

                builder.AddField("User ID", user.Id.ToString(), true);

                string roles = "";
                foreach (DiscordRole discordRole in user.Roles)
                {
                    roles += (roles == "" ? "" : ", ") + discordRole.Name;
                }
                builder.AddField("Roles", roles == "" ? "-" : roles, true);

                int messages = 0;
                if (members.ContainsKey(user.Id))
                    if (members[user.Id].Messages != null)
                        messages = members[user.Id].Messages.Count;

                builder.AddField("Messages last week", messages.ToString(), true);

                int infraction = 0;
                if (infractions.ContainsKey(user.Id))
                    if (infractions[user.Id].ListOfInfractions != null)
                        infraction = infractions[user.Id].ListOfInfractions.Count;

                builder.AddField("Infractions", infraction.ToString(), true);

                DiscordUser duser = client.GetUserAsync(user.Id).Result;
                if (duser.BannerUrl != null && duser.BannerUrl != "")
                    builder.WithImageUrl(duser.BannerUrl);
            }

            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithColor(DiscordColor.Green);
            return builder.Build();
            //await channel.SendMessageAsync(welcome ? "My Children, new member came to us." : "", builder.Build());
        }

        public static DiscordEmbed UserAvatar(BaseDiscordClient client, DiscordMember user)
        {
            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Avatar of {user.Username}");
            builder.WithImageUrl(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithColor(DiscordColor.Green);
            return builder.Build();
        }

        public static async Task SendDM(DiscordMember user, DiscordChannel rules, DiscordChannel roles)
        {
            await user.SendMessageAsync($"Welcome to {Formatter.Bold("Far Cry Modding")} Discord server! Have a great time here \uD83D\uDE09{Environment.NewLine}{Environment.NewLine}Head over {rules.Mention} for how to behave on the server.{Environment.NewLine}Take a look to {roles.Mention} to assign a role with a faction from Far Cry games you like and show it to other members.{Environment.NewLine}Oh, and don't forget to invite your friends to the server as well! https://discord.gg/fTtgQezapG");
        }

        public static async Task Help(BaseDiscordClient client, DiscordUser user, DiscordChannel channel)
        {
            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Help");
            builder.WithDescription("List of available commands of Joseph Seed bot.");
            builder.AddField("Convert values to BinHex", $"Syntax: {Formatter.InlineCode("!binhex <type> <value>") + Environment.NewLine}Example: {Formatter.InlineCode("!binhex Int32 1300")}", false);
            builder.AddField("Convert values to readable", $"Syntax: {Formatter.InlineCode("!readable <type> <value>") + Environment.NewLine}Example: {Formatter.InlineCode("!readable Int32 14050000")}", false);
            builder.AddField("Create CRC of a value", $"Syntax: {Formatter.InlineCode("!crc <32 or 64> <value>") + Environment.NewLine}Example: {Formatter.InlineCode("!crc 32 example_value")}", false);
            builder.AddField("Swap BinHex string endianness", $"Syntax: {Formatter.InlineCode("!swap <value>") + Environment.NewLine}Example: {Formatter.InlineCode("!swap 14050000")}", false);
            builder.AddField("Lookup for a value of a hash", $"Syntax: {Formatter.InlineCode("!lookup <string or file or file5> <value>") + Environment.NewLine}Example: {Formatter.InlineCode("!lookup string C6F72FC2")}", false);
            builder.AddField("Find sector ID from position", $"Syntax: {Formatter.InlineCode("!sector <vector 2D position>") + Environment.NewLine}Example: {Formatter.InlineCode("!sector -1300,-800")}", false);
            builder.AddField("Make text lowercase", $"Syntax: {Formatter.InlineCode("!lower <text>") + Environment.NewLine}Example: {Formatter.InlineCode("!lower ABCdef")}", false);
            builder.AddField("Convert color from RGBA to Vector4 or HTML HEX and vice versa", $"Syntax: {Formatter.InlineCode("!color <type> <color>") + Environment.NewLine}Example: {Formatter.InlineCode("!color rgba 0.5,0.5,0.5,1")}{Environment.NewLine}{Formatter.InlineCode("!color vec4 120,120,120,255")}{Environment.NewLine}{Formatter.InlineCode("!color hex 120,120,120,255")}", false);
            builder.AddField("Info about user", $"Syntax: {Formatter.InlineCode("!user <name or ID>") + Environment.NewLine}Example: {Formatter.InlineCode("!user ArmanIII")}", false);
            builder.AddField("User's avatar", $"Syntax: {Formatter.InlineCode("!avatar <name or ID>") + Environment.NewLine}Example: {Formatter.InlineCode("!avatar ArmanIII")}", false);
            builder.AddField("How long the bot is running", $"Syntax: {Formatter.InlineCode("!runs <bot type>") + Environment.NewLine}Example: {Formatter.InlineCode("!runs 1")}", false);
            builder.AddField("Server info", $"Syntax: {Formatter.InlineCode("!serverinfo")}", false);
            builder.AddField("Bot version", $"Syntax: {Formatter.InlineCode("!version <bot type>") + Environment.NewLine}Example: {Formatter.InlineCode("!version 1")}", false);
            builder.AddField("Starboard info", $"Syntax: {Formatter.InlineCode("!starboard")} or {Formatter.InlineCode("!starboard <name or ID>")}" + Environment.NewLine + $"Example: {Formatter.InlineCode("!starboard ArmanIII")}", false);
            builder.AddField("Rotation converting help", $"Syntax: {Formatter.InlineCode("!helprot")}", false);
            builder.AddField("List of <type>", "UInt8, Int8, UInt16, Int16, UInt32, Int32, UInt64, Int64, Float32, Float64, Vector2, Vector3, Vector4, String, Enum, Hash32, Hash64, Id32, Id64, ComputeHash32, ComputeHash64", false);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithColor(DiscordColor.Green);
            await channel.SendMessageAsync("", builder.Build());
        }

        public static async Task HelpRotation(BaseDiscordClient client, DiscordUser user, DiscordChannel channel)
        {
            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Rotation converting");
            builder.WithDescription("List of available rotation commands.");

            builder.AddField("From axis to quaternion", $"Syntax: {Formatter.InlineCode("!rotation axis2quat <source> <type>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation axis2quat -4,-10,150 deg")}", false);
            builder.AddField("From quaternion to axis", $"Syntax: {Formatter.InlineCode("!rotation quat2axis <source> <type>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation quat2axis -0.02571,-0.06428,0.96431,0.25556 deg")}", false);

            builder.AddField("From axis to euler", $"Syntax: {Formatter.InlineCode("!rotation axis2euler <source> <in type> <order> <out type>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation axis2euler -4,-10,150 deg XYZ deg")}", false);
            builder.AddField("From euler to axis", $"Syntax: {Formatter.InlineCode("!rotation euler2axis <source> <in type> <order> <out type>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation euler2axis 6.38570,-4.72958,150.57727 deg XYZ deg")}", false);

            builder.AddField("From euler to quaternion", $"Syntax: {Formatter.InlineCode("!rotation euler2quat <source> <type> <order>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation euler2quat 6.38570,-4.72958,150.57727 deg XYZ")}", false);
            builder.AddField("From quaternion to euler", $"Syntax: {Formatter.InlineCode("!rotation quat2euler <source> <type> <order>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation quat2euler -0.02571,-0.06428,0.96431,0.25556 deg XYZ")}", false);

            builder.AddField("Convert radians to degrees", $"Syntax: {Formatter.InlineCode("!rotation rad2deg <source>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation rad2deg 1.745329")}", false);
            builder.AddField("Convert degrees to radians", $"Syntax: {Formatter.InlineCode("!rotation deg2rad <source>") + Environment.NewLine}Example: {Formatter.InlineCode("!rotation deg2rad 100")}", false);

            builder.AddField("The <source>", "Source data of rotation.", false);
            builder.AddField("The <type>", "It can be deg or rad, defines type of input or output.", false);
            builder.AddField("The <order>", "Order of euler rotation. Possible orders are " + string.Join(", ", RotationConverting.EulerOrder), false);

            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithColor(DiscordColor.Green);
            await channel.SendMessageAsync("", builder.Build());
        }

        public static async Task DailyText(BaseDiscordClient client, DiscordChannel channel)
        {
            if (dailyTextDate == "")
                return;

            DateTime dt = DateTime.Parse(dailyTextDate);

            if (dt.Ticks > DateTime.UtcNow.Ticks)
                return;

            int daysSt = (DateTime.UtcNow - dt).Days;
            int selPg = daysSt % dailyTextSpace;
            int selSr = daysSt % dailyTextSpace;

            string pilgrimageTitle = "";
            string pilgrimageDesc = "";
            string sermonDesc = "";

            if (selPg == 0) { pilgrimageTitle = "The Call"; pilgrimageDesc = "Joseph Seed hears the Voice. It calls on him to become a leader to give hope to wayward souls."; }
            if (selPg == 1) { pilgrimageTitle = "The Cleansing"; pilgrimageDesc = "Joseph Seed affirms his obedience to the Voice by cleansing himself with his own two hands, becoming born again."; }
            if (selPg == 2) { pilgrimageTitle = "The Father"; pilgrimageDesc = "Joseph Seed's message reaches the ears of his first true followers. They soon begin to call him their Father because of his great wisdom and guidance."; }
            if (selPg == 3) { pilgrimageTitle = "The Revelation"; pilgrimageDesc = "The Voice reveals the coming Collapse, and the true purpose of Joseph's ministry: to save our souls from destruction and guide them to Eden's Gate."; }
            if (selPg == 4) { pilgrimageTitle = "The Family"; pilgrimageDesc = "Joseph Seed collects his blood family--John, Jacob, and Faith. He anoints them as his Heralds so that they may help guide the growing family of believers."; }
            if (selPg == 5) { pilgrimageTitle = "The Snakes"; pilgrimageDesc = "Joseph Seed is forced to defend his family from traitors and the unbelievers they bring to Eden's Gate."; }
            if (selPg == 6) { pilgrimageTitle = "The Homecoming"; pilgrimageDesc = "The Voice guides the Father to bring his disciples to Hope, the place destined to be our New Garden after the Collapse."; }
            if (selPg == 7) { pilgrimageTitle = "The Message"; pilgrimageDesc = "The Father and his Heralds begin to share their message with the people of Hope, offering them salvation from the Collapse."; }
            if (selPg == 8) { pilgrimageTitle = "The Sacrament"; pilgrimageDesc = "The Bliss is gifted to disciples who are too full of fear and doubt, elevating them to Angels who can better help prepare for the Collapse."; }
            if (selPg == 9) { pilgrimageTitle = "The Threshold"; pilgrimageDesc = "The Father prophesies that the coming of a White Horse is the signal that the Collapse is near."; }
            if (selPg == 10) { pilgrimageTitle = "The Reaping"; pilgrimageDesc = "Chaos swallows the Garden as the First Seal is broken. The heretics fight against the Family as we collect our final harvest of souls and material goods."; }
            if (selPg == 11) { pilgrimageTitle = "The Collapse"; pilgrimageDesc = "The Seals are opened and fire cleanses the Earth. In the Gates, our Family waits."; }
            if (selPg == 12) { pilgrimageTitle = "The Garden"; pilgrimageDesc = "After seven years, the Gates are opened to a changed world and the Father's Chosen inherit our New Garden."; }

            if (selSr == 0) sermonDesc = "Bless the name of those who have dealt you blows. Be grateful to those who have caused you harm. For it is these sufferings that have led you to me.";
            if (selSr == 1) sermonDesc = "He who ignores the low flight of the bird, the darkening skies, and the taste of iron in the blowing wind deserves the thunder and lightning that will rain down upon him.";
            if (selSr == 2) sermonDesc = "They quote prophets who were born slaves. They sing the praises of saviours born of the people. But in their arrogance, they will never understand that the messenger is not of their caste.";
            if (selSr == 3) sermonDesc = "They may be united by blood or joined by fortune, but they cannot claim to be family. For the only legitimate family, the only one spared from evil, is the family of those who serve the Father.";
            if (selSr == 4) sermonDesc = "They command you not to kill, not to steal. Do you think they are doing it to save your soul? No. They could not care less about your soul or your life. Killing, stealing - they just want to be the only ones allowed to do those things.";
            if (selSr == 5) sermonDesc = "Do not be afraid to punish those who bar your path to the original paradise. Worry not about the justice of mankind. For theirs is the justice of the guilty and the dead.";
            if (selSr == 6) sermonDesc = "Forget everything you know, for everything you know will be destroyed.";
            if (selSr == 7) sermonDesc = "They judged you for your manners and they mocked your burns. Soon they will have no manners, for they will be nothing but burns.";
            if (selSr == 8) sermonDesc = "Let us thank the Father who was chosen by the Voice, the brother who protects us from evil, and the brother who listens to our heart.";
            if (selSr == 9) sermonDesc = "We have left behind only illusions, families that were not our families in a world that was not our world. May that theatre of shadows burn.";
            if (selSr == 10) sermonDesc = "Those who open their eyes will see, those who listen will hear, those whose hearts are pure will join us.";
            if (selSr == 11) sermonDesc = "We will build our fortress and it will be impregnable. Nothing will be able to shake loose the stones cemented in place by our faith.";
            if (selSr == 12) sermonDesc = "We are a family and Joseph is our Father. Together we will walk to the gates of Heaven.";
            if (selSr == 13) sermonDesc = "Praise the heavens for giving us our brother John, who hears our confessions, our sister Faith, who soothes us, our brother Jacob, who protects us, and our Father Joseph, whose love is unending.";

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, cultEmote);

            if (pilgrimageTitle != "" || sermonDesc != "")
            {
                DiscordMessageBuilder dmb = new();
                dmb.Content = "My Children, let's remind Eden's Gate.";

                if (pilgrimageTitle != "")
                {
                    DiscordEmbedBuilder builder = new();
                    builder.WithTitle($"{cultEmoteI} {pilgrimageTitle}");
                    builder.WithDescription(pilgrimageDesc);
                    builder.WithThumbnail($"attachment://{Path.GetFileName("a_pilgrimage.jpg")}");
                    builder.WithColor(new DiscordColor(70, 155, 70));
                    builder.WithFooter($"The Pilgrimage • Station {selPg + 1} of 13");

                    dmb.AddFile("a_pilgrimage.jpg", File.Open(m_Path + @"/a_pilgrimage.jpg", FileMode.Open));
                    dmb.AddEmbed(builder.Build());
                }

                if (sermonDesc != "")
                {
                    DiscordEmbedBuilder builder = new();
                    builder.WithTitle($"{cultEmoteI} Sermon from the Project at Eden's Gate");
                    builder.WithDescription(sermonDesc);
                    builder.WithThumbnail($"attachment://{Path.GetFileName("a_sermon.png")}");
                    builder.WithColor(new DiscordColor(220, 220, 220));
                    builder.WithFooter($"Project at Eden's Gate • Sermon {selSr + 1} of 14");

                    dmb.AddFile("a_sermon.png", File.Open(m_Path + @"/a_sermon.png", FileMode.Open));
                    dmb.AddEmbed(builder.Build());
                }

                await channel.SendMessageAsync(dmb);
            }
        }

        public static async Task ServerInfo(BaseDiscordClient client, DiscordChannel channel, DiscordGuild guild)
        {
            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, cultEmote);

            string boostTierCnt = "";
            if (guild.PremiumTier == PremiumTier.None) boostTierCnt = "0";
            if (guild.PremiumTier == PremiumTier.Tier_1) boostTierCnt = "1";
            if (guild.PremiumTier == PremiumTier.Tier_2) boostTierCnt = "2";
            if (guild.PremiumTier == PremiumTier.Tier_3) boostTierCnt = "3";

            string verLevel = "";
            if (guild.VerificationLevel == VerificationLevel.None) verLevel = "None - Anyone can join and chat right away.";
            if (guild.VerificationLevel == VerificationLevel.Low) verLevel = "Low - Users are required to have a verified email attached to their account in order to be able to chat.";
            if (guild.VerificationLevel == VerificationLevel.Medium) verLevel = "Medium - Users are required to have a verified email attached to their account, and account age need to be at least 5 minutes in order to be able to chat.";
            if (guild.VerificationLevel == VerificationLevel.High) verLevel = "High - Users are required to have a verified email attached to their account, account age need to be at least 5 minutes, and they need to be in the server for at least 10 minutes in order to be able to chat.";
            if (guild.VerificationLevel == VerificationLevel.Highest) verLevel = "Highest - Users are required to have a verified phone number attached to their account.";

            var dateSpan = DateTimeSpan.CompareDates(guild.CreationTimestamp.DateTime, DateTime.Now);
            string time = dateSpan.ToFormattedString();

            var members = await guild.GetAllMembersAsync().ToListAsync();

            int boosters = members.Where(u => u.Roles.Any(r => r.Id == boostRole)).Count();

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} {guild.Name}");
            builder.AddField("Description", guild.Description, false);
            builder.AddField("Verification Level", verLevel, false);
            builder.AddField("Members", guild.MemberCount.ToString(), true);
            builder.AddField("Created on", guild.CreationTimestamp.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), true);
            builder.AddField("Server age", time, true);
            builder.AddField("Roles", guild.Roles.Count.ToString(), true);
            builder.AddField("Emojis", guild.Emojis.Count.ToString(), true);
            builder.AddField("Stickers", guild.Stickers.Count.ToString(), true);
            builder.AddField("Channels", guild.Channels.Count.ToString(), true);
            builder.AddField("Boosters count", boosters.ToString(), true);
            builder.AddField("Premium tier", $"{boostTierCnt} ({guild.PremiumSubscriptionCount} boosts)", true);
            builder.AddField("Rules", guild.RulesChannel.Mention, true);
            builder.WithFooter($"Guild ID: {guild.Id}");
            builder.WithThumbnail(guild.IconUrl);
            builder.WithImageUrl($"attachment://{Path.GetFileName("a_server.jpg")}");
            builder.WithColor(DiscordColor.Green);

            DiscordMessageBuilder dmb = new();
            dmb.AddFile("a_server.jpg", File.Open(m_Path + @"/a_server.jpg", FileMode.Open));
            dmb.AddEmbed(builder.Build());
            await channel.SendMessageAsync(dmb);
        }

        public static async Task<DiscordEmbed> ShowStarboardAsync(DiscordGuild guild, DiscordUser user)
        {
            DiscordEmbedBuilder builder = new();
            builder.WithFooter("Starboarding since");
            builder.WithTimestamp(DateTime.Parse(starboardSince));

            if (user == null)
            {
                builder.WithTitle($"Leaderboard");
                builder.WithThumbnail("https://i.ibb.co/CQvbvDq/trophy-1f3c6.png");
                builder.WithColor(DiscordColor.Gold);

                Dictionary<ulong, int> authors = new();
                Dictionary<ulong, int> authorsRecv = new();
                Dictionary<ulong, int> messages = new();
                Dictionary<ulong, ulong> channels = new();
                Dictionary<ulong, int> usersReacted = new();
                int allReacts = 0;

                foreach (KeyValuePair<ulong, Starboard> sd in starboardData)
                {
                    if (authors.ContainsKey(sd.Value.AuthorID))
                        authors[sd.Value.AuthorID]++;
                    else
                        authors.Add(sd.Value.AuthorID, 1);

                    if (authorsRecv.ContainsKey(sd.Value.AuthorID))
                        authorsRecv[sd.Value.AuthorID] += sd.Value.ReactsCount;
                    else
                        authorsRecv.Add(sd.Value.AuthorID, sd.Value.ReactsCount);

                    messages.Add(sd.Key, sd.Value.ReactsCount);
                    channels.Add(sd.Key, sd.Value.ChannelID);

                    foreach (ulong userReacted in sd.Value.UsersReacted)
                        if (usersReacted.ContainsKey(userReacted))
                            usersReacted[userReacted]++;
                        else
                            usersReacted.Add(userReacted, 1);

                    allReacts += sd.Value.ReactsCount;
                }

                var sortedAuthors = from entry in authors orderby entry.Value descending select entry;
                var sortedMessages = from entry in messages orderby entry.Value descending select entry;
                var sortedUsersReacted = from entry in usersReacted orderby entry.Value descending select entry;

                int numAuthors = authors.Count;
                if (authors.Count > 10)
                    numAuthors = 10;

                int numMessages = messages.Count;
                if (messages.Count > 3)
                    numMessages = 3;

                int numUsersReacted = usersReacted.Count;
                if (usersReacted.Count > 3)
                    numUsersReacted = 3;

                string descMessages = "";
                for (int i = 0; i < numMessages; i++)
                {
                    string url = $"https://discord.com/channels/{guild.Id}/{channels[sortedMessages.ElementAt(i).Key]}/{sortedMessages.ElementAt(i).Key}";
                    descMessages += $"{Formatter.Bold($"#{i + 1}")} {Formatter.MaskedUrl(sortedMessages.ElementAt(i).Key.ToString(), new(url))} ({Formatter.Bold(sortedMessages.ElementAt(i).Value.ToString())} reactions){Environment.NewLine}";
                }
                builder.AddField("Top messages", descMessages);

                string descAuthors = "";
                for (int i = 0; i < numAuthors; i++)
                {
                    descAuthors += $"{Formatter.Bold($"#{i + 1}")} ";

                    try
                    {
                        DiscordMember member = await guild.GetMemberAsync(sortedAuthors.ElementAt(i).Key);
                        descAuthors += $"{member.Mention} {member.Username}#{member.Discriminator}";
                    }
                    catch (Exception)
                    {
                        descAuthors += $"{sortedAuthors.ElementAt(i).Key}";
                    }

                    descAuthors += $" ({Formatter.Bold(sortedAuthors.ElementAt(i).Value.ToString())} posts, has {Formatter.Bold(authorsRecv[sortedAuthors.ElementAt(i).Key].ToString())} reacts){Environment.NewLine}";
                }
                builder.AddField("Top members", descAuthors);

                string descUsersReacted = "";
                for (int i = 0; i < numUsersReacted; i++)
                {
                    descUsersReacted += $"{Formatter.Bold($"#{i + 1}")} ";

                    try
                    {
                        DiscordMember member = await guild.GetMemberAsync(sortedUsersReacted.ElementAt(i).Key);
                        descUsersReacted += $"{member.Mention} {member.Username}#{member.Discriminator}";
                    }
                    catch (Exception)
                    {
                        descAuthors += $"{sortedUsersReacted.ElementAt(i).Key}";
                    }

                    descUsersReacted += $" ({Formatter.Bold(sortedUsersReacted.ElementAt(i).Value.ToString())} reacts given){Environment.NewLine}";
                }
                builder.AddField("Top givers", descUsersReacted);

                builder.WithDescription($"There are {Formatter.Bold(starboardData.Count().ToString())} starboarded messages with {Formatter.Bold(allReacts.ToString())} reactions.");
            }
            else
            {
                IEnumerable<Starboard> memberElms = starboardData.Values.Where(s => s.AuthorID == user.Id);
                int cnt = memberElms.Count();

                builder.WithTitle($"{user.Username}#{user.Discriminator}");
                builder.WithThumbnail(user.AvatarUrl);
                builder.WithColor(DiscordColor.Gold);
                builder.WithDescription($"User has {Formatter.Bold(cnt.ToString())} starboarded posts!");
            }

            return builder.Build();
        }

        public static async Task<DiscordEmbed> ShowTopTalkersAsync(DiscordGuild guild)
        {
            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"Top talkers");
            builder.WithColor(DiscordColor.Gold);
            builder.WithFooter("Counting since");
            builder.WithTimestamp(DateTime.Parse(topTalkersSince));

            long lastWeekTicks = DateTime.Now.Ticks - TimeSpan.FromDays(7).Ticks;

            Dictionary<ulong, int> membersWeek = new();
            Dictionary<ulong, int> membersAll = new();
            int allMessages = 0;
            int allUsers = 0;

            foreach (KeyValuePair<ulong, Member> sd in members)
            {
                foreach (KeyValuePair<ulong, long> message in sd.Value.Messages)
                {
                    if (message.Value > lastWeekTicks)
                    {
                        if (membersWeek.ContainsKey(sd.Key))
                            membersWeek[sd.Key]++;
                        else
                            membersWeek.Add(sd.Key, 1);
                    }
                }

                if (membersAll.ContainsKey(sd.Key))
                    membersAll[sd.Key] += sd.Value.AllMessages;
                else
                    membersAll.Add(sd.Key, sd.Value.AllMessages);

                allMessages += sd.Value.AllMessages;
                allUsers++;
            }

            var sortedMembersWeek = from entry in membersWeek orderby entry.Value descending select entry;
            var sortedMembersAll = from entry in membersAll orderby entry.Value descending select entry;

            int numMembersWeek = membersWeek.Count;
            if (membersWeek.Count > 5)
                numMembersWeek = 5;

            int numMembersAll = membersAll.Count;
            if (membersAll.Count > 5)
                numMembersAll = 5;

            string descMembersWeek = "";
            for (int i = 0; i < numMembersWeek; i++)
            {
                descMembersWeek += $"{Formatter.Bold($"#{i + 1}")} ";

                try
                {
                    DiscordMember member = await guild.GetMemberAsync(sortedMembersWeek.ElementAt(i).Key);
                    descMembersWeek += $"{member.Mention} {member.Username}#{member.Discriminator}";
                }
                catch (Exception)
                {
                    descMembersWeek += $"{sortedMembersWeek.ElementAt(i).Key}";
                }

                descMembersWeek += $" ({Formatter.Bold(sortedMembersWeek.ElementAt(i).Value.ToString())} messages){Environment.NewLine}";
            }
            builder.AddField("Top talkers last week", descMembersWeek);

            string descMembersAll = "";
            for (int i = 0; i < numMembersAll; i++)
            {
                descMembersAll += $"{Formatter.Bold($"#{i + 1}")} ";

                try
                {
                    DiscordMember member = await guild.GetMemberAsync(sortedMembersAll.ElementAt(i).Key);
                    descMembersAll += $"{member.Mention} {member.Username}#{member.Discriminator}";
                }
                catch (Exception)
                {
                    descMembersWeek += $"{sortedMembersAll.ElementAt(i).Key}";
                }

                descMembersAll += $" ({Formatter.Bold(sortedMembersAll.ElementAt(i).Value.ToString())} messages){Environment.NewLine}";
            }
            builder.AddField("Top talkers all time", descMembersAll);

            builder.WithDescription($"There are members who sent the most messages last week and members who sent the most messages since counting.{Environment.NewLine}There are {Formatter.Bold(allMessages.ToString())} messages from {Formatter.Bold(allUsers.ToString())} members.");
            return builder.Build();
        }
    }

    public class SupportCommandsClass
    {
        public static string ConvertingSector(DiscordClient client, string position)
        {
            string[] readedSplit = position.Split(',');

            if (readedSplit.Length != 2)
            {
                return $"\u2757 Bad usage.";
            }

            double sourceX = double.Parse(readedSplit[0], CultureInfo.InvariantCulture);
            double sourceY = double.Parse(readedSplit[1], CultureInfo.InvariantCulture);

            if (sourceX < -5120.0)
            {
                return $"\u2757 X position is out of bounds of terrain. It must be higher than -5120.";
            }
            if (sourceY < -5120.0)
            {
                return $"\u2757 Y position is out of bounds of terrain. It must be higher than -5120.";
            }
            if (sourceX > 5119.9)
            {
                return $"\u2757 X position is out of bounds of terrain. It must be lower than 5120.";
            }
            if (sourceY > 5119.9)
            {
                return $"\u2757 Y position is out of bounds of terrain. It must be lower than 5120.";
            }

            double tmpX = sourceX + 5120.0;
            double tmpY = sourceY + 5120.0;

            tmpX /= 64.0;
            tmpY /= 64.0;

            int sectX = (int)Math.Floor(tmpX);
            int sectY = (int)Math.Floor(tmpY);

            int mainSectChar = (int)Math.Floor(sectY / 16.0);
            int mainSectNum = (int)Math.Floor(sectX / 16.0);

            int sectID = (sectY * 160) + sectX;

            char[] sectChar = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J' };

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
            return $"{cultEmoteI} Position {Formatter.Bold(position)} is located in sector {Formatter.Bold(sectChar[mainSectChar] + mainSectNum.ToString())}, world sector ID {Formatter.Bold(sectID.ToString())} and its coordinates {Formatter.Bold($"X{sectX}Y{sectY}")}.";

        }

        public static string ConvertingCRC(DiscordClient client, string message, int type)
        {
            string outputDEC;
            string outputHEX;
            string outputBinHEX;

            message = message.Replace("`", "");

            if (type == 32)
            {
                outputDEC = CRC32.Hash(message).ToString();
                byte[] bytes = BitConverter.GetBytes(CRC32.Hash(message));
                outputHEX = bytes.Reverse().ToArray().ByteArrayToHexViaLookup32();
                outputBinHEX = bytes.ByteArrayToHexViaLookup32();
            }
            else if (type == 64)
            {
                outputDEC = CRC64.Hash(message).ToString();
                byte[] bytes = BitConverter.GetBytes(CRC64.Hash(message));
                outputHEX = bytes.Reverse().ToArray().ByteArrayToHexViaLookup32();
                outputBinHEX = bytes.ByteArrayToHexViaLookup32();
            }
            else
            {
                return $"\u2757 Bad usage.";
            }

            string warn = "";
            //if (message != message.ToLower())
            //    warn = $"{Environment.NewLine}{Format.Italics("NOTE: Filepath must be lowercase otherwise it will not work.")}";

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
            return $"{cultEmoteI} CRC{type} value of {Formatter.InlineCode(message)} is in DEC {Formatter.Bold(outputDEC)}, in HEX {Formatter.Bold(outputHEX)} and in BinHex {Formatter.Bold(outputBinHEX)}{warn}";
        }

        public static string ConvertingReadable(DiscordClient client, string value, string type)
        {
            try
            {
                string output = "";

                value = value.Replace("`", "");

                byte[] bts = value.StringToByteArray();

                if (type == "UInt16") output = BitConverter.ToUInt16(bts, 0).ToString();
                else if (type == "Int16") output = BitConverter.ToInt16(bts, 0).ToString();
                else if (type == "UInt32") output = BitConverter.ToUInt32(bts, 0).ToString();
                else if (type == "Int32") output = BitConverter.ToInt32(bts, 0).ToString();
                else if (type == "UInt64") output = BitConverter.ToUInt64(bts, 0).ToString();
                else if (type == "Int64") output = BitConverter.ToInt64(bts, 0).ToString();
                else if (type == "UInt8") output = bts[0].ToString();
                else if (type == "Int8") output = ((sbyte)bts[0]).ToString();

                else if (type == "Float32") output = BitConverter.ToSingle(bts, 0).ToString();
                else if (type == "Float64") output = BitConverter.ToDouble(bts, 0).ToString();

                else if (type == "Vector2")
                {
                    float X = BitConverter.ToSingle(bts, 0);
                    float Y = BitConverter.ToSingle(bts, 4);

                    output = X + "," + Y;
                }
                else if (type == "Vector3")
                {
                    float X = BitConverter.ToSingle(bts, 0);
                    float Y = BitConverter.ToSingle(bts, 4);
                    float Z = BitConverter.ToSingle(bts, 8);

                    output = X + "," + Y + "," + Z;
                }
                else if (type == "Vector4")
                {
                    float X = BitConverter.ToSingle(bts, 0);
                    float Y = BitConverter.ToSingle(bts, 4);
                    float Z = BitConverter.ToSingle(bts, 8);
                    float W = BitConverter.ToSingle(bts, 12);

                    output = X + "," + Y + "," + Z + "," + W;
                }

                else if (type == "String") output = Encoding.UTF8.GetString(bts, 0, bts.Length);

                else if (type == "Enum") output = BitConverter.ToInt32(bts, 0).ToString();

                else if (type == "Hash32") output = BitConverter.ToUInt32(bts, 0).ToString();
                else if (type == "Hash64") output = BitConverter.ToUInt64(bts, 0).ToString();

                else if (type == "Id32") output = BitConverter.ToUInt32(bts, 0).ToString();
                else if (type == "Id64") output = BitConverter.ToUInt64(bts, 0).ToString();

                else throw new Exception();

                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
                return $"{cultEmoteI} Converted value of BinHex {Formatter.InlineCode(value)} is {Formatter.Bold(output)}";
            }
            catch (Exception)
            {
                return $"\u2757 Bad usage.";
            }
        }

        public static string ConvertingBinHex(DiscordClient client, string value, string type)
        {
            try
            {
                string output = "";

                value = value.Replace("`", "");

                if (type == "UInt16") output = BitConverter.GetBytes(ushort.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "Int16") output = BitConverter.GetBytes(short.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "UInt32") output = BitConverter.GetBytes(uint.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "Int32") output = BitConverter.GetBytes(int.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "UInt64") output = BitConverter.GetBytes(ulong.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "Int64") output = BitConverter.GetBytes(long.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "UInt8") output = (new byte[] { byte.Parse(value) }).ByteArrayToHexViaLookup32();
                else if (type == "Int8") output = ((byte[])(Array)(new sbyte[] { sbyte.Parse(value) })).ByteArrayToHexViaLookup32();

                else if (type == "Float32") output = BitConverter.GetBytes(float.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "Float64") output = BitConverter.GetBytes(double.Parse(value)).ByteArrayToHexViaLookup32();

                else if (type == "Vector2")
                {
                    var parts = value.Split(',');
                    output = BitConverter.GetBytes(float.Parse(parts[0])).ByteArrayToHexViaLookup32();
                    output += BitConverter.GetBytes(float.Parse(parts[1])).ByteArrayToHexViaLookup32();
                }
                else if (type == "Vector3")
                {
                    var parts = value.Split(',');
                    output = BitConverter.GetBytes(float.Parse(parts[0])).ByteArrayToHexViaLookup32();
                    output += BitConverter.GetBytes(float.Parse(parts[1])).ByteArrayToHexViaLookup32();
                    output += BitConverter.GetBytes(float.Parse(parts[2])).ByteArrayToHexViaLookup32();
                }
                else if (type == "Vector4")
                {
                    var parts = value.Split(',');
                    output = BitConverter.GetBytes(float.Parse(parts[0])).ByteArrayToHexViaLookup32();
                    output += BitConverter.GetBytes(float.Parse(parts[1])).ByteArrayToHexViaLookup32();
                    output += BitConverter.GetBytes(float.Parse(parts[2])).ByteArrayToHexViaLookup32();
                    output += BitConverter.GetBytes(float.Parse(parts[3])).ByteArrayToHexViaLookup32();
                }

                else if (type == "String")
                {
                    var data = Encoding.UTF8.GetBytes(value);
                    Array.Resize(ref data, data.Length + 1);
                    output = data.ByteArrayToHexViaLookup32();
                }

                else if (type == "Enum") output = BitConverter.GetBytes(int.Parse(value)).ByteArrayToHexViaLookup32();

                else if (type == "Hash32") output = BitConverter.GetBytes(uint.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "Hash64") output = BitConverter.GetBytes(ulong.Parse(value)).ByteArrayToHexViaLookup32();

                else if (type == "Id32") output = BitConverter.GetBytes(uint.Parse(value)).ByteArrayToHexViaLookup32();
                else if (type == "Id64") output = BitConverter.GetBytes(ulong.Parse(value)).ByteArrayToHexViaLookup32();

                else if (type == "ComputeHash32") output = BitConverter.GetBytes(CRC32.Hash(value)).ByteArrayToHexViaLookup32();
                else if (type == "ComputeHash64") output = BitConverter.GetBytes(CRC64.Hash(value)).ByteArrayToHexViaLookup32();

                else throw new Exception();

                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
                return $"{cultEmoteI} Converted value of {Formatter.InlineCode(value)} is in BinHex {Formatter.Bold(output)}";
            }
            catch (Exception)
            {
                return $"\u2757 Bad usage.";
            }
        }

        public static string ConvertingLookup(DiscordClient client, DiscordMessage message, string type, string hash)
        {
            string ret = "";

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);

            Task cont = new(() =>
            {
                try
                {
                    string hashType = "";
                    string output = "";

                    if (type == "string" || type == "file5")
                    {
                        uint hashDec = 0, hashDecRev = 0;
                        bool isDec = uint.TryParse(hash, out hashDec);

                        if (!isDec)
                        {
                            byte[] hashByte = hash.StringToByteArray();
                            byte[] hashByteRev = hashByte.Reverse().ToArray();
                            hashDec = BitConverter.ToUInt32(hashByte, 0);
                            hashDecRev = BitConverter.ToUInt32(hashByteRev, 0);
                        }

                        string line;
                        StreamReader file = new(Program.m_Path + @"/" + (type == "string" ? "FCBConverterStrings" : "FCBConverterFileNames_5") + ".list");
                        while ((line = file.ReadLine()) != null && output == "")
                        {
                            uint a = CRC32.Hash(line);

                            if (a == hashDec && !isDec)
                            {
                                hashType = "BinHex CRC32";
                                output = line;
                            }
                            else if (a == hashDec && isDec)
                            {
                                hashType = "DEC CRC32";
                                output = line;
                            }
                            else if (a == hashDecRev)
                            {
                                hashType = "HEX CRC32";
                                output = line;
                            }
                        }
                        file.Close();
                    }

                    if (type == "file")
                    {
                        ulong hashDec = 0, hashDecRev = 0;
                        bool isDec = ulong.TryParse(hash, out hashDec);

                        if (!isDec)
                        {
                            byte[] hashByte = hash.StringToByteArray();
                            byte[] hashByteRev = hashByte.Reverse().ToArray();
                            hashDec = BitConverter.ToUInt64(hashByte, 0);
                            hashDecRev = BitConverter.ToUInt64(hashByteRev, 0);
                        }

                        string line;
                        StreamReader file = new(Program.m_Path + @"/FCBConverterFileNames.list");
                        while ((line = file.ReadLine()) != null && output == "")
                        {
                            ulong a = CRC64.Hash(line);

                            if (a == hashDec && !isDec)
                            {
                                hashType = "BinHex CRC64";
                                output = line;
                            }
                            else if (a == hashDec && isDec)
                            {
                                hashType = "DEC CRC64";
                                output = line;
                            }
                            else if (a == hashDecRev)
                            {
                                hashType = "HEX CRC64";
                                output = line;
                            }
                        }
                        file.Close();
                    }

                    if (output == "")
                        ret = $"{cultEmoteI} For {hashType} {Formatter.InlineCode(hash)} there isn't any known string or filename.";
                    else
                        ret = $"{cultEmoteI} {Formatter.InlineCode(hash)} is {hashType} for {Formatter.InlineCode(output)}";
                }
                catch (Exception)
                {
                    ret = $"\u2757 Bad usage.";
                }

                if (message != null) message.ModifyAsync(ret);
            });

            cont.Start();

            if (message == null)
            {
                cont.Wait();
                return ret;
            }

            return "";
        }

        public static string ConvertingSwap(DiscordClient client, string hex)
        {
            try
            {
                byte[] bytes = hex.StringToByteArray();

                bytes = bytes.Reverse().ToArray();

                string output = bytes.ByteArrayToHexViaLookup32();

                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
                return $"{cultEmoteI} Reversed HEX string is {Formatter.InlineCode(output)}";
            }
            catch (Exception)
            {
                return $"\u2757 Bad usage.";
            }
        }

        public static string ConvertingLower(DiscordClient client, string str)
        {
            try
            {
                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
                return $"{cultEmoteI} Converted string to lowercase: {Formatter.InlineCode(str.ToLower())}";
            }
            catch (Exception)
            {
                return $"\u2757 Bad usage.";
            }
        }

        public static async Task Ban(CommandContext ctx, DiscordUser user, string duration = "", [RemainingText] string reason = "")
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelBan)
                await ctx.Message.DeleteAsync();

            if (ctx.Member.Id == user.Id)
            {
                await ctx.Channel.SendMessageAsync($"\u2757 You can't ban yourself.");
                return;
            }

            long ticks = 0;

            if (duration != "")
            {
                TimeSpan durationTS = duration.StringToTimespan();
                ticks = DateTime.Now.Ticks + durationTS.Ticks;
            }

            if (Program.bans.ContainsKey(user.Id))
            {
                Program.bans[user.Id].Banned = true;
                Program.bans[user.Id].UnbanTicks = ticks;
                Program.bans[user.Id].BannedTicks = DateTime.Now.Ticks;
            }
            else
                Program.bans.Add(user.Id, new Ban() { Banned = true, UnbanTicks = ticks, BannedTicks = DateTime.Now.Ticks });

            string durationStr = "";
            if (duration != "")
            {
                DateTime endDT = new(ticks);
                durationStr = $"{Formatter.Bold(DateTimeSpan.CompareDates(endDT, DateTime.Now).ToFormattedString())} ({endDT.ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))})";
            }

            try
            {
                if (Program.banSendPM)
                {
                    DiscordMember member = await ctx.Guild.GetMemberAsync(user.Id);
                    string message = $"{Formatter.Bold($"You have been banned from {ctx.Guild.Name}.")}{Environment.NewLine}{Formatter.Bold("Reason:") + " " + (reason == "" ? "No reason provided" : reason)}{Environment.NewLine}{Formatter.Bold("Duration:") + " " + (durationStr == "" ? "No duration provided" : durationStr)}";
                    await member.SendMessageAsync(message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            await ctx.Guild.BanMemberAsync(user.Id, 0, reason);

            Program.SaveBans();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Banned user");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} has been banned.");
            if (duration != "")
            {
                builder.AddField("Duration", durationStr);
            }
            builder.AddField("Reason", reason == "" ? "-" : reason);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(DiscordColor.Red);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        public static async Task Mute(CommandContext ctx, DiscordUser user, string duration = "", [RemainingText] string reason = "")
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelMute)
                await ctx.Message.DeleteAsync();

            if (ctx.Member.Id == user.Id)
            {
                await ctx.Channel.SendMessageAsync($"\u2757 You can't mute yourself.");
                return;
            }

            long ticks = 0;

            if (duration != "")
            {
                TimeSpan durationTS = duration.StringToTimespan();
                ticks = DateTime.Now.Ticks + durationTS.Ticks;
            }

            if (Program.mutes.ContainsKey(user.Id))
            {
                Program.mutes[user.Id].Mutted = true;
                Program.mutes[user.Id].UnmuteTicks = ticks;
                Program.mutes[user.Id].MuttedTicks = DateTime.Now.Ticks;
                Program.mutes[user.Id].MuttedReason = reason;
            }
            else
                Program.mutes.Add(user.Id, new Mute() { Mutted = true, UnmuteTicks = ticks, MuttedTicks = DateTime.Now.Ticks, MuttedReason = reason });

            try
            {
                DiscordMember member = await ctx.Guild.GetMemberAsync(user.Id);
                await member.GrantRoleAsync(ctx.Guild.Roles.Values.Where(r => r.Id == Program.mutedRole).Single());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            Program.SaveMutes();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Muted user");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} has been muted.");
            if (duration != "")
            {
                DateTime endDT = new(ticks);
                string durationStr = DateTimeSpan.CompareDates(endDT, DateTime.Now).ToFormattedString();
                builder.AddField("Duration", $"{Formatter.Bold(durationStr)} ({endDT.ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))})");
            }
            builder.AddField("Reason", reason == "" ? "-" : reason);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(DiscordColor.Yellow);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        public static string ConvertingColor(DiscordClient client, string type, string color)
        {
            double sourceX = 0;
            double sourceY = 0;
            double sourceZ = 0;
            double sourceW = 0;
            string output = "";

            if (color.Contains(','))
            {
                string[] readedSplit = color.Split(',');

                if (readedSplit.Length != 4)
                {
                    return $"\u2757 Bad usage.";
                }

                sourceX = Math.Round(double.Parse(readedSplit[0], CultureInfo.InvariantCulture), 6);
                sourceY = Math.Round(double.Parse(readedSplit[1], CultureInfo.InvariantCulture), 6);
                sourceZ = Math.Round(double.Parse(readedSplit[2], CultureInfo.InvariantCulture), 6);
                sourceW = Math.Round(double.Parse(readedSplit[3], CultureInfo.InvariantCulture), 6);
            }
            else if (color.StartsWith("#") & color.Length == 9)
            {
                int argb = int.Parse(color.Replace("#", ""), NumberStyles.HexNumber);

                Color clr = Color.FromArgb(
                    (byte)(argb & 0xff),
                    (byte)((argb & -16777216) >> 0x18),
                    (byte)((argb & 0xff0000) >> 0x10),
                    (byte)((argb & 0xff00) >> 8)
                    );

                sourceX = Convert.ToInt16(clr.R);
                sourceY = Convert.ToInt16(clr.G);
                sourceZ = Convert.ToInt16(clr.B);
                sourceW = Convert.ToInt16(clr.A);
            }
            else
            {
                return $"\u2757 Bad usage.";
            }

            if (type == "rgba")
            {
                sourceX *= 255;
                sourceY *= 255;
                sourceZ *= 255;
                sourceW *= 255;

                output = $"Source color {Formatter.InlineCode(color)} is in RGBA {Formatter.InlineCode($"{sourceX.ToString(CultureInfo.InvariantCulture)},{sourceY.ToString(CultureInfo.InvariantCulture)},{sourceZ.ToString(CultureInfo.InvariantCulture)},{sourceW.ToString(CultureInfo.InvariantCulture)}")}.";
            }
            else if (type == "vec4")
            {
                sourceX /= 255;
                sourceY /= 255;
                sourceZ /= 255;
                sourceW /= 255;

                output = $"Source color {Formatter.InlineCode(color)} is in Vector4 {Formatter.InlineCode($"{sourceX.ToString(CultureInfo.InvariantCulture)},{sourceY.ToString(CultureInfo.InvariantCulture)},{sourceZ.ToString(CultureInfo.InvariantCulture)},{sourceW.ToString(CultureInfo.InvariantCulture)}")}.";
            }
            else if (type == "hex")
            {
                if (sourceX <= 1 && sourceY <= 1 && sourceZ <= 1 && sourceW <= 1)
                {
                    sourceX *= 255;
                    sourceY *= 255;
                    sourceZ *= 255;
                    sourceW *= 255;
                }

                string cR = (((int)sourceX).ToString("X").Length == 1 ? "0" : "") + ((int)sourceX).ToString("X");
                string cG = (((int)sourceY).ToString("X").Length == 1 ? "0" : "") + ((int)sourceY).ToString("X");
                string cB = (((int)sourceZ).ToString("X").Length == 1 ? "0" : "") + ((int)sourceZ).ToString("X");
                string cW = (((int)sourceW).ToString("X").Length == 1 ? "0" : "") + ((int)sourceW).ToString("X");

                output = $"Source color {Formatter.InlineCode(color)} is in HEX (RGBA) #{cR}{cG}{cB}{cW}";
            }
            else
            {
                return $"\u2757 Bad usage.";
            }

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);
            return $"{cultEmoteI} {output}";
        }

        public static string ConvertRotation(DiscordClient client, string act, string src, string p1, string p2, string p3)
        {
            try
            {
                string[] inVal = src.Split(',');

                DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(client, Program.cultEmote);

                if (act == "rad2deg")
                {
                    float p = float.Parse(inVal[0], CultureInfo.InvariantCulture);
                    p = RotationConverting.Rad2Deg(p);
                    return $"{cultEmoteI} Source radians {Formatter.InlineCode(src)} is in degrees {Formatter.Bold(RotationConverting.Float2Str(p))}.";
                }

                if (act == "deg2rad")
                {
                    float p = float.Parse(inVal[0], CultureInfo.InvariantCulture);
                    p = RotationConverting.Deg2Rad(p);
                    return $"{cultEmoteI} Source degrees {Formatter.InlineCode(src)} is in radians {Formatter.Bold(RotationConverting.Float2Str(p))}.";
                }

                if (!RotationConverting.RotTypes.Contains(p1))
                    return $"\u2757 Bad usage - wrong rotation input type.";

                string type = "";
                if (p1 == "deg") type = "degrees";
                if (p1 == "rad") type = "radians";

                if (act == "axis2quat" && inVal.Length == 3 && p1 != "")
                {
                    Vector3 v = new Vector3()
                    {
                        X = float.Parse(inVal[0], CultureInfo.InvariantCulture),
                        Y = float.Parse(inVal[1], CultureInfo.InvariantCulture),
                        Z = float.Parse(inVal[2], CultureInfo.InvariantCulture)
                    };
                    if (p1 == "deg") v = RotationConverting.Deg2Rad(v);
                    float angle = v.Length();

                    Quaternion q = RotationConverting.Axis2Quaternion(v, angle);

                    return $"{cultEmoteI} Source axis {Formatter.InlineCode(src)} in {Formatter.InlineCode(type)} is in quaternion {Formatter.Bold(RotationConverting.Quat2Str(q))}.";
                }
                if (act == "quat2axis" && inVal.Length == 4 && p1 != "")
                {
                    Quaternion q = new Quaternion()
                    {
                        X = float.Parse(inVal[0], CultureInfo.InvariantCulture),
                        Y = float.Parse(inVal[1], CultureInfo.InvariantCulture),
                        Z = float.Parse(inVal[2], CultureInfo.InvariantCulture),
                        W = float.Parse(inVal[3], CultureInfo.InvariantCulture)
                    };

                    (Vector3, float) v = RotationConverting.Quaternion2Axis(q);
                    Vector3 vm = RotationConverting.Angles2MagAxis(v);

                    if (p1 == "deg")
                    {
                        v.Item2 = RotationConverting.Rad2Deg(v.Item2);
                        vm = RotationConverting.Rad2Deg(vm);
                    }

                    return $"{cultEmoteI} Source quaternion {Formatter.InlineCode(src)} is in axis in {Formatter.Bold(type)} {Formatter.Bold(RotationConverting.VecAngle2Str(v))}. Magnituded value in {Formatter.Bold(type)} {Formatter.Bold(RotationConverting.Vec2Str(vm))}.";
                }

                if (act == "axis2euler" && inVal.Length == 3 && p1 != "" && p2 != "" && p3 != "")
                {
                    p2 = p2.ToUpper();

                    if (!RotationConverting.RotTypes.Contains(p3))
                        return $"\u2757 Bad usage - wrong rotation output type.";

                    if (!RotationConverting.EulerOrder.Contains(p2))
                        return $"\u2757 Bad usage - wrong euler order.";

                    Vector3 v = new Vector3()
                    {
                        X = float.Parse(inVal[0], CultureInfo.InvariantCulture),
                        Y = float.Parse(inVal[1], CultureInfo.InvariantCulture),
                        Z = float.Parse(inVal[2], CultureInfo.InvariantCulture)
                    };
                    if (p1 == "deg") v = RotationConverting.Deg2Rad(v);
                    float angle = v.Length();

                    Quaternion q = RotationConverting.Axis2Quaternion(v, angle);
                    v = RotationConverting.Quaternion2Euler(q, p2);

                    string type2 = "";
                    if (p3 == "deg")
                    {
                        v = RotationConverting.Rad2Deg(v);
                        type2 = "degrees";
                    }
                    if (p3 == "rad") type2 = "radians";

                    return $"{cultEmoteI} Source axis {Formatter.InlineCode(src)} in {Formatter.InlineCode(type)} is in euler ordered by {Formatter.Bold(p2)} {Formatter.Bold(RotationConverting.Vec2Str(v))} in {Formatter.Bold(type2)}.";
                }
                if (act == "euler2axis" && inVal.Length == 3 && p1 != "" && p2 != "" && p3 != "")
                {
                    p2 = p2.ToUpper();

                    if (!RotationConverting.RotTypes.Contains(p3))
                        return $"\u2757 Bad usage - wrong rotation output type.";

                    if (!RotationConverting.EulerOrder.Contains(p2))
                        return $"\u2757 Bad usage - wrong euler order.";

                    Vector3 v = new Vector3()
                    {
                        X = float.Parse(inVal[0], CultureInfo.InvariantCulture),
                        Y = float.Parse(inVal[1], CultureInfo.InvariantCulture),
                        Z = float.Parse(inVal[2], CultureInfo.InvariantCulture)
                    };
                    if (p1 == "deg") v = RotationConverting.Deg2Rad(v);

                    Quaternion q = RotationConverting.Euler2Quaternion(v, p2);
                    (Vector3, float) vn = RotationConverting.Quaternion2Axis(q);
                    Vector3 vm = RotationConverting.Angles2MagAxis(vn);

                    string type2 = "";
                    if (p3 == "deg")
                    {
                        vn.Item2 = RotationConverting.Rad2Deg(vn.Item2);
                        vm = RotationConverting.Rad2Deg(vm);
                        type2 = "degrees";
                    }
                    if (p3 == "rad") type2 = "radians";

                    return $"{cultEmoteI} Source euler ordered by {Formatter.InlineCode(p2)} {Formatter.InlineCode(src)} in {Formatter.InlineCode(type)} is in axis in {Formatter.Bold(type)} {Formatter.Bold(RotationConverting.VecAngle2Str(vn))}. Magnituded value in {Formatter.Bold(type2)} {Formatter.Bold(RotationConverting.Vec2Str(vm))}.";
                }

                if (act == "euler2quat" && inVal.Length == 3 && p1 != "" && p2 != "")
                {
                    p2 = p2.ToUpper();

                    if (!RotationConverting.EulerOrder.Contains(p2))
                        return $"\u2757 Bad usage - wrong euler order.";

                    Vector3 v = new Vector3()
                    {
                        X = float.Parse(inVal[0], CultureInfo.InvariantCulture),
                        Y = float.Parse(inVal[1], CultureInfo.InvariantCulture),
                        Z = float.Parse(inVal[2], CultureInfo.InvariantCulture)
                    };
                    if (p1 == "deg") v = RotationConverting.Deg2Rad(v);

                    Quaternion q = RotationConverting.Euler2Quaternion(v, p2);

                    return $"{cultEmoteI} Source euler ordered by {Formatter.InlineCode(p2)} {Formatter.InlineCode(src)} in {Formatter.InlineCode(type)} is in quaternion {Formatter.Bold(RotationConverting.Quat2Str(q))}.";
                }
                if (act == "quat2euler" && inVal.Length == 4 && p1 != "" && p2 != "")
                {
                    p2 = p2.ToUpper();

                    if (!RotationConverting.EulerOrder.Contains(p2))
                        return $"\u2757 Bad usage - wrong euler order.";

                    Quaternion q = new Quaternion()
                    {
                        X = float.Parse(inVal[0], CultureInfo.InvariantCulture),
                        Y = float.Parse(inVal[1], CultureInfo.InvariantCulture),
                        Z = float.Parse(inVal[2], CultureInfo.InvariantCulture),
                        W = float.Parse(inVal[3], CultureInfo.InvariantCulture)
                    };

                    Vector3 v = RotationConverting.Quaternion2Euler(q, p2);

                    if (p1 == "deg")
                        v = RotationConverting.Rad2Deg(v);

                    return $"{cultEmoteI} Source quaternion {Formatter.InlineCode(src)} is in euler ordered by {Formatter.Bold(p2)} {Formatter.Bold(RotationConverting.Vec2Str(v))} in {Formatter.Bold(type)}.";
                }

                return $"\u2757 Bad usage.";
            }
            catch (Exception)
            {
                return $"\u2757 Bad usage.";
            }
        }
    }

    public class SlashCommands : ApplicationCommandModule
    {
        [SlashCommand("user", "Get info about an user.")]
        [RequireGuildSlash]
        public async Task UserCommand(InteractionContext ctx, [Option("user", "The user to get it for")] DiscordUser user = null)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            user ??= ctx.Member;
            DiscordEmbed em = Program.UserJoinedMsg(ctx.Client, user as DiscordMember, false);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().AddEmbed(em));
        }

        [SlashCommand("avatar", "Get user's avatar.")]
        [RequireGuildSlash]
        public async Task AvatarCommand(InteractionContext ctx, [Option("user", "The user to get it for")] DiscordUser user = null)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            user ??= ctx.Member;
            DiscordEmbed em = Program.UserAvatar(ctx.Client, user as DiscordMember);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().AddEmbed(em));
        }

        [SlashCommand("starboard", "Show leaderboard for starboard. Optional param user show stats for only set user.")]
        [RequireGuildSlash]
        public async Task StarboardCommand(InteractionContext ctx, [Option("user", "The user to get it for")] DiscordUser user = null)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            DiscordEmbed em = await Program.ShowStarboardAsync(ctx.Guild, user);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().AddEmbed(em));
        }

        [SlashCommand("sector", "Return worldsector ID from position.")]
        [RequireGuildSlash]
        public async Task SectorCommand(InteractionContext ctx, [Option("position", "Vector 2D position.")] string position)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingSector(ctx.Client, position);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("crc", "Make CRC from entered string.")]
        [RequireGuildSlash]
        public async Task CRCCommand(InteractionContext ctx,
            [Choice("CRC 32", 32)]
            [Choice("CRC 64", 64)]
            [Option("Type", "Type of CRC")] long type,
            [Option("Value", "Value to convert")] string value)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingCRC(ctx.Client, value, (int)type);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("readable", "Convert a BinHex value to defined type.")]
        [RequireGuildSlash]
        public async Task ReadableCommand(InteractionContext ctx, [Option("type", "Type into a which will be converted the BinHex value")] TypesEnum type, [Option("value", "Value to convert")] string value)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingReadable(ctx.Client, value, type.GetName());

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("binhex", "Convert a defined type to BinHex value.")]
        [RequireGuildSlash]
        public async Task BinHexCommand(InteractionContext ctx, [Option("type", "Type into a which will be converted the readable value")] TypesEnum type, [Option("value", "Value to convert")] string value)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingBinHex(ctx.Client, value, type.GetName());

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("lookup", "Will search in known filelist or in known strings list for entered hash.")]
        [RequireGuildSlash]
        public async Task LookupCommand(InteractionContext ctx,
            [Choice("Find value in known strings", "string")]
            [Choice("Find value in known files > FC3", "file")]
            [Choice("Find value in known files for FC2", "file5")]
            [Option("Type", "Type of lookup")] string type,
            [Option("Value", "Hashed value to find")] string hash)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingLookup(ctx.Client, null, type, hash);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("swap", "Swap HEX string endianness.")]
        [RequireGuildSlash]
        public async Task SwapCommand(InteractionContext ctx, [Option("hex", "Hex string to be swapped.")] string hex)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingSwap(ctx.Client, hex);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("lower", "Make string lowercase.")]
        [RequireGuildSlash]
        public async Task LowerCommand(InteractionContext ctx, [Option("str", "String for converting to lowercase.")] string str)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingLower(ctx.Client, str);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("color", "Converts RGBA color to Vector4 or HTML HEX and vice versa.")]
        [RequireGuildSlash]
        public async Task ColorCommand(InteractionContext ctx,
            [Choice("Converts the input color to RGBA", "rgba")]
            [Choice("Converts the input color to Vector4", "vec4")]
            [Choice("Converts the input color to HTML HEX", "hex")]
            [Option("Type", "Format of output color")] string type,
            [Option("Color", "Input color value")] string color)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertingColor(ctx.Client, type, color);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        [SlashCommand("rotation", "Converts between various rotation formats.")]
        [RequireGuildSlash]
        public async Task RotationCommand(InteractionContext ctx,
            [Choice("From axis to quaternion", "axis2quat")]
            [Choice("From quaternion to axis", "quat2axis")]
            [Choice("From axis to euler", "axis2euler")]
            [Choice("From euler to axis", "euler2axis")]
            [Choice("From euler to quaternion", "euler2quat")]
            [Choice("From quaternion to euler", "quat2euler")]
            [Choice("Convert radians to degrees", "rad2deg")]
            [Choice("Convert degrees to radians", "deg2rad")]
            [Option("Action", "Type of action to do")] string act,
            [Option("Source", "Input data to convert")] string src,
            [Choice("Radians", "rad")]
            [Choice("Degrees", "deg")]
            [Option("InputType", "Type of input data")] string p1 = "",
            [Choice("XYZ", "XYZ")]
            [Choice("YXZ", "YXZ")]
            [Choice("ZXY", "ZXY")]
            [Choice("ZYX", "ZYX")]
            [Choice("YZX", "YZX")]
            [Choice("XZY", "XZY")]
            [Option("Order", "Order of euler rotation")] string p2 = "",
            [Choice("Radians", "rad")]
            [Choice("Degrees", "deg")]
            [Option("OutputType", "Type of output data")] string p3 = ""
            )
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            string ret = SupportCommandsClass.ConvertRotation(ctx.Client, act, src, p1, p2, p3);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent(ret));
        }

        // context menu

        [ContextMenu(ApplicationCommandType.UserContextMenu, "User info")]
        [RequireGuildContext]
        public async Task UserMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            DiscordEmbed em = Program.UserJoinedMsg(ctx.Client, ctx.TargetMember, false);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().AddEmbed(em));
        }

        [ContextMenu(ApplicationCommandType.UserContextMenu, "User info (admin)")]
        [RequireAdminRole]
        [RequireGuildContext]
        public async Task UserMenuAdmin(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);
            await ctx.DeleteResponseAsync();

            DiscordEmbed em = Program.UserJoinedMsg(ctx.Client, ctx.TargetMember, false);

            var channel = await ctx.Client.GetChannelAsync(Program.staffChannelID);
            await channel.SendMessageAsync(ctx.User.Mention, em);
        }

        [ContextMenu(ApplicationCommandType.UserContextMenu, "User avatar")]
        [RequireGuildContext]
        public async Task AvatarMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            DiscordEmbed em = Program.UserAvatar(ctx.Client, ctx.TargetMember);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().AddEmbed(em));
        }

        [ContextMenu(ApplicationCommandType.UserContextMenu, "Starboard stats")]
        [RequireGuildContext]
        public async Task StarboardMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            DiscordEmbed em = await Program.ShowStarboardAsync(ctx.Guild, ctx.TargetMember);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().AddEmbed(em));
        }

        [ContextMenu(ApplicationCommandType.MessageContextMenu, "Test command")]
        [RequireAdminRole]
        [RequireGuildContext]
        public async Task MessageMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent("Test command"));
        }

        /*[ContextMenu(ApplicationCommandType.MessageContextMenu, "FAQ")]
        [RequireAdminRole]
        [RequireGuildContext]
        public async Task FAQMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            await ctx.DeleteResponseAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.TargetMessage.RespondAsync($"{cultEmoteI} ");
        }*/

        [ContextMenu(ApplicationCommandType.MessageContextMenu, "Duplicate")]
        [RequireAdminRole]
        [RequireGuildContext]
        public async Task DuplicateMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            await ctx.DeleteResponseAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.TargetMessage.RespondAsync($"{cultEmoteI} {ctx.TargetMessage.Author.Mention} {Program.menuCtxDupl}");
        }

        [ContextMenu(ApplicationCommandType.MessageContextMenu, "Language")]
        [RequireAdminRole]
        [RequireGuildContext]
        public async Task LanguageMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            await ctx.DeleteResponseAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.TargetMessage.RespondAsync($"{cultEmoteI} {ctx.TargetMessage.Author.Mention} {Program.menuCtxLang}");
        }

        [ContextMenu(ApplicationCommandType.MessageContextMenu, "Rules")]
        [RequireAdminRole]
        [RequireGuildContext]
        public async Task RulesMenu(ContextMenuContext ctx)
        {
            await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);

            await ctx.DeleteResponseAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.TargetMessage.RespondAsync($"{cultEmoteI} {ctx.TargetMessage.Author.Mention} {Program.menuCtxRules}");
        }
    }

    public class InfoModule : BaseCommandModule
    {
        [Command("slashrefresh")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task SlashRefreshAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            await Program._slash.RefreshCommands();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.Channel.SendMessageAsync($"{cultEmoteI} Slash commands refreshed!");
        }

        [Command("perms")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task PermsAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            Program.SetChannelPermissions(ctx);
        }

        [Command("permss")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task PermssAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            List<DiscordOverwriteBuilder> permsBuilder = new();

            var rl = ctx.Guild.GetRole(846424998888734731);
            var pb = new DiscordOverwriteBuilder(rl);
            pb.Deny(Permissions.SendVoiceMessages | Permissions.All);
            permsBuilder.Add(pb);

            DiscordChannel channel = ctx.Guild.GetChannel(1187811138105262081);
            //var p = channel.PermissionOverwrites;
            await channel.ModifyAsync(x => x.PermissionOverwrites = permsBuilder);
        }

        [Command("a-say")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task SayAsync(CommandContext ctx, [RemainingText] string message)
        {
            await ctx.TriggerTypingAsync();

            await ctx.Channel.SendMessageAsync(message);

            await ctx.Message.DeleteAsync();
        }

        [Command("a-sayc")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task SayCAsync(CommandContext ctx, string channelID, [RemainingText] string message)
        {
            await ctx.TriggerTypingAsync();

            var channel = ctx.Guild.GetChannel(ulong.Parse(channelID));
            await channel.SendMessageAsync(message);
        }

        [Command("a-saydm")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task SayDMAsync(CommandContext ctx, string userID, [RemainingText] string message)
        {
            await ctx.TriggerTypingAsync();

            var user = await ctx.Guild.GetMemberAsync(ulong.Parse(userID));

            await user.SendMessageAsync(message);

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.Message.RespondAsync($"{cultEmoteI} Message sent to " + user.Mention);
        }

        [Command("a-edit")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task EditAsync(CommandContext ctx, string messageID, [RemainingText] string message)
        {
            await ctx.TriggerTypingAsync();

            DiscordChannel channel = ctx.Channel; // ctx.Guild.GetChannel(ulong.Parse(channelID));
            DiscordMessage messagei = await channel.GetMessageAsync(ulong.Parse(messageID));
            await messagei.ModifyAsync(message);

            await ctx.Message.DeleteAsync();
        }

        [Command("a-sayembed")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task SayEmbedAsync(CommandContext ctx, string channelID, string name)
        {
            await ctx.TriggerTypingAsync();

            OwnCommand c = Program.ownCommands[name];

            DiscordMessageBuilder dmb = new();
            dmb = Program.BuildEmbed(dmb, c);

            var channel = ctx.Guild.GetChannel(ulong.Parse(channelID));
            await channel.SendMessageAsync(dmb);
        }

        [Command("a-reply")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task ReplyAsync(CommandContext ctx, string messageID, [RemainingText] string message)
        {
            await ctx.TriggerTypingAsync();

            DiscordChannel channel = ctx.Channel; // ctx.Guild.GetChannel(ulong.Parse(channelID));
            DiscordMessage messagei = await channel.GetMessageAsync(ulong.Parse(messageID));
            await messagei.RespondAsync(message);

            await ctx.Message.DeleteAsync();
        }

        [Command("a-roles")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task RolesAsync(CommandContext ctx)
        {
            string spacer = Formatter.Bold("- - - - - - - - - - - - - - - - - -");

            DiscordEmoji emojiStar = DiscordEmoji.FromGuildEmote(ctx.Client, Program.starEmote);

            string msg = "";
            msg += $"{emojiStar}{Formatter.Bold("Show your favorite faction!")}{emojiStar}{Environment.NewLine}";
            msg += $"Assign a role with a faction from Far Cry games you like and show it to other members.{Environment.NewLine}{Environment.NewLine}";
            msg += $"To add a role, click on the corresponding green button. To remove the role, click on the red button. Grey button is for show more info about the faction, it'll redirect you to Far Cry Wiki.{Environment.NewLine}{Environment.NewLine}";
            msg += $"Sometimes the Joseph bot can be offline, so please wait till it'll be online again.{Environment.NewLine}";

            DiscordMessage topMsg = await ctx.Channel.SendMessageAsync(msg);

            await Task.Delay(1000);

            foreach (Roles fr in Program.factionRoles)
            {
                DiscordButtonComponent btnAdd = new(ButtonStyle.Success, $"btnAddFaction{fr.InternalName}", "Add");
                DiscordButtonComponent btnRemove = new(ButtonStyle.Danger, $"btnRemoveFaction{fr.InternalName}", "Remove");

                DiscordRole role = ctx.Guild.GetRole(fr.RoleID);
                DiscordEmoji emoji = null;
                if (fr.GameEmoji != 0)
                    emoji = DiscordEmoji.FromGuildEmote(ctx.Client, fr.GameEmoji);

                DiscordEmbedBuilder builder = new();
                builder.WithDescription(fr.Description);
                builder.WithTitle($"{emoji ?? ""}{(fr.EmoteStr != "" ? fr.EmoteStr : "")} {role.Name}" + (fr.Game != "" ? $" ({fr.Game})" : ""));
                if (fr.FactionIcon != "") builder.WithThumbnail($"attachment://{fr.FactionIcon}");
                builder.WithColor(role.Color);

                DiscordMessageBuilder dmbf = new();
                dmbf.Content = spacer;
                dmbf.AddEmbed(builder.Build());
                if (fr.URL == "")
                    dmbf.AddComponents(btnAdd, btnRemove);
                else
                {
                    dmbf.AddComponents(btnAdd, btnRemove, new DiscordLinkButtonComponent(fr.URL, "More info"));
                }

                Stream str = null;
                if (fr.FactionIcon != "")
                {
                    str = File.Open(Program.m_Path + @"/" + fr.FactionIcon, FileMode.Open);
                    dmbf.AddFile(fr.FactionIcon, str);
                }

                await ctx.Channel.SendMessageAsync(dmbf);

                if (str != null) str.Dispose();

                await Task.Delay(1000);
            }

            DiscordMessageBuilder dmb = new();
            dmb.Content = $"{spacer}{Environment.NewLine}To see all your selected factions or remove all of them, use these buttons:";
            dmb.AddComponents(new DiscordButtonComponent(ButtonStyle.Primary, $"btnShowFactions", "Show my factions"), new DiscordButtonComponent(ButtonStyle.Danger, $"btnRemoveFactions", "Remove all my factions"));
            await ctx.Channel.SendMessageAsync(dmb);

            await Task.Delay(1000);

            await ctx.Channel.SendMessageAsync($"{spacer}{Environment.NewLine}Go to top: {topMsg.JumpLink}");
        }

        [Command("a-welcome")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task WelcomeAsync(CommandContext ctx, ulong userID)
        {
            await ctx.TriggerTypingAsync();

            var user = await ctx.Guild.GetMemberAsync(userID);
            var channel = ctx.Guild.GetChannel(Program.channelWelcome);

            DiscordEmbed em = Program.UserJoinedMsg(ctx.Client, user, true);
            await ctx.Channel.SendMessageAsync("My Children, new member came to us.", em);
        }

        [Command("a-welcomedm")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task WelcomeDMAsync(CommandContext ctx, ulong userID)
        {
            await ctx.TriggerTypingAsync();

            var user = await ctx.Guild.GetMemberAsync(userID);
            var channelRules = ctx.Guild.GetChannel(Program.channelRules);
            var channelRoles = ctx.Guild.GetChannel(Program.channelRoles);

            await Program.SendDM(user, channelRules, channelRoles);
        }

        [Command("a-boost")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task BoostAsync(CommandContext ctx, string channelID, ulong userID)
        {
            await ctx.TriggerTypingAsync();

            var channel = ctx.Guild.GetChannel(ulong.Parse(channelID));
            var user = await ctx.Guild.GetMemberAsync(userID);

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            DiscordEmoji boostEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.boostEmote);

            await channel.SendMessageAsync($"{cultEmoteI} My Children, this kind member {user.Mention} keeps our Garden green. {user.Mention} become our next herald {boostEmoteI}.");
        }

        [Command("purge")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task PurgeAsync(CommandContext ctx, int limit = 100, [RemainingText] string reason = "")
        {
            await ctx.TriggerTypingAsync();

            var messages = await ctx.Channel.GetMessagesAsync(limit).ToListAsync();

            var filteredMessages = messages.Where(x => (DateTimeOffset.UtcNow - x.Timestamp).TotalDays <= 14);
            var count = filteredMessages.Count();
            if (count == 0)
                await ctx.Channel.SendMessageAsync("Nothing to delete.");
            else
                await ctx.Channel.DeleteMessagesAsync(messages, reason == "" ? "Messages deleted using bot." : reason);

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.Channel.SendMessageAsync($"{cultEmoteI} {limit} messages deleted!");
        }

        [Command("warrant")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task WarrantAsync(CommandContext ctx, DiscordMember user, [RemainingText] string text = "")
        {
            await ctx.TriggerTypingAsync();
            Program.MakeWarrantPicture(user, ctx.Channel, text);
        }

        [Command("system")]
        [Description("Show info about system.")]
        public async Task SystemAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            string proc_info = @"lscpu | egrep 'Model name|Socket|Thread|NUMA|CPU\(s\)|MHz'".Bash();

            string uptime_all = "uptime".Bash();
            string uptime_duration = "uptime -p".Bash();
            string uptime_date = "uptime -s".Bash();

            string mem = "free -m".Bash();

            string distro = "cat /proc/version".Bash();

            await ctx.Channel.SendMessageAsync($"{Formatter.Bold("Running on Wedos VPS ON")}, system distro: {distro}{Environment.NewLine}{Formatter.BlockCode(proc_info + Environment.NewLine + mem + Environment.NewLine + $"Uptime: {uptime_all}It is {uptime_duration}Started on {uptime_date}")}");

            /*string model = "";
            string proc_name = "";

            List<string> fileLines = File.ReadAllLines("/proc/cpuinfo").ToList();
            foreach (string line in fileLines)
            {
                if (string.IsNullOrEmpty(line)) continue;

                string[] parts = line.Split(':');
                if (parts.Length != 2) continue;

                string keyName = parts[0].Replace(" ", string.Empty).Trim();
                string value = parts[1].Trim();

                if (keyName == "Model")
                    model = value;

                if (keyName == "modelname")
                    proc_name = value;
            }

            string proc_info = @"lscpu | egrep 'Model name|Socket|Thread|NUMA|CPU\(s\)|MHz'".Bash();

            string uptime_all = "uptime".Bash();
            string uptime_duration = "uptime -p".Bash();
            string uptime_date = "uptime -s".Bash();

            string temp_str = "cat /sys/class/thermal/thermal_zone0/temp".Bash();
            double temp_dec = Math.Round(double.Parse(temp_str) / 1000, 1);

            string mem = "free -m".Bash();

            await ctx.Channel.SendMessageAsync($"{Formatter.Bold(model)}{Environment.NewLine}{Formatter.BlockCode(proc_name + Environment.NewLine + proc_info + Environment.NewLine + mem + Environment.NewLine + $"Uptime: {uptime_all}It is {uptime_duration}Started on {uptime_date}CPU temp: {temp_dec}°C")}");
            */
        }

        [Command("runs")]
        [Description("Show how long the bot is running.")]
        public async Task RunsAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            var runs = DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime();
            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.Channel.SendMessageAsync($"{cultEmoteI} I got up before {runs.ToReadableString()}, it was {Process.GetCurrentProcess().StartTime.ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))}");
        }

        [Command("version")]
        [Description("Get bot version.")]
        public async Task VersionAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.Channel.SendMessageAsync($"{cultEmoteI} {Program.version}");
        }

        [Command("netver")]
        [Description("Get NET version.")]
        public async Task NetVerAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            var runtimeVer = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            await ctx.Channel.SendMessageAsync($"{cultEmoteI} App running on {runtimeVer}");
        }

        [Command("ban")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task BanAsync(CommandContext ctx, DiscordUser user, [RemainingText] string reason = "")
        {
            await SupportCommandsClass.Ban(ctx, user, "", reason);
        }

        [Command("bant")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task BanTAsync(CommandContext ctx, DiscordUser user, string duration, [RemainingText] string reason = "")
        {
            await SupportCommandsClass.Ban(ctx, user, duration, reason);
        }

        [Command("unban")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task UnBanAsync(CommandContext ctx, DiscordUser user, [RemainingText] string reason = "")
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelUnBan)
                await ctx.Message.DeleteAsync();

            if (Program.bans.ContainsKey(user.Id))
            {
                Program.bans[user.Id].Banned = false;
                Program.bans[user.Id].UnbanTicks = 0;
                Program.bans[user.Id].BannedTicks = 0;
            }

            await ctx.Guild.UnbanMemberAsync(user.Id, reason);

            Program.SaveBans();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Unbanned user");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} has been unbanned.");
            builder.AddField("Reason", reason == "" ? "-" : reason);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(DiscordColor.Green);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        [Command("banstat")]
        [Aliases("bans")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task BanStatAsync(CommandContext ctx, DiscordUser user)
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelBanInfo)
                await ctx.Message.DeleteAsync();

            string status = "is not";
            DiscordColor clr = DiscordColor.Green;
            string duration = "-";
            string left = "-";
            string tillDate = "";
            string reason = "-";
            string bannedOn = "-";

            if (Program.bans.ContainsKey(user.Id))
            {
                if (Program.bans[user.Id].Banned)
                {
                    status = "is";
                    clr = DiscordColor.Red;

                    if (Program.bans[user.Id].UnbanTicks > 0)
                    {
                        var dateSpan = DateTimeSpan.CompareDates(new(Program.bans[user.Id].UnbanTicks), new(Program.bans[user.Id].BannedTicks));
                        duration = dateSpan.ToFormattedString();

                        dateSpan = DateTimeSpan.CompareDates(new(Program.bans[user.Id].UnbanTicks), DateTime.Now);
                        left = dateSpan.ToFormattedString();

                        tillDate = $"({new DateTime(Program.bans[user.Id].UnbanTicks).ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))})";
                    }

                    bannedOn = new DateTime(Program.bans[user.Id].BannedTicks).ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"));

                    DiscordBan discordBan = await ctx.Guild.GetBanAsync(user);
                    reason = discordBan.Reason;
                }
            }

            if (reason == null || reason == "") reason = "-";

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Ban status");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} {Formatter.Bold(status)} banned.");
            builder.AddField("Duration", $"{Formatter.Bold(duration)} {tillDate} UTC");
            builder.AddField("Left", $"{Formatter.Bold(left)}");
            builder.AddField("Banned on", bannedOn + " UTC");
            builder.AddField("Reason", reason);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(clr);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        [Command("mute")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task MuteAsync(CommandContext ctx, DiscordUser user, [RemainingText] string reason = "")
        {
            await SupportCommandsClass.Mute(ctx, user, "", reason);
        }

        [Command("mutet")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task MuteTAsync(CommandContext ctx, DiscordUser user, string duration, [RemainingText] string reason = "")
        {
            await SupportCommandsClass.Mute(ctx, user, duration, reason);
        }

        [Command("unmute")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task UnMuteAsync(CommandContext ctx, DiscordUser user, [RemainingText] string reason = "")
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelUnMute)
                await ctx.Message.DeleteAsync();

            if (Program.mutes.ContainsKey(user.Id))
            {
                Program.mutes[user.Id].Mutted = false;
                Program.mutes[user.Id].UnmuteTicks = 0;
                Program.mutes[user.Id].MuttedTicks = 0;
            }

            try
            {
                DiscordMember member = await ctx.Guild.GetMemberAsync(user.Id);
                await member.RevokeRoleAsync(ctx.Guild.Roles.Values.Where(r => r.Id == Program.mutedRole).Single());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            Program.SaveMutes();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Unmuted user");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} has been unmuted.");
            builder.AddField("Reason", reason == "" ? "-" : reason);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(DiscordColor.Green);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        [Command("mutestat")]
        [Aliases("mutes")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task MuteStatAsync(CommandContext ctx, DiscordUser user)
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelMuteInfo)
                await ctx.Message.DeleteAsync();

            string status = "is not";
            DiscordColor clr = DiscordColor.Green;
            string duration = "-";
            string left = "-";
            string tillDate = "";
            string bannedOn = "-";
            string reason = "-";

            if (Program.mutes.ContainsKey(user.Id))
            {
                if (Program.mutes[user.Id].Mutted)
                {
                    status = "is";
                    clr = DiscordColor.Yellow;

                    if (Program.mutes[user.Id].UnmuteTicks > 0)
                    {
                        var dateSpan = DateTimeSpan.CompareDates(new(Program.mutes[user.Id].UnmuteTicks), new(Program.mutes[user.Id].MuttedTicks));
                        duration = dateSpan.ToFormattedString();

                        dateSpan = DateTimeSpan.CompareDates(new(Program.mutes[user.Id].UnmuteTicks), DateTime.Now);
                        left = dateSpan.ToFormattedString();

                        tillDate = $"({new DateTime(Program.mutes[user.Id].UnmuteTicks).ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))})";
                    }

                    bannedOn = new DateTime(Program.mutes[user.Id].MuttedTicks).ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"));

                    reason = Program.mutes[user.Id].MuttedReason;
                }
            }

            if (reason == null || reason == "") reason = "-";

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Mute status");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} {Formatter.Bold(status)} muted.");
            builder.AddField("Duration", $"{Formatter.Bold(duration)} {tillDate} UTC");
            builder.AddField("Left", $"{Formatter.Bold(left)}");
            builder.AddField("Muted on", bannedOn + " UTC");
            builder.AddField("Reason", reason);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(clr);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        [Command("infraction")]
        [Aliases("warn")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task InfractionAsync(CommandContext ctx, DiscordMember user, [RemainingText] string infraction)
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelInfr)
                await ctx.Message.DeleteAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            DiscordEmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Infraction");
            builder.WithDescription($"Infraction has been added to user {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")}.");
            builder.AddField("Text", infraction);
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.AddField("Date added", $"{DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))}");
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(DiscordColor.Yellow);

            DiscordMessage msg = await ctx.Channel.SendMessageAsync("", builder.Build());

            InfractionEntry ie = new();
            ie.Message = infraction;
            ie.Ticks = DateTime.Now.Ticks;
            ie.MessageID = msg.Id;
            ie.ChannelID = ctx.Channel.Id;

            if (Program.infractions.ContainsKey(user.Id))
            {
                Program.infractions[user.Id].ListOfInfractions.Add(ie);
            }
            else
            {
                Infraction ifr = new();
                ifr.ListOfInfractions = new();
                ifr.ListOfInfractions.Add(ie);
                Program.infractions.Add(user.Id, ifr);
            }

            Program.SaveInfractions();

            await user.SendMessageAsync($"{Formatter.Bold("You received infraction:")}{Environment.NewLine}{infraction}");
        }

        [Command("infractionstat")]
        [Aliases("warnstat", "infractions")]
        [Hidden]
        [RequireAdminRoleCommands]
        public async Task InfractionStatAsync(CommandContext ctx, DiscordUser user)
        {
            await ctx.TriggerTypingAsync();

            if (Program.msgDelInfrInfo)
                await ctx.Message.DeleteAsync();

            int infrCount = 0;
            DiscordColor clr = DiscordColor.Green;
            DiscordEmbedBuilder builder = new();

            if (Program.infractions.Count > 0)
            {
                if (Program.infractions.ContainsKey(user.Id))
                {
                    infrCount = Program.infractions[user.Id].ListOfInfractions.Count;

                    foreach (InfractionEntry ie in Program.infractions[user.Id].ListOfInfractions)
                    {
                        DateTime dt = new DateTime(ie.Ticks);
                        builder.AddField(dt.ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en")), ie.Message);
                    }
                }
            }

            if (infrCount > 0)
                clr = DiscordColor.Red;

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            builder.WithTitle($"{cultEmoteI} Infractions status");
            builder.WithDescription($"User {user.Mention} {Formatter.Bold($"{user.Username}#{user.Discriminator}")} has {Formatter.Bold(infrCount.ToString())}  infractions.");
            builder.WithThumbnail(user.GetAvatarUrl(ImageFormat.Auto));
            builder.WithFooter($"User ID: {user.Id}");
            builder.WithColor(clr);

            await ctx.Channel.SendMessageAsync("", builder.Build());
        }

        [Command("starboard")]
        public async Task StarboardAsync(CommandContext ctx, DiscordMember user = null)
        {
            await ctx.TriggerTypingAsync();

            _ = Task.Run(async () =>
            {
                DiscordEmbed embed = await Program.ShowStarboardAsync(ctx.Guild, user);

                await ctx.Channel.SendMessageAsync("", embed);
            });

            await Task.CompletedTask;
        }

        [Command("toptalkers")]
        public async Task TopTalkersAsync(CommandContext ctx, DiscordMember user = null)
        {
            await ctx.TriggerTypingAsync();

            _ = Task.Run(async () =>
            {
                DiscordEmbed embed = await Program.ShowTopTalkersAsync(ctx.Guild);

                await ctx.Channel.SendMessageAsync("", embed);
            });

            await Task.CompletedTask;
        }

        [Command("help")]
        [Description("Show help.")]
        public async Task HelpAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            await Program.Help(ctx.Client, ctx.Guild.CurrentMember, ctx.Channel);
        }

        [Command("helprot")]
        [Description("Show help.")]
        public async Task HelpRotAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            await Program.HelpRotation(ctx.Client, ctx.Guild.CurrentMember, ctx.Channel);
        }

        [Command("serverinfo")]
        [Description("Show info about the server.")]
        public async Task ServerInfoAsync(CommandContext ctx)
        {
            await ctx.TriggerTypingAsync();

            await Program.ServerInfo(ctx.Client, ctx.Channel, ctx.Guild);
        }

        [Command("user")]
        [Aliases("userinfo", "whois", "member", "profile")]
        [Description("Get info about an user.")]
        public async Task UserAsync(CommandContext ctx, DiscordMember user)
        {
            await ctx.TriggerTypingAsync();

            DiscordEmbed em = Program.UserJoinedMsg(ctx.Client, user, false);
            await ctx.Channel.SendMessageAsync("", em);
        }

        [Command("avatar")]
        [Description("Get user's avatar.")]
        public async Task AvatarAsync(CommandContext ctx, DiscordMember user)
        {
            await ctx.TriggerTypingAsync();

            DiscordEmbed em = Program.UserAvatar(ctx.Client, user);
            await ctx.Channel.SendMessageAsync("", em);
        }

        [Command("sector")]
        [Description("Return worldsector ID from position.")]
        public async Task SectorAsync(CommandContext ctx, string position)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingSector(ctx.Client, position));
        }

        [Command("crc")]
        [Description("Make CRC from entered string.")]
        public async Task CrcAsync(CommandContext ctx, int type, [RemainingText] string message)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingCRC(ctx.Client, message, type));
        }

        [Command("readable")]
        [Description("Convert a BinHex value to defined type.")]
        public async Task ReadableAsync(CommandContext ctx, string type, string value)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingReadable(ctx.Client, value, type));
        }

        [Command("binhex")]
        [Description("Convert a defined type to BinHex value.")]
        public async Task BinHexAsync(CommandContext ctx, string type, [RemainingText] string value)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingBinHex(ctx.Client, value, type));
        }

        [Command("lookup")]
        [Description("Will search in known filelist or in known strings list for entered hash.")]
        public async Task LookupAsync(CommandContext ctx, string type, string hash)
        {
            await ctx.TriggerTypingAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);
            var message = await ctx.Channel.SendMessageAsync($"{cultEmoteI} {Formatter.Italic("Searching...")}");

            SupportCommandsClass.ConvertingLookup(ctx.Client, message, type, hash);
        }

        [Command("swap")]
        [Aliases("reverse")]
        [Description("Swap HEX string endianness.")]
        public async Task SwapAsync(CommandContext ctx, string hex)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingSwap(ctx.Client, hex));
        }

        [Command("lower")]
        [Description("Make string lowercase.")]
        public async Task LowerAsync(CommandContext ctx, [RemainingText] string str)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingLower(ctx.Client, str));
        }

        [Command("color")]
        [Description("Converts RGBA color to Vector4 or HTML HEX and vice versa.")]
        public async Task ColorAsync(CommandContext ctx, string type, string color)
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertingColor(ctx.Client, type, color));
        }

        [Command("rotation")]
        [Description("Converts between various rotation formats.")]
        public async Task RotationAsync(CommandContext ctx, string act, string src, string p1 = "", string p2 = "", string p3 = "")
        {
            await ctx.TriggerTypingAsync();
            await ctx.Channel.SendMessageAsync(SupportCommandsClass.ConvertRotation(ctx.Client, act, src, p1, p2, p3));
        }


        /*[Command("say")]
        [Summary("Echoes a message.")]
        public Task SayAsync([Remainder][Summary("The text to echo")] string echo)
            => ReplyAsync(echo);*/

        // ReplyAsync is a method on ModuleBase 

        // ~sample square 20 -> 400
        /*[Command("square")]
        [Summary("Squares a number.")]
        public async Task SquareAsync(
            [Summary("The number to square.")]
        int num)
        {
            // We can also access the channel from the Command Context.
            await Context.Channel.SendMessageAsync($"{num}^2 = {Math.Pow(num, 2)}");
        }*/

        /*[Command("test")]
        [Summary("test")]
        public async Task TestAsync()
        {
            Emote.TryParse(Program.cultEmote, out var cultEmoteI);

            EmbedBuilder builder = new EmbedBuilder();
            builder.WithTitle($"{cultEmoteI} Member left Eden's Gate");
            builder.AddField("Name", Context.User.Mention + " " + Context.User.ToString(), false);
            builder.WithThumbnailUrl(Context.User.GetAvatarUrl());
            builder.WithColor(Color.Green);
            await Context.Channel.SendMessageAsync("My children, member left us.", false, builder.Build());
        }*/

        // ~sample userinfo --> foxbot#0282
        // ~sample userinfo @Khionu --> Khionu#8708
        // ~sample userinfo Khionu#8708 --> Khionu#8708
        // ~sample userinfo Khionu --> Khionu#8708
        // ~sample userinfo 96642168176807936 --> Khionu#8708
        // ~sample whois 96642168176807936 --> Khionu#8708
        /*[Command("userinfo")]
        [Summary
        ("Returns info about the current user, or the user parameter, if one passed.")]
        [Alias("user", "whois")]
        public async Task UserInfoAsync(
            [Summary("The (optional) user to get info from")]
        SocketUser user = null)
        {
            var userInfo = user ?? Context.Client.CurrentUser;
            await ReplyAsync($"{userInfo.Username}#{userInfo.Discriminator}");
        }*/

        /*[Command("embed")]
        [Summary("embed")]
        public async Task EmbedAsync()
        {
            EmbedBuilder builder = new EmbedBuilder();

            builder.WithTitle("Ice Wizard Stats");
            builder.AddField("Cost", "3", true);    // true - for inline
            builder.AddField("HP", "665", true);
            builder.AddField("DPS", "42", true);
            builder.AddField("Hit Speed", "1.5sec", true);
            builder.AddField("SlowDown", "35%", true);
            builder.AddField("AOE", "63", true);
            //builder.WithThumbnailUrl("http://...");

            builder.WithColor(Color.Red);
            await Context.Channel.SendMessageAsync("", false, builder.Build());
        }*/

        /*[Command("runs")]
        [Summary("runs")]
        public async Task RunsAsync()
        {
            if (Context.User is SocketGuildUser callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Name == "Admin"))
                {
                    await Context.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            Emote.TryParse(Program.cultEmote, out var cultEmoteI);
            var runs = DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime();
            await Context.Channel.SendMessageAsync($"{cultEmoteI} I got up before: {runs.ToReadableString()}");
        }*/

        /*[Command("test")]
        [Hidden]
        [RequirePermissions(Permissions.Administrator)]
        public async Task TestAsync(CommandContext ctx)
        {
            if (ctx.User is DiscordMember callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Id == Program.adminRole))
                {
                    await ctx.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            await Program.DailyText(ctx.Client, ctx.Channel);
        }*/

        /*[Command("testin")]
        [Hidden]
        [RequirePermissions(Permissions.Administrator)]
        public async Task TestInAsync(CommandContext ctx)
        {
            List<DiscordSelectComponentOption> options = new();
            options.Add(new("Far Cry 5", "fc5", "Released in 2018"));
            options.Add(new("Far Cry New Dawn", "fcnd", "Released in 2019"));
            DiscordSelectComponent dsc = new("dsc", "Select what FC you like...", options);

            List<DiscordSelectComponentOption> options2 = new();
            options2.Add(new("Highwaymen", "highwaymen", "Nationwide confederation of marauders", false));
            options2.Add(new("Scavengers", "scavengers", "People of Hope County who survived the Collapse", false));
            DiscordSelectComponent dsc2 = new("dsc2", "Select what role you want...", options2, false, 1, options2.Count);

            DiscordButtonComponent btn = new(ButtonStyle.Danger, "btn", "Remove all roles");

            DiscordButtonComponent btn2 = new(ButtonStyle.Primary, "btn2", "Send me greeting");

            DiscordMessageBuilder a = new();
            a.Content = "Testing of Discord Components. None of these actions will affect your profile.";
            a.AddComponents(dsc);
            a.AddComponents(dsc2);
            a.AddComponents(btn);
            a.AddComponents(btn2);

            await ctx.Channel.SendMessageAsync(a);
        }*/

        /*Process ffmpeg;

        [Command("join")]
        [Hidden]
        [RequirePermissions(Permissions.Administrator)]
        public async Task JoinCommand(CommandContext ctx, DiscordChannel channel = null)
        {
            channel ??= ctx.Member.VoiceState?.Channel;
            await channel.ConnectAsync();
        }

        [Command("play")]
        [Hidden]
        [RequirePermissions(Permissions.Administrator)]
        public async Task PlayCommand(CommandContext ctx, string path)
        {
            var vnext = ctx.Client.GetVoiceNext();
            var connection = vnext.GetConnection(ctx.Guild);

            var transmit = connection.GetTransmitSink();

            var pcm = ConvertAudioToPcm(path);
            await pcm.CopyToAsync(transmit);
            await pcm.DisposeAsync();
        }

        [Command("stop")]
        [Hidden]
        [RequirePermissions(Permissions.Administrator)]
        public async Task StopCommand(CommandContext ctx)
        {
            ffmpeg.Kill();
        }

        [Command("leave")]
        [Hidden]
        [RequirePermissions(Permissions.Administrator)]
        public async Task LeaveCommand(CommandContext ctx)
        {
            var vnext = ctx.Client.GetVoiceNext();
            var connection = vnext.GetConnection(ctx.Guild);

            connection.Disconnect();
        }

        private Stream ConvertAudioToPcm(string filePath)
        {
            ffmpeg = Process.Start(new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $@"-i ""{filePath}"" -ac 2 -f s16le -ar 48000 pipe:1",
                RedirectStandardOutput = true,
                UseShellExecute = false
            });

            return ffmpeg.StandardOutput.BaseStream;
        }*/

        /*
        [Command("radio")]
        [Description("Loads radio list.")]
        public async Task SystemAsync(CommandContext ctx, string name)
        {
            await ctx.TriggerTypingAsync();

            DiscordEmoji cultEmoteI = DiscordEmoji.FromGuildEmote(ctx.Client, Program.cultEmote);

            bool res = Program.LoadMusic(name);

            if (res)
                await ctx.Channel.SendMessageAsync($"{cultEmoteI} Music list changed to {Formatter.Bold(name)}.");
            else
                await ctx.Channel.SendMessageAsync($"{cultEmoteI} This music list was not found.");
        }
        */
    }
}
