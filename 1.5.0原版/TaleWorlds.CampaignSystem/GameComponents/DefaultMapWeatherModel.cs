using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000131 RID: 305
	public class DefaultMapWeatherModel : MapWeatherModel
	{
		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x0007A8BE File Offset: 0x00078ABE
		private float SunRiseNorm
		{
			get
			{
				return (float)CampaignTime.SunRise / (float)CampaignTime.HoursInDay;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x0007A8CD File Offset: 0x00078ACD
		private float SunSetNorm
		{
			get
			{
				return (float)CampaignTime.SunSet / (float)CampaignTime.HoursInDay;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x0007A8DC File Offset: 0x00078ADC
		private float DayTime
		{
			get
			{
				return (float)(CampaignTime.SunSet - CampaignTime.SunRise);
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x0007A8EA File Offset: 0x00078AEA
		public override CampaignTime WeatherUpdatePeriod
		{
			get
			{
				return CampaignTime.Hours(4f);
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x0600192F RID: 6447 RVA: 0x0007A8F8 File Offset: 0x00078AF8
		public override CampaignTime WeatherUpdateFrequency
		{
			get
			{
				return new CampaignTime(this.WeatherUpdatePeriod.NumTicks / (long)(Campaign.Current.DefaultWeatherNodeDimension * Campaign.Current.DefaultWeatherNodeDimension));
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x0007A92F File Offset: 0x00078B2F
		private CampaignTime PreviousRainDataCheckForWetness
		{
			get
			{
				return CampaignTime.Hours(24f);
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0007A93C File Offset: 0x00078B3C
		private uint GetSeed(CampaignTime campaignTime, Vec2 position)
		{
			campaignTime += new CampaignTime((long)Campaign.Current.UniqueGameId.GetHashCode());
			int num;
			int num2;
			this.GetNodePositionForWeather(position, out num, out num2);
			uint num3 = (uint)(campaignTime.ToHours / this.WeatherUpdatePeriod.ToHours);
			if (campaignTime.ToSeconds % this.WeatherUpdatePeriod.ToSeconds < this.WeatherUpdateFrequency.ToSeconds * (double)(num * Campaign.Current.DefaultWeatherNodeDimension + num2))
			{
				num3 -= 1U;
			}
			return num3;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0007A9CD File Offset: 0x00078BCD
		public override AtmosphereState GetInterpolatedAtmosphereState(CampaignTime timeOfYear, Vec3 pos)
		{
			if (this._atmosphereGrid == null)
			{
				this._atmosphereGrid = new AtmosphereGrid();
				this._atmosphereGrid.Initialize();
			}
			return this._atmosphereGrid.GetInterpolatedStateInfo(pos);
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x0007A9FC File Offset: 0x00078BFC
		private Vec2 GetNodePositionForWeather(Vec2 pos, out int xIndex, out int yIndex)
		{
			if (Campaign.Current.MapSceneWrapper != null)
			{
				Vec2 terrainSize = Campaign.Current.MapSceneWrapper.GetTerrainSize();
				float num = terrainSize.X / (float)Campaign.Current.DefaultWeatherNodeDimension;
				float num2 = terrainSize.Y / (float)Campaign.Current.DefaultWeatherNodeDimension;
				xIndex = (int)(pos.x / num);
				yIndex = (int)(pos.y / num2);
				float a = (float)xIndex * num;
				float b = (float)yIndex * num2;
				return new Vec2(a, b);
			}
			xIndex = 0;
			yIndex = 0;
			return Vec2.Zero;
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0007AA80 File Offset: 0x00078C80
		public override AtmosphereInfo GetAtmosphereModel(CampaignVec2 position)
		{
			float hourOfDayNormalized = this.GetHourOfDayNormalized();
			float seasonFactor;
			float num;
			this.GetSeasonTimeFactorOfCampaignTime(CampaignTime.Now, out seasonFactor, out num, true);
			DefaultMapWeatherModel.SunPosition sunPosition = this.GetSunPosition(hourOfDayNormalized, seasonFactor);
			float environmentMultiplier = this.GetEnvironmentMultiplier(sunPosition);
			float num2 = this.GetModifiedEnvironmentMultiplier(environmentMultiplier);
			num2 = MathF.Max(MathF.Pow(num2, 1.5f), 0.001f);
			Vec3 sunColor = this.GetSunColor(environmentMultiplier);
			AtmosphereState interpolatedAtmosphereState = this.GetInterpolatedAtmosphereState(CampaignTime.Now, position.AsVec3());
			float temperature = this.GetTemperature(ref interpolatedAtmosphereState, seasonFactor);
			float humidity = this.GetHumidity(ref interpolatedAtmosphereState, seasonFactor);
			Campaign.Current.Models.MapWeatherModel.UpdateWeatherForPosition(position, CampaignTime.Now);
			CampaignTime.Seasons seasons;
			bool isRaining;
			float num3;
			float num4;
			this.GetSeasonRainAndSnowDataForOpeningMission(position.ToVec2(), out seasons, out isRaining, out num3, out num4);
			string selectedAtmosphereId = this.GetSelectedAtmosphereId(seasons, isRaining, num4, num3);
			TerrainType terrainTypeAtPosition = Campaign.Current.MapSceneWrapper.GetTerrainTypeAtPosition(position);
			AtmosphereInfo result = default(AtmosphereInfo);
			result.Seed = (uint)CampaignTime.Now.ToSeconds;
			result.SunInfo.Altitude = sunPosition.Altitude;
			result.SunInfo.Angle = sunPosition.Angle;
			result.SunInfo.Color = sunColor;
			result.SunInfo.Brightness = this.GetSunBrightness(environmentMultiplier, false);
			result.SunInfo.Size = this.GetSunSize(environmentMultiplier);
			result.SunInfo.RayStrength = this.GetSunRayStrength(environmentMultiplier);
			result.SunInfo.MaxBrightness = this.GetSunBrightness(1f, true);
			result.RainInfo.Density = num3;
			result.SnowInfo.Density = num4;
			result.AmbientInfo.EnvironmentMultiplier = MathF.Max(num2 * 0.5f, 0.001f);
			result.AmbientInfo.AmbientColor = this.GetAmbientFogColor(num2);
			result.AmbientInfo.MieScatterStrength = this.GetMieScatterStrength(environmentMultiplier);
			result.AmbientInfo.RayleighConstant = this.GetRayleighConstant(environmentMultiplier);
			result.SkyInfo.Brightness = this.GetSkyBrightness(hourOfDayNormalized, environmentMultiplier);
			result.FogInfo.Density = this.GetFogDensity(environmentMultiplier, position.AsVec3());
			result.FogInfo.Color = this.GetFogColor(num2);
			result.FogInfo.Falloff = 1.48f;
			result.TimeInfo.TimeOfDay = this.GetHourOfDay();
			result.TimeInfo.WinterTimeFactor = this.GetWinterTimeFactor(CampaignTime.Now);
			result.TimeInfo.DrynessFactor = this.GetDrynessFactor(CampaignTime.Now);
			result.TimeInfo.NightTimeFactor = this.GetNightTimeFactor();
			result.TimeInfo.Season = (int)seasons;
			result.NauticalInfo.WaveStrength = this.GetWaveStrengthForPosition(position);
			result.NauticalInfo.WindVector = Campaign.Current.Models.MapWeatherModel.GetWindForPosition(position);
			result.NauticalInfo.CanUseLowAltitudeAtmosphere = 0;
			result.NauticalInfo.UseSceneWindDirection = 1;
			result.NauticalInfo.IsRiverBattle = ((terrainTypeAtPosition == TerrainType.River) ? 1 : 0);
			result.NauticalInfo.UsesNavalSimulatedWater = ((terrainTypeAtPosition == TerrainType.River || terrainTypeAtPosition == TerrainType.Water || terrainTypeAtPosition == TerrainType.OpenSea || terrainTypeAtPosition == TerrainType.CoastalSea) ? 1 : 0);
			result.AreaInfo.Temperature = temperature;
			result.AreaInfo.Humidity = humidity;
			result.PostProInfo.MinExposure = MBMath.Lerp(-3f, -2f, this.GetExposureCoefficientBetweenDayNight(), 1E-05f);
			result.PostProInfo.MaxExposure = MBMath.Lerp(2f, 0f, num2, 1E-05f);
			result.PostProInfo.BrightpassThreshold = MBMath.Lerp(0.7f, 0.9f, num2, 1E-05f);
			result.PostProInfo.MiddleGray = 0.1f;
			result.InterpolatedAtmosphereName = selectedAtmosphereId;
			return result;
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x0007AE5F File Offset: 0x0007905F
		public override void InitializeCaches()
		{
			this._weatherDataCache = new MapWeatherModel.WeatherEvent[Campaign.Current.DefaultWeatherNodeDimension * Campaign.Current.DefaultWeatherNodeDimension];
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x0007AE84 File Offset: 0x00079084
		public override MapWeatherModel.WeatherEvent UpdateWeatherForPosition(CampaignVec2 position, CampaignTime ct)
		{
			float num;
			float num2;
			this.GetSnowAndRainDataForPosition(position.ToVec2(), ct, out num, out num2);
			Vec2 vec;
			if (num > 0.55f)
			{
				float snowValue = num;
				vec = position.ToVec2();
				return this.SetIsBlizzardOrSnowFromFunction(snowValue, ct, vec);
			}
			float rainValue = num2;
			vec = position.ToVec2();
			return this.SetIsRainingOrWetFromFunction(rainValue, ct, vec);
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x0007AED0 File Offset: 0x000790D0
		private MapWeatherModel.WeatherEvent SetIsBlizzardOrSnowFromFunction(float snowValue, CampaignTime campaignTime, in Vec2 position)
		{
			int defaultWeatherNodeDimension = Campaign.Current.DefaultWeatherNodeDimension;
			int num;
			int num2;
			Vec2 nodePositionForWeather = this.GetNodePositionForWeather(position, out num, out num2);
			if (snowValue >= 0.65000004f)
			{
				float frequency = (snowValue - 0.55f) / 0.45f;
				uint seed = this.GetSeed(campaignTime, position);
				bool currentWeatherInAdjustedPosition = this.GetCurrentWeatherInAdjustedPosition(seed, frequency, 0.1f, nodePositionForWeather);
				this._weatherDataCache[num2 * defaultWeatherNodeDimension + num] = (currentWeatherInAdjustedPosition ? MapWeatherModel.WeatherEvent.Blizzard : MapWeatherModel.WeatherEvent.Snowy);
			}
			else
			{
				this._weatherDataCache[num2 * defaultWeatherNodeDimension + num] = ((snowValue > 0.55f) ? MapWeatherModel.WeatherEvent.Snowy : MapWeatherModel.WeatherEvent.Clear);
			}
			return this._weatherDataCache[num2 * defaultWeatherNodeDimension + num];
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x0007AF6C File Offset: 0x0007916C
		private MapWeatherModel.WeatherEvent SetIsRainingOrWetFromFunction(float rainValue, CampaignTime campaignTime, in Vec2 position)
		{
			int defaultWeatherNodeDimension = Campaign.Current.DefaultWeatherNodeDimension;
			int num;
			int num2;
			Vec2 nodePositionForWeather = this.GetNodePositionForWeather(position, out num, out num2);
			if (rainValue >= 0.6f)
			{
				float frequency = (rainValue - 0.6f) / 0.39999998f;
				uint seed = this.GetSeed(campaignTime, position);
				this._weatherDataCache[num2 * defaultWeatherNodeDimension + num] = MapWeatherModel.WeatherEvent.Clear;
				if (this.GetCurrentWeatherInAdjustedPosition(seed, frequency, 0.45f, nodePositionForWeather))
				{
					this._weatherDataCache[num2 * defaultWeatherNodeDimension + num] = MapWeatherModel.WeatherEvent.HeavyRain;
				}
				else
				{
					CampaignTime campaignTime2 = new CampaignTime(campaignTime.NumTicks - this.WeatherUpdatePeriod.NumTicks);
					uint seed2 = this.GetSeed(campaignTime2, position);
					float num3;
					float num4;
					this.GetSnowAndRainDataForPosition(position, campaignTime2, out num3, out num4);
					float frequency2 = (num4 - 0.6f) / 0.39999998f;
					while (campaignTime.NumTicks - campaignTime2.NumTicks < this.PreviousRainDataCheckForWetness.NumTicks)
					{
						if (this.GetCurrentWeatherInAdjustedPosition(seed2, frequency2, 0.45f, nodePositionForWeather))
						{
							this._weatherDataCache[num2 * defaultWeatherNodeDimension + num] = MapWeatherModel.WeatherEvent.LightRain;
							break;
						}
						campaignTime2 = new CampaignTime(campaignTime2.NumTicks - this.WeatherUpdatePeriod.NumTicks);
						seed2 = this.GetSeed(campaignTime2, position);
						this.GetSnowAndRainDataForPosition(position, campaignTime2, out num3, out num4);
						frequency2 = (num4 - 0.6f) / 0.39999998f;
					}
				}
			}
			else
			{
				this._weatherDataCache[num2 * defaultWeatherNodeDimension + num] = MapWeatherModel.WeatherEvent.Clear;
			}
			return this._weatherDataCache[num2 * defaultWeatherNodeDimension + num];
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x0007B0F8 File Offset: 0x000792F8
		private bool GetCurrentWeatherInAdjustedPosition(uint seed, float frequency, float chanceModifier, in Vec2 adjustedPosition)
		{
			float num = frequency * chanceModifier;
			float mapDiagonal = Campaign.MapDiagonal;
			Vec2 vec = adjustedPosition;
			float num2 = mapDiagonal * vec.X;
			vec = adjustedPosition;
			return num > MBRandom.RandomFloatWithSeed(seed, (uint)(num2 + vec.Y));
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x0007B138 File Offset: 0x00079338
		private string GetSelectedAtmosphereId(CampaignTime.Seasons selectedSeason, bool isRaining, float snowValue, float rainValue)
		{
			string result = "semicloudy_field_battle";
			if (Settlement.CurrentSettlement != null && (Settlement.CurrentSettlement.IsFortification || Settlement.CurrentSettlement.IsVillage))
			{
				result = "semicloudy_" + Settlement.CurrentSettlement.Culture.StringId;
			}
			if (selectedSeason == CampaignTime.Seasons.Winter)
			{
				if (snowValue >= 0.85f)
				{
					result = "dense_snowy";
				}
				else
				{
					result = "semi_snowy";
				}
			}
			else
			{
				if (rainValue > 0.6f)
				{
					result = "wet";
				}
				if (isRaining)
				{
					if (rainValue >= 0.85f)
					{
						result = "dense_rainy";
					}
					else
					{
						result = "semi_rainy";
					}
				}
			}
			return result;
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x0007B1CC File Offset: 0x000793CC
		private void GetSeasonRainAndSnowDataForOpeningMission(Vec2 position, out CampaignTime.Seasons selectedSeason, out bool isRaining, out float rainValue, out float snowFallDensity)
		{
			MapWeatherModel.WeatherEvent weatherEventInPosition = Campaign.Current.Models.MapWeatherModel.GetWeatherEventInPosition(position);
			MapWeatherModel.WeatherEventEffectOnTerrain weatherEffectOnTerrainForPosition = Campaign.Current.Models.MapWeatherModel.GetWeatherEffectOnTerrainForPosition(position);
			selectedSeason = CampaignTime.Now.GetSeasonOfYear;
			rainValue = 0f;
			snowFallDensity = 0.85f;
			isRaining = false;
			switch (weatherEventInPosition)
			{
			case MapWeatherModel.WeatherEvent.Clear:
				if (selectedSeason == CampaignTime.Seasons.Winter)
				{
					selectedSeason = ((CampaignTime.Now.GetDayOfSeason > CampaignTime.DaysInSeason / 2) ? CampaignTime.Seasons.Spring : CampaignTime.Seasons.Autumn);
				}
				break;
			case MapWeatherModel.WeatherEvent.LightRain:
				if (selectedSeason == CampaignTime.Seasons.Winter)
				{
					selectedSeason = ((CampaignTime.Now.GetDayOfSeason > CampaignTime.DaysInSeason / 2) ? CampaignTime.Seasons.Spring : CampaignTime.Seasons.Autumn);
				}
				rainValue = 0.7f;
				break;
			case MapWeatherModel.WeatherEvent.HeavyRain:
				if (selectedSeason == CampaignTime.Seasons.Winter)
				{
					selectedSeason = ((CampaignTime.Now.GetDayOfSeason > CampaignTime.DaysInSeason / 2) ? CampaignTime.Seasons.Spring : CampaignTime.Seasons.Autumn);
				}
				isRaining = true;
				rainValue = 0.85f + MBRandom.RandomFloatRanged(0f, 0.14999998f);
				break;
			case MapWeatherModel.WeatherEvent.Snowy:
				selectedSeason = CampaignTime.Seasons.Winter;
				rainValue = 0.55f;
				snowFallDensity = 0.55f + MBRandom.RandomFloatRanged(0f, 0.3f);
				break;
			case MapWeatherModel.WeatherEvent.Blizzard:
				selectedSeason = CampaignTime.Seasons.Winter;
				rainValue = 0.85f;
				snowFallDensity = 0.85f;
				break;
			case MapWeatherModel.WeatherEvent.Storm:
				isRaining = true;
				rainValue = 0.85f + MBRandom.RandomFloatRanged(0f, 0.14999998f);
				snowFallDensity = ((selectedSeason != CampaignTime.Seasons.Winter) ? 0f : snowFallDensity);
				if (selectedSeason == CampaignTime.Seasons.Winter)
				{
					selectedSeason = ((CampaignTime.Now.GetDayOfSeason > CampaignTime.DaysInSeason / 2) ? CampaignTime.Seasons.Spring : CampaignTime.Seasons.Autumn);
				}
				break;
			}
			if (weatherEffectOnTerrainForPosition == MapWeatherModel.WeatherEventEffectOnTerrain.Wet)
			{
				rainValue = MathF.Max(0.6f, rainValue);
			}
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x0007B380 File Offset: 0x00079580
		private DefaultMapWeatherModel.SunPosition GetSunPosition(float hourNorm, float seasonFactor)
		{
			float altitude;
			float angle;
			if (hourNorm >= this.SunRiseNorm && hourNorm < this.SunSetNorm)
			{
				this._sunIsMoon = false;
				float amount = (hourNorm - this.SunRiseNorm) / (this.SunSetNorm - this.SunRiseNorm);
				altitude = MBMath.Lerp(0f, 180f, amount, 1E-05f);
				angle = 50f * seasonFactor;
			}
			else
			{
				this._sunIsMoon = true;
				if (hourNorm >= this.SunSetNorm)
				{
					hourNorm -= 1f;
				}
				float num = (hourNorm - (this.SunSetNorm - 1f)) / (this.SunRiseNorm - (this.SunSetNorm - 1f));
				num = ((num < 0f) ? 0f : ((num > 1f) ? 1f : num));
				altitude = MBMath.Lerp(180f, 0f, num, 1E-05f);
				angle = 50f * seasonFactor;
			}
			return new DefaultMapWeatherModel.SunPosition(angle, altitude);
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x0007B460 File Offset: 0x00079660
		private Vec3 GetSunColor(float environmentMultiplier)
		{
			Vec3 vec;
			if (!this._sunIsMoon)
			{
				vec = new Vec3(1f, 1f - (1f - MathF.Pow(environmentMultiplier, 0.3f)) / 2f, 0.9f - (1f - MathF.Pow(environmentMultiplier, 0.3f)) / 2.5f, -1f);
			}
			else
			{
				vec = new Vec3(0.85f - MathF.Pow(environmentMultiplier, 0.4f), 0.8f - MathF.Pow(environmentMultiplier, 0.5f), 0.8f - MathF.Pow(environmentMultiplier, 0.8f), -1f);
				vec = Vec3.Vec3Max(vec, new Vec3(0.05f, 0.05f, 0.1f, -1f));
			}
			return vec;
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x0007B524 File Offset: 0x00079724
		private float GetSunBrightness(float environmentMultiplier, bool forceDay = false)
		{
			float num;
			if (!this._sunIsMoon || forceDay)
			{
				num = MathF.Sin(MathF.Pow((environmentMultiplier - 0.001f) / 0.999f, 1.2f) * 1.5707964f) * 85f;
				num = MathF.Min(MathF.Max(num, 0.2f), 35f);
			}
			else
			{
				num = 0.2f;
			}
			return num;
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x0007B586 File Offset: 0x00079786
		private float GetSunSize(float envMultiplier)
		{
			return 0.1f + (1f - envMultiplier) / 8f;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x0007B59C File Offset: 0x0007979C
		private float GetSunRayStrength(float envMultiplier)
		{
			return MathF.Min(MathF.Max(MathF.Sin(MathF.Pow((envMultiplier - 0.001f) / 0.999f, 0.4f) * 3.1415927f / 2f) - 0.15f, 0.01f), 0.5f);
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x0007B5EC File Offset: 0x000797EC
		private float GetEnvironmentMultiplier(DefaultMapWeatherModel.SunPosition sunPos)
		{
			float num;
			if (this._sunIsMoon)
			{
				num = sunPos.Altitude / 180f * 2f;
			}
			else
			{
				num = sunPos.Altitude / 180f * 2f;
			}
			num = ((num > 1f) ? (2f - num) : num);
			num = MathF.Pow(num, 0.5f);
			float num2 = 1f - 0.011111111f * sunPos.Angle;
			float num3 = MBMath.ClampFloat(num * num2, 0f, 1f);
			return MBMath.ClampFloat(MathF.Min(MathF.Sin(num3 * num3) * 2f, 1f), 0f, 1f) * 0.999f + 0.001f;
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x0007B6A4 File Offset: 0x000798A4
		private float GetModifiedEnvironmentMultiplier(float envMultiplier)
		{
			float num;
			if (!this._sunIsMoon)
			{
				num = (envMultiplier - 0.001f) / 0.999f;
				num = num * 0.999f + 0.001f;
			}
			else
			{
				num = (envMultiplier - 0.001f) / 0.999f;
				num = num * 0f + 0.001f;
			}
			return num;
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x0007B6F4 File Offset: 0x000798F4
		private float GetSkyBrightness(float hourNorm, float envMultiplier)
		{
			float x = (envMultiplier - 0.001f) / 0.999f;
			float num;
			if (!this._sunIsMoon)
			{
				num = MathF.Sin(MathF.Pow(x, 1.3f) * 1.5707964f) * 80f;
				num -= 1f;
				num = MathF.Min(MathF.Max(num, 0.055f), 25f);
			}
			else
			{
				num = 0.055f;
			}
			return num;
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x0007B764 File Offset: 0x00079964
		private float GetFogDensity(float environmentMultiplier, Vec3 pos)
		{
			float num = this._sunIsMoon ? 0.5f : 0.4f;
			float num2 = 1f - environmentMultiplier;
			float num3 = 1f - MBMath.ClampFloat((pos.z - 30f) / 200f, 0f, 0.9f);
			return MathF.Min((0f + num * num2) * num3, 10f);
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x0007B7CC File Offset: 0x000799CC
		private Vec3 GetFogColor(float environmentMultiplier)
		{
			Vec3 vec;
			if (!this._sunIsMoon)
			{
				vec = new Vec3(1f - (1f - environmentMultiplier) / 7f, 0.75f - environmentMultiplier / 4f, 0.55f - environmentMultiplier / 5f, -1f);
			}
			else
			{
				vec = new Vec3(1f - environmentMultiplier * 10f, 0.75f + environmentMultiplier * 1.5f, 0.65f + environmentMultiplier * 2f, -1f);
				vec = Vec3.Vec3Max(vec, new Vec3(0.55f, 0.59f, 0.6f, -1f));
			}
			return vec;
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x0007B870 File Offset: 0x00079A70
		private Vec3 GetAmbientFogColor(float moddedEnvMul)
		{
			return Vec3.Vec3Min(new Vec3(0.15f, 0.3f, 0.5f, -1f) + new Vec3(moddedEnvMul / 3f, moddedEnvMul / 2f, moddedEnvMul / 1.5f, -1f), new Vec3(1f, 1f, 1f, -1f));
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x0007B8D8 File Offset: 0x00079AD8
		private float GetMieScatterStrength(float envMultiplier)
		{
			return (1f + (1f - envMultiplier)) * 10f;
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x0007B8F0 File Offset: 0x00079AF0
		private float GetRayleighConstant(float envMultiplier)
		{
			float num = (envMultiplier - 0.001f) / 0.999f;
			return MathF.Min(MathF.Max(1f - MathF.Sin(MathF.Pow(num, 0.45f) * 3.1415927f / 2f) + (0.14f + num * 2f), 0.65f), 0.99f);
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x0007B950 File Offset: 0x00079B50
		private float GetHourOfDay()
		{
			return (float)(CampaignTime.Now.ToHours % (double)CampaignTime.HoursInDay);
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x0007B972 File Offset: 0x00079B72
		private float GetHourOfDayNormalized()
		{
			return this.GetHourOfDay() / (float)CampaignTime.HoursInDay;
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x0007B984 File Offset: 0x00079B84
		private float GetNightTimeFactor()
		{
			float num = this.GetHourOfDay() - (float)CampaignTime.SunRise;
			for (num %= (float)CampaignTime.HoursInDay; num < 0f; num += (float)CampaignTime.HoursInDay)
			{
			}
			num = MathF.Max(num - this.DayTime, 0f);
			return MathF.Min(num / 0.1f, 1f);
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x0007B9E4 File Offset: 0x00079BE4
		private float GetExposureCoefficientBetweenDayNight()
		{
			float hourOfDay = this.GetHourOfDay();
			float result = 0f;
			if (hourOfDay > (float)CampaignTime.SunRise && hourOfDay < (float)(CampaignTime.SunRise + 2))
			{
				result = 1f - (hourOfDay - (float)CampaignTime.SunRise) / 2f;
			}
			if (hourOfDay < (float)CampaignTime.SunSet && hourOfDay > (float)(CampaignTime.SunSet - 2))
			{
				result = (hourOfDay - (float)(CampaignTime.SunSet - 2)) / 2f;
			}
			if (hourOfDay > (float)CampaignTime.SunSet || hourOfDay < (float)CampaignTime.SunRise)
			{
				result = 1f;
			}
			return result;
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x0007BA68 File Offset: 0x00079C68
		public override void GetSnowAndRainDataForPosition(Vec2 position, CampaignTime ct, out float snowValue, out float rainValue)
		{
			int num;
			int num2;
			Vec2 nodePositionForWeather = this.GetNodePositionForWeather(position, out num, out num2);
			float snowAmountAtPosition = Campaign.Current.MapSceneWrapper.GetSnowAmountAtPosition(position);
			float rainAmountAtPosition = Campaign.Current.MapSceneWrapper.GetRainAmountAtPosition(nodePositionForWeather);
			float value = snowAmountAtPosition / 255f;
			float value2 = rainAmountAtPosition / 255f;
			float amount;
			float amount2;
			Campaign.Current.Models.MapWeatherModel.GetSeasonTimeFactorOfCampaignTime(ct, out amount, out amount2, true);
			float num3 = MBMath.Lerp(0.55f, -0.1f, amount, 1E-05f);
			float num4 = MBMath.Lerp(0.7f, 0.3f, amount2, 1E-05f);
			float num5 = MBMath.SmoothStep(num3 - 0.65f, num3 + 0.65f, value);
			float num6 = MBMath.SmoothStep(num4 - 0.45f, num4 + 0.45f, value2);
			snowValue = MBMath.Lerp(0f, num5, num5, 1E-05f);
			rainValue = num6;
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x0007BB48 File Offset: 0x00079D48
		public override MapWeatherModel.WeatherEvent GetWeatherEventInPosition(Vec2 pos)
		{
			int num;
			int num2;
			this.GetNodePositionForWeather(pos, out num, out num2);
			return this._weatherDataCache[num2 * Campaign.Current.DefaultWeatherNodeDimension + num];
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x0007BB78 File Offset: 0x00079D78
		public override MapWeatherModel.WeatherEventEffectOnTerrain GetWeatherEffectOnTerrainForPosition(Vec2 pos)
		{
			switch (this.GetWeatherEventInPosition(pos))
			{
			case MapWeatherModel.WeatherEvent.Clear:
				return MapWeatherModel.WeatherEventEffectOnTerrain.Default;
			case MapWeatherModel.WeatherEvent.LightRain:
				return MapWeatherModel.WeatherEventEffectOnTerrain.Wet;
			case MapWeatherModel.WeatherEvent.HeavyRain:
				return MapWeatherModel.WeatherEventEffectOnTerrain.Wet;
			case MapWeatherModel.WeatherEvent.Snowy:
				return MapWeatherModel.WeatherEventEffectOnTerrain.Wet;
			case MapWeatherModel.WeatherEvent.Blizzard:
				return MapWeatherModel.WeatherEventEffectOnTerrain.Wet;
			default:
				return MapWeatherModel.WeatherEventEffectOnTerrain.Default;
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x0007BBB4 File Offset: 0x00079DB4
		private float GetWinterTimeFactor(CampaignTime timeOfYear)
		{
			float result = 0f;
			if (timeOfYear.GetSeasonOfYear == CampaignTime.Seasons.Winter)
			{
				float amount = MathF.Abs((float)Math.IEEERemainder(CampaignTime.Now.ToSeasons, 1.0));
				result = MBMath.SplitLerp(0f, 0.75f, 0f, 0.5f, amount, 1E-05f);
			}
			return result;
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x0007BC14 File Offset: 0x00079E14
		private float GetDrynessFactor(CampaignTime timeOfYear)
		{
			float result = 0f;
			float num = MathF.Abs((float)Math.IEEERemainder(CampaignTime.Now.ToSeasons, 1.0));
			switch (timeOfYear.GetSeasonOfYear)
			{
			case CampaignTime.Seasons.Summer:
			{
				float amount = MBMath.ClampFloat(num * 2f, 0f, 1f);
				result = MBMath.Lerp(0f, 1f, amount, 1E-05f);
				break;
			}
			case CampaignTime.Seasons.Autumn:
				result = 1f;
				break;
			case CampaignTime.Seasons.Winter:
				result = MBMath.Lerp(1f, 0f, num, 1E-05f);
				break;
			}
			return result;
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x0007BCB8 File Offset: 0x00079EB8
		public override void GetSeasonTimeFactorOfCampaignTime(CampaignTime ct, out float timeFactorForSnow, out float timeFactorForRain, bool snapCampaignTimeToWeatherPeriod = true)
		{
			if (snapCampaignTimeToWeatherPeriod)
			{
				ct = CampaignTime.Hours((float)((int)(ct.ToHours / this.WeatherUpdatePeriod.ToHours / 2.0) * (int)this.WeatherUpdatePeriod.ToHours * 2));
			}
			float yearProgress = (float)ct.ToSeasons % 4f;
			timeFactorForSnow = this.CalculateTimeFactorForSnow(yearProgress);
			timeFactorForRain = this.CalculateTimeFactorForRain(yearProgress);
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x0007BD28 File Offset: 0x00079F28
		private float CalculateTimeFactorForSnow(float yearProgress)
		{
			float result = 0f;
			if (yearProgress > 1.5f && (double)yearProgress <= 3.5)
			{
				result = MBMath.Map(yearProgress, 1.5f, 3.5f, 0f, 1f);
			}
			else if (yearProgress <= 1.5f)
			{
				result = MBMath.Map(yearProgress, 0f, 1.5f, 0.75f, 0f);
			}
			else if (yearProgress > 3.5f)
			{
				result = MBMath.Map(yearProgress, 3.5f, 4f, 1f, 0.75f);
			}
			return result;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0007BDB8 File Offset: 0x00079FB8
		private float CalculateTimeFactorForRain(float yearProgress)
		{
			float result = 0f;
			if (yearProgress > 1f && (double)yearProgress <= 2.5)
			{
				result = MBMath.Map(yearProgress, 1f, 2.5f, 0f, 1f);
			}
			else if (yearProgress <= 1f)
			{
				result = MBMath.Map(yearProgress, 0f, 1f, 1f, 0f);
			}
			else if (yearProgress > 2.5f)
			{
				result = 1f;
			}
			return result;
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x0007BE34 File Offset: 0x0007A034
		private float GetTemperature(ref AtmosphereState gridInfo, float seasonFactor)
		{
			if (gridInfo == null)
			{
				return 0f;
			}
			float temperatureAverage = gridInfo.TemperatureAverage;
			float num = (seasonFactor - 0.5f) * -2f;
			float num2 = gridInfo.TemperatureVariance * num;
			return temperatureAverage + num2;
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0007BE6C File Offset: 0x0007A06C
		private float GetHumidity(ref AtmosphereState gridInfo, float seasonFactor)
		{
			if (gridInfo == null)
			{
				return 0f;
			}
			float humidityAverage = gridInfo.HumidityAverage;
			float num = (seasonFactor - 0.5f) * 2f;
			float num2 = gridInfo.HumidityVariance * num;
			return MBMath.ClampFloat(humidityAverage + num2, 0f, 100f);
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0007BEB3 File Offset: 0x0007A0B3
		public override Vec2 GetWindForPosition(CampaignVec2 position)
		{
			return Vec2.Side * 0.26f;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0007BEC4 File Offset: 0x0007A0C4
		private float GetWaveStrengthForPosition(CampaignVec2 position)
		{
			if (position.IsOnLand)
			{
				return 0.26f;
			}
			return Campaign.Current.Models.MapWeatherModel.GetWindForPosition(position).Length;
		}

		// Token: 0x0400082E RID: 2094
		private const float MinSunAngle = 0f;

		// Token: 0x0400082F RID: 2095
		private const float MaxSunAngle = 50f;

		// Token: 0x04000830 RID: 2096
		private const float MinEnvironmentMultiplier = 0.001f;

		// Token: 0x04000831 RID: 2097
		private const float DayEnvironmentMultiplier = 1f;

		// Token: 0x04000832 RID: 2098
		private const float NightEnvironmentMultiplier = 0.001f;

		// Token: 0x04000833 RID: 2099
		private const float SnowStartThreshold = 0.55f;

		// Token: 0x04000834 RID: 2100
		private const float DenseSnowStartThreshold = 0.85f;

		// Token: 0x04000835 RID: 2101
		private const float NoSnowDelta = 0.1f;

		// Token: 0x04000836 RID: 2102
		private const float WetThreshold = 0.6f;

		// Token: 0x04000837 RID: 2103
		private const float WetThresholdForTexture = 0.3f;

		// Token: 0x04000838 RID: 2104
		private const float LightRainStartThreshold = 0.7f;

		// Token: 0x04000839 RID: 2105
		private const float DenseRainStartThreshold = 0.85f;

		// Token: 0x0400083A RID: 2106
		private const float SnowFrequencyModifier = 0.1f;

		// Token: 0x0400083B RID: 2107
		private const float RainFrequencyModifier = 0.45f;

		// Token: 0x0400083C RID: 2108
		private const float MaxSnowCoverage = 0.75f;

		// Token: 0x0400083D RID: 2109
		private const float WaveMultiplierForSettlements = 0.3f;

		// Token: 0x0400083E RID: 2110
		private MapWeatherModel.WeatherEvent[] _weatherDataCache;

		// Token: 0x0400083F RID: 2111
		private AtmosphereGrid _atmosphereGrid;

		// Token: 0x04000840 RID: 2112
		private bool _sunIsMoon;

		// Token: 0x020005C1 RID: 1473
		private struct SunPosition
		{
			// Token: 0x17000F80 RID: 3968
			// (get) Token: 0x06005166 RID: 20838 RVA: 0x001901DF File Offset: 0x0018E3DF
			// (set) Token: 0x06005167 RID: 20839 RVA: 0x001901E7 File Offset: 0x0018E3E7
			public float Angle { get; private set; }

			// Token: 0x17000F81 RID: 3969
			// (get) Token: 0x06005168 RID: 20840 RVA: 0x001901F0 File Offset: 0x0018E3F0
			// (set) Token: 0x06005169 RID: 20841 RVA: 0x001901F8 File Offset: 0x0018E3F8
			public float Altitude { get; private set; }

			// Token: 0x0600516A RID: 20842 RVA: 0x00190201 File Offset: 0x0018E401
			public SunPosition(float angle, float altitude)
			{
				this = default(DefaultMapWeatherModel.SunPosition);
				this.Angle = angle;
				this.Altitude = altitude;
			}
		}
	}
}
