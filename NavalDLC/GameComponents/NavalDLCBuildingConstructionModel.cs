using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010F RID: 271
	public class NavalDLCBuildingConstructionModel : BuildingConstructionModel
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x0008FF83 File Offset: 0x0008E183
		public override int TownBoostCost
		{
			get
			{
				return base.BaseModel.TownBoostCost;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0008FF90 File Offset: 0x0008E190
		public override int TownBoostBonus
		{
			get
			{
				return base.BaseModel.TownBoostBonus;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0008FF9D File Offset: 0x0008E19D
		public override int CastleBoostCost
		{
			get
			{
				return base.BaseModel.CastleBoostCost;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0008FFAA File Offset: 0x0008E1AA
		public override int CastleBoostBonus
		{
			get
			{
				return base.BaseModel.CastleBoostBonus;
			}
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0008FFB8 File Offset: 0x0008E1B8
		public override ExplainedNumber CalculateDailyConstructionPower(Town town, bool includeDescriptions = false)
		{
			ExplainedNumber result = base.BaseModel.CalculateDailyConstructionPower(town, includeDescriptions);
			Clan ownerClan = town.OwnerClan;
			Kingdom kingdom = (ownerClan != null) ? ownerClan.Kingdom : null;
			if (kingdom != null && kingdom.HasPolicy(NavalPolicies.MaritimeWealEdict) && !town.Settlement.HasPort)
			{
				result.AddFactor(0.2f, NavalPolicies.MaritimeWealEdict.Name);
			}
			return result;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0009001A File Offset: 0x0008E21A
		public override int CalculateDailyConstructionPowerWithoutBoost(Town town)
		{
			return base.BaseModel.CalculateDailyConstructionPowerWithoutBoost(town);
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00090028 File Offset: 0x0008E228
		public override int GetBoostCost(Town town)
		{
			return base.BaseModel.GetBoostCost(town);
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x00090036 File Offset: 0x0008E236
		public override int GetBoostAmount(Town town)
		{
			return base.BaseModel.GetBoostAmount(town);
		}
	}
}
