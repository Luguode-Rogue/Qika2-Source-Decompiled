using System;
using NavalDLC.Settlements.Building;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000110 RID: 272
	public class NavalDLCBuildingModel : BuildingModel
	{
		// Token: 0x060013E9 RID: 5097 RVA: 0x0009004C File Offset: 0x0008E24C
		public override bool CanAddBuildingTypeToTown(BuildingType buildingType, Town town)
		{
			if (buildingType == NavalBuildingTypes.SettlementShipyard)
			{
				return town.IsTown && town.Settlement.HasPort;
			}
			return base.BaseModel.CanAddBuildingTypeToTown(buildingType, town);
		}
	}
}
