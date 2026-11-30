# BetterCardsExampleActions

API 1 示例：余牌打击（按其它手牌数量计算伤害并抽牌）与弃牌护盾（按弃牌堆数量计算格挡）。

先在仓库根目录运行 `tools/build.ps1`，或先编译主 Mod，再在本目录运行：

```powershell
./build.ps1 -GameDirectory 'D:/Games/Slay the Spire 2'
```

安装 `package/BetterCardsExampleActions` 到游戏 `mods` 下，与 BetterCards 各自保持独立文件夹。只安装示例不会自动修改卡牌；重启后在工坊搜索示例动作，将它添加到自己的牌上。

本源码目录不附带预编译 DLL 或绑定旧 DLL 哈希的示例方案。自行编译后，在工坊添加动作并保存、导出新方案。联机双方使用同一份编译文件。

完整说明见 [扩展动作 Mod 开发说明](../../扩展动作Mod开发说明.md)。
