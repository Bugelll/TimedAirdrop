import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]


def read(name: str) -> str:
    return (ROOT / name).read_text(encoding="utf-8-sig")


class TimedAirdropSourceContractTests(unittest.TestCase):
    def test_command_declares_configurable_callair_permission(self):
        command = read("CommandAirdrop.cs")
        config = read("TimedAirdropConfiguration.cs")

        self.assertIn('DefaultCommandPermission = "callair"', config)
        self.assertIn('Permissions => new List<string> { GetConfig().CommandPermission }', command)

    def test_configuration_exposes_expected_defaults(self):
        config = read("TimedAirdropConfiguration.cs")

        self.assertIn('DefaultVipPermission = "timedairdrop.vip"', config)
        self.assertIn('DefaultSvipPermission = "timedairdrop.svip"', config)
        self.assertIn('DefaultAdminPermission = "timedairdrop.admin"', config)
        self.assertIn('VipCooldownHours = 12', config)
        self.assertIn('SvipCooldownHours = 4', config)
        self.assertIn('AirdropRadius = 128f', config)
        self.assertIn('ShowAirdropCoordinates = true', config)
        self.assertIn('ApplyMissingDefaults()', config)

    def test_admin_permission_bypasses_cooldown_and_does_not_record_cooldown(self):
        command = read("CommandAirdrop.cs")
        readme = read("README.md")

        self.assertIn('player.HasPermission(config.AdminPermission)', command)
        self.assertIn('bool bypassesCooldown = isAdmin;', command)
        self.assertIn('if (!bypassesCooldown && Cooldowns.TryGetValue', command)
        self.assertIn('if (!bypassesCooldown)', command)
        self.assertIn('`timedairdrop.admin`', readme)
        self.assertIn('不写入冷却记录', readme)

    def test_airdrop_node_reflection_failure_is_guarded(self):
        command = read("CommandAirdrop.cs")

        self.assertIn('AirdropNodesField == null', command)
        self.assertIn('try', command)
        self.assertIn('Failed to read airdrop nodes', command)
        self.assertIn('当前游戏版本不兼容', command)

    def test_successful_non_admin_use_persists_cooldown_immediately(self):
        command = read("CommandAirdrop.cs")
        plugin = read("TimedAirdropPlugin.cs")

        self.assertIn('PersistCooldowns', plugin)
        self.assertIn('TimedAirdropPlugin.Instance?.PersistCooldowns();', command)
        self.assertNotIn('SaveCooldownsImmediately', command)


if __name__ == "__main__":
    unittest.main(verbosity=2)
