using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012C RID: 300
	public class NavalDLCPartyTransitionModel : PartyTransitionModel
	{
		// Token: 0x0600150F RID: 5391 RVA: 0x000952F8 File Offset: 0x000934F8
		public override CampaignTime GetTransitionTimeForEmbarking(MobileParty mobileParty)
		{
			if (!mobileParty.Anchor.IsValid)
			{
				return CampaignTime.Hours(48f);
			}
			float num = float.MaxValue;
			if (mobileParty.CurrentSettlement != null)
			{
				MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
				Settlement currentSettlement = mobileParty.CurrentSettlement;
				CampaignVec2 campaignVec = mobileParty.Anchor.Position;
				num = mapDistanceModel.GetDistance(currentSettlement, campaignVec, true, MobileParty.NavigationType.Naval);
			}
			else
			{
				CampaignVec2 campaignVec = mobileParty.EndPositionForNavigationTransition;
				if (campaignVec.IsValid())
				{
					MapDistanceModel mapDistanceModel2 = Campaign.Current.Models.MapDistanceModel;
					campaignVec = mobileParty.Anchor.Position;
					CampaignVec2 endPositionForNavigationTransition = mobileParty.EndPositionForNavigationTransition;
					float num2;
					num = mapDistanceModel2.GetDistance(campaignVec, endPositionForNavigationTransition, MobileParty.NavigationType.Naval, out num2);
				}
			}
			if (num < 10f)
			{
				return CampaignTime.Zero;
			}
			return CampaignTime.Hours(this.GetAnchorReachDurationInHours(num, 0f));
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000953B8 File Offset: 0x000935B8
		public override CampaignTime GetTransitionTimeDisembarking(MobileParty mobileParty)
		{
			if (mobileParty.IsInNavalAutoTravel)
			{
				return CampaignTime.Zero;
			}
			ExplainedNumber explainedNumber = new ExplainedNumber(2f, false, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.Unflinching, mobileParty, true, ref explainedNumber);
			return CampaignTime.Hours(explainedNumber.ResultNumber);
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000953FC File Offset: 0x000935FC
		public override CampaignTime GetFleetTravelTimeToSettlement(MobileParty mobileParty, Settlement targetSettlement)
		{
			AnchorPoint anchor = mobileParty.Anchor;
			CampaignVec2 campaignVec = anchor.Position;
			if (campaignVec.IsValid() || anchor.IsMovingToPoint)
			{
				float currentTravelTime = anchor.IsMovingToPoint ? ((float)(anchor.ArrivalTime - CampaignTime.Now).ToHours) : 0f;
				MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
				campaignVec = anchor.Position;
				campaignVec = (campaignVec.IsValid() ? anchor.Position : anchor.GetTargetPosition());
				float distance = mapDistanceModel.GetDistance(targetSettlement, campaignVec, true, MobileParty.NavigationType.Naval);
				return CampaignTime.Hours(this.GetAnchorReachDurationInHours(distance, currentTravelTime));
			}
			ExplainedNumber explainedNumber = new ExplainedNumber(48f, false, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.ShoreMaster, mobileParty, true, ref explainedNumber);
			return CampaignTime.Hours(explainedNumber.ResultNumber);
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000954C4 File Offset: 0x000936C4
		private float GetAnchorReachDurationInHours(float distance, float currentTravelTime = 0f)
		{
			distance = MathF.Pow(distance, 0.95f);
			return MBMath.ClampFloat(distance / 35f + currentTravelTime, 3f, 48f);
		}

		// Token: 0x04000B51 RID: 2897
		private const float MinHoursToMoveAnchor = 3f;

		// Token: 0x04000B52 RID: 2898
		private const float MaxHoursToMoveAnchor = 48f;

		// Token: 0x04000B53 RID: 2899
		private const float AnchorMoveSpeedPerHour = 35f;

		// Token: 0x04000B54 RID: 2900
		private const float DisembarkHours = 2f;

		// Token: 0x04000B55 RID: 2901
		private const float InstantEmbarkDistanceThresholdForAI = 10f;
	}
}
