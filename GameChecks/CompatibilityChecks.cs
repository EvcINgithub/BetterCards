using BetterCards.Modular;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.FoolArrows;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Serialization;
using MegaCrit.Sts2.Core.ValueProps;
static class CompatibilityChecks
{
    public static async Task Run()
    {
        var checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
        var player=LegacyPowerChecks.Player();var ally=LegacyPowerChecks.Player();
        T Card<T>() where T:FoolPrototypeCard {var card=(T)ModelDb.Card<T>().ToMutable();card.Owner=player;return card;}
        var ki=Card<BetterCardsFool_113_KiChant>();var plain=Card<BetterCardsFool_113_StrikeFool>();
        var verse=LegacyPowerChecks.Power<BetterCardsFool_113_KiVersePower>(player);
        Check(verse.ModifyCardPlayCount(ki,null,1)==2,"Old Ki Verse must repeat Ki");
        Check(verse.ModifyCardPlayCount(plain,null,1)==1,"Ki Verse repeated non-melody");
        var allyKi=ModelDb.Card<BetterCardsFool_113_KiChant>().ToMutable();allyKi.Owner=ally;Check(verse.ModifyCardPlayCount(allyKi,null,1)==1,"Ki Verse repeated another player's card");
        var block=Card<BetterCardsFool_113_ChoLimbs>();var play=LegacyPowerChecks.Play(block);
        var stretch=LegacyPowerChecks.Power<StretchPower>(player);
        await stretch.BeforeCardPlayed(play);
        LegacyPowerChecks.Set(stretch,"_amount",9);
        Check(stretch.ModifyBlockAdditive(player.Creature,5,ValueProp.Move,block,play)==2,"Stretch uses native opening snapshot even in a historical profile");
        var heavy=Card<BetterCardsFool_113_HeavyShot>();var aim=LegacyPowerChecks.Power<AimPower>(player);
        heavy.ExecutingEffect=heavy.ActiveEffects.Single();
        Check(aim.ModifyDamageAdditive(null,20,ValueProp.Move|ValueProp.FromArrow,player.Creature,heavy,null)==4,"Heavy Shot lost doubled aim");
        heavy.ExecutingEffect=new(){InstanceId="unrelated",Template="ShootArrow"};
        Check(aim.ModifyDamageAdditive(null,20,ValueProp.Move|ValueProp.FromArrow,player.Creature,heavy,null)==2,"Heavy module leaked into unrelated arrow module");
        var quietus=LegacyPowerChecks.Power<BetterCardsFool_113_QuietusPower>(player);
        var arrow=new ArrowSlot(player){Status=ArrowStatus.Away};var before=new ArrowSlot(player){Status=ArrowStatus.Away};var after=new ArrowSlot(player){Status=ArrowStatus.Away};
        await quietus.AfterArrowShot(player,arrow,new ThrowingPlayerChoiceContext(),heavy);
        Check(LegacyArrowDestruction.IsMarked(arrow)&&!LegacyArrowDestruction.IsDestroyed(arrow),"Quietus must mark before impact");
        var impaled=LegacyPowerChecks.Power<ImpaledPower>(ally);impaled.AddArrow(before);impaled.AddArrow(arrow);impaled.AddArrow(after);
        await LegacyArrowDestruction.FinishImpale(Task.CompletedTask,impaled,arrow);
        Check(impaled.Arrows.SequenceEqual(new[]{before,after}),"Destroyed arrow removal changed other arrows/order");
        Check(LegacyArrowDestruction.IsDestroyed(arrow)&&!arrow.IsAvailable,"Quietus arrow became retrievable");
        LegacyArrowDestruction.Mark(before);
        await ArrowCmd.DislodgeArrow(null!,impaled,new ThrowingPlayerChoiceContext(),heavy);
        Check(LegacyArrowDestruction.IsDestroyed(before)&&impaled.Arrows.Single()==after,"Marked arrow fired retrieval hooks or removed wrong slot");
        var modifiers=new List<ModifierModel>();ShareHostConfigurationPatch.Prefix("wire-test",ref modifiers,false);
        var fingerprint=ModularRuntime.Active!.Fingerprint;
        var message=new LobbyBeginRunMessage{playersInLobby=[],seed="wire-test",act1="OVERGROWTH",modifiers=modifiers.Select(m=>m.ToSerializable()).ToList()};
        var writer=new PacketWriter{WarnOnGrow=false};message.Serialize(writer);
        var reader=new PacketReader();reader.Reset(writer.Buffer);var received=new LobbyBeginRunMessage();received.Deserialize(reader);
        Check(received.modifiers!.Count==1 && reader.BitPosition==writer.BitPosition,"Snapshot packet truncated");
        ModularRuntime.End();var remote=received.modifiers!.Select(ModifierModel.FromSerializable).ToList();
        ReceiveHostConfigurationPatch.Prefix(received.seed!,ref remote);
        Check(remote.Count==0&&ModularRuntime.Active!.Fingerprint==fingerprint,"Host snapshot not restored before player generation");
        ModularRuntime.End();
        Console.WriteLine($"PASS: {checks} legacy compatibility / native lobby packet checks ({writer.BytePosition} bytes); no live multiplayer session claim.");
    }
}
