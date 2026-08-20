using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000197 RID: 407
	public abstract class PartyNavigationModel : MBGameModel<PartyNavigationModel>
	{
		// Token: 0x06001CCA RID: 7370
		public abstract bool CanPlayerNavigateToPosition(CampaignVec2 vec2, out MobileParty.NavigationType navigationType);

		// Token: 0x06001CCB RID: 7371
		public abstract float GetEmbarkDisembarkThresholdDistance();

		// Token: 0x06001CCC RID: 7372
		public abstract bool IsTerrainTypeValidForNavigationType(TerrainType terrainType, MobileParty.NavigationType navigationType);

		// Token: 0x06001CCD RID: 7373
		public abstract int[] GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType navigationType);

		// Token: 0x06001CCE RID: 7374
		public abstract bool HasNavalNavigationCapability(MobileParty mobileParty);
	}
}
