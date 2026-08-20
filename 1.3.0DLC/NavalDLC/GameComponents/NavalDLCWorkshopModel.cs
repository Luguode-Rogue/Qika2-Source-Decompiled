using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000141 RID: 321
	public class NavalDLCWorkshopModel : WorkshopModel
	{
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x0009859E File Offset: 0x0009679E
		public override int DaysForPlayerSaveWorkshopFromBankruptcy
		{
			get
			{
				return base.BaseModel.DaysForPlayerSaveWorkshopFromBankruptcy;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x000985AB File Offset: 0x000967AB
		public override int CapitalLowLimit
		{
			get
			{
				return base.BaseModel.CapitalLowLimit;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x000985B8 File Offset: 0x000967B8
		public override int InitialCapital
		{
			get
			{
				return base.BaseModel.InitialCapital;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060015AD RID: 5549 RVA: 0x000985C5 File Offset: 0x000967C5
		public override int DailyExpense
		{
			get
			{
				return base.BaseModel.DailyExpense;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x000985D2 File Offset: 0x000967D2
		public override int WarehouseCapacity
		{
			get
			{
				return base.BaseModel.WarehouseCapacity;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x000985DF File Offset: 0x000967DF
		public override int DefaultWorkshopCountInSettlement
		{
			get
			{
				return base.BaseModel.DefaultWorkshopCountInSettlement;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x000985EC File Offset: 0x000967EC
		public override int MaximumWorkshopsPlayerCanHave
		{
			get
			{
				return base.BaseModel.MaximumWorkshopsPlayerCanHave;
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x000985F9 File Offset: 0x000967F9
		public override int GetMaxWorkshopCountForClanTier(int tier)
		{
			return base.BaseModel.GetMaxWorkshopCountForClanTier(tier);
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00098607 File Offset: 0x00096807
		public override int GetCostForPlayer(Workshop workshop)
		{
			return base.BaseModel.GetCostForPlayer(workshop);
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00098615 File Offset: 0x00096815
		public override int GetCostForNotable(Workshop workshop)
		{
			return base.BaseModel.GetCostForNotable(workshop);
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00098623 File Offset: 0x00096823
		public override Hero GetNotableOwnerForWorkshop(Workshop workshop)
		{
			return base.BaseModel.GetNotableOwnerForWorkshop(workshop);
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00098634 File Offset: 0x00096834
		public override ExplainedNumber GetEffectiveConversionSpeedOfProduction(Workshop workshop, float speed, bool includeDescriptions)
		{
			ExplainedNumber effectiveConversionSpeedOfProduction = base.BaseModel.GetEffectiveConversionSpeedOfProduction(workshop, speed, includeDescriptions);
			Clan clan = workshop.Owner.Clan;
			Kingdom kingdom = (clan != null) ? clan.Kingdom : null;
			if (kingdom != null)
			{
				if (kingdom.HasPolicy(NavalPolicies.RoyalNavyPrerogative) && (workshop.WorkshopType.StringId == "smithy" || workshop.WorkshopType.StringId == "wood_WorkshopType"))
				{
					effectiveConversionSpeedOfProduction.AddFactor(-0.05f, NavalPolicies.RoyalNavyPrerogative.Name);
				}
				if (kingdom.HasPolicy(NavalPolicies.MaritimeWealEdict) && workshop.Settlement.HasPort)
				{
					effectiveConversionSpeedOfProduction.AddFactor(0.25f, NavalPolicies.MaritimeWealEdict.Name);
				}
			}
			return effectiveConversionSpeedOfProduction;
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x000986F0 File Offset: 0x000968F0
		public override int GetConvertProductionCost(WorkshopType workshopType)
		{
			return base.BaseModel.GetConvertProductionCost(workshopType);
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x000986FE File Offset: 0x000968FE
		public override bool CanPlayerSellWorkshop(Workshop workshop, out TextObject explanation)
		{
			return base.BaseModel.CanPlayerSellWorkshop(workshop, out explanation);
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x0009870D File Offset: 0x0009690D
		public override float GetTradeXpPerWarehouseProduction(EquipmentElement production)
		{
			return base.BaseModel.GetTradeXpPerWarehouseProduction(production);
		}
	}
}
