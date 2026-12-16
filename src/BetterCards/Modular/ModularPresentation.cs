using System.Globalization;
using BetterCards.Core;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
namespace BetterCards.Modular;

internal static class ModularPresentation
{
    internal static readonly Dictionary<string,string> PowerNames=new()
    {
        ["TunePower"]="调音（首次 Ki 升级手牌）",["KiVersePower"]="Wah／Cho 连奏",["MythicFormPower"]="神话形态",["QuietusPower"]="寂灭（箭矢保留）",["EnsemblePower"]="合奏",
        ["ArcheryPower"]="箭术",["HiddenRootsPower"]="潜根",["SongPathPower"]="歌之路",["ViolentChordPower"]="暴烈和弦",
        ["SimpletonPower"]="傻瓜",["YahPower"]="呀",["SerratedArrowsPower"]="锯齿箭",["MotifPower"]="主旋律",
        ["LostLutePower"]="失落鲁特琴",["HoningPower"]="磨砺",["CoveringFirePower"]="掩护射击",["AimPower"]="瞄准",
        ["StretchPower"]="拉伸",["ChoBarbsPower"]="暂时荆棘",["CompostPower"]="堆肥",["EncorePower"]="返场限制",
        ["ExplosiveArrowsPower"]="爆裂箭",["EnergyNextTurnPower"]="下回合能量",["DrawCardsNextTurnPower"]="下回合抽牌",
        ["LullabyPower"]="摇篮曲",["WeakPower"]="虚弱",["VulnerablePower"]="易伤",["DislikeYouPower"]="箭矢伤害增幅",
        ["VigorPower"]="活力",["LegacyAllIsWell"]="万事无忧",["LegacyEcstasy"]="狂喜",["LegacyKiVerse"]="Ki 连奏",
        ["LegacyQuietus"]="寂灭",["LegacyTune"]="旧版调律",["LegacyEnsemble"]="合奏"
    };
    private static System.Text.RegularExpressions.Regex? _powerPattern;
    private static int _powerPatternCount;
    internal static string LocalizeDescription(string text)
    {
        if(_powerPattern==null || _powerPatternCount!=PowerNames.Count){_powerPattern=new(@"\b(?:"+string.Join("|",PowerNames.Keys.Select(System.Text.RegularExpressions.Regex.Escape))+@")\b",System.Text.RegularExpressions.RegexOptions.CultureInvariant);_powerPatternCount=PowerNames.Count;}
        text=_powerPattern.Replace(text,m=>PowerNames[m.Value]);
        return text.Replace("SelectedEnemy","选定敌人").Replace("SelectedAlly","选定队友").Replace("AllAllies","所有队友").Replace("AllEnemies","所有敌人").Replace("RandomEnemy","随机敌人").Replace("Self","自己");
    }
    internal static string Description(FoolPrototypeCard card,IEnumerable<EffectDefinition>? effects=null)
    {
        if(effects==null && FoolOfficialText.Description(card) is {} official)return official;
        var inCombat=card.IsMutable && card.Owner?.PlayerCombatState!=null;
        var lines=new List<string>();
        foreach(var e in effects??card.ActiveEffects){
            if(BetterCards.Extensions.ActionExtensions.Get(e.Template) is {} extension){lines.Add(extension.Module.Description(key=>"{"+e.InstanceId+"_"+key+":diff()}"));continue;}
            if(e.Template=="ApplySelf.CompostPower" && FoolOfficialText.Compost(e.InstanceId) is {} compost){lines.Add(compost);continue;}
            if(e.Template=="History113.ScalingDagger"){lines.Add("造成{"+e.InstanceId+"_result:diff()}点伤害。\n可以被升级任意次。");continue;}
            if(e.Template=="History101.ScienceRider"){lines.Add(SpecialPresentation.Science(e,k=>"{"+e.InstanceId+"_"+k+":diff()}",card.Type,(MegaCrit.Sts2.Core.Models.Events.TinkerTime.RiderEffect)card.SpecialScienceRiderChoice));continue;}
            string Variable(string key)=>"{"+e.InstanceId+"_"+key+":diff()}";
            string Number(string key)
            {
                if(key=="amount"){
                    if(e.Template is "GrowingAimOnKill" or "GrowingAimOnShotKill")return Variable("grownAmount");
                    if(inCombat && e.Template is "DamagePerGeneratedSadness" or "DamagePerChoKiCard" or "DamagePerMelodyCard"
                        or "Legacy099.Conflagration" or "Legacy099.MementoMori" or "BlockPerMelody")return Variable("result");
                }
                return Variable(key);
            }
            if(ReviewedModuleText.TryDescribe(e,card.CurrentUpgradeLevel,Number,k=>card.Value(e,k),true) is {} reviewed){
                // Keep the editable formula visible when the result measures repetitions or a separate resource.
                if(inCombat)reviewed+=e.Template switch{
                    "BlockRepeatedPerMelody" or "ShootPerMelody" or "DamagePerMelodyHits"=>"（当前共"+Variable("result")+"次）",
                    "DrawPerMelody"=>"（当前抽"+Variable("result")+"张）",
                    "ExhaustModularSadnessForStretch"=>"（当前获得"+Variable("result")+"点拉伸）",
                    "ShootPerFlorescenceExhaust"=>"（当前造成"+Variable("result")+"点伤害）",
                    _=>""
                };
                lines.Add(reviewed);
                continue;
            }
            if(e.Template.StartsWith("Role.")){lines.Add(RolePresentation.Description(card,e));continue;}
            var index=0;
            var markers=e.Numbers.ToDictionary(x=>x.Key,x=>new LevelNumber(900000000+index++));
            var text=FoolPrototypeCatalog.Modules.Registry.Get(e.Template).Describe(e with {Numbers=markers},0);
            foreach(var (key,value) in markers)text=text.Replace(value.Base.ToString(CultureInfo.InvariantCulture),"{"+e.InstanceId+"_"+key+":diff()}");
            lines.Add(ReviewedModuleText.Normalize(LocalizeDescription(text)));
        }
        return SafeVersionLabels(ResourcePresentation.CardText(card,string.Join("\n",lines.Where(t=>t.Length>0)).Replace("将此牌变化为悲伤。\n打出后将此牌返回你的手牌。","将此牌变化为悲伤并返回你的手牌。")));
    }
    // Native MegaRichTextLabel treats every ASCII [...] as BBCode, including version labels.
    // Keep real formatting tags and the editor's plain-text version labels untouched.
    internal static string SafeVersionLabels(string text)=>System.Text.RegularExpressions.Regex.Replace(text,@"\[(0\.\d+(?:\.\d+)?)\]","【$1】");
    internal static bool IsCalculated(string template)=>template is "History113.ScalingDagger" or "Legacy099.Conflagration" or "Legacy099.MementoMori" or "ExhaustModularSadnessForStretch" or "DamagePerGeneratedSadness" or "DamagePerChoKiCard" or "DamagePerMelodyCard" or "BlockPerMelody" or "BlockRepeatedPerMelody" or "ShootPerFlorescenceExhaust" or "DrawPerMelody" or "ShootPerMelody" or "DamagePerMelodyHits";
    internal static decimal Calculate(FoolPrototypeCard card,EffectDefinition e)
    {
        decimal N(string name)=>card.Value(e,name);
        var hasCombat=card.IsMutable && card.Owner?.PlayerCombatState!=null;
        var melodies=hasCombat?MelodyCmd.MelodyCount(card.Owner!):0;
        return e.Template switch{
            "History113.ScalingDagger"=>Math.Min(int.MaxValue,N("amount")+N("perUpgrade")*card.CurrentUpgradeLevel+N("acceleration")*card.CurrentUpgradeLevel*(card.CurrentUpgradeLevel+1m)/2),
            "Legacy099.Conflagration"=>N("amount")+N("perCard")*Roles099Templates.Attacks(card),
            "Legacy099.MementoMori"=>N("amount")+N("perCard")*Silent099Templates.Discards(card),
            "ExhaustModularSadnessForStretch"=>N("perCard")*(hasCombat?PileType.Hand.GetPile(card.Owner!).Cards.Where(SadnessToken.Is).Count():0),
            "DamagePerGeneratedSadness"=>N("amount")+N("perCard")*(hasCombat?CombatManager.Instance.History.Entries.OfType<CardGeneratedEntry>().Count(x=>x.Creator==card.Owner && SadnessToken.Is(x.Card)):0),
            "DamagePerChoKiCard"=>N("amount")+N("perCard")*(hasCombat?card.Owner!.PlayerCombatState!.AllCards.Count(c=>c.Tags.Any(t=>t is CardTag.Cho or CardTag.Ki)):0),
            "DamagePerMelodyCard"=>N("amount")+N("perCard")*(hasCombat?card.Owner!.PlayerCombatState!.AllCards.Count(c=>c.Tags.Any(t=>t is CardTag.Wah or CardTag.Cho or CardTag.Ki)):0),
            "BlockPerMelody" or "DrawPerMelody"=>N("amount")+N("perMelody")*melodies,
            "ShootPerFlorescenceExhaust"=>N("amount")+N("perCard")*card.FlorescenceCount,
            "BlockRepeatedPerMelody" or "ShootPerMelody" or "DamagePerMelodyHits"=>N("hits")+N("perMelody")*melodies,
            _=>throw new InvalidDataException("Unsupported calculation")};
    }
    internal static bool IsArrowDamage(string template)=>template.StartsWith("Shoot",StringComparison.Ordinal);
    internal static bool IsBlock(string template)=>template is "GainBlock" or "BlockRepeatedPerMelody" or "BlockPreserveStretch" or "BlockAgainIfArrowAvailable";
    internal static bool IsDamage(string template)=>template is "History113.ScalingDagger" or "History108.TheBall" or "History100.Spite" or "History103.FollowThrough" or "History100.RecipientSupermassive" or "Legacy099.Conflagration" or "Legacy099.PactsEnd" or "Legacy099.FollowThrough" or "Legacy099.MementoMori" or "Damage" or "TimberFatalSweep114" or "TimberFatalSweep" or "DamageImpaledGainEnergy" or "DamageImpaledDraw" or "ImpaledDamageWeakVulnerable" or "DamageAgainAfterChoOrKi" or "DamageMultiplyIfImpaled" or "DamagePerMelodyHits" || IsArrowDamage(template);
}

