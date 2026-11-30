# BetterCards 扩展动作 Mod 开发说明（API 1）

当前文档对应 BetterCards 0.16.2 的 API 1（从 0.15.0 引入）、游戏 0.114.0、.NET 9。扩展是独立的游戏 Mod，不需要修改 BetterCards 源码，也不依赖 RitsuLib。

接口概览、分享与兼容承诺见 [扩展动作接口概览](扩展动作接口概览.md)。

## 第一版支持范围

- 注册在打出时执行的动作；自动出现在工坊的动作目录中，支持中文、拼音、首字母搜索。
- 定义可编辑数值参数、升级变化，以及用于卡面显示的动态伤害、格挡、普通数值。
- 在异步执行中组合伤害、格挡、抽牌、能量操作。需要游戏命令时，可获取真实来源卡牌、CardPlay 和选牌上下文。
- JSON、BC1、BC2、卡牌复制、角色拼接、方案保存和对局快照会保留动作的扩展依赖。
- 加入联机前检查扩展身份、版本、API 版本及注册 DLL 的完整 SHA-256；读档和载入配置时再次验证。

本版不提供通用被动事件注册、自定义持久状态保存、任意触发器编辑器、热加载或热卸载。新 DLL 或扩展更新需要重启游戏。当前局仍禁止切换配置。

## 直接体验示例

安装主 Mod，并将示例安装包内的 `BetterCardsExampleActions` 文件夹放入游戏 `mods` 目录。两个 Mod 各自保留自己的 DLL 和同名 JSON，不要把它们合并到同一个文件夹。

重启后，在工坊搜索「余牌打击」或 `ypdj`，也可以搜索「弃牌护盾」或 `qphd`。示例只增加动作，不自动修改方案或卡牌。

历史二进制示例包曾附带 `example.profile.json`（GitHub 源码不携带绑定旧 DLL 哈希的这份方案）：从配置页导入为新方案后，手动加载。该测试方案基于 0.114 合集，把铁甲的打击、防御换成示例动作，其余沿用底版。方案依赖随包编译的示例 DLL；自行重新编译导致校验值变化后，应从工坊重新添加相应动作并保存为新的方案。

## 编译示例

源代码在 [examples/BetterCardsExampleActions](examples/BetterCardsExampleActions)。GitHub 源码不附带 DLL；先在仓库根目录运行 `tools/build.ps1` 编译主 Mod，示例默认引用主项目的构建结果。独立使用示例目录时，可通过 `-BetterCardsDll` 指定已安装的 BetterCards.dll。

需要安装 .NET 9 SDK，并拥有游戏 0.114.0 的本地程序集。在示例目录运行：

```powershell
./build.ps1 -GameDirectory 'D:/Game/steamapps/common/Slay the Spire 2'
```

如果使用自定义 SDK 或引用路径：

```powershell
./build.ps1 -GameDirectory 'D:/Game/steamapps/common/Slay the Spire 2' `
  -Dotnet 'E:/tools/dotnet/dotnet.exe' `
  -BetterCardsDll 'D:/Game/steamapps/common/Slay the Spire 2/mods/BetterCards/BetterCards.dll'
```

成品在 `package/BetterCardsExampleActions`。只安装这个目录；不要将编译引用的 BetterCards.dll、sts2.dll 或 GodotSharp.dll 重复放入扩展目录。

## 注册生命周期与身份

在标记了游戏 `ModInitializer` 的初始化方法中调用：

```csharp
ActionExtensions.Register(
    new ExtensionInfo("MyActions", "我的动作包", "1.0.0"),
    firstAction,
    secondAction);
```

对应 manifest 必须声明：

```json
{
  "id": "MyActions",
  "name": "我的动作包",
  "version": "1.0.0",
  "has_pck": false,
  "has_dll": true,
  "min_game_version": "0.114.0",
  "dependencies": [{ "id": "BetterCards", "min_version": "0.15.0" }],
  "affects_gameplay": true
}
```

DLL、manifest 文件名、manifest 的 id 和注册的扩展 Id 请保持一致。游戏先加载依赖项；BetterCards 在模型初始化开始时安装并锁定所有已注册动作，早于方案校验及工坊目录建立。之后注册会明确报错。

