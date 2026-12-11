using System.Security.Cryptography;
using System.Text;
using BetterCards.Core;
using BetterCards.Modular;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;

internal static class SplitActionSmoke
{
    private static void Check(bool condition, string reason)
    {
        if (!condition) throw new InvalidOperationException(reason);
    }

    internal static async Task Run()
    {
        var previous = ModularRuntime.Profiles.SelectedId;
        var oldProfiles = BundledProfileCatalog.Current(false).ToDictionary(p => p.Id);
        foreach (var profile in BundledProfileCatalog.Current()) {
            ModularRuntime.ValidateComplete(profile.Configuration);
            var originals = oldProfiles[profile.Id].Configuration.Cards.ToDictionary(c => c.Id);
            foreach (var card in profile.Configuration.Cards) {
                var old = originals[card.Id];
                foreach (var effect in old.Effects) {
                    var split = card.Effects.Where(e => e.InstanceId.StartsWith(effect.InstanceId, StringComparison.Ordinal)).ToList();
                    if (effect.Template is "Role.Uppercut.1" or "Role.Putrefy.0" or "Role.TheEmpress.0")
                        Check(split.Select(e=>e.Template).SequenceEqual(["RolePower.WeakPower","RolePower.VulnerablePower"]) &&
                            split.All(e=>e.Target==effect.Target && e.Numbers["amount"]==effect.Numbers["Power"]),
                            profile.Name+" "+card.Name+" 应复用通用虚弱和易伤动作");
                    if (effect.Template == "Role.Severance.1")
                        Check(split.Select(e => e.Template).SequenceEqual(["SoulToDraw","SoulToDiscard","SoulToHand"]) &&
                            split.All(e => e.Numbers["count"] == new LevelNumber(1)), profile.Name + " 切断");
                    if (effect.Template == "Role.Prepared.0")
                        Check(split.Select(e => e.Template).SequenceEqual(["Draw","History100.Discard"]) &&
                            split.All(e => e.Numbers["count"] == effect.Numbers["Cards"]), profile.Name + " 早有准备");
                    if (effect.Template is "Role.CaptureSpirit.1" or "Role.GraveWarden.1")
                        Check(split.Single().Template == "SoulToDraw" && split[0].Numbers["count"] == effect.Numbers["Cards"], profile.Name + " 灵魂数量");
                    if (effect.Template == "Legacy099.SoulToDraw")
                        Check(card.Effects.Contains(effect) || ConfigurationJson.Write(split.Single()) == ConfigurationJson.Write(effect), profile.Name + " 旧版升级灵魂");
                }
            }
        }
        const string id = "builtin-history-114";
        var oldConfig = oldProfiles[id].Configuration;
        foreach(var baseline in new[]{oldConfig}.Concat(BundledProfileCatalog.PreviousSplits(oldConfig))) {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(ConfigurationJson.Write(baseline))));
        var oldCode = ProfileShareCode.Encode(ConfigurationJson.Write(new {
            Format = "BetterCards.Delta", Version = 1, BaseId = id, BaseHash = hash, Name = "旧底版测试", Description = "",
            Header = baseline with { Cards = [] }, Changed = Array.Empty<ModularCardDefinition>(), Removed = Array.Empty<string>()
        }));
        var decoded = ConfigurationJson.Read<ConfigurationProfileDocument>(DeltaProfileCode.Decode("BC2." + oldCode[4..]));
        Check(ConfigurationJson.Write(decoded.Configuration) == ConfigurationJson.Write(baseline), "Old share code changed");
        }
        var oldId=ModularRuntime.CreateProfile("拆分前对照",oldConfig);
        try {
            var before=await Outcomes(oldId);
            var after=await Outcomes(id);
            foreach(var pair in before)
                Check(after[pair.Key]==pair.Value,$"{pair.Key} expected {pair.Value}, got {after[pair.Key]}");
        } finally {
            ModularRuntime.SelectProfile(previous);
            ModularRuntime.DeleteProfile(oldId);
        }
        ModularRuntime.SelectProfile(id);
        var modified = ModularRuntime.Draft;
        var severance = modified.Cards.Single(c => c.Replaces == "CARD.SEVERANCE");
        var discount = modified.Cards.Single(c=>c.Replaces=="CARD.KINGLY_KICK").Effects.Single(e=>e.Template=="DiscountWhenDrawn");
        var custom = modified with { Cards = modified.Cards.Select(c => c.Replaces switch {
            "CARD.DEFEND_IRONCLAD" => c with { Effects = [severance.Effects.Single(e => e.Template == "SoulToHand") with {
                Numbers = new() { ["count"] = new(0,2) } }] },
            "CARD.KINGLY_KICK" => c with { Effects=c.Effects.Where(e=>e.Template!=discount.Template).ToList() },
            "CARD.STRIKE_IRONCLAD" => c with { Effects=[..c.Effects, discount with {InstanceId="moved",FromLevel=1}] },
            _ => c }).ToList() };
        var customId = ModularRuntime.CreateProfile("独立动作测试", custom);
        try {
            ModularRuntime.SelectProfile(customId);
            using var battle = new RoleMechanismSmoke.Battle("independent-souls");
            int Souls(PileType pile) => pile.GetPile(battle.Player).Cards.Count(ModularCardTags.IsSoul);
            battle.Reset();
            var kick=battle.Add("KinglyKick");
            var strike=battle.Add("StrikeIronclad");
            foreach(var c in new[]{kick,strike}){
                var cost=c.EnergyCost.GetWithModifiers(CostModifiers.All);
                await c.AfterCardDrawn(battle.Context,c,false);
                Check(c.EnergyCost.GetWithModifiers(CostModifiers.All)==cost,"Removed or inactive rule changed cost");
            }
            strike.UpgradeInternal(true);
            await strike.AfterCardDrawn(battle.Context,strike,false);
            Check(strike.EnergyCost.GetWithModifiers(CostModifiers.All)==0,"Transferred discount failed");
            battle.Reset();
            var hp = battle.Enemy.CurrentHp;
            await battle.Play("Severance");
            Check(hp - battle.Enemy.CurrentHp == 13 && Souls(PileType.Draw) == 1 && Souls(PileType.Discard) == 1 && Souls(PileType.Hand) == 1, "Severance outcomes");
            battle.Reset();
            var moved = await battle.Play("DefendIronclad");
            Check(Souls(PileType.Hand) == 0, "Zero quantity");
            moved.UpgradeInternal(true);
            await battle.Play(moved);
            Check(Souls(PileType.Hand) == 2 && Souls(PileType.Draw) == 0 && Souls(PileType.Discard) == 0, "Standalone upgraded hand module");
            battle.Reset();
            var capture = battle.Add("CaptureSpirit", PileType.Play);
            capture.UpgradeInternal(true);
            await battle.Play(capture);
            Check(Souls(PileType.Draw) == 4, "Upgraded Capture Spirit");
            battle.Reset();
            await battle.Play("GraveWarden");
            Check(battle.Player.Creature.Block == 8 && Souls(PileType.Draw) == 1, "Grave Warden");
            battle.Reset();
            var a = battle.Add("DefendIronclad", PileType.Draw);
            var b = battle.Add("StrikeIronclad", PileType.Draw);
            var prepared = battle.Add("Prepared", PileType.Play);
            prepared.UpgradeInternal(true);
            await battle.Play(prepared);
            Check(a.Pile?.Type == PileType.Discard && b.Pile?.Type == PileType.Discard, "Prepared must draw both cards before discarding");
        } finally {
            ModularRuntime.SelectProfile(previous);
            ModularRuntime.DeleteProfile(customId);
        }
        GD.Print("PASS: 16 presets, five previous BC2 bases, 22 before/after card comparisons at base and upgrade, moved rule and independent Soul generation.");
    }

    private static async Task<Dictionary<string,string>> Outcomes(string profile)
    {
        ModularRuntime.SelectProfile(profile);
        var results=new Dictionary<string,string>();
        using var battle=new RoleMechanismSmoke.Battle("split-before-and-after","Regent");
        foreach(var name in ("Constellation Putrefy Uppercut TheEmpress RocketPunch ShiningStrike Bolas ThrummingHatchet "+
            "Bombardment KinglyKick Stomp Pinpoint Midnight GrandFinale Clash HowlFromBeyond ParticleWall IAmInvincible Melancholy DrumOfBattle FanOfKnives UpMySleeve").Split(' ')) {
            for(int level=0;level<=1;level++){
                battle.Reset();
                var draw=battle.Add("StrikeIronclad",PileType.Draw);
                var card=battle.Add(name,PileType.Play);
                if(level>0 && card.IsUpgradable)card.UpgradeInternal(true);
                var player=battle.Player.PlayerCombatState!;
                var energy=player.Energy;
                var stars=player.Stars;
                var glow=card.ShouldGlowGold;
                var face=WordingExport.Plain(card.GetDescriptionForPile(PileType.Hand));
                Check(face.Length>0 && !face.Contains('{'),name+" unresolved text: "+face);
                await battle.Play(card);
                if(name=="DrumOfBattle" || name=="Midnight") await card.AfterCardExhausted(battle.Context,card,false);
                if(name=="KinglyKick")await card.AfterCardDrawn(battle.Context,card,false);
                if(name=="Melancholy")await card.AfterDeath(battle.Context,battle.Enemy,null,false,0);
                if(name=="RocketPunch"){
                    var status=battle.Add("Burn");
                    await card.AfterCardGeneratedForCombat(status,battle.Player);
                }
                var powers=string.Join(",",battle.Enemy.Powers.Concat(battle.Player.Creature.Powers).Select(p=>p.Id.Entry+"="+p.Amount));
                results[name+"+"+level]=string.Join("/",battle.Enemy.CurrentHp,battle.Player.Creature.Block,
                    player.Energy-energy,player.Stars-stars,card.Pile?.Type,draw.Pile?.Type,glow,
                    card.EnergyCost.GetWithModifiers(CostModifiers.All),player.Hand.Cards.Count,powers);
            }
        }
        return results;
    }
}