// Scope preview hooks to the effect being previewed, so moving a Heavy Shot or Wah Hammer
// template onto a multi-effect card does not multiply its unrelated attack modules.
internal sealed class ModuleDamageVar(string name,decimal amount,ValueProp props,EffectDefinition effect):DamageVar(name,amount,props)
{
    public override void UpdateCardPreview(CardModel card,CardPreviewMode mode,Creature? target,bool runGlobalHooks)
    {
        var modular=(FoolPrototypeCard)card;var old=modular.ExecutingEffect;modular.ExecutingEffect=effect;
        try{base.UpdateCardPreview(card,mode,target,runGlobalHooks);}finally{modular.ExecutingEffect=old;}
    }
}
internal sealed class ModuleGrowthDisplayVar(EffectDefinition effect):DynamicVar(effect.InstanceId+"_grownAmount",effect.Numbers["amount"].At(0))
{
    public override void UpdateCardPreview(CardModel card,CardPreviewMode mode,Creature? target,bool runGlobalHooks)
    {
        var modular=(FoolPrototypeCard)card;
        BaseValue=modular.Value(effect,"amount")+modular.GetPermanentGrowth(effect.InstanceId);
        PreviewValue=BaseValue;EnchantedValue=BaseValue;
    }
}
internal sealed class ModuleResultVar(EffectDefinition effect):DynamicVar(effect.InstanceId+"_result",0)
{
    public override void UpdateCardPreview(CardModel card,CardPreviewMode mode,Creature? target,bool runGlobalHooks)
    {
        var modular=(FoolPrototypeCard)card;
        if(effect.Template is "DamagePerGeneratedSadness" or "DamagePerChoKiCard" or "DamagePerMelodyCard"
            && !WasJustUpgraded && modular.DynamicVars[effect.InstanceId+"_amount"].WasJustUpgraded)
            UpgradeValueBy(0);
        var value=ModularPresentation.Calculate(modular,effect);
        BaseValue=value;
        DynamicVar preview=effect.Template switch{
            "History113.ScalingDagger" or "Legacy099.Conflagration" or "Legacy099.MementoMori" or "DamagePerGeneratedSadness" or "DamagePerChoKiCard" or "DamagePerMelodyCard"=>new ModuleDamageVar(Name,value,ValueProp.Move,effect),
            "ShootPerFlorescenceExhaust"=>new ModuleDamageVar(Name,value,ValueProp.Move|ValueProp.FromArrow,effect),
            "BlockPerMelody"=>new BlockVar(Name,value,ValueProp.Move),
            _=>new DynamicVar(Name,value)};
        preview.UpdateCardPreview(card,mode,target,runGlobalHooks);PreviewValue=preview.PreviewValue;EnchantedValue=preview.EnchantedValue;
    }
}

