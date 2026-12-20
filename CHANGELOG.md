# 变更记录

本文件记录玩家与贡献者能够感知的变化。版本号以模组清单为来源，约定见[版本约定](docs/dev/versioning.md)。Release 工作流按 tag 提取对应版本段落作为发行说明。

## [Unreleased]

## [0.1.3] - 2026-12-20

### 工坊摘要 / Workshop summary

适配游戏测试版 0.115.0、RitsuLib 0.6.24+ 与 Random Foreseer 0.20.x，保留正式版 0.111.1 支持。

Adapt for game Beta 0.115.0, RitsuLib 0.6.24+, and Random Foreseer 0.20.x while keeping stable 0.111.1 support.

### 兼容 / Compatibility

- 支持游戏正式版 0.111.1 和测试版 0.115.0（沿用 RitsuLib compat 0.114.0），最低依赖 RitsuLib 0.6.24 或更高版本。
- Supports game versions 0.111.1 stable and 0.115.0 beta (using RitsuLib compat 0.114.0). Requires RitsuLib 0.6.24 or newer.
- 适配游戏 0.115.0 的 `ModifyHpLostAfterOsty` 签名变更（`DamagePreviewTiming` 参数）。
- Adapts `ModifyHpLostAfterOsty` overrides to the 0.115.0 `DamagePreviewTiming` parameter.
- 测试版可选 Random Foreseer 适配更新为 0.20.x（`0.20.0` 起），正式版维持 0.13.x（`0.13.21` 起）。
- Updates the optional Random Foreseer adapter to the 0.20.x series (starting at `0.20.0`) on beta, while keeping 0.13.x (starting at `0.13.21`) on stable.

## [0.1.2] - 2026-11-30

### 兼容 / Compatibility

- 支持游戏正式版 0.111.1 和测试版 0.114.0，依赖 RitsuLib 0.6.16 或更高版本。
- Supports game versions 0.111.1 stable and 0.114.0 beta. Requires RitsuLib 0.6.16 or newer.
- 可选的 Random Foreseer 适配已在正式版 0.13.21 和测试版 0.17.1 验证。适配会检查接口，遇到不兼容版本时角色仍可游玩。
- Optional Random Foreseer integration was verified with 0.13.21 on stable and 0.17.1 on beta. The character remains playable if the prediction adapter cannot bind.
- 保留可直接选用莉奈娅的变更，并适配露米与连续锤击预测。
- Includes immediate character selection for Linnea and updates Lumi and Continuous Hammer forecasts.

## [0.1.1] - 2026-11-19

### 修复 / Fixed

- 莉奈娅在订阅并启用后立即可以选用，不再要求先以铁甲战士结束一局；四章世界线及后三章奖励解锁保留，第一章只记录进度，不再重复播放角色解锁。
- Linnea is now available as soon as the mod is installed and enabled, without first finishing a run as the Ironclad. All four worldline chapters and the later reward gates remain; chapter one records progress without repeating the character-unlock sequence.

### 兼容 / Compatibility

- 安装包支持游戏 0.107.1／0.113.1，最低依赖 RitsuLib 0.6.12；不再提供 0.113.0 内容变体。
- Supports game versions 0.107.1 / 0.113.1 and requires RitsuLib 0.6.12 or newer. The 0.113.0 content variant is no longer included.

## [0.1.0] - 2026-11-17

首个公开版本。 / First public release.

### 新增 / Added

- 可玩角色莉奈娅，以及露米、鼓励、预知、矿石等角色机制；包含 91 张主卡、4 张生成牌、6 件遗物和 3 种药水。
- Playable Linnea with Lumi, Encouragement, Foreknowledge, and Ore mechanics: 91 main cards, 4 generated cards, 6 relics, and 3 potions.
- 3 个新事件、2 个原版事件扩展、四章世界线与 16 组先古对话；提供完整中英文本地化。
- Three new events, two vanilla event extensions, four timeline chapters, and 16 Ancient dialogue groups, with Chinese and English localization.
- 自有角色姿态、卡图与图标、能量计、四种手势和主题表现；美术素材包含 AI 辅助生成内容。
- Custom character poses, card art, icons, energy counter, four gestures, and theme assets, including AI-assisted artwork.

### 试玩反馈 / Playtest feedback

- 落实多轮 MirrorSeek 试玩反馈，调整鼓励结算、露米独立伤害、预知、矿石交互及多张卡牌的数值、升级与时点。
- Applied multiple MirrorSeek playtest passes to Encouragement, Lumi damage, Foreknowledge, Ore interactions, and card values, upgrades, and timing.
- 海螺帮的遗赠生成露米+，并在每回合开始时鼓励4。
- Conch Gang Legacy generates Lumi+ and grants Encourage 4 at the start of each turn.

### 兼容 / Compatibility

- 支持游戏 0.107.1／0.113.0，最低依赖 RitsuLib 0.6.12；工坊变体布局按当前游戏分支选择内容 DLL。
- Supports game versions 0.107.1 / 0.113.0 and requires RitsuLib 0.6.12 or newer. The variant package selects the content DLL for the active game branch.

### 验证边界 / Validation limits

- 0.113.1 独立宿主已通过角色机制、房间边界恢复与普通对局回归；0.107.1 已完成配对构建，但其实机游玩与真实双客户端联机仍待复验。
- Character mechanics, room-boundary restoration, and an ordinary run passed in an isolated 0.113.1 host. The 0.107.1 build passed compilation and packaging, while live play on that branch and real two-client multiplayer still require verification.
