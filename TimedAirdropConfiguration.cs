using Rocket.API;

namespace Emqo.TimedAirdrop
{
    public class TimedAirdropConfiguration : IRocketPluginConfiguration
    {
        public const string DefaultCommandPermission = "callair";
        public const string DefaultVipPermission = "timedairdrop.vip";
        public const string DefaultSvipPermission = "timedairdrop.svip";
        public const string DefaultAdminPermission = "timedairdrop.admin";

        public string CommandPermission { get; set; } = DefaultCommandPermission;
        public string VipPermission { get; set; } = DefaultVipPermission;
        public string SvipPermission { get; set; } = DefaultSvipPermission;
        public string AdminPermission { get; set; } = DefaultAdminPermission;
        public int VipCooldownHours { get; set; } = 12;
        public int SvipCooldownHours { get; set; } = 4;
        public float AirdropRadius { get; set; } = 128f;
        public bool ShowAirdropCoordinates { get; set; } = true;

        public void LoadDefaults()
        {
            CommandPermission = DefaultCommandPermission;
            VipPermission = DefaultVipPermission;
            SvipPermission = DefaultSvipPermission;
            AdminPermission = DefaultAdminPermission;
            VipCooldownHours = 12;
            SvipCooldownHours = 4;
            AirdropRadius = 128f;
            ShowAirdropCoordinates = true;
        }

        public void ApplyMissingDefaults()
        {
            if (string.IsNullOrWhiteSpace(CommandPermission))
                CommandPermission = DefaultCommandPermission;
            if (string.IsNullOrWhiteSpace(VipPermission))
                VipPermission = DefaultVipPermission;
            if (string.IsNullOrWhiteSpace(SvipPermission))
                SvipPermission = DefaultSvipPermission;
            if (string.IsNullOrWhiteSpace(AdminPermission))
                AdminPermission = DefaultAdminPermission;
            if (VipCooldownHours <= 0)
                VipCooldownHours = 12;
            if (SvipCooldownHours <= 0)
                SvipCooldownHours = 4;
            if (AirdropRadius <= 0f)
                AirdropRadius = 128f;
        }
    }
}