public abstract partial class FoolPrototypeCard
{
    internal string DisplayTitle=>(_definition.Name=="黯淡匕首"?CurrentUpgradeLevel>=6?"无瑕匕首":CurrentUpgradeLevel>=3?"精致匕首":_definition.Name:_definition.Name)+(IsUpgraded?(MaxUpgradeLevel>1?"+"+CurrentUpgradeLevel:"+"):"");
    internal LocString ModuleDescription
    {
        get{
            if(!IsMutable || Owner?.PlayerCombatState==null)
                foreach(var variable in DynamicVars.Values.OfType<ExtensionResultVar>())variable.UpdateCardPreview(this,CardPreviewMode.Normal,null,false);
            foreach(var variable in DynamicVars.Values.OfType<ModuleGrowthDisplayVar>())variable.UpdateCardPreview(this,CardPreviewMode.Normal,null,false);
            if(!IsMutable || Owner?.PlayerCombatState==null)
                foreach(var variable in DynamicVars.Values.OfType<ModuleResultVar>())variable.UpdateCardPreview(this,CardPreviewMode.Normal,null,false);
            var key=Id.Entry+".description";
            LocManager.Instance.GetTable("cards").MergeWith(new(){[key]=ModularPresentation.Description(this)});
            var description=new LocString("cards",key);
            ResourcePresentation.AddArguments(this,description);
            return description;
        }
    }
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get{
            if(ActiveEffects.Any(e=>e.Template=="Forge"))yield return HoverTipFactory.Static(StaticHoverTip.Forge);
            if(ActiveEffects.Any(e=>e.Template is "SummonOsty" or "SummonPerEnergyX"))yield return HoverTipFactory.Static(StaticHoverTip.SummonStatic);
            if(ActiveEffects.Any(e=>e.Template=="EvokeFront" || e.Template.StartsWith("Role.MultiCast.")))yield return HoverTipFactory.Static(StaticHoverTip.Evoke);
            foreach(var id in ActiveEffects.Where(e=>e.Template.StartsWith("Channel.")).Select(e=>e.Template.Split('.')[1]).Distinct()){
                var type=typeof(CardModel).Assembly.GetType("MegaCrit.Sts2.Core.Models.Orbs."+id)!;
                yield return ModelDb.GetById<OrbModel>(ModelDb.GetId(type)).DumbHoverTip;
            }
            foreach(var tag in Tags)if(tag is CardTag.Wah or CardTag.Cho or CardTag.Ki)yield return HoverTipFactory.Static(Enum.Parse<StaticHoverTip>(tag+"Melody"));
            if(ActiveEffects.Any(e=>e.Template.Contains("Shoot")||e.Template.Contains("Arrow")||e.Template.Contains("Dislodge")))yield return ArrowHoverTip;
            var types=new HashSet<Type>();
            foreach(var e in ActiveEffects){
                if(FoolPowerTemplates.PowerTypes.TryGetValue(e.Template,out var type))types.Add(type);
                if(e.Template.Contains("Stretch") || e.Template=="BlockPerMelody")types.Add(typeof(StretchPower));
                if(e.Template.Contains("WeakVulnerable")){types.Add(typeof(WeakPower));types.Add(typeof(VulnerablePower));}
                if(e.Template.Contains("Vulnerable"))types.Add(typeof(VulnerablePower));
                if(e.Template.Contains("Aim"))types.Add(typeof(AimPower));
            }
            if(types.Remove(typeof(SoulboundPower)) || ActiveEffects.Any(e=>e.Template is SplitCardActions.SoulDraw or SplitCardActions.SoulDiscard or SplitCardActions.SoulHand or "SoulsPerEnergyX"))
                yield return HoverTipFactory.FromCard(ModularRuntime.Replace(RoleCatalog.Native("Soul")));
            foreach(var type in types){
                yield return HoverTipFactory.FromPower(ModelDb.GetById<PowerModel>(ModelDb.GetId(type)));
            }
            if(ActiveEffects.Any(e=>e.Template.Contains("Sadness")||e.Template=="ApplyEnnui"))yield return SadnessToken.Tip();
            if(ActiveEffects.Any(e=>e.Template.Contains("Joy")))yield return HoverTipFactory.FromCard<BetterCardsFool_113_Joy>();
            if(ActiveEffects.Any(e=>e.Template is "ExhaustShotsCreateTheShot" or "TransformHandToTheShot"))yield return HoverTipFactory.FromCard<BetterCardsFool_113_TheShot>();
        }
    }
}
[HarmonyPatch(typeof(CardModel),"get_Description")]
internal static class ModularCardDescriptionPatch
{[HarmonyPrefix]private static bool Prefix(CardModel __instance,ref LocString __result){if(__instance is not FoolPrototypeCard card)return true;__result=card.ModuleDescription;return false;}}
[HarmonyPatch(typeof(CardModel),"get_TitleLocString")]
internal static class ModularCardTitleLocPatch
{[HarmonyPrefix]private static bool Prefix(CardModel __instance,ref LocString __result){if(__instance is not FoolPrototypeCard card)return true;var key=card.Id.Entry+".title";LocManager.Instance.GetTable("cards").MergeWith(new(){[key]=card.Definition.Name});__result=new("cards",key);return false;}}
[HarmonyPatch(typeof(CardModel),"get_Title")]
internal static class ModularCardTitlePatch
{[HarmonyPrefix]private static bool Prefix(CardModel __instance,ref string __result){if(__instance is not FoolPrototypeCard card)return true;__result=card.DisplayTitle;return false;}}
[HarmonyPatch(typeof(CardModel),"get_SelectionScreenPrompt")]
internal static class ModularSelectionPromptPatch
{[HarmonyPrefix]private static bool Prefix(CardModel __instance,ref LocString __result){if(__instance is not FoolPrototypeCard card)return true;var table=LocManager.Instance.GetTable("cards");var key=card.Id.Entry+".selectionScreenPrompt";table.MergeWith(new(){[key]="选择卡牌"});__result=new("cards",key);return false;}}

