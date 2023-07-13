using DSharpPlus;
using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using DSharpPlus.SlashCommands;
using System.Linq;
using System.Threading.Tasks;

namespace JosephSeedBot
{
    public class RequireGuildSlashAttribute : SlashCheckBaseAttribute
    {
        public RequireGuildSlashAttribute()
        {
        }

        public override async Task<bool> ExecuteChecksAsync(InteractionContext ctx)
        {
            if (ctx.Guild == null)
            {
                await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);
                await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent("\u2757 You can't use that here."));
            }
            return ctx.Guild is not null;
        }
    }

    public class RequireGuildContextAttribute : ContextMenuCheckBaseAttribute
    {
        public RequireGuildContextAttribute()
        {
        }

        public override async Task<bool> ExecuteChecksAsync(ContextMenuContext ctx)
        {
            if (ctx.Guild == null)
            {
                await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);
                await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent("\u2757 You can't use that here."));
            }
            return ctx.Guild is not null;
        }
    }

    public class RequireAdminRoleAttribute : ContextMenuCheckBaseAttribute
    {
        public RequireAdminRoleAttribute()
        {
        }

        public override async Task<bool> ExecuteChecksAsync(ContextMenuContext ctx)
        {
            if (ctx.Member is DiscordMember callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Id == Program.ownerRole || r.Id == Program.adminRole || r.Id == Program.moderatorRole))
                {
                    await ctx.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource);
                    await ctx.EditResponseAsync(new DiscordWebhookBuilder().WithContent("\u2757 You can't use that."));
                    return false;
                }
            }

            return true;
        }
    }

    public class RequireAdminRoleCommandsAttribute : CheckBaseAttribute
    {
        public RequireAdminRoleCommandsAttribute()
        {
        }

        public override async Task<bool> ExecuteCheckAsync(CommandContext ctx, bool help)
        {
            if (ctx.User is DiscordMember callerUser)
            {
                if (!callerUser.Roles.Any(r => r.Id == Program.ownerRole || r.Id == Program.adminRole || r.Id == Program.moderatorRole))
                {
                    await ctx.Channel.SendMessageAsync($"\u2757 You can't use that.");
                    return false;
                }
            }

            return true;
        }
    }
}
