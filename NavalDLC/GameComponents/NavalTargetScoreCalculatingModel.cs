using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000149 RID: 329
	public class NavalTargetScoreCalculatingModel : TargetScoreCalculatingModel
	{
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x000993F3 File Offset: 0x000975F3
		public override float TravelingToAssignmentFactor
		{
			get
			{
				return base.BaseModel.TravelingToAssignmentFactor;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00099400 File Offset: 0x00097600
		public override float BesiegingFactor
		{
			get
			{
				return base.BaseModel.BesiegingFactor;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x0009940D File Offset: 0x0009760D
		public override float AssaultingTownFactor
		{
			get
			{
				return base.BaseModel.AssaultingTownFactor;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x0009941A File Offset: 0x0009761A
		public override float RaidingFactor
		{
			get
			{
				return base.BaseModel.RaidingFactor;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x00099427 File Offset: 0x00097627
		public override float DefendingFactor
		{
			get
			{
				return base.BaseModel.DefendingFactor;
			}
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x00099434 File Offset: 0x00097634
		public override float GetDefensivePatrollingFactor(bool isNavalPatrolling)
		{
			float num = base.BaseModel.GetDefensivePatrollingFactor(isNavalPatrolling);
			if (isNavalPatrolling)
			{
				num *= 0.66f;
			}
			return num;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0009945A File Offset: 0x0009765A
		public override float GetOffensivePatrollingFactor(bool isNavalPatrolling)
		{
			return Campaign.Current.Models.TargetScoreCalculatingModel.GetDefensivePatrollingFactor(isNavalPatrolling) * 2f;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00099477 File Offset: 0x00097677
		public override float GetTargetScoreForFaction(Settlement targetSettlement, Army.ArmyTypes missionType, MobileParty mobileParty, float ourStrength)
		{
			return base.BaseModel.GetTargetScoreForFaction(targetSettlement, missionType, mobileParty, ourStrength);
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x0009948C File Offset: 0x0009768C
		public override float CalculateDefensivePatrollingScoreForSettlement(Settlement settlement, bool isTargetingPort, MobileParty mobileParty)
		{
			if (!isTargetingPort)
			{
				return base.BaseModel.CalculateDefensivePatrollingScoreForSettlement(settlement, false, mobileParty);
			}
			if (!mobileParty.HasNavalNavigationCapability || !settlement.HasPort || settlement.MapFaction != mobileParty.MapFaction)
			{
				return 0f;
			}
			float num = (mobileParty.Food / -mobileParty.FoodChange > 5f) ? 1f : 0.2f;
			Clan ownerClan = settlement.OwnerClan;
			Hero leaderHero = mobileParty.LeaderHero;
			float num2 = (ownerClan == ((leaderHero != null) ? leaderHero.Clan : null)) ? 1f : 0.5f;
			bool flag = mobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && !mobileParty.TargetPosition.IsOnLand && mobileParty.TargetSettlement != null && !mobileParty.TargetSettlement.MapFaction.IsAtWarWith(mobileParty.MapFaction);
			bool flag2 = mobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && mobileParty.TargetPosition.IsOnLand;
			float num3 = flag ? 1.35f : 1f;
			float num4 = (3f + settlement.NearbyNavalThreatIntensity - settlement.NearbyNavalAllyIntensity * 1.5f) * (flag ? 1.5f : 1f);
			float num5 = mobileParty.Ships.SumQ((Ship x) => x.HitPoints / x.MaxHitPoints) / (float)mobileParty.Ships.Count;
			float num6 = flag2 ? 0.5f : 1f;
			return num3 * num2 * num4 * num5 * num6 * num * Campaign.Current.Models.TargetScoreCalculatingModel.GetDefensivePatrollingFactor(true);
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x00099617 File Offset: 0x00097817
		public override float CurrentObjectiveValue(MobileParty mobileParty)
		{
			return base.BaseModel.CurrentObjectiveValue(mobileParty);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x00099628 File Offset: 0x00097828
		public override float CalculateOffensivePatrollingScoreForSettlement(Settlement settlement, bool isTargetingPort, MobileParty mobileParty)
		{
			float num = (mobileParty.Food / -mobileParty.FoodChange > 6f) ? 1f : 0.2f;
			bool flag = mobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && !mobileParty.TargetPosition.IsOnLand && mobileParty.TargetSettlement != null && mobileParty.TargetSettlement == settlement && mobileParty.TargetSettlement.MapFaction.IsAtWarWith(mobileParty.MapFaction);
			bool flag2 = mobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && mobileParty.TargetPosition.IsOnLand;
			float num2 = flag ? 1.2f : 1f;
			float num3 = mobileParty.Ships.SumQ((Ship x) => x.HitPoints / x.MaxHitPoints) / (float)mobileParty.Ships.Count;
			float num4 = flag2 ? 0.5f : 1f;
			float num5 = settlement.IsVillage ? 1.2f : 1f;
			int num6 = 0;
			foreach (WarPartyComponent warPartyComponent in mobileParty.MapFaction.WarPartyComponents)
			{
				if (warPartyComponent.MobileParty != mobileParty && warPartyComponent.MobileParty.DefaultBehavior == AiBehavior.PatrolAroundPoint && warPartyComponent.MobileParty.TargetSettlement == settlement && warPartyComponent.MobileParty.IsTargetingPort)
				{
					num6++;
				}
			}
			float num7 = MathF.Pow(0.5f, (float)num6);
			return num2 * num3 * num * num4 * num7 * num5 * Campaign.Current.Models.TargetScoreCalculatingModel.GetOffensivePatrollingFactor(true);
		}
	}
}
