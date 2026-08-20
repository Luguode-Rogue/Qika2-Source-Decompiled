using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Encounters
{
	// Token: 0x02000300 RID: 768
	public class RetirementEncounter : LocationEncounter
	{
		// Token: 0x06002AD4 RID: 10964 RVA: 0x000B1672 File Offset: 0x000AF872
		public RetirementEncounter(Settlement settlement) : base(settlement)
		{
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000B167C File Offset: 0x000AF87C
		public override IMission CreateAndOpenMissionController(Location nextLocation, Location previousLocation = null, CharacterObject talkToChar = null, string playerSpecialSpawnTag = null)
		{
			IMission result = null;
			if (Settlement.CurrentSettlement.SettlementComponent is RetirementSettlementComponent)
			{
				int upgradeLevel = Settlement.CurrentSettlement.IsTown ? Settlement.CurrentSettlement.Town.GetWallLevel() : 1;
				result = CampaignMission.OpenRetirementMission(nextLocation.GetSceneName(upgradeLevel), nextLocation, null, null, "retirement_after_player_knockedout");
			}
			return result;
		}

		// Token: 0x04000C51 RID: 3153
		private const string UnconsciousGameMenuID = "retirement_after_player_knockedout";
	}
}
