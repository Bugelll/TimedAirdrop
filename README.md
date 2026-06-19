# TimedAirdrop

Unturned Rocket 插件，允许 VIP/SVIP 玩家召唤空投，并允许管理人员在活动期间绕过冷却批量召唤空投。

## 功能

- `/callair` 命令召唤空投到地图随机位置
- VIP 玩家默认冷却时间 12 小时，SVIP 玩家默认 4 小时
- 管理人员权限可绕过冷却时间，不写入冷却记录，适合活动批量生产空投
- 冷却时间持久化；普通 VIP/SVIP 成功召唤后会立即写入 `cooldowns.json`，服务器重启后保留
- 冷却时间、权限名、空投参数、坐标显示等可在配置中调整
- 对 Unturned 内部空投点字段读取失败做兼容性保护，避免直接报错

## 权限

| 权限 | 说明 |
|------|------|
| `callair` | 允许执行命令（建议加到 default 组，或按服规分配） |
| `timedairdrop.vip` | VIP，默认 12 小时冷却 |
| `timedairdrop.svip` | SVIP，默认 4 小时冷却 |
| `timedairdrop.admin` | 管理人员/活动权限；配合 `callair` 使用时可绕过冷却 |

## 配置

首次加载后 Rocket 会生成插件配置，默认值如下：

| 配置项 | 默认值 | 说明 |
|--------|--------|------|
| `CommandPermission` | `callair` | README 中约定的命令权限名；代码中的 Rocket 命令权限也使用 `callair` |
| `VipPermission` | `timedairdrop.vip` | VIP 权限名 |
| `SvipPermission` | `timedairdrop.svip` | SVIP 权限名 |
| `AdminPermission` | `timedairdrop.admin` | 绕过冷却的管理权限名 |
| `VipCooldownHours` | `12` | VIP 冷却小时数 |
| `SvipCooldownHours` | `4` | SVIP 冷却小时数 |
| `AirdropRadius` | `128` | 调用 `LevelManager.airdrop` 时传入的半径参数 |
| `ShowAirdropCoordinates` | `true` | 是否把空投坐标提示给玩家 |

## 安装

1. 编译项目：`dotnet build -c Release`
2. 复制 `bin/Release/net48/TimedAirdrop.dll` 到服务器 `Rocket/Plugins` 目录
