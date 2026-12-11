# BetterCards 扩展动作 Mod 开发说明（API 1）

本文档对应 BetterCards 0.17.0 的 API 1（自 0.15.0 引入）、游戏 0.115.0 与 .NET 9。扩展作为独立 Mod 运行，无需修改 BetterCards 源码，也不依赖 RitsuLib。

接口概览与兼容性说明见 [扩展动作接口概览](扩展动作接口概览.md)。

## API 1 支持范围

- **注册打出动作**：注册在出牌时（`OnPlay`）执行的自定义动作，自动进入工坊目录，支持中文、拼音和首字母搜索。
- **参数与动态卡面**：支持可编辑数值参数、升级成长，以及随战斗状态实时更新的动态伤害、格挡和普通数值。
- **战斗效果组合**：内置伤害、格挡、抽牌、能量等异步操作；需要更底层逻辑时，可直接拿到来源卡牌、`CardPlay` 和选牌上下文调用原版命令。
- **方案与联机集成**：JSON、BC1、BC2、卡牌复制、角色拼接、方案保存和对局快照均自动保留扩展依赖；联机握手、读档和载入方案时自动校验扩展 ID、版本、API 版本和 DLL 的 SHA-256。

当前版本聚焦于打出时动作，不含通用被动触发、自定义持久化状态和热重载，更新 DLL 后重启游戏生效。

## 体验示例

安装主 Mod 后，将示例包中的 `BetterCardsExampleActions` 文件夹单独放入游戏 `mods` 目录，与主 Mod 并列存放。

重启游戏后，在工坊搜索「余牌打击」（`ypdj`）或「弃牌护盾」（`qphd`）即可看到新增动作并添加到卡牌中。

## 编译示例

示例源码位于 [examples/BetterCardsExampleActions](examples/BetterCardsExampleActions)，需要 .NET 9 SDK 和游戏 0.115.0 本地程序集。

先在仓库根目录运行 `tools/build.ps1` 编译主 Mod（示例默认引用主项目的构建产物），再进入示例目录执行：

```powershell
./build.ps1 -GameDirectory 'D:/Game/steamapps/common/Slay the Spire 2'
```

如果独立编译或使用自定义 SDK 路径，可通过参数指定：

```powershell
./build.ps1 -GameDirectory 'D:/Game/steamapps/common/Slay the Spire 2' `
  -Dotnet 'E:/tools/dotnet/dotnet.exe' `
  -BetterCardsDll 'D:/Game/steamapps/common/Slay the Spire 2/mods/BetterCards/BetterCards.dll'
```

构建产物在 `package/BetterCardsExampleActions`，直接将该目录放入游戏 `mods` 即可，无需附带 `BetterCards.dll`、`sts2.dll` 或 `GodotSharp.dll`。

## 注册与 Manifest

在标记了游戏 `ModInitializer` 的初始化方法中一次性注册扩展内的全部动作：

```csharp
ActionExtensions.Register(
    new ExtensionInfo("MyActions", "我的动作包", "1.0.0"),
    firstAction,
    secondAction);
```

对应的 manifest 配置如下：

```json
{
  "id": "MyActions",
  "name": "我的动作包",
  "version": "1.0.0",
  "has_pck": false,
  "has_dll": true,
  "min_game_version": "0.115.0",
  "dependencies": [{ "id": "BetterCards", "min_version": "0.15.0" }],
  "affects_gameplay": true
}
```

需要注意几点约定：

- **身份一致**：DLL 文件名、manifest 文件名、manifest 中的 `id` 与 `ExtensionInfo` 传入的扩展 ID 保持一致。
- **注册时机**：游戏会先加载依赖项，BetterCards 在模型初始化阶段收集并锁定所有扩展动作（早于工坊目录构建和方案校验），超过该阶段后无法再注册。
- **命名规则**：扩展 ID、局部动作 ID、参数名和动态数值名以英文字母开头，仅使用字母、数字和下划线，最长 64 字符。动作的最终 ID 会自动加上前缀：`Ext.<扩展Id>.<局部动作Id>`（例如 `Ext.BetterCardsExampleActions.HandStrike`），与内置动作隔离。
- **原子校验**：注册时会检查 ID 冲突、参数范围、模板引用和 API 版本，校验不通过会整批报错跳过，不会半数生效。

## 动作定义

通过 `ActionModule` 描述一个扩展动作：

| 字段 | 用途 |
| --- | --- |
| Id / Name | 局部唯一标识 / 工坊显示名称 |
| Targets | 允许的目标类型，工坊据此生成目标选项 |
| Parameters | 可编辑数值参数（名称、范围与显示比例） |
| Values | 动态计算数值，名称不能与参数重名 |
| Description | 卡面与工坊共用的描述模板 |
| Execute | 异步执行逻辑，接收执行上下文与 `CancellationToken` |

使用 `NumberParameter("amount", 0, 10000)` 定义整数参数，工坊会自动支持基础值、每级变化和上下限校验。需要比例类参数时，设置 `DisplayScale: 100` 即可按整数百分比编辑（例如底层存 `0.25`，界面按 `25` 编辑）。建议为参数设置合理上限，避免开启无限升级后数值溢出。

## 动态数值与卡面

动态数值通过 `ActionValue` 定义，并在描述模板中按名称引用：

```csharp
new ActionValue("damage", ActionValueKind.Damage,
    value => value.Number("amount")
           + value.HandCount * value.Number("perCard"))
```

```csharp
value => $"造成{value("damage")}点伤害。抽{value("count")}张牌。"
```

BetterCards 会为每个动作实例自动分配独立的动态变量名，同一张牌可以放多个相同动作而互不干扰。工坊预览时显示「动态伤害／动态格挡／动态数值」占位，实战时根据当前状态刷新。

