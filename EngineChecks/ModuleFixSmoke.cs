using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using System.Text.RegularExpressions;

internal static class ModuleFixSmoke
{
    private static readonly List<string> Animations=[];
    private static void CaptureAnimation(string triggerName) => Animations.Add(triggerName);
    internal static async Task Run()
    {
        int checks=0;
        void Check(bool value,string why){if(!value)throw new Exception("Module fixes: "+why);checks++;}
        var original=ModularRuntime.Profiles.SelectedId;
        ModularRuntime.SelectProfile("builtin-all-0114");
        var config=ModularRuntime.Draft;
        var tagged=config.Cards.Single(c=>c.Replaces=="CARD.STRIKE_NECROBINDER");
        var untagged=config.Cards.Single(c=>c.Replaces=="CARD.STRIKE_IRONCLAD");
        config=config with{Cards=config.Cards.Select(c=>c.Id==tagged.Id?c with{Tags=[..c.Tags,"Hang"]}:c).ToList()};
        var profile=ModularRuntime.CreateProfile("模块修复检查",config);ModularRuntime.SelectProfile(profile);

        foreach(var amount in new[]{0,1,2,3,4,5,12}) {
            var definition=CustomCards.Placeholder with{VisualPool="Regent",RewardPool="Regent",CardType="Skill",Effects=[new(){InstanceId="gain",Template="GainEnergy",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(amount,1)}}]};
            var card=CustomCards.ArtPreview(definition,"ENERGY");
            var raw=card.GetDescriptionForPile(PileType.None);
            var icons=Regex.Matches(raw,@"\[img\][^\[]*regent_energy_icon.png\[/img\]").Count;
            Check(icons==(amount is >0 and <5?amount:1),"Native energy icon count: "+amount+" / "+raw);
            Check(!raw.Contains("点能量")&&!raw.Contains("{gain"),"Energy text or unresolved variable: "+raw);
            card.SetWorkshopPreviewLevel(1);
            raw=card.GetDescriptionForPile(PileType.None);
            Check(Regex.Matches(raw,@"\[img\][^\[]*regent_energy_icon.png\[/img\]").Count==(amount+1<5?amount+1:1),"Upgraded energy icon count");
            Check(card.DynamicVars.Count==1,"Presentation polluted gameplay variables");
        }
        var powerPreview=CustomCards.ArtPreview(CustomCards.Placeholder with{VisualPool="Silent",RewardPool="Silent",CardType="Power",Effects=[new(){InstanceId="next",Template="ApplySelf.EnergyNextTurnPower",Target=EffectTarget.Self,Numbers=new(){["amount"]=new(2)}}]},"ENERGY_POWER");
        Check(powerPreview.GetDescriptionForPile(PileType.None).Contains("silent_energy_icon.png"),"Delayed energy grant has no icons");
        var nativePrefix=new Harmony("BetterCards.ModuleFixSmoke");
        var trigger=AccessTools.Method(typeof(CreatureCmd),nameof(CreatureCmd.TriggerAnim));
        // Use the parameter name from the native signature, not a positional assumption.
        var capture=AccessTools.Method(typeof(ModuleFixSmoke),nameof(CaptureAnimation));
        nativePrefix.Patch(trigger,prefix:new HarmonyMethod(capture));
        try {
            using(var battle=new RoleMechanismSmoke.Battle("module-fixes","Regent")) {
                Animations.Clear();var before=battle.Player.PlayerCombatState!.Stars;
                await battle.Play("Venerate");
                Check(battle.Player.PlayerCombatState.Stars==before+2,"Star gain changed");
                Check(Animations.Contains("Cast"),"Generic GainStars omitted Cast animation");
                battle.Reset();
                var hang=battle.Add("Hang");
                for(int i=0;i<3;i++) {
                    var hp=battle.Enemy.CurrentHp;await battle.Play(hang);
                    Check(hp-battle.Enemy.CurrentHp==10*(1<<i),"Hang damage progression "+i);
                }
                var taggedCard=battle.Add("StrikeNecrobinder");var ordinary=battle.Add("StrikeIronclad");
                var life=battle.Enemy.CurrentHp;await battle.Play(taggedCard);
                Check(life-battle.Enemy.CurrentHp==6*8,"Explicit Hang tag ignored");
                life=battle.Enemy.CurrentHp;await battle.Play(ordinary);
                Check(life-battle.Enemy.CurrentHp==6,"Hang leaked to untagged card");
                var power=battle.Enemy.GetPower<HangPower>()!;
                Check(power.ModifyDamageMultiplicative(battle.Player.Creature,6,ValueProp.Move,battle.Player.Creature,taggedCard,null)==1,"Hang leaked to another target");
                Check(power.ModifyDamageMultiplicative(battle.Enemy,10,ValueProp.Move,battle.Player.Creature,RoleCatalog.Native("Hang"),null)==8,"Native Hang regressed");
                var statusText=new LocString("powers","HANG_POWER.smartDescription");statusText.Add("Amount",8);
                Check(statusText.GetFormattedText().Contains("吊杀标签"),"Hang status wording");
                battle.Reset();
                var claw=battle.Add("Claw");var peer=battle.Add("Claw",PileType.Draw);
                await battle.Play(claw);
                decimal Damage(FoolPrototypeCard c)=>c.DynamicVars.First(p=>p.Key.EndsWith("_Damage")).Value.BaseValue;
                Check(Damage(claw)==5&&Damage(peer)==5,"Claw modular peer growth");
                var loaded=(FoolPrototypeCard)CardModel.FromSerializable(peer.ToSerializable());
                Check(Damage(loaded)==5,"Claw growth lost after reload");
            }
        } finally {nativePrefix.UnpatchAll(nativePrefix.Id);ModularRuntime.SelectProfile(original);ModularRuntime.DeleteProfile(profile);}
        GD.Print($"PASS: {checks} module-fix checks (Hang/tag/target/native compatibility, Claw save growth, star gain/cast, native energy icons).");
    }
}
