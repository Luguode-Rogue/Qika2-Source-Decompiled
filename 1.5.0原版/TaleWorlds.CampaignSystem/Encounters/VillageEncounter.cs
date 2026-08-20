using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.Encounters
{
	// Token: 0x02000302 RID: 770
	public class VillageEncounter : LocationEncounter
	{
		// Token: 0x06002AD8 RID: 10968 RVA: 0x000B1792 File Offset: 0x000AF992
		public VillageEncounter(Settlement settlement) : base(settlement)
		{
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000B179C File Offset: 0x000AF99C
		public override IMission CreateAndOpenMissionController(Location nextLocation, Location previousLocation = null, CharacterObject talkToChar = null, string playerSpecialSpawnTag = null)
		{
			IMission result = null;
			if (nextLocation.StringId == "village_center")
			{
				result = CampaignMission.OpenVillageMission(nextLocation.GetSceneName(1), nextLocation, talkToChar);
			}
			return result;
		}
	}
}
