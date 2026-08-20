using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Encounters
{
	// Token: 0x02000301 RID: 769
	public class TownEncounter : LocationEncounter
	{
		// Token: 0x06002AD6 RID: 10966 RVA: 0x000B16D1 File Offset: 0x000AF8D1
		public TownEncounter(Settlement settlement) : base(settlement)
		{
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000B16DC File Offset: 0x000AF8DC
		public override IMission CreateAndOpenMissionController(Location nextLocation, Location previousLocation = null, CharacterObject talkToChar = null, string playerSpecialSpawnTag = null)
		{
			int num = base.Settlement.Town.GetWallLevel();
			string sceneName = nextLocation.GetSceneName(num);
			IMission result;
			if (nextLocation.StringId == "center")
			{
				if (Campaign.Current.IsMainHeroDisguised)
				{
					string civilianUpgradeLevelTag = Campaign.Current.Models.LocationModel.GetCivilianUpgradeLevelTag(num);
					result = CampaignMission.OpenDisguiseMission(sceneName, false, civilianUpgradeLevelTag, previousLocation);
				}
				else
				{
					result = CampaignMission.OpenTownCenterMission(sceneName, nextLocation, talkToChar, num, playerSpecialSpawnTag);
				}
			}
			else if (nextLocation.StringId == "arena")
			{
				result = CampaignMission.OpenArenaStartMission(sceneName, nextLocation, talkToChar);
			}
			else
			{
				num = Campaign.Current.Models.LocationModel.GetSettlementUpgradeLevel(PlayerEncounter.LocationEncounter);
				result = CampaignMission.OpenIndoorMission(sceneName, num, nextLocation, talkToChar);
			}
			return result;
		}
	}
}
