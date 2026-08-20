using System;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.Settlements.Building
{
	// Token: 0x0200007E RID: 126
	public class NavalBuildingTypes
	{
		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000907 RID: 2311 RVA: 0x0003F54B File Offset: 0x0003D74B
		public static BuildingType SettlementShipyard
		{
			get
			{
				return NavalBuildingTypes.Instance._buildingShipyard;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x0003F557 File Offset: 0x0003D757
		private static NavalBuildingTypes Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalBuildingTypes;
			}
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0003F563 File Offset: 0x0003D763
		public NavalBuildingTypes()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0003F577 File Offset: 0x0003D777
		private void RegisterAll()
		{
			this._buildingShipyard = this.Create("building_shipyard");
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0003F58A File Offset: 0x0003D78A
		private BuildingType Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<BuildingType>(new BuildingType(stringId));
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0003F5A4 File Offset: 0x0003D7A4
		private void InitializeAll()
		{
			this._buildingShipyard.Initialize(GameTexts.FindText("str_shipyard", null), new TextObject("{=bDDtGsyv}Allows ship production. Enables repair, trading, and upgrades of ships.", null), new int[]
			{
				0,
				4800,
				6000
			}, new Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[]
			{
				new Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>(BuildingEffectEnum.ShipProduction, BuildingEffectIncrementType.Add, 1f, 2f, 3f),
				new Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>(BuildingEffectEnum.MaximumShipCount, BuildingEffectIncrementType.Add, 9f, 12f, 15f)
			}, false, 0f, 1);
		}

		// Token: 0x0400053A RID: 1338
		private BuildingType _buildingShipyard;
	}
}