[HarmonyPatch(typeof(PowerModel),"get_PackedIconPath")]
internal static class LegacyPowerIconPatch
{
    [HarmonyPrefix]private static bool Prefix(PowerModel __instance,ref string __result)
    {
        if((Silent099Presentation.Icon(__instance)??Roles099Presentation.Icon(__instance)??HistoryPresentation.Icon(__instance)) is {} icon){var asset="res://images/atlases/power_atlas.sprites/"+icon+".tres";__result=Godot.ResourceLoader.Exists(asset)?asset:"res://images/powers/missing_power.png";return false;}
        if(!__instance.Id.Entry.StartsWith("BETTER_CARDS_FOOL_115_") && !__instance.Id.Entry.StartsWith("BETTER_CARDS_FOOL_113_") && !FoolPowerTemplates.PowerTypes.Values.Contains(__instance.GetType()) && __instance is not ImpaledPower)return true;
        var native=__instance.Id.Entry.Replace("BETTER_CARDS_FOOL_113_","").Replace("BETTER_CARDS_FOOL_114_","").Replace("BETTER_CARDS_FOOL_115_","").ToLowerInvariant();
        if(native=="free_card_power")native="ensemble_power";
        var path="res://images/atlases/power_atlas.sprites/"+native+".tres";__result=Godot.ResourceLoader.Exists(path)?path:"res://images/powers/missing_power.png";return false;
    }
}

