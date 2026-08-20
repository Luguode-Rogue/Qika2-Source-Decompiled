using System;
using NavalDLC.ComponentInterfaces;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200013C RID: 316
	public class NavalDLCStormModel : MapStormModel
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600157B RID: 5499 RVA: 0x00097810 File Offset: 0x00095A10
		public override float MinimumWeatherStrengthInsideStorm
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x00097817 File Offset: 0x00095A17
		public override int MaximumNumberOfStorms
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x0009781C File Offset: 0x00095A1C
		public override float GetPositionDamageForStorm(Storm storm, Vec2 shipPosition, Ship ship)
		{
			float maximumWeatherStrengthAtEye = NavalDLCManager.Instance.GameModels.MapStormModel.GetMaximumWeatherStrengthAtEye(storm);
			float num = storm.CurrentPosition.Distance(shipPosition);
			float num2 = this.MinimumWeatherStrengthInsideStorm;
			if (num < storm.EyeRadius)
			{
				num2 = maximumWeatherStrengthAtEye;
			}
			else
			{
				num2 = ((num + storm.EyeRadius < storm.EffectRadius) ? MBMath.Map(num, 0f, storm.EffectRadius, maximumWeatherStrengthAtEye, this.MinimumWeatherStrengthInsideStorm) : 0f);
			}
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			CampaignVec2 campaignVec = new CampaignVec2(shipPosition, false);
			PathFaceRecord faceIndex = mapSceneWrapper.GetFaceIndex(campaignVec);
			Campaign.Current.MapSceneWrapper.GetFaceTerrainType(faceIndex);
			float num3 = 0f;
			int seaWorthiness = ship.SeaWorthiness;
			if ((float)seaWorthiness / 2f <= num2 * 10f)
			{
				num3 = Campaign.Current.Models.CampaignShipParametersModel.GetShipSizeWeatherFactor(ship.ShipHull) * (num2 - (float)seaWorthiness / 400f) * ((100f - (float)seaWorthiness) / 100f);
				float maxValue = 10000f;
				float minValue = 1f;
				num3 = MBMath.ClampFloat(num3, minValue, maxValue);
			}
			return num3;
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00097938 File Offset: 0x00095B38
		public override float GetHourlyIntensityChangeForStorm(Storm storm)
		{
			CampaignVec2 campaignVec = new CampaignVec2(storm.CurrentPosition, false);
			if (!Campaign.Current.MapSceneWrapper.GetFaceIndex(campaignVec).IsValid())
			{
				return -0.05f;
			}
			if (NavalDLCManager.Instance.NavalMapSceneWrapper.GetWindAtPosition(campaignVec.ToVec2()).Length >= 0.15f)
			{
				return 0.01f;
			}
			return -0.01f;
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x000979A4 File Offset: 0x00095BA4
		public override float GetMaximumWeatherStrengthAtEye(Storm storm)
		{
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				return 3f;
			case Storm.StormTypes.ThunderStorm:
				return 6f;
			case Storm.StormTypes.Hurricane:
				return 10f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x000979E3 File Offset: 0x00095BE3
		public override void GetStormLifeSpan(out CampaignTime minimumDuration, out CampaignTime maximumDuration)
		{
			minimumDuration = CampaignTime.Days(10f);
			maximumDuration = minimumDuration + CampaignTime.Days(11f);
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x00097A10 File Offset: 0x00095C10
		public override float GetHourlyStormSpawnChanceForPosition(Vec2 position)
		{
			return 0.0025f;
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x00097A18 File Offset: 0x00095C18
		public override Storm.StormTypes GetSpawnedStormTypeForPosition(Vec2 position)
		{
			float num;
			float num2;
			Campaign.Current.Models.MapWeatherModel.GetSnowAndRainDataForPosition(position, CampaignTime.Now, out num, out num2);
			if (num2 <= 0.2f)
			{
				return Storm.StormTypes.Storm;
			}
			if (num2 <= 0.6f)
			{
				return Storm.StormTypes.ThunderStorm;
			}
			return Storm.StormTypes.Hurricane;
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x00097A58 File Offset: 0x00095C58
		public override bool CanPartyGetDamagedByStorm(MobileParty mobileParty)
		{
			return mobileParty.CurrentSettlement == null && mobileParty.IsCurrentlyAtSea && mobileParty.MapEvent == null;
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00097A78 File Offset: 0x00095C78
		public override float GetEffectRadiusOfStorm(Storm storm)
		{
			float num = 0f;
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				num = 20f;
				break;
			case Storm.StormTypes.ThunderStorm:
				num = 30f;
				break;
			case Storm.StormTypes.Hurricane:
				num = 40f;
				break;
			}
			float num2 = MBMath.Map(storm.Intensity, 0f, 1f, -0.2f, 0.2f);
			return num + num * num2;
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x00097AE4 File Offset: 0x00095CE4
		public override float GetEyeRadiusOfStorm(Storm storm)
		{
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				return 0f;
			case Storm.StormTypes.ThunderStorm:
				return 0f;
			case Storm.StormTypes.Hurricane:
				return storm.EffectRadius * 0.2f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00097B2C File Offset: 0x00095D2C
		public override float GetSpeedOfStorm(Storm storm)
		{
			switch (storm.StormType)
			{
			case Storm.StormTypes.Storm:
				return 3f;
			case Storm.StormTypes.ThunderStorm:
				return 2f;
			case Storm.StormTypes.Hurricane:
				return 1f;
			default:
				return 0f;
			}
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x00097B6B File Offset: 0x00095D6B
		public override CampaignTime GetDevelopingStateDurationOfStorm(Storm storm)
		{
			return CampaignTime.Hours(8f);
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00097B77 File Offset: 0x00095D77
		public override CampaignTime GetFinalizingStateDurationOfStorm(Storm storm)
		{
			return CampaignTime.Hours(8f);
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00097B83 File Offset: 0x00095D83
		public override float GetStormSpawnDistanceSquaredThresholdWithOtherStorms()
		{
			return 40000f;
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00097B8C File Offset: 0x00095D8C
		public override float GetNormalizedWindStrengthOfStormForPosition(Vec2 position)
		{
			Storm storm = null;
			foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm2.IsActive && storm2.CurrentPosition.Distance(position) < storm2.EffectRadius)
				{
					storm = storm2;
					break;
				}
			}
			if (storm != null)
			{
				float num = storm.EffectRadius - storm.CurrentPosition.Distance(position);
				float effectRadius = storm.EffectRadius;
				return num / effectRadius * storm.Intensity;
			}
			return 0f;
		}
	}
}
