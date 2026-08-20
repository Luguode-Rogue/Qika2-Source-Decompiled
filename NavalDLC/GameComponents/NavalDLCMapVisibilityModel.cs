using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000121 RID: 289
	public class NavalDLCMapVisibilityModel : MapVisibilityModel
	{
		// Token: 0x060014A3 RID: 5283 RVA: 0x000936DF File Offset: 0x000918DF
		public override float MaximumSeeingRange()
		{
			return base.BaseModel.MaximumSeeingRange();
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x000936EC File Offset: 0x000918EC
		public override float GetPartySeeingRangeBase(MobileParty party)
		{
			float num = base.BaseModel.GetPartySeeingRangeBase(party);
			if (party.IsCurrentlyAtSea)
			{
				if (party.IsInNavalAutoTravel)
				{
					num *= 0.5f;
				}
				Hero hero = null;
				if (Campaign.Current.IsNight && party.HasPerk(NavalPerks.Shipmaster.NightRaider, out hero, false))
				{
					num += 3f;
				}
			}
			return num;
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x00093748 File Offset: 0x00091948
		public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
		{
			ExplainedNumber partySpottingRange = base.BaseModel.GetPartySpottingRange(party, includeDescriptions);
			if (party.IsCurrentlyAtSea)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.RavenEye, party, true, ref partySpottingRange);
				partySpottingRange.AddFactor(0.3f, new TextObject("{=B0aCb3Je}At Sea", null));
				foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
				{
					if (storm.IsActive && storm.CurrentPosition.DistanceSquared(party.Position.ToVec2()) < storm.EffectRadius * storm.EffectRadius)
					{
						partySpottingRange.AddFactor(-0.4f, new TextObject("{=M6V6eCTg}Storm", null));
						break;
					}
				}
			}
			return partySpottingRange;
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x0009382C File Offset: 0x00091A2C
		public override float GetPartySpottingRatioForMainPartySeeingRange(MobileParty party)
		{
			return base.BaseModel.GetPartySpottingRatioForMainPartySeeingRange(party);
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x0009383A File Offset: 0x00091A3A
		public override float GetHideoutSpottingDistance()
		{
			return base.BaseModel.GetHideoutSpottingDistance();
		}

		// Token: 0x04000B2A RID: 2858
		private const float SeaSpottingRangeBonus = 0.3f;

		// Token: 0x04000B2B RID: 2859
		private const float StormSpottingRangePenalty = -0.4f;
	}
}
