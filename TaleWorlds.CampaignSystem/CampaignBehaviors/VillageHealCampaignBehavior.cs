using System;
using Helpers;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000470 RID: 1136
	public class VillageHealCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060049BB RID: 18875 RVA: 0x00171518 File Offset: 0x0016F718
		public override void RegisterEvents()
		{
			CampaignEvents.DailyTickSettlementEvent.AddNonSerializedListener(this, new Action<Settlement>(this.DailyTickSettlement));
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x00171534 File Offset: 0x0016F734
		private void DailyTickSettlement(Settlement settlement)
		{
			if ((settlement.IsVillage || settlement.IsTown) && settlement.SettlementHitPoints < 1f && settlement.Party.MapEvent == null && settlement.Party.SiegeEvent == null)
			{
				float num = (7000f - MathF.Min(7000f, MathF.Max(1000f, settlement.MapFaction.CurrentTotalStrength))) / 100000f;
				ExplainedNumber explainedNumber = new ExplainedNumber(0.06f + num, false, null);
				if (settlement.IsVillage && settlement.Village.TradeBound != null)
				{
					PerkHelper.AddPerkBonusForTown(DefaultPerks.Medicine.CleanInfrastructure, settlement.Village.TradeBound.Town, false, ref explainedNumber);
				}
				if (settlement.OwnerClan.Leader.GetPerkValue(DefaultPerks.Roguery.InBestLight))
				{
					explainedNumber.AddFactor(DefaultPerks.Roguery.InBestLight.SecondaryBonus, DefaultPerks.Roguery.InBestLight.Name);
				}
				IncreaseSettlementHealthAction.Apply(settlement, explainedNumber.ResultNumber);
			}
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x00171632 File Offset: 0x0016F832
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}
