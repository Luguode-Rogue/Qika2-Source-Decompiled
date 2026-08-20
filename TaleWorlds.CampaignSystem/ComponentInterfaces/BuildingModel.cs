using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000206 RID: 518
	public abstract class BuildingModel : MBGameModel<BuildingModel>
	{
		// Token: 0x06002032 RID: 8242
		public abstract bool CanAddBuildingTypeToTown(BuildingType buildingType, Town town);
	}
}