| 类型 | 卡面预览处理 |
| --- | --- |
| Number | 直接显示计算结果（如次数、张数） |
| Damage | 走普通攻击伤害预览，自动应用力量、虚弱、易伤等原版修正 |
| Block | 走普通格挡预览，自动应用敏捷等原版修正，并标记卡牌可获得格挡 |

计算函数返回 `0 ~ 2147483647` 的原始整数即可。原版攻防修正由游戏自动套用，公式里直接算基础值，执行时也传入原始值，不需要额外叠修正。

### 计算上下文

`ActionValueContext` 是只读战斗快照：

| 属性 | 含义 |
| --- | --- |
| InCombat / UpgradeLevel | 是否处于战斗中 / 当前升级等级 |
| Number(name) / Numbers | 经升级等调整后的参数当前值 |
| HandCount | 当前手牌数（卡牌在手中预览时自动排除自身） |
| DrawPileCount / DiscardPileCount / ExhaustPileCount | 抽牌堆 / 弃牌堆 / 消耗堆张数 |
| PlayerBlock / PlayerHealth | 使用者当前格挡、生命 |
| HasTarget / TargetBlock / TargetHealth | 是否有指定目标及其当前格挡、生命 |

非战斗状态下各项战斗计数为 0；没有指定目标（包括全体或随机目标）时，`HasTarget` 为 `false`，目标属性为 0。计算函数保持纯函数逻辑，只读取快照算值，不修改游戏状态、不抽牌、不消耗随机数。

### 预览与结算时点

```csharp
await context.Damage(context.Calculate("damage"), cancellation: cancellation);
```

- `Calculate` 和 `Values` 每次访问都会读取最新战斗状态。如果同一段逻辑需要基于同一刻的状态算多个值，可以先把 `context.Values` 存到局部变量中复用。
- 普通卡牌打出时会先离开手牌，因此 `HandCount` 在手牌预览阶段排除了来源卡本身，使预览与打出时的计数口径一致。
- 预览反映的是出牌前的当前状态，不会提前模拟前序动作。例如“先抽牌再按手牌数打伤害”，预览按当前手牌计算，实际结算时再调用 `Calculate` 就会计入刚抽的牌。

## 执行上下文

执行回调中常用接口：

- `Damage(amount, hits, cancellation)`：对所选目标造成普通攻击伤害，返回是否造成击杀。支持指定敌人、全体敌人、随机敌人。
- `GainBlock(amount, cancellation)`：为所选友方目标提供格挡。支持自己、指定队友、全体队友。
- `Draw(count, cancellation)`、`GainEnergy(amount, cancellation)`：为使用者抽牌或增加能量。
- `Number(name)`、`Calculate(name)`：读取参数值或实时计算动态原始值。
- `Target`、`CanContinue`：当前目标与战斗是否仍在进行。
- `SourceCard`、`Choices`、`Play`：底层原版对象与选牌上下文，供需要直接调用游戏异步命令的场景使用。

编写执行逻辑时的实用建议：

- `Targets` 声明与实际调用的方法保持对应（例如只打敌人的动作不开放 `Self` 目标）。
- 组合动作按顺序 `await`；在伤害后继续抽牌等后续步骤前，先检查 `CanContinue`，避免战斗已结束仍继续执行。
- 涉及随机和选牌时统一使用游戏提供的 RNG 与选牌上下文，避免引入 `System.Random`、本地时间或本机文件导致联机不同步。
- 直接调用 `SourceCard`、`Choices`、`Play` 等原版内部接口时，跨版本兼容与联机同步需自行验证。

## 方案依赖与联机校验

在工坊添加动作，或用代码构建效果时，BetterCards 会自动写入 `effect.extension` 依赖信息（包含扩展 ID、版本、API 版本和注册 DLL 的 SHA-256）：

```csharp
var effect = ActionExtensions.CreateEffect("Ext.MyActions.MyAction", "action1");
effect.Numbers["amount"] = new LevelNumber(6, 3);
```

复制卡牌时依赖会随动作保留；移除方案中全部相关扩展动作后，方案会自动解除对该扩展的依赖。

- **方案存储与更新**：方案导出只保存动作声明与参数，不含代码或卡图。扩展更新后如果 DLL 哈希改变，旧方案不会静默切到新逻辑；需要兼容旧方案可保留旧版 DLL，迁移到新版时在新方案里重新添加动作即可。
- **缺失与不匹配处理**：未安装对应扩展或 DLL 不一致时，相关方案无法导入、加载或继续旧档，但会保留在本地库中并说明原因，不会覆盖原方案。启动时若当前方案不可用，会自动切回可用底版并提示。
- **联机校验**：复用游戏原生连接握手，双方需启用相同扩展及一致的 DLL（同版本号但文件内容不同也会拦截）。校验通过后客户端沿用房主方案，支持普通／极速模式的新局与读档，不传输 DLL 或卡图。如果扩展还通过外部配置文件或额外程序集影响玩法，记得同步更新版本号以保持双端一致。

## 发布前自测清单

1. 重启游戏，确认动作出现在工坊且支持中文／拼音搜索；同一张牌添加两份相同动作，确认参数互不干扰。
2. 调整基础值与升级增量，核对卡面预览和实际结算；验证力量、易伤、敏捷只生效一次。
3. 改变手牌或牌堆数量后对比预览与结算结果，并测试战斗中保存读档后再次打出。
4. 测试 JSON、完整码、短码的导出与导入，以及卡牌复制、角色拼接后的依赖保留情况。
5. 双端安装相同文件、客户端切换不同本地方案，验证普通和极速模式的新局与读档。
6. 分别测试卸载扩展、修改版本、同版本替换不同 DLL 三种情况，确认联机握手和方案加载能正常拦截并给出清晰提示。