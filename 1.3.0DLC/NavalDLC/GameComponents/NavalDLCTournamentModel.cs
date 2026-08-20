using System;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200013D RID: 317
	public class NavalDLCTournamentModel : TournamentModel
	{
		// Token: 0x0600158C RID: 5516 RVA: 0x00097C40 File Offset: 0x00095E40
		public override MBList<ItemObject> GetEliteRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			MBList<ItemObject> eliteRewardItems = base.BaseModel.GetEliteRewardItems(town, regularRewardMinValue, regularRewardMaxValue);
			foreach (string objectName in new string[]
			{
				"head_breaker_2haxe",
				"world_chopper__1haxe"
			})
			{
				ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(objectName);
				if (@object != null)
				{
					eliteRewardItems.Add(@object);
				}
			}
			return eliteRewardItems;
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00097CA4 File Offset: 0x00095EA4
		public override MBList<ItemObject> GetRegularRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			return base.BaseModel.GetRegularRewardItems(town, regularRewardMinValue, regularRewardMaxValue);
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00097CB4 File Offset: 0x00095EB4
		public override TournamentGame CreateTournament(Town town)
		{
			return base.BaseModel.CreateTournament(town);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00097CC2 File Offset: 0x00095EC2
		public override int GetInfluenceReward(Hero winner, Town town)
		{
			return base.BaseModel.GetInfluenceReward(winner, town);
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x00097CD1 File Offset: 0x00095ED1
		public override int GetNumLeaderboardVictoriesAtGameStart()
		{
			return base.BaseModel.GetNumLeaderboardVictoriesAtGameStart();
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x00097CDE File Offset: 0x00095EDE
		public override Equipment GetParticipantArmor(CharacterObject participant)
		{
			return base.BaseModel.GetParticipantArmor(participant);
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00097CEC File Offset: 0x00095EEC
		public override int GetRenownReward(Hero winner, Town town)
		{
			return base.BaseModel.GetRenownReward(winner, town);
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00097CFB File Offset: 0x00095EFB
		[return: TupleElementNames(new string[]
		{
			"skill",
			"xp"
		})]
		public override ValueTuple<SkillObject, int> GetSkillXpGainFromTournament(Town town)
		{
			return base.BaseModel.GetSkillXpGainFromTournament(town);
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00097D09 File Offset: 0x00095F09
		public override float GetTournamentEndChance(TournamentGame tournament)
		{
			return base.BaseModel.GetTournamentEndChance(tournament);
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00097D17 File Offset: 0x00095F17
		public override float GetTournamentSimulationScore(CharacterObject character)
		{
			return base.BaseModel.GetTournamentSimulationScore(character);
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00097D25 File Offset: 0x00095F25
		public override float GetTournamentStartChance(Town town)
		{
			return base.BaseModel.GetTournamentStartChance(town);
		}
	}
}