每个扩展一次性提交全部动作。重复扩展身份、重复动作身份、无效参数、未知描述数值、API 不匹配会拒绝注册；定义检查失败的批次不会部分安装。

扩展 Id、局部动作 Id、参数及动态数值名称须以英文字母开头，其余使用字母、数字或下划线，最多 64 字符。动作最终编号为 `Ext.扩展Id.局部动作Id`。例如：`Ext.BetterCardsExampleActions.HandStrike`。不能覆盖原有动作编号。

## 动作定义

`ActionModule` 包含：

| 字段 | 用途 |
| --- | --- |
| Id / Name | 稳定局部身份 / 工坊显示名称 |
| Targets | 可选目标类型；工坊据此提供目标选项 |
| Parameters | 可编辑数值参数的名称、范围和显示比例 |
| Values | 动态计算结果，名称不能与参数重名 |
| Description | 一份描述模板，供工坊与卡面使用 |
| Execute | 异步执行逻辑，接收上下文与取消信号 |

所有扩展动作的时机固定为 `OnPlay`，不能通过编辑 JSON 改成回合结束或被动。

`NumberParameter("amount", 0, 10000)` 表示整数参数。工坊支持基值、每级变化、上下限。比率可显式设置 `DisplayScale: 100`：存储 0.25 时按整数百分比 25 编辑。V1 不允许把普通卡面参数声明为任意小数。

建议给合理上限，避免因用户开启无限升级而产生不可表示的数值。现有范围校验仍适用。

## 动态数值与卡面

示例：

```csharp
new ActionValue("damage", ActionValueKind.Damage,
    value => value.Number("amount")
           + value.HandCount * value.Number("perCard"))
```

描述模板通过传入函数引用参数和计算结果：

```csharp
value => $"造成{value("damage")}点伤害。抽{value("count")}张牌。"
```

不要自己拼游戏变量编号。BetterCards 会按每个动作实例生成独立变量名，同一卡牌可放多个相同动作。工坊缺乏战斗状态时显示「动态伤害／动态格挡／动态数值」标记；实际卡面根据上下文显示结果。

| 类型 | 卡面预览处理 |
| --- | --- |
| Number | 直接显示计算结果，如次数 |
| Damage | 通过普通攻击伤害预览，应用力量、虚弱、目标易伤等原版修正 |
| Block | 通过普通格挡预览，应用敏捷等原版修正，并标记该牌能获得格挡 |

计算函数必须返回 **0～2147483647 的整数原始值**。伤害和格挡不要在公式中重复加入原版修正，执行时也不要拿 PreviewValue 当原始数值。

### 计算上下文

`ActionValueContext` 是只读状态快照，不含可变游戏对象或随机数发生器：

| 属性 | 含义 |
| --- | --- |
| InCombat / UpgradeLevel | 是否有战斗上下文 / 当前升级级别 |
| Number(name) / Numbers | 当前实例经过升级等调整后的参数基值 |
| HandCount | 当前手牌数量；卡牌还在手牌中预览时排除来源卡本身 |
| DrawPileCount / DiscardPileCount / ExhaustPileCount | 对应牌堆数量 |
| PlayerBlock / PlayerHealth | 使用者当前格挡、生命 |
| HasTarget / TargetBlock / TargetHealth | 是否有指定目标及其当前格挡、生命 |

无战斗时，战斗计数为零；没有指定目标时 HasTarget 为 false，目标数值为零。群体／随机目标不提供一个假定的单一目标，V1 不支持通过此快照逐个敌人计算不同伤害。需要新的统计口径时，应扩充公开快照接口，不要依赖私有类反射。

计算函数应是纯函数：不得抽牌、改变状态、消耗随机数、读取时间或本机配置。只读快照减少误用，但并不沙箱隔离第三方 DLL。

### 预览与结算的时点

```csharp
await context.Damage(context.Calculate("damage"), cancellation: cancellation);
```

`Calculate` 每次读取最新战斗状态，不缓存上一次预览。`Values` 每次获取也生成新快照；如果自行保存了该对象，它不会自动更新。

普通卡牌打出时会先离开手牌，因此 HandCount 在手中预览时排除自身，在执行时直接读取牌堆。示例按此口径计算其它手牌数。

