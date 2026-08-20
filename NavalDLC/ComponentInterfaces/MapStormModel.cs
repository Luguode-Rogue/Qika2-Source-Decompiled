using System;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.ComponentInterfaces
{
	// Token: 0x0200015B RID: 347
	public abstract class MapStormModel : MBGameModel<MapStormModel>
	{
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060016BF RID: 5823
		public abstract float MinimumWeatherStrengthInsideStorm { get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060016C0 RID: 5824
		public abstract int MaximumNumberOfStorms { get; }

		// Token: 0x060016C1 RID: 5825
		public abstract float GetPositionDamageForStorm(Storm storm, Vec2 shipPosition, Ship ship);

		// Token: 0x060016C2 RID: 5826
		public abstract float GetHourlyIntensityChangeForStorm(Storm storm);

		// Token: 0x060016C3 RID: 5827
		public abstract void GetStormLifeSpan(out CampaignTime minimumDuration, out CampaignTime maximumDuration);

		// Token: 0x060016C4 RID: 5828
		public abstract CampaignTime GetDevelopingStateDurationOfStorm(Storm storm);

		// Token: 0x060016C5 RID: 5829
		public abstract CampaignTime GetFinalizingStateDurationOfStorm(Storm storm);

		// Token: 0x060016C6 RID: 5830
		public abstract float GetHourlyStormSpawnChanceForPosition(Vec2 position);

		// Token: 0x060016C7 RID: 5831
		public abstract Storm.StormTypes GetSpawnedStormTypeForPosition(Vec2 position);

		// Token: 0x060016C8 RID: 5832
		public abstract bool CanPartyGetDamagedByStorm(MobileParty mobileParty);

		// Token: 0x060016C9 RID: 5833
		public abstract float GetEffectRadiusOfStorm(Storm storm);

		// Token: 0x060016CA RID: 5834
		public abstract float GetEyeRadiusOfStorm(Storm storm);

		// Token: 0x060016CB RID: 5835
		public abstract float GetSpeedOfStorm(Storm storm);

		// Token: 0x060016CC RID: 5836
		public abstract float GetMaximumWeatherStrengthAtEye(Storm storm);

		// Token: 0x060016CD RID: 5837
		public abstract float GetStormSpawnDistanceSquaredThresholdWithOtherStorms();

		// Token: 0x060016CE RID: 5838
		public abstract float GetNormalizedWindStrengthOfStormForPosition(Vec2 position);
	}
}
