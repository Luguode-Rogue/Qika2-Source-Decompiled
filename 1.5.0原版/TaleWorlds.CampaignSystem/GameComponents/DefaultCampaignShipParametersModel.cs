using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000105 RID: 261
	public class DefaultCampaignShipParametersModel : CampaignShipParametersModel
	{
		// Token: 0x0600173D RID: 5949 RVA: 0x0006C5D4 File Offset: 0x0006A7D4
		public override float GetShipSizeWeatherFactor(ShipHull shipHull)
		{
			return 0f;
		}

		// Token: 0x0600173E RID: 5950 RVA: 0x0006C5DB File Offset: 0x0006A7DB
		public override float GetDefaultCombatFactor(ShipHull shipHull)
		{
			return 0f;
		}

		// Token: 0x0600173F RID: 5951 RVA: 0x0006C5E2 File Offset: 0x0006A7E2
		public override float GetCampaignSpeedBonusFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0006C5E9 File Offset: 0x0006A7E9
		public override float GetCrewCapacityBonusFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0006C5F0 File Offset: 0x0006A7F0
		public override float GetShipWeightFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001742 RID: 5954 RVA: 0x0006C5F7 File Offset: 0x0006A7F7
		public override float GetForwardDragFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001743 RID: 5955 RVA: 0x0006C5FE File Offset: 0x0006A7FE
		public override float GetCrewShieldHitPointsFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001744 RID: 5956 RVA: 0x0006C605 File Offset: 0x0006A805
		public override int GetAdditionalAmmoBonus(Ship ship)
		{
			return 0;
		}

		// Token: 0x06001745 RID: 5957 RVA: 0x0006C608 File Offset: 0x0006A808
		public override float GetMaxOarPowerFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001746 RID: 5958 RVA: 0x0006C60F File Offset: 0x0006A80F
		public override float GetMaxOarForceFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001747 RID: 5959 RVA: 0x0006C616 File Offset: 0x0006A816
		public override float GetSailForceFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001748 RID: 5960 RVA: 0x0006C61D File Offset: 0x0006A81D
		public override float GetCrewMeleeDamageFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x0006C624 File Offset: 0x0006A824
		public override int GetAdditionalArcherQuivers(Ship ship)
		{
			return 0;
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x0006C627 File Offset: 0x0006A827
		public override int GetAdditionalThrowingWeaponStack(Ship ship)
		{
			return 0;
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0006C62A File Offset: 0x0006A82A
		public override float GetSailRotationSpeedFactor(Ship ship)
		{
			return 0f;
		}

		// Token: 0x0600174C RID: 5964 RVA: 0x0006C631 File Offset: 0x0006A831
		public override float GetFurlUnfurlSpeedFactor(Ship ship)
		{
			return 0f;
		}
	}
}
