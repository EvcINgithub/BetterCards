# BetterCards

[GitHub 仓库](https://github.com/EvcINgithub/BetterCards) · [反馈问题](https://github.com/EvcINgithub/BetterCards/issues)

《杀戮尖塔 2》的模块化卡牌编辑 Mod。在游戏内调整卡牌数值、组合动作效果、制作并分享配置方案，也可以使用历史版本底版跨版本混搭。

当前源码版本 **0.16.10**，适用游戏 **0.114.0**，使用 **.NET 9**。BetterCards 本体无需 RitsuLib 或 BaseLib。

0.16.10 按审核结果更新动作名称、卡面描述和工坊文案，保留参数与升级联动；能量与星能按原版图标规则显示。包含获得星能时的施法表现、通用攻击命中特效及吊杀标签联动修复。爪击说明明确其模块化联动范围，疯狂科学未选择事件附加效果时显示「？？？」。

## 玩家功能

- 编辑名称、类型、稀有度、颜色、牌池、初始数量、费用、升级、关键词和动作模块。
- 编辑列的四个分区可独立展开，标题栏显示当前配置摘要。点击顶部分区名可跳转，切换卡牌时保留展开状态。
- 同名牌显示所属牌池。添加效果时可搜效果名或说明，查看作用目标和可调参数。动作参数表可对照基础值与升级结果，小窗口也可边编辑边看卡面描述。
- 新增、复制、删除卡牌时保留牌池、类型和搜索条件。勾选「批量选择」后可批量复制或删除，也可按角色或选中的卡牌拼接方案。
- 内置 0.99、0.100～0.111、0.113、0.114 共 15 套历史底版。历史复现只针对卡牌，怪物和事件仍使用当前游戏环境。
- 中文、拼音和首字母搜索；实时卡面预览；自绘、导入、复用与导出卡图。
- JSON、方案码、独立卡图包和全库备份；导入方案另存为新方案。
- 联机使用房主当前局配置，卡图从本地加载，缺图使用默认图。

游戏内入口：**设置 → 游戏设置 → BetterCards**。当前局规则锁定，编辑和切换方案影响之后的新局。

GitHub 的源码 ZIP 不能直接作为游戏 Mod 安装；应使用安装包或自行编译。

## 扩展动作 Mod

API 1 支持独立 Mod 注册打出时动作、可编辑参数和动态数值，并收录到工坊。

- [接口范围、依赖校验和兼容边界](扩展动作接口概览.md)
- [完整开发说明与 API 用法](扩展动作Mod开发说明.md)
- [示例动作包源码](examples/BetterCardsExampleActions)

扩展 DLL 不包含在方案里；联机双方需有一致的已注册扩展集合及文件。预览不模拟前序动作。API 1 不提供通用被动事件、自定义持久状态框架或热加载，详细边界以开发说明为准。

## 编译

需要 .NET 9 SDK 和自行安装的游戏 0.114.0。仓库不附带游戏程序集、资源包或第三方 Mod。以下示例适用于 Windows PowerShell：

```powershell
./tools/build.ps1 -GameDirectory 'D:/Games/Slay the Spire 2'
./tools/check.ps1 -GameDirectory 'D:/Games/Slay the Spire 2'
./tools/package.ps1
```

默认编译主 Mod 和示例扩展；仅编译主 Mod 可加 `-SkipExample`。主 Mod 成品在 `src/BetterCards/bin/Release/net9.0`，安装包输出到 `dist`。编译和打包不会自动安装进游戏。

若 Godot 编译依赖无法从默认 NuGet 源取得，可使用与游戏匹配的 Godot C# 编辑器内的 `GodotSharp/Tools/nupkgs` 目录：

```powershell
./tools/build.ps1 -GameDirectory 'D:/Games/Slay the Spire 2' `
  -NuGetSource 'D:/Tools/Godot/GodotSharp/Tools/nupkgs'
```

示例扩展的安装方法见其 [README](examples/BetterCardsExampleActions/README.md)。

## 源码结构

| 目录 | 内容 |
| --- | --- |
| `src/BetterCards` | Mod 入口、运行时、工坊界面、联机处理、动作与内嵌历史方案 |
| `Core` | 方案模型、验证、动作定义与持久化等基础逻辑 |
| `Checks` | 不依赖游戏的核心行为检查 |
| `GameChecks` | 使用本地游戏程序集的检查 |
| `EngineChecks` | 需要 Godot 和本地游戏资源的引擎检查源码 |
| `examples` | 独立扩展动作 Mod 示例 |
| `reference` | 测试实际读取的少量基准数据；不是运行时资源目录 |
| `tools` | 可配置本机游戏路径的构建、检查和打包脚本 |

`.g.cs`、`Pinyin.txt` 和 `Modular/Profiles*/*.json` 是构建所需输入，请保留。部分生成代码与历史规则存在游戏实现来源，见 [来源与授权说明](NOTICE.md)。

动作文案的审核输入保存在 [动作效果名称与显示文案审核表](动作效果名称与显示文案审核表.md)。表中原文和示例值保留用于对照，游戏使用生成后的模板。修改批注后，可用 Node.js 运行 `node tools/apply-wording-review.mjs`，重新生成 `ApprovedModuleText.g.cs` 和文案检查数据；运行引擎检查的 `--approved-wording` 模式前也需要执行此命令。普通编译不需要 Node.js。

## 许可证与来源

维护者有权授权的自有代码和文档采用 [MIT](LICENSE)。游戏来源、第三方内容和待核对内容不由 MIT 重新授权，范围见 [NOTICE](NOTICE.md) 和 [文件清单](THIRD_PARTY_FILES.md)。

## 兼容与反馈

0.16.3 修复了长方案码输入框的滚动条、复制卡牌到新方案时确认按钮的布局，以及不同本地方案在游戏初始化模型编号时产生的联机哈希差异。联机双方请使用相同版本的 BetterCards 和玩法 Mod，包括无色卡扩充包 TestBox。

0.16.2 修复了与 RitsuLib 0.6.16、TestBox 0.3.27 组合下的方案专属卡牌编号冲突，见 [修复与验证范围](0.16.2联机模型编号兼容修复.md)。这不代表已验证所有 Mod 组合。

本地双进程联机及多种极速读档已经测试，Steam 双机真人完整验收尚未完成。历史效果（例如旧版计划妥当）可能保留多人问题；非 Windows 和 Steam Deck 未实机验证。

反馈时请附游戏与 Mod 版本、所用方案、复现步骤及相关日志。分享日志前自行检查是否含个人路径或账户信息。
