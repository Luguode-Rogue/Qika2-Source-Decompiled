using System;
using Helpers;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000130 RID: 304
	public class DefaultMapVisibilityModel : MapVisibilityModel
	{
		// Token: 0x06001925 RID: 6437 RVA: 0x0007A593 File Offset: 0x00078793
		public override float MaximumSeeingRange()
		{
			return 60f;
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x0007A59A File Offset: 0x0007879A
		public override float GetPartySeeingRangeBase(MobileParty party)
		{
			if (!Campaign.Current.IsNight)
			{
				return 12f;
			}
			return 6f;
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x0007A5B4 File Offset: 0x000787B4
		public override ExplainedNumber GetPartySpottingRange(MobileParty party, bool includeDescriptions = false)
		{
			float partySeeingRangeBase = Campaign.Current.Models.MapVisibilityModel.GetPartySeeingRangeBase(party);
			ExplainedNumber result = new ExplainedNumber(partySeeingRangeBase, includeDescriptions, null);
			SkillHelper.AddSkillBonusForParty(DefaultSkillEffects.TrackingSpottingDistance, party, ref result);
			PerkHelper.AddPerkBonusForParty(DefaultPerks.Bow.EagleEye, party, false, ref result);
			Hero effectiveScout = party.EffectiveScout;
			if (effectiveScout != null)
			{
				TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace);
				if (faceTerrainType == TerrainType.Forest && PartyBaseHelper.HasFeat(party.Party, DefaultCulturalFeats.BattanianForestSpeedFeat))
				{
					result.AddFactor(0.15f, GameTexts.FindText("str_culture", null));
				}
				if (!party.IsCurrentlyAtSea)
				{
					if ((faceTerrainType == TerrainType.Plain || faceTerrainType == TerrainType.Steppe) && effectiveScout.GetPerkValue(DefaultPerks.Scouting.WaterDiviner))
					{
						result.AddFactor(DefaultPerks.Scouting.WaterDiviner.PrimaryBonus, DefaultPerks.Scouting.WaterDiviner.Name);
					}
					if (Campaign.Current.IsNight)
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.NightRunner, party, false, ref result);
					}
					else
					{
						PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.DayTraveler, party, false, ref result);
					}
				}
				if (!party.IsMoving && party.StationaryStartTime.ElapsedHoursUntilNow >= 1f)
				{
					PerkHelper.AddPerkBonusForParty(DefaultPerks.Scouting.VantagePoint, party, true, ref result);
				}
				if (effectiveScout.GetPerkValue(DefaultPerks.Scouting.MountedScouts) && !party.IsCurrentlyAtSea)
				{
					float num = 0f;
					for (int i = 0; i < party.MemberRoster.Count; i++)
					{
						if (party.MemberRoster.GetCharacterAtIndex(i).DefaultFormationClass.Equals(FormationClass.Cavalry))
						{
							num += (float)party.MemberRoster.GetElementNumber(i);
						}
					}
					if (num / (float)party.MemberRoster.TotalManCount >= 0.5f)
					{
						result.AddFactor(DefaultPerks.Scouting.MountedScouts.PrimaryBonus, DefaultPerks.Scouting.MountedScouts.Name);
					}
				}
			}
			result.LimitMax(Campaign.Current.Models.MapVisibilityModel.MaximumSeeingRange(), new TextObject("{=6qv6Hdww}Limit", null));
			return result;
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x0007A7B0 File Offset: 0x000789B0
		public override float GetPartySpottingRatioForMainPartySeeingRange(MobileParty party)
		{
			float num = 1f;
			if (Campaign.Current.MapSceneWrapper.GetFaceTerrainType(party.CurrentNavigationFace) == TerrainType.Forest)
			{
				float num2 = -0.3f;
				Hero hero = null;
				if (MobileParty.MainParty.HasPerk(DefaultPerks.Scouting.KeenSight, out hero, false))
				{
					num2 += num2 * DefaultPerks.Scouting.KeenSight.PrimaryBonus;
				}
				num += num2;
			}
			int num3 = (party.Army != null && party.Army.LeaderParty == party) ? party.Army.TotalManCount : party.MemberRoster.TotalManCount;
			return MBMath.ClampFloat(1.1f - 0.5f * MathF.Pow(2.7182817f, (float)(-(float)num3) / 200f), 0f, 1f) * num;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x0007A86C File Offset: 0x00078A6C
		public override float GetHideoutSpottingDistance()
		{
			float num = MobileParty.MainParty.SeeingRange * 1.2f;
			Hero hero = null;
			if (MobileParty.MainParty.HasPerk(DefaultPerks.Scouting.RumourNetwork, out hero, true))
			{
				return num * (1f + DefaultPerks.Scouting.RumourNetwork.SecondaryBonus);
			}
			return num;
		}

		// Token: 0x0400082D RID: 2093
		private const float PartySpottingDifficultyInForests = 0.3f;
	}
}
