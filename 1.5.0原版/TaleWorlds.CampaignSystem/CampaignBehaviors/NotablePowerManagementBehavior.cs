using System;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200043D RID: 1085
	public class NotablePowerManagementBehavior : CampaignBehaviorBase
	{
		// Token: 0x060045E3 RID: 17891 RVA: 0x00153588 File Offset: 0x00151788
		public override void RegisterEvents()
		{
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.OnHeroCreated));
			CampaignEvents.DailyTickHeroEvent.AddNonSerializedListener(this, new Action<Hero>(this.DailyTickHero));
			CampaignEvents.RaidCompletedEvent.AddNonSerializedListener(this, new Action<BattleSideEnum, RaidEventComponent>(this.OnRaidCompleted));
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x001535DA File Offset: 0x001517DA
		private void OnHeroCreated(Hero hero, bool isMaternal)
		{
			if (hero.IsNotable)
			{
				hero.AddPower((float)Campaign.Current.Models.NotablePowerModel.GetInitialPower(hero));
			}
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x00153600 File Offset: 0x00151800
		private void DailyTickHero(Hero hero)
		{
			if (hero.IsAlive && hero.IsNotable)
			{
				hero.AddPower(Campaign.Current.Models.NotablePowerModel.CalculateDailyPowerChangeForHero(hero, false).ResultNumber);
				this.BalanceGoldAndPowerOfNotable(hero);
			}
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x00153648 File Offset: 0x00151848
		private void OnRaidCompleted(BattleSideEnum winnerSide, RaidEventComponent mapEvent)
		{
			foreach (Hero hero in mapEvent.MapEventSettlement.Notables)
			{
				hero.AddPower(-5f);
			}
		}

		// Token: 0x060045E7 RID: 17895 RVA: 0x001536A4 File Offset: 0x001518A4
		private void BalanceGoldAndPowerOfNotable(Hero notable)
		{
			if (notable.Gold > 10500)
			{
				int num = (notable.Gold - 10000) / 500;
				GiveGoldAction.ApplyBetweenCharacters(notable, null, num * 500, true);
				notable.AddPower((float)num);
				return;
			}
			if (notable.Gold < 4500 && notable.Power > 0f)
			{
				int num2 = (5000 - notable.Gold) / 500;
				GiveGoldAction.ApplyBetweenCharacters(null, notable, num2 * 500, true);
				notable.AddPower((float)(-(float)num2));
			}
		}

		// Token: 0x060045E8 RID: 17896 RVA: 0x0015372E File Offset: 0x0015192E
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x04001417 RID: 5143
		private const int GoldLimitForNotablesToStartGainingPower = 10000;

		// Token: 0x04001418 RID: 5144
		private const int GoldLimitForNotablesToStartLosingPower = 5000;

		// Token: 0x04001419 RID: 5145
		private const int GoldNeededToGainOnePower = 500;
	}
}
