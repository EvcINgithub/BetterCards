using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

internal static class BladeTagSmoke
{
    internal static async Task Run()
    {
        void Check(bool value, string message) { if (!value) throw new Exception(message); }
        var previous = ModularRuntime.Profiles.SelectedId;
        ModularRuntime.SelectProfile("builtin-all-0114");
        var baseline = ModularRuntime.Draft;
        var blade = baseline.Cards.Single(c => c.Replaces == "CARD.SOVEREIGN_BLADE");
        var attack = blade.Effects.Single(e => e.Template == "Role.SovereignBlade.0");
        var config = baseline with { Cards = baseline.Cards.Select(c => c.Replaces switch {
            "CARD.STRIKE_IRONCLAD" => c with { Effects = [..c.Effects, attack with { InstanceId = "bladeA" }, attack with { InstanceId = "bladeB" }] },
            "CARD.STRIKE_REGENT" => c with { Tags = [..c.Tags, "SovereignBlade"] },
            _ => c
        }).ToList() };
        var profile = ModularRuntime.CreateProfile("剑标签检查", config);
        ModularRuntime.SelectProfile(profile);
        try {
            using var b = new RoleMechanismSmoke.Battle("blade-tag","Regent");
            b.Reset();
            var moved = b.Add("StrikeIronclad", PileType.Discard);
            var tagged = b.Add("StrikeRegent");
            var plain = b.Add("StrikeSilent");
            var spent = b.Add("SovereignBlade", PileType.Exhaust);
            var original = moved.DynamicVars["bladeA_Damage"].BaseValue;
            var ordinary = tagged.Definition.Effects.First(e => e.Template == "Damage").InstanceId + "_amount";
            var before = tagged.DynamicVars[ordinary].BaseValue;
            Check(RoleForge.IsBlade(moved) && RoleForge.IsBlade(tagged) && !RoleForge.IsBlade(plain), "Blade recognition");
            var recipients = (await RoleForge.Forge(5,b.Player,null)).ToList();
            Check(recipients.Count == 2 && recipients.Contains(moved) && recipients.Contains(tagged), "Unexpected forged recipients");
            foreach (var key in new[]{"bladeA_Damage","bladeB_Damage"})
                Check(moved.DynamicVars[key].BaseValue == original+5, "Moved blade action missed forge");
            Check(tagged.DynamicVars[ordinary].BaseValue == before, "Forge modified ordinary damage");
            Check(spent.DynamicVars.Values.First(v=>v.Name.EndsWith("_Damage")).BaseValue == original+5, "Exhausted blade missed forge");
            var loaded = (FoolPrototypeCard)CardModel.FromSerializable(moved.ToSerializable());
            Check(loaded.DynamicVars["bladeB_Damage"].BaseValue == original+5 && RoleForge.IsBlade(loaded), "Blade state lost on reload");
            await b.Play("SummonForth");
            Check(moved.Pile?.Type == PileType.Hand && spent.Pile?.Type == PileType.Hand, "Blade retrieval");
            var sage = await PowerCmd.Apply<SwordSagePower>(b.Context,b.Player.Creature,2,b.Player.Creature,null);
            Check(tagged.BaseReplayCount == 2 && moved.BaseReplayCount == 2 && plain.BaseReplayCount == 0, "Sword Sage recognition");
            await PowerCmd.Remove(sage!);
            Check(tagged.BaseReplayCount == 0 && moved.BaseReplayCount == 0, "Sword Sage removal");
            await PowerCmd.Apply<ConquerorPower>(b.Context,b.Enemy,1,b.Player.Creature,null);
            var hp = b.Enemy.CurrentHp;
            await b.Play(tagged);
            Check(hp-b.Enemy.CurrentHp == before*2, "Conqueror ignored explicit blade tag");
            foreach (var historical099 in new[]{false,true}) {
                b.Reset();
                moved = b.Add("StrikeIronclad");
                tagged = b.Add("StrikeRegent");
                decimal hits = moved.DynamicVars["bladeB_HitCount"].BaseValue;
                PowerModel legacySage;
                if (historical099) {
                    var power = await PowerCmd.Apply<BetterCardsRoles_099_SwordSagePower>(b.Context,b.Player.Creature,2,b.Player.Creature,null);
                    Check(power!.TryModifyEnergyCostInCombat(tagged,1,out var cost) && cost==3, "Historical blade cost missed tag");
                    legacySage=power;
                } else {
                    legacySage=(await PowerCmd.Apply<BetterCardsHistory_101_SwordSagePower>(b.Context,b.Player.Creature,2,b.Player.Creature,null))!;
                }
                Check(moved.DynamicVars["bladeB_HitCount"].BaseValue==hits+2,"Historical Sword Sage missed moved action");
                await PowerCmd.Remove(legacySage);
                Check(moved.DynamicVars["bladeB_HitCount"].BaseValue==hits,"Historical Sword Sage removal");
            }
            b.Reset();
            b.Add("StrikeRegent",PileType.Exhaust);
            var generated=(await RoleForge.Forge(2,b.Player,null)).Single();
            Check(generated is BetterCardsRole_114_SovereignBlade && generated.Pile?.Type==PileType.Hand, "Exhaust-only forge failed to generate standard blade");
        } finally {
            ModularRuntime.SelectProfile(previous);
            ModularRuntime.DeleteProfile(profile);
        }
        GD.Print("PASS: Sovereign Blade tags, forge, moved and duplicate actions, reload, retrieval, replays, Conqueror and exhausted generation.");
    }
}
