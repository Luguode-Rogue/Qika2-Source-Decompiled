using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C2 RID: 450
	public abstract class MapWeatherModel : MBGameModel<MapWeatherModel>
	{
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001E49 RID: 7753
		public abstract CampaignTime WeatherUpdateFrequency { get; }

		// Token: 0x06001E4A RID: 7754
		public abstract AtmosphereState GetInterpolatedAtmosphereState(CampaignTime timeOfYear, Vec3 pos);

		// Token: 0x06001E4B RID: 7755
		public abstract AtmosphereInfo GetAtmosphereModel(CampaignVec2 position);

		// Token: 0x06001E4C RID: 7756
		public abstract void GetSeasonTimeFactorOfCampaignTime(CampaignTime ct, out float timeFactorForSnow, out float timeFactorForRain, bool snapCampaignTimeToWeatherPeriod = true);

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06001E4D RID: 7757
		public abstract CampaignTime WeatherUpdatePeriod { get; }

		// Token: 0x06001E4E RID: 7758
		public abstract MapWeatherModel.WeatherEvent UpdateWeatherForPosition(CampaignVec2 position, CampaignTime ct);

		// Token: 0x06001E4F RID: 7759
		public abstract void InitializeCaches();

		// Token: 0x06001E50 RID: 7760
		public abstract MapWeatherModel.WeatherEvent GetWeatherEventInPosition(Vec2 pos);

		// Token: 0x06001E51 RID: 7761
		public abstract void GetSnowAndRainDataForPosition(Vec2 position, CampaignTime ct, out float snowValue, out float rainValue);

		// Token: 0x06001E52 RID: 7762
		public abstract MapWeatherModel.WeatherEventEffectOnTerrain GetWeatherEffectOnTerrainForPosition(Vec2 pos);

		// Token: 0x06001E53 RID: 7763
		public abstract Vec2 GetWindForPosition(CampaignVec2 position);

		// Token: 0x0200062D RID: 1581
		public enum WeatherEvent
		{
			// Token: 0x04001A26 RID: 6694
			Clear,
			// Token: 0x04001A27 RID: 6695
			LightRain,
			// Token: 0x04001A28 RID: 6696
			HeavyRain,
			// Token: 0x04001A29 RID: 6697
			Snowy,
			// Token: 0x04001A2A RID: 6698
			Blizzard,
			// Token: 0x04001A2B RID: 6699
			Storm
		}

		// Token: 0x0200062E RID: 1582
		public enum WeatherEventEffectOnTerrain
		{
			// Token: 0x04001A2D RID: 6701
			Default,
			// Token: 0x04001A2E RID: 6702
			Wet
		}
	}
}
