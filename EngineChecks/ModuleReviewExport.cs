using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using System.Text;
using System.Text.RegularExpressions;

internal static class ModuleReviewExport
{
    private static string Cell(string value) => value.Replace("|", "&#124;").ReplaceLineEndings("<br>");
    private static string Icons(string value) => Regex.Replace(value, @"\[img\](.*?)\[/img\]",
        m => m.Groups[1].Value.Contains("star_icon") ? "★" : "⚡");
    internal static void Run()
    {
        var cards = BundledProfileCatalog.Current().SelectMany(p => p.Configuration.Cards)
            .Concat(ModularRuntime.DefaultsFor("0.113").Cards).ToArray();
        var text = new StringBuilder("# 动作效果名称与显示文案审核表\n\n");
        text.AppendLine("对应本次修复后的源码。每个效果／目标一行，覆盖工坊内置动作目录；不包含未安装的第三方扩展。名称与文案直接调用游戏内生成逻辑，不靠手工抄写。\n");
        text.AppendLine("“卡面描述”是此动作单独放到牌上、未升级时的实际显示内容；优先使用内置方案的示例参数，没有示例时按工坊添加动作的默认值（通常为 1）生成。工坊目录说明也使用它自己的默认参数，因而可能与卡面示例数值不同。⚡ 表示原版能量图标，★ 表示星能图标。\n");
        text.AppendLine("请在最后一列写修改意见，例如“效果名改为……；卡面改为……；工坊改为……”。ID、目标和参数供定位，请保留。文案中的数值是示例，修改文字不应把可编辑数值固定死。表内保留现状供审核，本次没有擅自统一全部名称。\n");
        text.AppendLine("| 效果 ID | 目标 | 效果名 | 卡面描述（示例） | 工坊显示内容 | 示例来源／参数 | 你的修改 |\n| --- | --- | --- | --- | --- | --- | --- |");
        int count = 0;
        foreach(var spec in FoolPrototypeCatalog.Modules.Registry.All.Where(s => !SpecialBridge.EmptyActions.Contains(s.Id)).OrderBy(s => s.Id, StringComparer.Ordinal))
        foreach(var target in spec.Targets.OrderBy(t => (int)t)) {
            var source = cards.FirstOrDefault(c => c.Effects.Any(e => e.Template == spec.Id && e.Target == target && e.ActiveAt(0)));
            var effect = source?.Effects.First(e => e.Template == spec.Id && e.Target == target && e.ActiveAt(0))
                ?? new EffectDefinition { InstanceId="review", Template=spec.Id, Target=target, Timing=spec.Timing,
                    Numbers=spec.Parameters.ToDictionary(p => p.Name, p => new LevelNumber(Math.Clamp(1m,p.Minimum,p.Maximum))) };
            var definition = (source ?? CustomCards.Placeholder) with { Cost=new(0), XCost=false, StarCost=null, StarXCost=false, Keywords=[], KeywordChanges=[], Effects=[effect with{FromLevel=0,ThroughLevel=null}], MaximumUpgradeLevel=1 };
            var card = CustomCards.ArtPreview(definition,"MODULE_REVIEW");
            var face = WordingExport.Plain(Icons(card.GetDescriptionForPile(PileType.None)));
            var title = ModularEditorOverlay.ModuleTitle(spec);
            var workshop = ModularEditorOverlay.ModuleLabel(spec);
            var sample = (source?.Name ?? "工坊默认参数")+"；"+string.Join("，",effect.Numbers.Select(p=>p.Key+"="+p.Value.At(0)));
            text.AppendLine("| "+string.Join(" | ",new[]{spec.Id,ModularEditorOverlay.TargetLabel(target),title,face,workshop,sample,""}.Select(Cell))+" |");
            count++;
        }
        text.AppendLine($"\n合计 {count} 行。\n");
        var root=System.IO.Path.GetFullPath(System.IO.Path.Combine(ProjectSettings.GlobalizePath("res://"),".."));
        // Never overwrite the user's annotated review sheet.
        System.IO.File.WriteAllText(System.IO.Path.Combine(root,"动作效果名称与显示文案审核表.generated.md"),text.ToString(),new UTF8Encoding(false));
        GD.Print($"PASS: exported {count} module/target review rows using actual card and workshop text.");
    }
}
