using Rocket.API;
using Rocket.Unturned.Chat;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Emqo.TimedAirdrop
{
    public class CommandAirdrop : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public string Name => "callair";
        public string Help => "召唤空投到地图随机位置";
        public string Syntax => "";
        public List<string> Aliases => new List<string>();
        public List<string> Permissions => new List<string> { GetConfig().CommandPermission };

        public static Dictionary<CSteamID, DateTime> Cooldowns = new Dictionary<CSteamID, DateTime>();

        private static readonly FieldInfo AirdropNodesField = typeof(LevelManager).GetField("airdropNodes", BindingFlags.Static | BindingFlags.NonPublic);

        private static TimedAirdropConfiguration GetConfig()
        {
            var config = TimedAirdropPlugin.Instance?.Configuration.Instance ?? new TimedAirdropConfiguration();
            if (TimedAirdropPlugin.Instance == null)
                config.LoadDefaults();
            config.ApplyMissingDefaults();
            return config;
        }

        public void Execute(IRocketPlayer caller, string[] command)
        {
            var config = GetConfig();
            var player = (UnturnedPlayer)caller;
            var steamId = player.CSteamID;

            bool isAdmin = player.HasPermission(config.AdminPermission);
            bool isSvip = player.HasPermission(config.SvipPermission);
            bool isVip = player.HasPermission(config.VipPermission);
            bool bypassesCooldown = isAdmin;

            if (!isAdmin && !isSvip && !isVip)
            {
                UnturnedChat.Say(player, "你没有权限使用此命令！", UnityEngine.Color.red);
                return;
            }

            int cooldownHours = isSvip ? config.SvipCooldownHours : config.VipCooldownHours;

            if (!bypassesCooldown && Cooldowns.TryGetValue(steamId, out DateTime lastUse))
            {
                var remaining = lastUse.AddHours(cooldownHours) - DateTime.Now;
                if (remaining.TotalSeconds > 0)
                {
                    UnturnedChat.Say(player, $"冷却中！剩余时间: {remaining.Hours}小时{remaining.Minutes}分钟", UnityEngine.Color.yellow);
                    return;
                }
            }

            if (AirdropNodesField == null)
            {
                UnturnedChat.Say(player, "当前游戏版本不兼容：无法读取地图空投点！", UnityEngine.Color.red);
                return;
            }

            List<AirdropDevkitNode> nodes;
            try
            {
                nodes = AirdropNodesField.GetValue(null) as List<AirdropDevkitNode>;
            }
            catch (Exception ex)
            {
                Rocket.Core.Logging.Logger.LogError($"Failed to read airdrop nodes: {ex.Message}");
                UnturnedChat.Say(player, "当前游戏版本不兼容：读取地图空投点失败！", UnityEngine.Color.red);
                return;
            }

            if (nodes == null || nodes.Count == 0)
            {
                UnturnedChat.Say(player, "地图没有空投点！", UnityEngine.Color.red);
                return;
            }

            var node = nodes[UnityEngine.Random.Range(0, nodes.Count)];
            var point = node.transform.position;

            LevelManager.airdrop(point, node.id, config.AirdropRadius);

            if (!bypassesCooldown)
            {
                Cooldowns[steamId] = DateTime.Now;
                TimedAirdropPlugin.Instance?.PersistCooldowns();
            }

            if (config.ShowAirdropCoordinates)
                UnturnedChat.Say(player, $"空投将投放在 ({point.x:F0}, {point.y:F0}, {point.z:F0}) 坐标", UnityEngine.Color.green);
            else
                UnturnedChat.Say(player, "空投已经开始投放！", UnityEngine.Color.green);
        }
    }
}
