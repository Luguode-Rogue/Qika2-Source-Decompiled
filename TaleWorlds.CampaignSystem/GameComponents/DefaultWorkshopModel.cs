using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000171 RID: 369
	public class DefaultWorkshopModel : WorkshopModel
	{
		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x0008FCFD File Offset: 0x0008DEFD
		public override int WarehouseCapacity
		{
			get
			{
				return 6000;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x0008FD04 File Offset: 0x0008DF04
		public override int DaysForPlayerSaveWorkshopFromBankruptcy
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x0008FD07 File Offset: 0x0008DF07
		public override int CapitalLowLimit
		{
			get
			{
				return 5000;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x0008FD0E File Offset: 0x0008DF0E
		public override int InitialCapital
		{
			get
			{
				return 10000;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001BB3 RID: 7091 RVA: 0x0008FD15 File Offset: 0x0008DF15
		public override int DailyExpense
		{
			get
			{
				return 100;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x0008FD19 File Offset: 0x0008DF19
		public override int DefaultWorkshopCountInSettlement
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001BB5 RID: 7093 RVA: 0x0008FD1C File Offset: 0x0008DF1C
		public override int MaximumWorkshopsPlayerCanHave
		{
			get
			{
				return this.GetMaxWorkshopCountForClanTier(Campaign.Current.Models.ClanTierModel.MaxClanTier);
			}
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x0008FD38 File Offset: 0x0008DF38
		public override ExplainedNumber GetEffectiveConversionSpeedOfProduction(Workshop workshop, float speed, bool includeDescription)
		{
			ExplainedNumber result = new ExplainedNumber(speed, includeDescription, null);
			Settlement settlement = workshop.Settlement;
			if (settlement.OwnerClan.Kingdom != null)
			{
				if (settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.ForgivenessOfDebts))
				{
					result.AddFactor(-0.05f, DefaultPolicies.ForgivenessOfDebts.Name);
				}
				if (settlement.OwnerClan.Kingdom.ActivePolicies.Contains(DefaultPolicies.StateMonopolies))
				{
					result.AddFactor(-0.1f, DefaultPolicies.StateMonopolies.Name);
				}
			}
			if (settlement.IsFortification)
			{
				settlement.Town.AddEffectOfBuildings(BuildingEffectEnum.WorkshopProduction, ref result);
				Hero governor = settlement.Town.Governor;
				if (governor != null && governor.CurrentSettlement == settlement.Town.Settlement)
				{
					TraitEffectHelper.ApplyTraitEffect(governor, DefaultPersonalityTraitEffects.CalculatingWorkshopEffect, ref result);
				}
			}
			PerkHelper.AddPerkBonusForTown(DefaultPerks.Trade.MercenaryConnections, settlement.Town, true, ref result);
			PerkHelper.AddPerkBonusForCharacter(DefaultPerks.Steward.Sweatshops, BattleEnvironment.Any, workshop.Owner.CharacterObject, true, ref result);
			return result;
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x0008FE3C File Offset: 0x0008E03C
		public override int GetMaxWorkshopCountForClanTier(int tier)
		{
			return tier + 1;
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x0008FE41 File Offset: 0x0008E041
		public override int GetCostForPlayer(Workshop workshop)
		{
			return workshop.WorkshopType.EquipmentCost + (int)workshop.Settlement.Town.Prosperity * 4 + this.InitialCapital / 5;
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x0008FE6B File Offset: 0x0008E06B
		public override int GetCostForNotable(Workshop workshop)
		{
			return (workshop.WorkshopType.EquipmentCost + (int)workshop.Settlement.Town.Prosperity / 2 + workshop.Capital) / 2;
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x0008FE98 File Offset: 0x0008E098
		public override Hero GetNotableOwnerForWorkshop(Workshop workshop)
		{
			List<ValueTuple<Hero, float>> list = new List<ValueTuple<Hero, float>>();
			foreach (Hero hero in workshop.Settlement.Notables)
			{
				if (hero.IsAlive && hero != workshop.Owner)
				{
					int count = hero.OwnedWorkshops.Count;
					float item = Math.Max(hero.Power, 0f) / MathF.Pow(10f, (float)count);
					list.Add(new ValueTuple<Hero, float>(hero, item));
				}
			}
			return MBRandom.ChooseWeighted<Hero>(list);
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x0008FF40 File Offset: 0x0008E140
		public override int GetConvertProductionCost(WorkshopType workshopType)
		{
			return workshopType.EquipmentCost;
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x0008FF48 File Offset: 0x0008E148
		public override bool CanPlayerSellWorkshop(Workshop workshop, out TextObject explanation)
		{
			Campaign.Current.Models.WorkshopModel.GetCostForNotable(workshop);
			Hero notableOwnerForWorkshop = Campaign.Current.Models.WorkshopModel.GetNotableOwnerForWorkshop(workshop);
			explanation = ((notableOwnerForWorkshop == null) ? new TextObject("{=oqPf2Gdp}There isn't any prospective buyer in the town.", null) : null);
			return notableOwnerForWorkshop != null;
		}

		// Token: 0x06001BBD RID: 7101 RVA: 0x0008FF98 File Offset: 0x0008E198
		public override float GetTradeXpPerWarehouseProduction(EquipmentElement production)
		{
			return (float)production.GetBaseValue() * 0.1f;
		}
	}
}
