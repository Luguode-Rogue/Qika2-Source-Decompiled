using System;
using System.Linq;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200012A RID: 298
	public class NavalDLCPartySpeedCalculationModel : PartySpeedModel
	{
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x00094A0D File Offset: 0x00092C0D
		public override float BaseSpeed
		{
			get
			{
				return base.BaseModel.BaseSpeed;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060014FF RID: 5375 RVA: 0x00094A1A File Offset: 0x00092C1A
		public override float MinimumSpeed
		{
			get
			{
				return base.BaseModel.MinimumSpeed;
			}
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x00094A27 File Offset: 0x00092C27
		public override ExplainedNumber CalculateBaseSpeed(MobileParty party, bool includeDescriptions = false, int additionalTroopOnFootCount = 0, int additionalTroopOnHorseCount = 0)
		{
			if (party.IsCurrentlyAtSea)
			{
				return this.CalculateNavalBaseSpeed(party, includeDescriptions);
			}
			return base.BaseModel.CalculateBaseSpeed(party, includeDescriptions, additionalTroopOnFootCount, additionalTroopOnHorseCount);
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x00094A4C File Offset: 0x00092C4C
		private ExplainedNumber CalculateNavalBaseSpeed(MobileParty mobileParty, bool includeDescriptions = false)
		{
			if (!mobileParty.Ships.Any<Ship>())
			{
				return new ExplainedNumber(4f, includeDescriptions, null);
			}
			float num = 0f;
			float maxValue = float.MaxValue;
			int num2 = 0;
			int num3 = mobileParty.MemberRoster.TotalManCount;
			float num4 = mobileParty.TotalWeightCarried;
			int num5 = mobileParty.Ships.Count;
			int num6 = 0;
			this.GetMobilePartyShipSpeedData(mobileParty, ref num2, ref num6, ref num, ref maxValue);
			if (mobileParty.AttachedParties.Count != 0)
			{
				foreach (MobileParty mobileParty2 in mobileParty.AttachedParties)
				{
					num5 += mobileParty2.Ships.Count;
					num3 += mobileParty2.MemberRoster.TotalManCount;
					num4 += mobileParty2.TotalWeightCarried;
					this.GetMobilePartyShipSpeedData(mobileParty2, ref num2, ref num6, ref num, ref maxValue);
				}
			}
			float baseNumber = (num / (float)num5 + maxValue) * 0.5f;
			ExplainedNumber result = new ExplainedNumber(baseNumber, includeDescriptions, null);
			if (mobileParty.IsFishingParty())
			{
				Settlement bound = mobileParty.VillagerPartyComponent.Village.Bound;
				PerkHelper.AddPerkBonusForTown(NavalPerks.Shipmaster.GhostShip, bound.Town, false, ref result);
			}
			ExplainedNumber explainedNumber = new ExplainedNumber((float)num2, false, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.FleetCommander, mobileParty, false, ref explainedNumber);
			num2 = explainedNumber.RoundedResultNumber;
			Hero hero = null;
			if (mobileParty.HasPerk(NavalPerks.Shipmaster.ChainToOars, out hero, true))
			{
				num3 += mobileParty.PrisonRoster.TotalManCount;
			}
			foreach (MobileParty mobileParty3 in mobileParty.AttachedParties)
			{
				Hero hero2 = null;
				if (mobileParty3.HasPerk(NavalPerks.Shipmaster.ChainToOars, out hero2, true))
				{
					num3 += mobileParty3.PrisonRoster.TotalManCount;
				}
			}
			if (num3 < num2)
			{
				float underSkeletalCrewEffect = this.GetUnderSkeletalCrewEffect((float)num3, (float)num2);
				TextObject textObject = null;
				if (includeDescriptions)
				{
					textObject = new TextObject("{=4LlzFaUa}Undermanned ({AVAILABLE_CREW}/{NEEDED_CREW})", null);
					textObject.SetTextVariable("AVAILABLE_CREW", num3);
					textObject.SetTextVariable("NEEDED_CREW", num2);
				}
				result.AddFactor(underSkeletalCrewEffect, textObject);
			}
			if (num3 > num6)
			{
				float overCrewSizeEffect = this.GetOverCrewSizeEffect(num3, num6);
				TextObject textObject2 = null;
				if (includeDescriptions)
				{
					textObject2 = new TextObject("{=X8V6b6mC}Overmanned ({AVAILABLE_CREW}/{NEEDED_CREW})", null);
					textObject2.SetTextVariable("AVAILABLE_CREW", num3);
					textObject2.SetTextVariable("NEEDED_CREW", num6);
				}
				result.AddFactor(overCrewSizeEffect, textObject2);
			}
			int num7 = (int)Campaign.Current.Models.InventoryCapacityModel.CalculateInventoryCapacity(mobileParty, mobileParty.IsCurrentlyAtSea, false, 0, 0, 0, false).ResultNumber;
			if (num4 > (float)num7)
			{
				ExplainedNumber overburdenedEffect = this.GetOverburdenedEffect(mobileParty, num4 - (float)num7, num7, includeDescriptions);
				result.AddFromExplainedNumber(overburdenedEffect, NavalDLCPartySpeedCalculationModel._textOverburdened);
			}
			if (num5 > 3)
			{
				int num8 = num5 - 3;
				float num9 = 0.2f;
				float num10 = 0.5f;
				float num11 = num9 / (1f + (float)Math.Exp((double)(-(double)num10 * ((float)num8 - 3f))));
				Hero hero3 = null;
				if (mobileParty.HasPerk(NavalPerks.Shipmaster.ShoreMaster, out hero3, true))
				{
					num11 *= 1f + NavalPerks.Shipmaster.ShoreMaster.SecondaryBonus;
				}
				Hero hero4 = null;
				if (mobileParty.HasPerk(NavalPerks.Shipmaster.FleetCommander, out hero4, false))
				{
					num11 *= 1f + NavalPerks.Shipmaster.FleetCommander.PrimaryBonus;
				}
				result.AddFactor(-num11, NavalDLCPartySpeedCalculationModel._textOverFleetSize);
			}
			if (mobileParty.IsDisorganized)
			{
				result.AddFactor(-0.4f, NavalDLCPartySpeedCalculationModel._textDisorganized);
			}
			result.LimitMin(this.MinimumSpeed);
			return result;
		}

		// Token: 0x06001502 RID: 5378 RVA: 0x00094DD0 File Offset: 0x00092FD0
		public override ExplainedNumber CalculateFinalSpeed(MobileParty mobileParty, ExplainedNumber finalSpeed)
		{
			ExplainedNumber result = base.BaseModel.CalculateFinalSpeed(mobileParty, finalSpeed);
			TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(mobileParty.CurrentNavigationFace);
			if (mobileParty.IsCurrentlyAtSea)
			{
				if (faceTerrainType == TerrainType.OpenSea)
				{
					result.AddFactor(0.448f, NavalDLCPartySpeedCalculationModel._openSeaEffect);
				}
				else if (faceTerrainType == TerrainType.River)
				{
					result.AddFactor(0.5f, NavalDLCPartySpeedCalculationModel._riverEffect);
				}
				if (mobileParty.Ships.Count > 0)
				{
					float num = 0f;
					foreach (Ship ship in mobileParty.Ships)
					{
						if (ship.ShipHull.CanNavigateShallowWater)
						{
							if (faceTerrainType == TerrainType.CoastalSea || faceTerrainType == TerrainType.River || faceTerrainType == TerrainType.UnderBridge)
							{
								num += ship.GetCampaignSpeed() * 0.066f;
							}
							else
							{
								num -= ship.GetCampaignSpeed() * 0.066f;
							}
						}
					}
					result.Add(num / (float)mobileParty.Ships.Count, NavalDLCPartySpeedCalculationModel._textShallowDraftPenalty, null);
				}
				if (!mobileParty.IsInNavalAutoTravel)
				{
					Hero hero = null;
					if ((faceTerrainType == TerrainType.River || faceTerrainType == TerrainType.CoastalSea || faceTerrainType == TerrainType.UnderBridge) && mobileParty.HasPerk(NavalPerks.Shipmaster.RiverRaider, out hero, false))
					{
						result.AddFactor(-0.448f * NavalPerks.Shipmaster.RiverRaider.PrimaryBonus, NavalPerks.Shipmaster.RiverRaider.Name);
					}
					if (faceTerrainType == TerrainType.River || faceTerrainType == TerrainType.CoastalSea || faceTerrainType == TerrainType.UnderBridge)
					{
						FeatHelper.ApplyCultureFeat(mobileParty.Party, NavalCulturalFeats.NordShipMovementFeat, ref result);
					}
					SkillHelper.AddSkillBonusForParty(NavalSkillEffects.WindBonus, mobileParty, ref result);
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.OldSaltsTouch, mobileParty, true, ref result);
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.FavorableTide, mobileParty, true, ref result);
					if (mobileParty.IsMainParty && NavalStorylineData.IsNavalStoryLineActive())
					{
						result.Add(1f, NavalDLCPartySpeedCalculationModel._gunnarEffect, null);
					}
				}
				float num2 = this.CalculateWindBoostForParty(mobileParty);
				result.AddFactor(num2 * (1f + result.SumOfFactors), NavalDLCPartySpeedCalculationModel._windEffect);
				result.LimitMax(10f, null);
			}
			return result;
		}

		// Token: 0x06001503 RID: 5379 RVA: 0x00094FD8 File Offset: 0x000931D8
		private float CalculateWindBoostForParty(MobileParty mobileParty)
		{
			Vec2 windForPosition = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(mobileParty.Position);
			float num = MathF.Abs(mobileParty.Bearing.RotationInRadians - windForPosition.RotationInRadians) * 57.29578f;
			if (windForPosition.Length <= 0f)
			{
				return 0f;
			}
			if (num < 120f)
			{
				float num2 = MBMath.ClampFloat(MBMath.Map(num, 0f, 120f, windForPosition.Length, 0f) * 1.5f, 0f, 1.5f);
				Hero hero = null;
				if (!mobileParty.IsInNavalAutoTravel && mobileParty.HasPerk(NavalPerks.Shipmaster.FairWinds, out hero, false))
				{
					num2 += NavalPerks.Shipmaster.FairWinds.PrimaryBonus;
				}
				return num2;
			}
			float result = 0f;
			Hero hero2 = null;
			if (!mobileParty.IsInNavalAutoTravel && mobileParty.HasPerk(NavalPerks.Shipmaster.ShockAndAwe, out hero2, true))
			{
				result = NavalPerks.Shipmaster.ShockAndAwe.SecondaryBonus;
			}
			return result;
		}

		// Token: 0x06001504 RID: 5380 RVA: 0x000950D0 File Offset: 0x000932D0
		private ExplainedNumber GetOverburdenedEffect(MobileParty party, float extraWeightCarried, int partyCapacity, bool includeDescriptions)
		{
			ExplainedNumber result = new ExplainedNumber(-1f * (extraWeightCarried / (float)partyCapacity), includeDescriptions, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.VeteransWisdom, party, false, ref result);
			return result;
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x00095104 File Offset: 0x00093304
		private void GetMobilePartyShipSpeedData(MobileParty mobileParty, ref int neededSkeletalCrew, ref int maximumCrewLimit, ref float totalShipSpeed, ref float minimumShipSpeed)
		{
			foreach (Ship ship in mobileParty.Ships)
			{
				neededSkeletalCrew += ship.SkeletalCrewCapacity;
				maximumCrewLimit += ship.TotalCrewCapacity;
				float campaignSpeed = ship.GetCampaignSpeed();
				totalShipSpeed += campaignSpeed;
				if (campaignSpeed < minimumShipSpeed)
				{
					minimumShipSpeed = campaignSpeed;
				}
			}
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x00095180 File Offset: 0x00093380
		private float GetOverCrewSizeEffect(int totalMenCount, int maxCrewSize)
		{
			return 1f / ((float)totalMenCount / (float)maxCrewSize) - 1f;
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x00095194 File Offset: 0x00093394
		private float GetUnderSkeletalCrewEffect(float totalManCount, float neededSkeletalCrew)
		{
			float num = totalManCount / neededSkeletalCrew;
			return -(1f - num) * 0.4f;
		}

		// Token: 0x04000B40 RID: 2880
		private const float RiverBonus = 0.5f;

		// Token: 0x04000B41 RID: 2881
		private const float OpenSeaBonus = 0.448f;

		// Token: 0x04000B42 RID: 2882
		private const int PartyFleetSizeThreshold = 3;

		// Token: 0x04000B43 RID: 2883
		private const int RaftStateSpeed = 4;

		// Token: 0x04000B44 RID: 2884
		private const float DisorganizedEffect = -0.4f;

		// Token: 0x04000B45 RID: 2885
		private const float WindDeadZoneThresholdInDegrees = 60f;

		// Token: 0x04000B46 RID: 2886
		private const float OverburdenedEffect = -1f;

		// Token: 0x04000B47 RID: 2887
		private const float MaximumNavalSpeed = 10f;

		// Token: 0x04000B48 RID: 2888
		private static readonly TextObject _textOverburdened = new TextObject("{=xgO3cCgR}Overburdened", null);

		// Token: 0x04000B49 RID: 2889
		private static readonly TextObject _textOverFleetSize = new TextObject("{=D3OvWCpp}Over fleet size", null);

		// Token: 0x04000B4A RID: 2890
		private static readonly TextObject _textDisorganized = new TextObject("{=JuwBb2Yg}Disorganized", null);

		// Token: 0x04000B4B RID: 2891
		private static readonly TextObject _textShallowDraftPenalty = new TextObject("{=RU7pNBts}Shallow Draft", null);

		// Token: 0x04000B4C RID: 2892
		private static readonly TextObject _openSeaEffect = new TextObject("{=KzEFMlfZ}Open Sea", null);

		// Token: 0x04000B4D RID: 2893
		private static readonly TextObject _riverEffect = new TextObject("{=UvIsHvrt}River", null);

		// Token: 0x04000B4E RID: 2894
		private static readonly TextObject _windEffect = new TextObject("{=lJDeXyt1}Wind", null);

		// Token: 0x04000B4F RID: 2895
		private static readonly TextObject _gunnarEffect = new TextObject("{=LSVGrpMr}Gunnar's Skill", null);

		// Token: 0x04000B50 RID: 2896
		private readonly TextObject _cultureEffect = GameTexts.FindText("str_culture", null);
	}
}