预览不模拟前序动作：例如先抽牌再按手牌数攻击，实际结算会计入刚抽的牌，预览只表示当前状态。多段动作之间应自行选择何时重新调用 Calculate。如果读取相同快照来计算多个值，请显式保存 `context.Values` 并在自己的逻辑中使用它。

## 执行上下文

- `Damage(amount, hits, cancellation)`：对动作配置的目标造成普通攻击伤害，返回是否击杀的结果。
- `GainBlock(amount, cancellation)`：对动作配置的友方目标获得普通格挡。
- `Draw(count, cancellation)`、`GainEnergy(amount, cancellation)`：作用于使用者。
- `Number(name)`、`Calculate(name)`：取得参数或当前动态原始值。
- `Target`、`CanContinue`：配置的目标和当前战斗是否仍可继续。
- `SourceCard`、`Choices`、`Play`：真实游戏对象及上下文，供需要直接调用原版异步命令的作者使用。

伤害方法支持指定敌人、所有敌人、随机敌人；格挡方法支持自己、指定队友、所有队友。Targets 应与执行逻辑相符。不要为只能打敌人的动作开放 Self 目标。

组合动作必须按顺序 await。不要启动无人等待的任务；伤害后若继续抽牌，应先检查 CanContinue，避免战斗已经结束仍执行下一步。使用游戏提供的 RNG 和选牌上下文，不能使用 System.Random、DateTime 或本机文件决定战斗结果。

原生命令并非稳定跨版本 API；直接使用这些对象的扩展仍需自行测试联机。V1 没有接管第三方新增 Power、回调或存档字段的生命周期。

## 配置、缺失扩展与联机

在工坊添加动作时自动写入 `effect.extension`：扩展 Id、版本、API 版本和注册 DLL 的 SHA-256。代码构建效果请使用：

```csharp
var effect = ActionExtensions.CreateEffect("Ext.MyActions.MyAction", "action1");
effect.Numbers["amount"] = new LevelNumber(6, 3);
```

不要手写或删除依赖标记，也不要为了绕过验证改写 SHA。拷贝卡牌时，该标记自然随动作保留；移除全部扩展动作后，方案也不再需要该扩展。

配置导出只保存声明和数值，不保存委托、DLL、计算缓存或卡图内容。更新扩展后，应保留旧 DLL 备份；旧方案不会悄悄改用新版执行逻辑。若需要迁移，在新方案中重新添加新版动作并检查参数，再开新局。

未安装或文件不匹配时，相关方案不能导入、加载、开局或继续旧存档。已经在本地方案库中的条目会保留并显示原因；若启动时当前方案不可用，会切换到可用底版并提示，原方案内容不被覆盖。其它正常方案仍能使用。

联机复用原生连接握手，双方需要启用相同扩展及相同 DLL，即使某扩展暂时未被当前方案使用也需要一致。这与游戏原有的玩法 Mod 列表检查保持一致。版本号相同但 DLL 不同也会拒绝连接。校验只覆盖注册 DLL；额外外部配置、依赖程序集或资源也影响玩法时，由扩展作者保证它们一致并更新版本，不能把此机制当作完整第三方代码安全验证。

客户端本地方案仍可与房主不同；通过扩展校验后使用房主方案。普通／极速的新局和读档都适用。仍然不传输 DLL 或卡图，缺图继续使用本地默认图。

## 开发验收建议

1. 重启游戏，确认动作出现且中文／拼音搜索能找到；为卡牌添加两份动作，确认参数相互独立。
2. 修改基础值及升级值，检查卡面与实际伤害／格挡；再验证力量、易伤、敏捷只修正一次。
3. 改变牌堆数量后再次预览、打出，验证值会刷新；保存读档后再次执行。
4. 导出 JSON、完整码、短码，导入为新方案；复制少量卡牌或拼接角色，确认依赖保留。
5. 双方安装相同文件，客户端选择不同方案，测试普通和极速的新局及读档。
6. 分别卸载扩展、改变版本、使用同版本不同 DLL，确认连接或方案加载被拒绝，并明确提示依赖。

随包自动检查使用真实游戏程序集、Godot 和原生握手流程，但不等于已完成 Steam 双机真人验收。
