using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Models.Powers;

internal static class SadnessTagSmoke
{
    internal static async Task Run()
    {
        void Check(bool ok,string message){ if(!ok)throw new Exception(message); }
        var previous=ModularRuntime.Profiles.SelectedId;
        ModularRuntime.SelectProfile("builtin-all-0114");
        var baseline=ModularRuntime.Draft;
        var standard=baseline.Cards.Single(c=>c.Replaces=="CARD.SADNESS");
        var marked=CustomCards.Copy(standard) with {Tags=["Sadness"],Name="试验悲伤"};
        var config=baseline with {Cards=[..baseline.Cards,marked]};
        var duplicate=config with {Cards=[..config.Cards,CustomCards.Copy(marked) with {Tags=["Sadness"]}]};
        Check(ModularRuntime.ProfileBlockReason(duplicate)?.Contains("最多指定一种悲伤牌")==true,"Duplicate tag accepted");
        Check(!CustomCards.Copy(marked).Tags.Contains("Sadness"),"Editor copy duplicated unique tag");
        Check(ModularRuntime.ProfileBlockReason(config with {Cards=config.Cards.Where(c=>c.Id!=standard.Id).ToList()})==null,"Explicit target cannot replace default generation dependency");
        var profile=ModularRuntime.CreateProfile("悲伤标签检查",ConfigurationJson.Read<CardConfiguration>(ConfigurationJson.Write(config)));
        ModularRuntime.SelectProfile(profile);
        try {
            using var b=new RoleMechanismSmoke.Battle("sadness-tag","Fool");
            b.Reset();
            var old=b.Add("Sadness");
            Check(!SadnessToken.Is(old),"Original remained tagged after transfer");
            await b.Play("BrightenUp");
            var hand=PileType.Hand.GetPile(b.Player);
            var generated=hand.Cards.Where(SadnessToken.Is).ToArray();
            Check(generated.Length==2 && generated.All(c=>c.Id.ToString()==marked.Id),"Generated wrong type or quantity");
            Check(SadnessToken.Is(CardModel.FromSerializable(generated[0].ToSerializable())),"Lost custom identity on reload");
            await b.Play("PunchOfJoy");
            Check(hand.Cards.Count(SadnessToken.Is)==1 && hand.Cards.Contains(old),"Transformed wrong card");
            b.Reset();
            var lamp=(BizarreLamp)ModelDb.Relic<BizarreLamp>().ToMutable();lamp.Owner=b.Player;
            await lamp.BeforeHandDraw(b.Player,b.Context,b.State);
            Check(hand.Cards.Count(SadnessToken.Is)==1 && hand.Cards.Any(c=>c is BetterCardsFool_113_Joy),"Lamp generated wrong emotion");
            var fertilizer=(Fertilizer)ModelDb.Relic<Fertilizer>().ToMutable();fertilizer.Owner=b.Player;
            await fertilizer.AfterCardGeneratedForCombat(hand.Cards.Single(SadnessToken.Is),b.Player);
            await fertilizer.AfterCardGeneratedForCombat(old,b.Player);
            Check(b.Player.Creature.GetPowerAmount<StrengthPower>()==1,"Fertilizer recognition diverged");
        } finally {
            ModularRuntime.SelectProfile(previous);
            ModularRuntime.DeleteProfile(profile);
        }
        Check(SadnessToken.Is(ModelDb.Card<BetterCardsFool_113_Sadness>()),"Legacy profile did not restore standard Sadness");
        GD.Print("PASS: unique Sadness, copies, JSON, legacy fallback, custom generation, transformation, save identity and relic interactions.");
    }
}