// Give changed states explicit legacy text; borrowing the 0.114 descriptions would be misleading.
[HarmonyPatch(typeof(LocTable),nameof(LocTable.GetRawText))]
internal static class LegacyPowerTextPatch
{
    internal static bool TryText(string key,out string text)
    {
        if(ModularRuntime.Ready && key is "HANG_POWER.description" or "HANG_POWER.smartDescription"){
            text=key.EndsWith("smartDescription")?"该生物受到带有吊杀标签的牌（包括原版吊杀）的伤害变为{Amount}倍。":"该生物受到带有吊杀标签的牌（包括原版吊杀）的伤害提高，倍率由吊杀层数决定。";
            return true;
        }
        if(Silent099Presentation.TryText(key,out text)||Roles099Presentation.TryText(key,out text)||HistoryPresentation.TryText(key,out text))return true;
        if(key.StartsWith("BETTER_CARDS_FOOL_114_") || key.StartsWith("BETTER_CARDS_FOOL_115_")){
            var parts=key[22..].Split('.');
            var (name,rule)=parts[0] switch {
                "TUNE_POWER"=>("调音","每当你获得叽旋律时，升级手牌中的随机{Amount}张牌。"),
                "VIOLENT_CHORD_POWER"=>("暴力和弦","每当你获得哇旋律时，对所有敌人造成{Amount}点伤害。"),
                "KI_VERSE_POWER"=>("叽 诗句","本回合你打出的下{Amount}张哇或啾牌会额外打出一次。"),
                "YAH_POWER"=>("呀！","每回合第一次让箭矢松脱时，获得{Amount}点能量。"),
                "SHOW_OFF_POWER"=>("炫技","如果下一次射击击杀敌人，来源卡牌的瞄准永久增加{Amount}点。"),
                _=>("","")
            };
            text=parts.Length==2 && parts[1]=="title"?name:rule;
            return name.Length>0 && parts.Length==2 && parts[1] is "title" or "description";
        }
        text="";if(!key.StartsWith("BETTER_CARDS_FOOL_113_"))return false;
        var pair=key[22..].Split('.');if(pair.Length!=2)return false;
        var (title,description)=pair[0] switch{
            "TUNE_POWER"=>("调律","回合结束时，如果你本回合演奏过 Ki 音律，获得 {Amount} 次免费出牌。"),
            "FREE_CARD_POWER"=>("免费出牌","接下来从手牌打出的 {Amount} 张牌费用为零。"),
            "ENSEMBLE_POWER"=>("合奏","其他玩家接下来打出的 {Amount} 次牌费用为零；重复打出也会消耗次数。"),
            "ALL_IS_WELL_POWER"=>("万事皆好","每当你生成模块化悲伤时，获得 {Amount} 点格挡。"),
            "ECSTASY_POWER"=>("狂喜","你的回合开始时，将手牌中随机 {Amount} 张模块化悲伤变为模块化喜悦。"),
            "ENNUI_POWER"=>("厌倦","每回合额外抽 {Amount} 张牌，并在抽牌前生成 {Cards} 张模块化悲伤。"),
            "MYTHIC_FORM_POWER"=>("神话形态","每回合抽牌前生成 {Amount} 张随机塔罗牌，其中 {Upgraded} 张已升级。"),
            "KI_VERSE_POWER"=>("Ki 连奏","本回合接下来的 {Amount} 张音律牌额外打出一次，包括 Ki。"),
            "QUIETUS_POWER"=>("寂灭","本回合下一次射击造成 {Amount} 倍伤害，并永久销毁本场战斗射出的那支箭。"),
            "SHOW_OFF_POWER"=>("炫耀","本回合下一次有效击杀，使来源卡牌永久增加 {Amount} 层瞄准。"),
            _=>("","")};
        if(title=="")return false;
        text=ReviewedModuleText.Normalize(pair[1]=="title"?title:description).Replace(" Ki ","叽").Replace("Ki 连奏","叽连奏");return pair[1] is "title" or "description";
    }
    [HarmonyPrefix]private static bool Prefix(string key,ref string __result){if(!TryText(key,out var text))return true;__result=text;return false;}
}
[HarmonyPatch(typeof(LocTable),nameof(LocTable.HasEntry))]
internal static class LegacyPowerTextExistsPatch
{[HarmonyPrefix]private static bool Prefix(string key,ref bool __result){if(!LegacyPowerTextPatch.TryText(key,out _))return true;__result=true;return false;}}


[HarmonyPatch(typeof(CardModel),"get_HasBetaPortrait")]
internal static class ModularBetaArtExistsPatch
{[HarmonyPrefix]private static bool Prefix(CardModel __instance,ref bool __result){if(__instance is not FoolPrototypeCard card)return true;__result=card.Definition.Artwork==null&&(card.Original?.HasBetaPortrait??false);return false;}}
