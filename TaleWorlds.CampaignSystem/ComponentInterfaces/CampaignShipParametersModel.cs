using System;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200020A RID: 522
	public abstract class CampaignShipParametersModel : MBGameModel<CampaignShipParametersModel>
	{
		// Token: 0x06002041 RID: 8257
		public abstract float GetShipSizeWeatherFactor(ShipHull shipHull);

		// Token: 0x06002042 RID: 8258
		public abstract float GetDefaultCombatFactor(ShipHull shipHull);

		// Token: 0x06002043 RID: 8259
		public abstract float GetCampaignSpeedBonusFactor(Ship ship);

		// Token: 0x06002044 RID: 8260
		public abstract float GetCrewCapacityBonusFactor(Ship ship);

		// Token: 0x06002045 RID: 8261
		public abstract float GetShipWeightFactor(Ship ship);

		// Token: 0x06002046 RID: 8262
		public abstract float GetForwardDragFactor(Ship ship);

		// Token: 0x06002047 RID: 8263
		public abstract float GetCrewShieldHitPointsFactor(Ship ship);

		// Token: 0x06002048 RID: 8264
		public abstract int GetAdditionalAmmoBonus(Ship ship);

		// Token: 0x06002049 RID: 8265
		public abstract float GetMaxOarPowerFactor(Ship ship);

		// Token: 0x0600204A RID: 8266
		public abstract float GetMaxOarForceFactor(Ship ship);

		// Token: 0x0600204B RID: 8267
		public abstract float GetSailForceFactor(Ship ship);

		// Token: 0x0600204C RID: 8268
		public abstract float GetCrewMeleeDamageFactor(Ship ship);

		// Token: 0x0600204D RID: 8269
		public abstract int GetAdditionalArcherQuivers(Ship ship);

		// Token: 0x0600204E RID: 8270
		public abstract int GetAdditionalThrowingWeaponStack(Ship ship);

		// Token: 0x0600204F RID: 8271
		public abstract float GetSailRotationSpeedFactor(Ship ship);

		// Token: 0x06002050 RID: 8272
		public abstract float GetFurlUnfurlSpeedFactor(Ship ship);
	}
}
