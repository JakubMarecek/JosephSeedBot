using Discord;
using Discord.Commands;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace JosephSeedBot
{
    class Program
    {
        public static string m_Path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        const string token = "ODU0OTYwNzI3NDEyNzAzMjQy.YMriOQ.kA4izadw0wjWrpldb6xpg7rnAdI";

        public const string cultEmote = "<:Cult:847021965737852938>";
        public const string happyFatherEmote = "<:HappyFather:846442150577438750>";
        public const string boostEmote = "<a:boostanim:854413314699034645>";

        public const ulong channelWelcome = 846424999522467914;
        const ulong channelGoodbye = 854261305736167474;
        const ulong channelInfo = 849161039349284905;
        const ulong channelChat = 846424999522467910;
        public const ulong channelRules = 846424999522467912;
        public const ulong channelRoles = 864459166668029962;

        const ulong channelInfoMembers = 857144433019453440;
        const ulong channelInfoEmojis = 857144756285866054;
        const ulong channelInfoHeralds = 857525052722118686;
        const ulong channelInfoModders = 863907519885869098;
        const ulong channelInfoBoostTier = 866572932104847360;

        const ulong countdownMessageID = 856659350977118252;
        const ulong rolesMessageID = 864459260587278336;

        const ulong boostRole = 847148866905964567;
        const ulong modderRole = 846438522202095716;

        const ulong facHighwaymenRole = 864478080219086868;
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
        const ulong nsfwRole = 847024393280290846;

        readonly string[] piratedKeywords = new string[] { "cracked game", "cracked version", "pirated game", "pirated version", "pirated copy", "cracked copy", "crack game", "crack link" };

        static int statusCnt = 0;
        bool dailyText = true;

        public const string version = "20210720-0015";

        // Program entry point
        static void Main(string[] args)
        {
            // Call the Program constructor, followed by the 
            // MainAsync method and wait until it finishes (which should be never).
            new Program().MainAsync().GetAwaiter().GetResult();
        }

        private readonly DiscordSocketClient _client;

        // Keep the CommandService and DI container around for use with commands.
        // These two types require you install the Discord.Net.Commands package.
        private readonly CommandService _commands;
        private readonly IServiceProvider _services = null;

        private Program()
        {
            _client = new DiscordSocketClient(new DiscordSocketConfig
            {
                // How much logging do you want to see?
                LogLevel = LogSeverity.Info,

                // If you or another service needs to do anything with messages
                // (eg. checking Reactions, checking the content of edited/deleted messages),
                // you must set the MessageCacheSize. You may adjust the number as needed.
                //MessageCacheSize = 50,

                // If your platform doesn't have native WebSockets,
                // add Discord.Net.Providers.WS4Net from NuGet,
                // add the `using` at the top, and uncomment this line:
                //WebSocketProvider = WS4NetProvider.Instance

                GatewayIntents =
                    GatewayIntents.Guilds |
                    GatewayIntents.GuildMembers |
                    GatewayIntents.GuildMessageReactions |
                    GatewayIntents.GuildMessages |
                    GatewayIntents.GuildVoiceStates,

                TotalShards = 1,
                MessageCacheSize = 0,
                ExclusiveBulkDelete = true,
                AlwaysDownloadUsers = true,
            });

            _commands = new CommandService(new CommandServiceConfig
            {
                // Again, log level:
                LogLevel = LogSeverity.Info,

                // There's a few more properties you can set,
                // for example, case-insensitive commands.
                CaseSensitiveCommands = false,
            });

            // Subscribe the logging handler to both the client and the CommandService.
            _client.Log += Log;
            _commands.Log += Log;

            // Setup your DI container.
            //_services = ConfigureServices();

        }

        // If any services require the client, or the CommandService, or something else you keep on hand,
        // pass them as parameters into this method as needed.
        // If this method is getting pretty long, you can seperate it out into another file using partials.
        /*private static IServiceProvider ConfigureServices()
        {
            var map = new ServiceCollection()
                // Repeat this for all the service classes
                // and other dependencies that your commands might need.
                .AddSingleton(new SomeServiceClass());

            // When all your required services are in the collection, build the container.
            // Tip: There's an overload taking in a 'validateScopes' bool to make sure
            // you haven't made any mistakes in your dependency graph.
            return map.BuildServiceProvider();
        }*/

        // Example of a logging handler. This can be re-used by addons
        // that ask for a Func<LogMessage, Task>.
        private static Task Log(LogMessage message)
        {
            switch (message.Severity)
            {
                case LogSeverity.Critical:
                case LogSeverity.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
                case LogSeverity.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case LogSeverity.Info:
                    Console.ForegroundColor = ConsoleColor.White;
                    break;
                case LogSeverity.Verbose:
                case LogSeverity.Debug:
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    break;
            }
            string data = $"{DateTime.Now,-19} [{message.Severity,8}] {message.Source}: {message.Message} {message.Exception}";

            Console.WriteLine(data);
            Console.ResetColor();

            File.AppendAllText(m_Path + @"/" + DateTime.Now.ToString("yyyy-MM-dd") + ".log", data + Environment.NewLine);

            // If you get an error saying 'CompletedTask' doesn't exist,
            // your project is targeting .NET 4.5.2 or lower. You'll need
            // to adjust your project's target framework to 4.6 or higher
            // (instructions for this are easily Googled).
            // If you *need* to run on .NET 4.5 for compat/other reasons,
            // the alternative is to 'return Task.Delay(0);' instead.
            return Task.CompletedTask;
        }

        private async Task MainAsync()
        {
            // Centralize the logic for commands into a separate method.
            await InitCommands();

            // Login and connect.
            await _client.LoginAsync(TokenType.Bot, token
                // < DO NOT HARDCODE YOUR TOKEN >
                /*Environment.GetEnvironmentVariable("DiscordToken")*/);
            await _client.StartAsync();

            // Wait infinitely so your bot actually stays connected.
            await Task.Delay(Timeout.Infinite);
        }

        private async Task InitCommands()
        {
            // Either search the program and add all Module classes that can be found.
            // Module classes MUST be marked 'public' or they will be ignored.
            // You also need to pass your 'IServiceProvider' instance now,
            // so make sure that's done before you get here.
            //await _commands.AddModulesAsync(Assembly.GetEntryAssembly(), _services);
            // Or add Modules manually if you prefer to be a little more explicit:
            await _commands.AddModuleAsync<InfoModule>(_services);
            // Note that the first one is 'Modules' (plural) and the second is 'Module' (singular).

            // Subscribe a handler to see if a message invokes a command.
            _client.MessageReceived += HandleCommandAsync;
            _client.UserJoined += AnnounceJoinedUser;
            _client.UserLeft += AnnounceLeftUser;
            _client.Ready += Client_Ready;
            _client.GuildMemberUpdated += Client_GuildMemberUpdated;
            _client.ReactionAdded += ReactionAdded;
            _client.ReactionRemoved += ReactionRemoved;
        }

        private async Task HandleCommandAsync(SocketMessage arg)
        {
            // Bail out if it's a System Message.
            SocketUserMessage msg = arg as SocketUserMessage;
            if (msg == null) return;

            // We don't want the bot to respond to itself or other bots.
            if (msg.Author.Id == _client.CurrentUser.Id || msg.Author.IsBot) return;

            var context = new SocketCommandContext(_client, msg);
            //await Log(new(LogSeverity.Info, msg.Author.ToString() + " in " + context.Channel.ToString(), msg.Content));

            string msgL = msg.Content.ToLower();
            if (piratedKeywords.Any(msgL.Contains))
            {
                await context.Channel.SendMessageAsync($"\u2620");
                await context.Channel.SendMessageAsync($"https://youtu.be/i8ju_10NkGY");
            }

            // Create a number to track where the prefix ends and the command begins
            int pos = 0;
            // Replace the '!' with whatever character
            // you want to prefix your commands with.
            // Uncomment the second half if you also want
            // commands to be invoked by mentioning the bot instead.
            if (msg.HasCharPrefix('!', ref pos) /* || msg.HasMentionPrefix(_client.CurrentUser, ref pos) */)
            {
                // Create a Command Context.
                //var context = new SocketCommandContext(_client, msg);

                // Execute the command. (result does not indicate a return value, 
                // rather an object stating if the command executed successfully).
                var result = await _commands.ExecuteAsync(context, pos, _services);

                // Uncomment the following lines if you want the bot
                // to send a message if it failed.
                // This does not catch errors from commands with 'RunMode.Async',
                // subscribe a handler for '_commands.CommandExecuted' to see those.
                //if (!result.IsSuccess && result.Error != CommandError.UnknownCommand)
                //    await msg.Channel.SendMessageAsync(result.ErrorReason);
            }

            if (msg.HasMentionPrefix(_client.CurrentUser, ref pos))
            {
                //var result = await _commands.ExecuteAsync(context, pos, _servicesMentions);

                string message = msg.Content[pos..].ToLower().Trim();

                Emote.TryParse(cultEmote, out var emote);

                if (message == "hi" || message.Contains("thank"))
                {
                    Random random = new();
                    int rnd = random.Next(0, 4);
                    string output = "";

                    if (rnd == 0) output = "Blessings.";
                    if (rnd == 1) output = "Go in peace.";
                    if (rnd == 2) output = "Blessings, brother / sister.";
                    if (rnd == 3) output = "Blessings, my child.";

                    await context.Channel.SendMessageAsync($"{msg.Author.Mention} {emote} {output}");
                }
                else if (message == "who")
                {
                    await context.Channel.SendFileAsync(m_Path + @"/a_joseph_seed.jpg", $"{msg.Author.Mention} {emote} I am your Father and you are my Children. Together, we will march to Eden's Gate.");
                }
                else if (message == "praise the father")
                {
                    Emote.TryParse(happyFatherEmote, out var happyFatherEmoteI);
                    await context.Channel.SendMessageAsync($"{emote} \uD83D\uDE0C {happyFatherEmoteI}");
                }
                else if (message == "quote")
                {
                    Random random = new();
                    int rnd = random.Next(0, 12);
                    string output = "";

                    if (rnd == 0) output = "I told you that God wouldn’t let you take me.";
                    if (rnd == 1) output = "I did not ask for this. I was chosen.";
                    if (rnd == 2) output = "I can save you. But you have to have faith.";
                    if (rnd == 3) output = "The collapse has begun. And we will take what we need. And we will preserve what we have. And we will kill all those who stand in our way.";
                    if (rnd == 4) output = "Something is coming... You can feel it, can't you?";
                    if (rnd == 5) output = "No one is coming to save you.";
                    if (rnd == 6) output = "I don't claim to be a perfect man, but I saw what was coming and I chose to act.";
                    if (rnd == 7) output = "The lord giveth and the lord...Taketh. Pain. Sacrifice. These are all part of his test.";
                    if (rnd == 8) output = "And I saw, behold it was a white horse… and hell followed with him.";
                    if (rnd == 9) output = "We will not let their greed, their immorality, their depravity, hurt us anymore.";
                    if (rnd == 10) output = "Despite all that you have done, you are not beyond salvation. You're not here by accident or by chance.";
                    if (rnd == 11) output = "Even those who fight against us seek salvation. You're proof of that.";

                    await context.Channel.SendMessageAsync($"{emote} {output}");
                }
                else if (message == "help")
                {
                    await Help(msg.Channel, _client.CurrentUser);
                }
                else
                {
                    await context.Channel.SendMessageAsync($"{msg.Author.Mention} {emote} I can't tell you more, ask any admin here.");
                }
            }

            if (msg.Content == _client.CurrentUser.Mention) // another way
            {
                Emote.TryParse(cultEmote, out var emote);
                await context.Channel.SendMessageAsync($"{msg.Author.Mention} {emote} How can I help you? Ask me {Format.Code("help")}.");
            }
        }

        private async Task AnnounceJoinedUser(SocketGuildUser user) //Welcomes the new user
        {
            var channel = _client.GetChannel(channelWelcome) as SocketTextChannel; // Gets the channel to send the message in
            await UserJoinedMsg(user, channel, true);

            ITextChannel channelRules = _client.GetChannel(Program.channelRules) as ITextChannel;
            ITextChannel channelRoles = _client.GetChannel(Program.channelRoles) as ITextChannel;
            await SendDM(user, channelRules, channelRoles);
        }

        private async Task AnnounceLeftUser(SocketGuildUser user)
        {
            if (user.IsBot || user.IsWebhook) return;
            var channel = _client.GetChannel(channelGoodbye) as SocketTextChannel;

            Emote.TryParse(cultEmote, out var cultEmoteI);

            EmbedBuilder builder = new EmbedBuilder();
            builder.WithTitle($"{cultEmoteI} Member left Eden's Gate");
            builder.AddField("Name", user.Mention + " " + user.ToString(), false);
            builder.WithThumbnailUrl(user.GetAvatarUrl());
            builder.WithColor(Color.Red);
            await channel.SendMessageAsync("My Children, a seal has been opened.", false, builder.Build());
        }

        private async Task Client_Ready()
        {
            //new Timer(_ => Status_Tick(), null, 0, 1000 * 30);
            System.Timers.Timer aTimer = new System.Timers.Timer();
            aTimer.Elapsed += new ElapsedEventHandler(Status_Tick);
            aTimer.Interval = 60000 * 30; // tick every 30mins
            aTimer.Enabled = true;
            Status_Tick(null, null);

            System.Timers.Timer bTimer = new System.Timers.Timer();
            bTimer.Elapsed += new ElapsedEventHandler(StatusCountdown_Tick);
            bTimer.Interval = 60000 * 60 * 12; //  tick every 12h
            bTimer.Enabled = true;
            StatusCountdown_Tick(null, null);

            System.Timers.Timer cTimer = new System.Timers.Timer();
            cTimer.Elapsed += new ElapsedEventHandler(StatusServer_Tick);
            cTimer.Interval = 60000 * 10; //  tick every 10mins
            cTimer.Enabled = true;
            StatusServer_Tick(null, null);

            await Task.CompletedTask;
        }

        private async void Status_Tick(object source, ElapsedEventArgs e)
        {
            string status = "";

            if (statusCnt == 0) status = "Relaxing...";
            if (statusCnt == 1) status = "Preaching at Joseph's Compound";
            if (statusCnt == 2) status = "Preaching at Eden's Convent";
            if (statusCnt == 3) status = "Visiting Veteran's Center";
            if (statusCnt == 4) status = "Seeing status of John's Gate";
            if (statusCnt == 5) status = "Checking Bliss at Faith's Gate";
            if (statusCnt == 6) status = "Helping at Jacob's Armory";
            if (statusCnt == 7) status = "Trying to convince Rye";
            if (statusCnt == 8) status = "Preaching at Joseph's Word";
            if (statusCnt == 9) status = "Relaxing...";

            statusCnt++;

            if (statusCnt > 9)
                statusCnt = 0;

            await _client.SetGameAsync(status, null, ActivityType.Playing);
        }

        private async void StatusCountdown_Tick(object source, ElapsedEventArgs e)
        {
            //if (countdownMessageID == 0)
            //    return;

            var channel = _client.GetChannel(channelInfo) as ISocketMessageChannel;

            var msg = await channel.GetMessageAsync(countdownMessageID);

            DateTime dt = new(2021, 10, 7);
            int daysSt = (dt - DateTime.UtcNow).Days;

            var dateSpan = DateTimeSpan.CompareDates(dt, DateTime.UtcNow);

            string time = dateSpan.ToFormattedString(false);

            string onlyDay = daysSt == 1 ? " day" : " days";

            Emote.TryParse(cultEmote, out var cultEmoteI);
            await channel.ModifyMessageAsync(countdownMessageID, msg => msg.Content = $"{cultEmoteI} You will meet Antón Castillo on {Format.Bold(dt.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")))}, that's {Format.Bold(time)}or {Format.Bold(daysSt.ToString() + onlyDay)}.");
            //await msg.ModifyAsync(msg => msg.Content = $"{cultEmoteI} You will meet Antón Castillo on {Format.Bold(dt.ToLongDateString())}, that's {Format.Bold(time)}or {Format.Bold(daysSt.ToString())} days.");
        }
        
        private async void StatusServer_Tick(object source, ElapsedEventArgs e)
        {
            var chMembers = _client.GetChannel(channelInfoMembers) as SocketVoiceChannel;
            var chEmojis = _client.GetChannel(channelInfoEmojis) as SocketVoiceChannel;
            var chHeralds = _client.GetChannel(channelInfoHeralds) as SocketVoiceChannel;
            var chModders = _client.GetChannel(channelInfoModders) as SocketVoiceChannel;
            var chBoostTier = _client.GetChannel(channelInfoBoostTier) as SocketVoiceChannel;

            var guild = chMembers.Guild;

            await guild.DownloadUsersAsync();

            string membersCnt = guild.Users.Where(u => !u.IsBot).Count().ToString();
            string emojisCnt = guild.Emotes.Count.ToString();
            string heraldsCnt = guild.Users.Where(u => u.Roles.Any(r => r.Id == boostRole)).Count().ToString();
            string moddersCnt = guild.Users.Where(u => u.Roles.Any(r => r.Id == modderRole)).Count().ToString();
            string boostTierCnt = "";
            if (guild.PremiumTier == PremiumTier.None) boostTierCnt = "0";
            if (guild.PremiumTier == PremiumTier.Tier1) boostTierCnt = "1";
            if (guild.PremiumTier == PremiumTier.Tier2) boostTierCnt = "2";
            if (guild.PremiumTier == PremiumTier.Tier3) boostTierCnt = "3";

            /*string members = $"\uD83D\uDE0E Peggies: {membersCnt}";
            string emojis = $"\uD83D\uDCAF Emojis: {emojisCnt}";
            string heralds = $"\uD83D\uDC8E Heralds: {heraldsCnt}";
            string modders = $"\uD83D\uDD29 Modders: {moddersCnt}";*/

            if (chMembers.Name.Split(':')[1].Trim() != membersCnt)
                await chMembers.ModifyAsync(prop => prop.Name = $"{chMembers.Name.Split(':')[0]}: {membersCnt}");

            if (chEmojis.Name.Split(':')[1].Trim() != emojisCnt)
                await chEmojis.ModifyAsync(prop => prop.Name = $"{chEmojis.Name.Split(':')[0]}: {emojisCnt}");

            if (chHeralds.Name.Split(':')[1].Trim() != heraldsCnt)
                await chHeralds.ModifyAsync(prop => prop.Name = $"{chHeralds.Name.Split(':')[0]}: {heraldsCnt}");

            if (chModders.Name.Split(':')[1].Trim() != moddersCnt)
                await chModders.ModifyAsync(prop => prop.Name = $"{chModders.Name.Split(':')[0]}: {moddersCnt}");

            if (chBoostTier.Name.Split(':')[1].Trim() != boostTierCnt)
                await chBoostTier.ModifyAsync(prop => prop.Name = $"{chBoostTier.Name.Split(':')[0]}: {boostTierCnt}");


            if (DateTime.UtcNow.Hour == 12 && dailyText)
            {
                var chChat = _client.GetChannel(channelChat) as ISocketMessageChannel;
                await DailyText(chChat);
                dailyText = false;
            }
            if (DateTime.UtcNow.Hour != 12 && !dailyText)
                dailyText = true;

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

        private async Task Client_GuildMemberUpdated(SocketGuildUser before, SocketGuildUser after)
        {
            bool oldHasRole = before.Roles.Any(r => r.Id == boostRole);
            bool newHasRole = after.Roles.Any(r => r.Id == boostRole);

            if (!oldHasRole && newHasRole)
            {
                SocketTextChannel channel = _client.GetChannel(channelChat) as SocketTextChannel;

                Emote.TryParse(cultEmote, out var cultEmoteI);
                Emote.TryParse(boostEmote, out var boostEmoteI);
                await channel.SendMessageAsync($"{cultEmoteI} My Children, this kind member {after.Mention} keeps our Garden green. {after.Mention} become our next herald {boostEmoteI}.");
            }

            if (oldHasRole && !newHasRole)
            {
                SocketTextChannel channel = _client.GetChannel(channelChat) as SocketTextChannel;

                Emote.TryParse(cultEmote, out var cultEmoteI);
                await channel.SendMessageAsync($"{cultEmoteI} My Children, we lost our herald {before.Mention}, join together and prepare for The Collapse.");
            }
        }

        private async Task ReactionAdded(Cacheable<IUserMessage, UInt64> message, ISocketMessageChannel channel, SocketReaction reaction)
        {
            if (message.Id == rolesMessageID)
            {
                var user = reaction.User.Value;

                if (reaction.Emote.Name == "\uD83D\uDE0F") await (user as IGuildUser).AddRoleAsync(nsfwRole);
                if (reaction.Emote.Name == "Highwaymen") await (user as IGuildUser).AddRoleAsync(facHighwaymenRole);
                if (reaction.Emote.Name == "Scavengers") await (user as IGuildUser).AddRoleAsync(facScavengersRole);
                if (reaction.Emote.Name == "Cult") await (user as IGuildUser).AddRoleAsync(facEdensGateRole);
                if (reaction.Emote.Name == "Resistance") await (user as IGuildUser).AddRoleAsync(facResistanceRole);
                if (reaction.Emote.Name == "RoyalArmy") await (user as IGuildUser).AddRoleAsync(facPagansRoyalArmyRole);
                if (reaction.Emote.Name == "GoldenPath") await (user as IGuildUser).AddRoleAsync(facGoldenPathRole);
                if (reaction.Emote.Name == "Pirates") await (user as IGuildUser).AddRoleAsync(facPiratesRole);
                if (reaction.Emote.Name == "Privateers") await (user as IGuildUser).AddRoleAsync(facPrivateersRole);
                if (reaction.Emote.Name == "Rakyat") await (user as IGuildUser).AddRoleAsync(facRakyatRole);
                if (reaction.Emote.Name == "UFLL") await (user as IGuildUser).AddRoleAsync(facUFLLRole);
                if (reaction.Emote.Name == "APR") await (user as IGuildUser).AddRoleAsync(facAPRRole);
                if (reaction.Emote.Name == "KriegerCorp") await (user as IGuildUser).AddRoleAsync(facKriegerCorpRole);
            }
        }

        private async Task ReactionRemoved(Cacheable<IUserMessage, UInt64> message, ISocketMessageChannel channel, SocketReaction reaction)
        {
            if (message.Id == rolesMessageID)
            {
                var user = reaction.User.Value;

                if (reaction.Emote.Name == "\uD83D\uDE0F") await (user as IGuildUser).RemoveRoleAsync(nsfwRole);
                if (reaction.Emote.Name == "Highwaymen") await (user as IGuildUser).RemoveRoleAsync(facHighwaymenRole);
                if (reaction.Emote.Name == "Scavengers") await (user as IGuildUser).RemoveRoleAsync(facScavengersRole);
                if (reaction.Emote.Name == "Cult") await (user as IGuildUser).RemoveRoleAsync(facEdensGateRole);
                if (reaction.Emote.Name == "Resistance") await (user as IGuildUser).RemoveRoleAsync(facResistanceRole);
                if (reaction.Emote.Name == "RoyalArmy") await (user as IGuildUser).RemoveRoleAsync(facPagansRoyalArmyRole);
                if (reaction.Emote.Name == "GoldenPath") await (user as IGuildUser).RemoveRoleAsync(facGoldenPathRole);
                if (reaction.Emote.Name == "Pirates") await (user as IGuildUser).RemoveRoleAsync(facPiratesRole);
                if (reaction.Emote.Name == "Privateers") await (user as IGuildUser).RemoveRoleAsync(facPrivateersRole);
                if (reaction.Emote.Name == "Rakyat") await (user as IGuildUser).RemoveRoleAsync(facRakyatRole);
                if (reaction.Emote.Name == "UFLL") await (user as IGuildUser).RemoveRoleAsync(facUFLLRole);
                if (reaction.Emote.Name == "APR") await (user as IGuildUser).RemoveRoleAsync(facAPRRole);
                if (reaction.Emote.Name == "KriegerCorp") await (user as IGuildUser).RemoveRoleAsync(facKriegerCorpRole);
            }
        }



        public static async Task UserJoinedMsg(SocketGuildUser user, SocketTextChannel channel, bool welcome)
        {
            if ((user.IsBot || user.IsWebhook) && welcome) return;

            var dateSpan = DateTimeSpan.CompareDates(user.CreatedAt.DateTime, DateTime.UtcNow);
            string time = dateSpan.ToFormattedString();

            Emote.TryParse(cultEmote, out var cultEmoteI);

            EmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} {(welcome ? "New member" : "Member")} of Eden's Gate");
            builder.AddField("Name", user.Mention + " " + user.ToString(), false);
            builder.AddField("Account age", time, !welcome);
            builder.AddField("Created on", user.CreatedAt.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), !welcome);

            if (!welcome)
            {
                dateSpan = DateTimeSpan.CompareDates(user.JoinedAt?.DateTime ?? DateTime.UtcNow, DateTime.UtcNow);
                time = dateSpan.ToFormattedString();

                builder.AddField("Member for", time, true);
                builder.AddField("Joined at", user.JoinedAt?.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), true);

                var boostSince = user.PremiumSince;
                if (boostSince != null)
                    builder.AddField("Booster since", user.PremiumSince?.DateTime.ToString("dddd, dd MMMM yyyy", new CultureInfo("en")), true);
                
                builder.AddField("User ID", user.Id.ToString(), true);
            }
            
            builder.WithThumbnailUrl(user.GetAvatarUrl());
            builder.WithColor(Color.Green);
            await channel.SendMessageAsync(welcome ? "My Children, new member came to us." : "", false, builder.Build());
        }

        public static async Task SendDM(SocketGuildUser user, ITextChannel rules, ITextChannel roles)
        {
            await user.SendMessageAsync($"Welcome to {Format.Bold("Far Cry Modding")} Discord server! Have a great time here \uD83D\uDE09{Environment.NewLine}{Environment.NewLine}Head over {rules.Mention} for how to behave on the server.{Environment.NewLine}Take a look to {roles.Mention} to assign a role with a faction from Far Cry games you like and show it to other members.{Environment.NewLine}Oh, and don't forget to invite your friends to the server as well! https://discord.gg/fTtgQezapG");
        }

        public static async Task Help(ISocketMessageChannel channel, SocketSelfUser user)
        {
            Emote.TryParse(cultEmote, out var cultEmoteI);

            EmbedBuilder builder = new();
            builder.WithTitle($"{cultEmoteI} Help");
            builder.WithDescription("List of available commands of Joseph Seed bot.");
            builder.AddField("Convert values to BinHex", $"Syntax: {Format.Code("!binhex <type> <value>") + Environment.NewLine}Example: {Format.Code("!binhex Int32 1300")}", false);
            builder.AddField("Convert values to readable", $"Syntax: {Format.Code("!readable <type> <value>") + Environment.NewLine}Example: {Format.Code("!readable Int32 14050000")}", false);
            builder.AddField("Create CRC of a value", $"Syntax: {Format.Code("!crc <32 or 64> <value>") + Environment.NewLine}Example: {Format.Code("!crc 32 example_value")}", false);
            builder.AddField("Swap BinHex string endianness", $"Syntax: {Format.Code("!swap <value>") + Environment.NewLine}Example: {Format.Code("!swap 14050000")}", false);
            builder.AddField("Lookup for a value of a hash", $"Syntax: {Format.Code("!lookup <string or file or file5> <value>") + Environment.NewLine}Example: {Format.Code("!lookup string C6F72FC2")}", false);
            builder.AddField("Find sector ID from position", $"Syntax: {Format.Code("!sector <vector 2D position>") + Environment.NewLine}Example: {Format.Code("!sector -1300,-800")}", false);
            builder.AddField("Info about user", $"Syntax: {Format.Code("!user <name or ID>") + Environment.NewLine}Example: {Format.Code("!user ArmanIII")}", false);
            builder.AddField("How long the bot is running", $"Syntax: {Format.Code("!runs")}", false);
            builder.AddField("Bot version", $"Syntax: {Format.Code("!version")}", false);
            builder.AddField("List of <type>", "UInt16, Int16, UInt32, Int32, UInt64, Int64, Float32, Float64, Vector2, Vector3, Vector4, String, Enum, Hash32, Hash64, Id32, Id64, ComputeHash32, ComputeHash64", false);
            builder.WithThumbnailUrl(user.GetAvatarUrl());
            builder.WithColor(Color.Green);
            await channel.SendMessageAsync("", false, builder.Build());
        }

        public static async Task DailyText(ISocketMessageChannel channel)
        {
            DateTime dt = new(2021, 7, 31);
            int daysSt = (DateTime.UtcNow - dt).Days;
            int selPg = daysSt % 20;
            int selSr = daysSt % 20;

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

            Emote.TryParse(cultEmote, out var cultEmoteI);

            if (pilgrimageTitle != "")
            {
                EmbedBuilder builder = new();
                builder.WithTitle($"{cultEmoteI} {pilgrimageTitle}");
                builder.WithDescription(pilgrimageDesc);
                builder.WithThumbnailUrl($"attachment://{Path.GetFileName("a_pilgrimage.jpg")}");
                builder.WithColor(70, 155, 70);
                builder.WithFooter($"The Pilgrimage • Station {selPg + 1} of 13");
                await channel.SendFileAsync(m_Path + @"/a_pilgrimage.jpg", "My Children, let's remind Eden's Gate.", false, builder.Build());
            }

            if (sermonDesc != "")
            {
                EmbedBuilder builder = new();
                builder.WithTitle($"{cultEmoteI} Sermon from the Project at Eden's Gate");
                builder.WithDescription(sermonDesc);
                builder.WithThumbnailUrl($"attachment://{Path.GetFileName("a_sermon.png")}");
                builder.WithColor(220, 220, 220);
                builder.WithFooter($"Project at Eden's Gate • Sermon {selSr + 1} of 14");
                await channel.SendFileAsync(m_Path + @"/a_sermon.png", "", false, builder.Build());
            }
        }
    }

    public class InfoModule : ModuleBase<SocketCommandContext>
    {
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

        [Command("saychannel")]
        [Summary("saychannel")]
        public async Task SayChannelAsync(string channelID, [Remainder] string message)
        {
            if (Context.User is SocketGuildUser callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Name == "Admin"))
                {
                    await Context.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            await Context.Guild.GetTextChannel(ulong.Parse(channelID)).SendMessageAsync(message);
        }

        [Command("boost")]
        [Summary("boost")]
        public async Task BoostAsync(string channelID, ulong userID)
        {
            if (Context.User is SocketGuildUser callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Name == "Admin"))
                {
                    await Context.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            var user = Context.Guild.GetUser(userID);

            Emote.TryParse(Program.cultEmote, out var cultEmoteI);
            Emote.TryParse(Program.boostEmote, out var boostEmoteI);
            await Context.Guild.GetTextChannel(ulong.Parse(channelID)).SendMessageAsync($"{cultEmoteI} My Children, this kind member {user.Mention} keeps our Garden green. {user.Mention} become our next herald {boostEmoteI}.");
        }

        [Command("welcome")]
        [Summary("welcome")]
        public async Task WelcomeAsync(ulong userID)
        {
            if (Context.User is SocketGuildUser callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Name == "Admin"))
                {
                    await Context.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            var user = Context.Guild.GetUser(userID);
            var channel = Context.Guild.GetTextChannel(Program.channelWelcome);

            await Program.UserJoinedMsg(user, channel, true);
        }

        [Command("welcomedm")]
        [Summary("welcomedm")]
        public async Task WelcomeDMAsync(ulong userID)
        {
            if (Context.User is SocketGuildUser callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Name == "Admin"))
                {
                    await Context.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            SocketGuildUser user = Context.Guild.GetUser(userID);
            ITextChannel channelRules = Context.Guild.GetTextChannel(Program.channelRules);
            ITextChannel channelRoles = Context.Guild.GetTextChannel(Program.channelRoles);

            await Program.SendDM(user, channelRules, channelRoles);
        }

        [Command("test")]
        [Summary("test")]
        public async Task TestAsync()
        {
            if (Context.User is SocketGuildUser callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Name == "Admin"))
                {
                    await Context.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return;
                }
            }

            await Program.DailyText(Context.Channel);
        }



        [Command("help")]
        [Summary("Show help.")]
        public async Task HelpAsync()
        {
            await Program.Help(Context.Channel, Context.Client.CurrentUser);
        }

        [Command("runs")]
        [Summary("Show how long the bot is running.")]
        public async Task RunsAsync()
        {
            var runs = DateTime.UtcNow - Process.GetCurrentProcess().StartTime.ToUniversalTime();
            Emote.TryParse(Program.cultEmote, out var emote);
            await Context.Channel.SendMessageAsync($"{emote} I got up before {runs.ToReadableString()}, it was {Process.GetCurrentProcess().StartTime.ToUniversalTime().ToString("dddd, dd MMMM yyyy HH:mm:ss", new CultureInfo("en"))}");
        }

        [Command("system")]
        [Summary("Show info about system.")]
        public async Task SystemAsync()
        {
            string model = "";
            string proc_name = "";

            List<string> fileLines = File.ReadAllLines("/proc/cpuinfo").ToList();
            foreach (string line in fileLines)
            {
                if (String.IsNullOrEmpty(line)) continue;

                string[] parts = line.Split(':');
                if (parts.Length != 2) continue;

                string keyName = parts[0].Replace(" ", String.Empty).Trim();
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

            await Context.Channel.SendMessageAsync($"{Format.Bold(model)}{Environment.NewLine}{Format.Code(proc_name + Environment.NewLine + proc_info + Environment.NewLine + mem + Environment.NewLine + $"Uptime: {uptime_all}It is {uptime_duration}Started on {uptime_date}CPU temp: {temp_dec}°C")}");
        }

        [Command("version")]
        [Summary("Get bot version.")]
        public async Task VersionAsync()
        {
            Emote.TryParse(Program.cultEmote, out var cultEmoteI);
            await Context.Channel.SendMessageAsync($"{cultEmoteI} {Program.version}");
        }

        [Command("user")]
        [Alias("userinfo", "whois", "member")]
        [Summary("Get info about an user.")]
        public async Task UserAsync(SocketGuildUser user /*ulong userID*/)
        {
            //var user = Context.Guild.GetUser(userID);
            await Program.UserJoinedMsg(user, Context.Channel as SocketTextChannel, false);
        }

        [Command("fix")]
        [Summary("Say fast fixes.")]
        public async Task FixAsync()
        {
            Emote.TryParse(Program.cultEmote, out var emote);
            await Context.Channel.SendMessageAsync($"{emote} Try delete the following folder {Format.Code(@"C:\Users\<Windows profile name>\AppData\Local\Temp\.net\")}");
        }

        [Command("sector")]
        [Summary("Return worldsector ID from position.")]
        public async Task SectorAsync(string position)
        {
            string[] readedSplit = position.Split(',');

            double sourceX = double.Parse(readedSplit[0], CultureInfo.InvariantCulture);
            double sourceY = double.Parse(readedSplit[1], CultureInfo.InvariantCulture);

            if (sourceX < -5120.0)
            {
                await Context.Channel.SendMessageAsync($"\u2757 X position is out of bounds of terrain. It must be higher than -5120.");
                return;
            }
            if (sourceY < -5120.0)
            {
                await Context.Channel.SendMessageAsync($"\u2757 Y position is out of bounds of terrain. It must be higher than -5120.");
                return;
            }
            if (sourceX > 5119.9)
            {
                await Context.Channel.SendMessageAsync($"\u2757 X position is out of bounds of terrain. It must be lower than 5120.");
                return;
            }
            if (sourceY > 5119.9)
            {
                await Context.Channel.SendMessageAsync($"\u2757 Y position is out of bounds of terrain. It must be lower than 5120.");
                return;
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

            Emote.TryParse(Program.cultEmote, out var emote);
            await Context.Channel.SendMessageAsync($"{emote} Position {Format.Bold(position)} is located in sector {Format.Bold(sectChar[mainSectChar] + mainSectNum.ToString())}, world sector ID {Format.Bold(sectID.ToString())} and its coordinates {Format.Bold($"X{sectX}Y{sectY}")}.");
        }

        [Command("crc")]
        [Summary("Make CRC from entered string.")]
        public async Task CrcAsync(int type, [Remainder] string message)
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
                await Context.Channel.SendMessageAsync($"\u2757 Bad usage.");
                return;
            }

            string warn = "";
            //if (message != message.ToLower())
            //    warn = $"{Environment.NewLine}{Format.Italics("NOTE: Filepath must be lowercase otherwise it will not work.")}";

            Emote.TryParse(Program.cultEmote, out var emote);
            await Context.Channel.SendMessageAsync($"{emote} CRC{type} value of {Format.Code(message)} is in DEC {Format.Bold(outputDEC)}, in HEX {Format.Bold(outputHEX)} and in BinHex {Format.Bold(outputBinHEX)}{warn}");
        }

        [Command("readable")]
        [Summary("Convert a BinHex value to defined type.")]
        public async Task ReadableAsync(string type, string value)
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

                Emote.TryParse(Program.cultEmote, out var emote);
                await Context.Channel.SendMessageAsync($"{emote} Converted value of BinHex {Format.Code(value)} is {Format.Bold(output)}");
            }
            catch (Exception)
            {
                await Context.Channel.SendMessageAsync($"\u2757 Bad usage.");
            }
        }

        [Command("binhex")]
        [Summary("Convert a defined type to BinHex value.")]
        public async Task BinHexAsync(string type, [Remainder] string value)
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

                Emote.TryParse(Program.cultEmote, out var emote);
                await Context.Channel.SendMessageAsync($"{emote} Converted value of {Format.Code(value)} is in BinHex {Format.Bold(output)}");
            }
            catch (Exception)
            {
                await Context.Channel.SendMessageAsync($"\u2757 Bad usage.");
            }
        }

        [Command("lookup")]
        [Summary("Will search in known filelist or in known strings list for entered hash.")]
        public async Task LookupAsync(string type, string hash)
        {
            Emote.TryParse(Program.cultEmote, out var emote);
            var message = await Context.Channel.SendMessageAsync($"{emote} {Format.Italics("Searching...")}");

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
                        message.ModifyAsync(msg => msg.Content = $"{emote} For {hashType} {Format.Code(hash)} there isn't any known string or filename.");
                    else
                        message.ModifyAsync(msg => msg.Content = $"{emote} {Format.Code(hash)} is {hashType} for {Format.Code(output)}");
                }
                catch (Exception)
                {
                    message.ModifyAsync(msg => msg.Content = $"\u2757 Bad usage.");
                }
            });

            cont.Start();
        }

        [Command("swap")]
        [Alias("reverse")]
        [Summary("Swap HEX string endianness.")]
        public async Task SwapAsync(string hex)
        {
            try
            {
                byte[] bytes = hex.StringToByteArray();

                bytes = bytes.Reverse().ToArray();

                string output = bytes.ByteArrayToHexViaLookup32();

                Emote.TryParse(Program.cultEmote, out var emote);
                await Context.Channel.SendMessageAsync($"{emote} Reversed HEX string is {Format.Code(output)}");
            }
            catch (Exception)
            {
                await Context.Channel.SendMessageAsync($"\u2757 Bad usage.");
            }
        }
    }

    //=================================================================================================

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
        public static string ToFormattedString(this DateTimeSpan dateSpan, bool includeHoursMinutes = true)
        {
            string time = "";

            if (dateSpan.Years > 0) time += dateSpan.Years + " year" + (dateSpan.Years == 1 ? "" : "s") + " ";
            if (dateSpan.Months > 0) time += dateSpan.Months + " month" + (dateSpan.Months == 1 ? "" : "s") + " ";
            if (dateSpan.Days > 0) time += dateSpan.Days + " day" + (dateSpan.Days == 1 ? "" : "s") + " ";

            if (dateSpan.Years == 0 && dateSpan.Months == 0 && includeHoursMinutes)
            {
                if (dateSpan.Hours > 0) time += dateSpan.Hours + " hour" + (dateSpan.Hours == 1 ? "" : "s") + " ";

                if (dateSpan.Days == 0)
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
}
