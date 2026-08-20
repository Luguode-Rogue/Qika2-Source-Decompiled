using System;
using System.Collections.Generic;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000122 RID: 290
	public class NavalDLCMapWeatherModel : MapWeatherModel
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x0009384F File Offset: 0x00091A4F
		public override CampaignTime WeatherUpdateFrequency
		{
			get
			{
				return base.BaseModel.WeatherUpdateFrequency;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x0009385C File Offset: 0x00091A5C
		public override CampaignTime WeatherUpdatePeriod
		{
			get
			{
				return base.BaseModel.WeatherUpdatePeriod;
			}
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x0009386C File Offset: 0x00091A6C
		public override AtmosphereInfo GetAtmosphereModel(CampaignVec2 position)
		{
			AtmosphereInfo atmosphereModel = base.BaseModel.GetAtmosphereModel(position);
			if (!position.IsOnLand)
			{
				atmosphereModel.NauticalInfo.UseSceneWindDirection = 0;
				atmosphereModel.NauticalInfo.CanUseLowAltitudeAtmosphere = 1;
				atmosphereModel.NauticalInfo.IsInsideStorm = (this.IsPositionInsideStormForMission(position) ? 1 : 0);
				float f;
				if (atmosphereModel.NauticalInfo.IsInsideStorm == 1)
				{
					f = (atmosphereModel.NauticalInfo.WindVector.Length - 0.1f) * 0.3333333f / 0.9f + 0.6666667f;
				}
				else
				{
					f = atmosphereModel.NauticalInfo.WindVector.Length * 0.13333336f / 0.39333335f + 0.4f;
				}
				atmosphereModel.NauticalInfo.WindVector = atmosphereModel.NauticalInfo.WindVector.Normalized() * f;
			}
			else
			{
				atmosphereModel.NauticalInfo.WindVector = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(position).Normalized() * 0.26f;
			}
			return atmosphereModel;
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x00093981 File Offset: 0x00091B81
		public override AtmosphereState GetInterpolatedAtmosphereState(CampaignTime timeOfYear, Vec3 pos)
		{
			return base.BaseModel.GetInterpolatedAtmosphereState(timeOfYear, pos);
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x00093990 File Offset: 0x00091B90
		public override void GetSeasonTimeFactorOfCampaignTime(CampaignTime ct, out float timeFactorForSnow, out float timeFactorForRain, bool snapCampaignTimeToWeatherPeriod = true)
		{
			base.BaseModel.GetSeasonTimeFactorOfCampaignTime(ct, out timeFactorForSnow, out timeFactorForRain, snapCampaignTimeToWeatherPeriod);
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x000939A4 File Offset: 0x00091BA4
		public override void GetSnowAndRainDataForPosition(Vec2 position, CampaignTime ct, out float snowValue, out float rainValue)
		{
			base.BaseModel.GetSnowAndRainDataForPosition(position, ct, out snowValue, out rainValue);
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm.CurrentPosition.DistanceSquared(position) < storm.EffectRadius * storm.EffectRadius)
				{
					rainValue = 1f;
					break;
				}
			}
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x00093A34 File Offset: 0x00091C34
		public override MapWeatherModel.WeatherEventEffectOnTerrain GetWeatherEffectOnTerrainForPosition(Vec2 pos)
		{
			MapWeatherModel.WeatherEventEffectOnTerrain result = base.BaseModel.GetWeatherEffectOnTerrainForPosition(pos);
			using (List<Storm>.Enumerator enumerator = NavalDLCManager.Instance.StormManager.SpawnedStorms.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.HasWetWeatherEffectAtPosition(pos))
					{
						result = MapWeatherModel.WeatherEventEffectOnTerrain.Wet;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x00093AA4 File Offset: 0x00091CA4
		public override void InitializeCaches()
		{
			base.BaseModel.InitializeCaches();
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x00093AB4 File Offset: 0x00091CB4
		public override MapWeatherModel.WeatherEvent GetWeatherEventInPosition(Vec2 pos)
		{
			MapWeatherModel.WeatherEvent weatherEventInPosition = base.BaseModel.GetWeatherEventInPosition(pos);
			if (weatherEventInPosition == MapWeatherModel.WeatherEvent.Clear)
			{
				Storm storm = null;
				foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
				{
					if (storm2.IsActive && storm2.CurrentPosition.Distance(pos) < storm2.EffectRadius * 1.25f)
					{
						storm = storm2;
						break;
					}
				}
				if (storm != null)
				{
					return MapWeatherModel.WeatherEvent.Storm;
				}
			}
			return weatherEventInPosition;
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x00093B4C File Offset: 0x00091D4C
		public override Vec2 GetWindForPosition(CampaignVec2 position)
		{
			Vec2 windAtPosition = NavalDLCManager.Instance.NavalMapSceneWrapper.GetWindAtPosition(position.ToVec2());
			float num = MathF.Clamp(windAtPosition.Length, 0.06666667f, 0.46f);
			windAtPosition.Normalize();
			float normalizedWindStrengthOfStormForPosition = NavalDLCManager.Instance.GameModels.MapStormModel.GetNormalizedWindStrengthOfStormForPosition(position.ToVec2());
			float num2 = 0f;
			if (normalizedWindStrengthOfStormForPosition > 0f)
			{
				num2 = MBMath.Map(normalizedWindStrengthOfStormForPosition, 0f, 1f, 0.1f, 0.6f);
			}
			return windAtPosition * MathF.Clamp(num + num2, 1E-05f, 1f);
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x00093BEC File Offset: 0x00091DEC
		public override MapWeatherModel.WeatherEvent UpdateWeatherForPosition(CampaignVec2 position, CampaignTime ct)
		{
			return base.BaseModel.UpdateWeatherForPosition(position, ct);
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x00093BFC File Offset: 0x00091DFC
		private bool IsPositionInsideStormForMission(CampaignVec2 position)
		{
			Storm storm = null;
			foreach (Storm storm2 in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				if (storm2.IsActive && storm2.CurrentPosition.DistanceSquared(position.ToVec2()) < storm2.EffectRadius * storm2.EffectRadius)
				{
					storm = storm2;
					break;
				}
			}
			if (storm != null)
			{
				float num = storm.CurrentPosition.DistanceSquared(position.ToVec2());
				float num2 = storm.EffectRadius * storm.EffectRadius;
				float num3 = num / num2;
				float num4 = 0.64000005f;
				return num3 <= num4;
			}
			return false;
		}

		// Token: 0x04000B2C RID: 2860
		private const float MaximumWindSpeed = 30f;

		// Token: 0x04000B2D RID: 2861
		private const float MinWindWithStormOnCampaignMap = 0.1f;

		// Token: 0x04000B2E RID: 2862
		private const float MaxWindWithStormOnCampaignMap = 1f;

		// Token: 0x04000B2F RID: 2863
		private const float MinWindWithoutStormOnCampaignMap = 0.06666667f;

		// Token: 0x04000B30 RID: 2864
		private const float MaxWindWithoutStormOnCampaignMap = 0.46f;

		// Token: 0x04000B31 RID: 2865
		private const float MinWindSpeedRatioWithStormOnMission = 0.6666667f;

		// Token: 0x04000B32 RID: 2866
		private const float MaxWindSpeedRatioWithStormOnMission = 1f;

		// Token: 0x04000B33 RID: 2867
		private const float MinWindSpeedRatioWithoutStormOnMission = 0.4f;

		// Token: 0x04000B34 RID: 2868
		private const float MaxWindSpeedRatioWithoutStormOnMission = 0.53333336f;
	}
}
