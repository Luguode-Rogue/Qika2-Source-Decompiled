using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000156 RID: 342
	public class DefaultSettlementPatrolModel : SettlementPatrolModel
	{
		// Token: 0x06001AAE RID: 6830 RVA: 0x00087138 File Offset: 0x00085338
		public override CampaignTime GetPatrolPartySpawnDuration(Settlement settlement, bool naval)
		{
			Building guardHouse = this.GetGuardHouse(settlement);
			return CampaignTime.Days(10f - ((float)guardHouse.CurrentLevel - 1f) * 2f);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x0008716B File Offset: 0x0008536B
		public override bool CanSettlementHavePatrolParties(Settlement settlement, bool naval)
		{
			return settlement.OwnerClan != null && !settlement.OwnerClan.IsRebelClan && settlement.IsTown && this.HasGuardHouse(settlement);
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00087193 File Offset: 0x00085393
		private bool HasGuardHouse(Settlement settlement)
		{
			return this.GetGuardHouse(settlement) != null;
		}

		// Token: 0x06001AB1 RID: 6833 RVA: 0x000871A0 File Offset: 0x000853A0
		private Building GetGuardHouse(Settlement settlement)
		{
			if (settlement.Town != null)
			{
				foreach (Building building in settlement.Town.Buildings)
				{
					if (building.BuildingType == DefaultBuildingTypes.SettlementGuardHouse && building.CurrentLevel > 0)
					{
						return building;
					}
				}
			}
			return null;
		}

		// Token: 0x06001AB2 RID: 6834 RVA: 0x00087218 File Offset: 0x00085418
		public override PartyTemplateObject GetPartyTemplateForPatrolParty(Settlement settlement, bool naval)
		{
			Building guardHouse = this.GetGuardHouse(settlement);
			if (guardHouse == null)
			{
				return null;
			}
			switch ((int)Campaign.Current.Models.BuildingEffectModel.GetBuildingEffect(guardHouse, BuildingEffectEnum.PatrolPartyStrength).ResultNumber)
			{
			case 1:
				return settlement.OwnerClan.Culture.SettlementPatrolPartyTemplateWeak;
			case 2:
				return settlement.OwnerClan.Culture.SettlementPatrolPartyTemplateModerate;
			case 3:
				return settlement.OwnerClan.Culture.SettlementPatrolPartyTemplateStrong;
			default:
				return settlement.OwnerClan.Culture.SettlementPatrolPartyTemplateWeak;
			}
		}
	}
}
