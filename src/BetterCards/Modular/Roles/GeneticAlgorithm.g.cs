// Generated finite command implementations from 0.114; no original CardModel.OnPlay delegation.
#nullable enable annotations
#nullable disable warnings
#pragma warning disable CS1998
using BetterCards.Core;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Void = MegaCrit.Sts2.Core.Models.Cards.Void;
namespace BetterCards.Modular;
public abstract partial class FoolPrototypeCard {
internal async Task R_GeneticAlgorithm_Play0(PlayerChoiceContext choiceContext, CardPlay cardPlay) {
await CreatureCmd.GainBlock(base.Owner.Creature, RoleVars("GeneticAlgorithm").Block, cardPlay);
int intValue = RoleVars("GeneticAlgorithm")["Increase"].IntValue;
R_GeneticAlgorithm_BuffFromPlay(intValue);
if(base.DeckVersion is FoolPrototypeCard deck)deck.ForRoleEffects("GeneticAlgorithm",()=>deck.R_GeneticAlgorithm_BuffFromPlay(intValue),RoleEffect("GeneticAlgorithm").InstanceId);
}
private const string R_GeneticAlgorithm__increaseKey = "Increase";
private int R_GeneticAlgorithm__currentBlock {get=>(int)RoleState("GeneticAlgorithm","_currentBlock",1);set=>SetRoleState("GeneticAlgorithm","_currentBlock",value);}
private int R_GeneticAlgorithm__increasedBlock {get=>(int)RoleState("GeneticAlgorithm","_increasedBlock",0);set=>SetRoleState("GeneticAlgorithm","_increasedBlock",value);}
public int R_GeneticAlgorithm_CurrentBlock
	{
		get
		{
			return R_GeneticAlgorithm__currentBlock;
		}
		set
		{
			AssertMutable();
			R_GeneticAlgorithm__currentBlock = value;
			RoleVars("GeneticAlgorithm").Block.BaseValue = R_GeneticAlgorithm__currentBlock;
		}
	}
private IEnumerable<DynamicVar> R_GeneticAlgorithm_Vars => new DynamicVar[2]
	{
		new BlockVar(R_GeneticAlgorithm_CurrentBlock, ValueProp.Move),
		new IntVar("Increase", 3m)
	};
public int R_GeneticAlgorithm_IncreasedBlock
	{
		get
		{
			return R_GeneticAlgorithm__increasedBlock;
		}
		set
		{
			AssertMutable();
			R_GeneticAlgorithm__increasedBlock = value;
		}
	}
protected void R_GeneticAlgorithm_AfterDowngraded()
	{
		R_GeneticAlgorithm_UpdateBlock();
	}
private void R_GeneticAlgorithm_BuffFromPlay(int extraBlock)
	{
		R_GeneticAlgorithm_IncreasedBlock += extraBlock;
		R_GeneticAlgorithm_UpdateBlock();
	}
private void R_GeneticAlgorithm_UpdateBlock()
	{
		R_GeneticAlgorithm_CurrentBlock = (int)RoleConfiguredValue("GeneticAlgorithm","Block") + R_GeneticAlgorithm_IncreasedBlock;
	}
}
public sealed class BetterCardsRole_114_GeneticAlgorithm():FoolPrototypeCard(RoleCatalog.Card("GeneticAlgorithm")) {  }