using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000454 RID: 1108
	public class PlayerVariablesBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004798 RID: 18328 RVA: 0x0015F9CC File Offset: 0x0015DBCC
		public override void RegisterEvents()
		{
			CampaignEvents.PlayerDesertedBattleEvent.AddNonSerializedListener(this, new Action<int>(this.OnPlayerDesertedBattle));
			CampaignEvents.VillageLooted.AddNonSerializedListener(this, new Action<Village>(this.OnVillageLooted));
			CampaignEvents.OnPlayerBattleEndEvent.AddNonSerializedListener(this, new Action<MapEvent>(this.OnPlayerBattleEnd));
		}

		// Token: 0x06004799 RID: 18329 RVA: 0x0015FA1E File Offset: 0x0015DC1E
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600479A RID: 18330 RVA: 0x0015FA20 File Offset: 0x0015DC20
		private void OnPlayerDesertedBattle(int sacrificedMenCount)
		{
			SkillLevelingManager.OnTacticsUsed(MobileParty.MainParty, (float)(sacrificedMenCount * 50));
			TraitLevelingHelper.OnTroopsSacrificed();
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x0015FA36 File Offset: 0x0015DC36
		private void OnVillageLooted(Village village)
		{
			if (PlayerEncounter.Current != null && PlayerEncounter.PlayerIsAttacker && PlayerEncounter.EncounterSettlement != null && PlayerEncounter.EncounterSettlement.Village == village)
			{
				TraitLevelingHelper.OnVillageRaided();
			}
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x0015FA5F File Offset: 0x0015DC5F
		private void OnPlayerBattleEnd(MapEvent mapEvent)
		{
			TraitLevelingHelper.OnBattleWon(mapEvent, mapEvent.GetPlayerBattleContributionRate());
		}
	}
}
