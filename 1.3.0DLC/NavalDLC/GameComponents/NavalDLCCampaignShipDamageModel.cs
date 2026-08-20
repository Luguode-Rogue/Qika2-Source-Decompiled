using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000111 RID: 273
	public class NavalDLCCampaignShipDamageModel : CampaignShipDamageModel
	{
		// Token: 0x060013EB RID: 5099 RVA: 0x00090084 File Offset: 0x0008E284
		public override int GetHourlyShipDamage(MobileParty owner, Ship ship)
		{
			int result = 0;
			if (owner.CurrentSettlement == null && owner.MapEvent == null && Campaign.Current.MapSceneWrapper.GetFaceTerrainType(owner.CurrentNavigationFace) == TerrainType.OpenSea)
			{
				result = (int)this.CalculateOpenSeaAttritionDamageForShip(ship);
			}
			return result;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x000900C8 File Offset: 0x0008E2C8
		public override float GetEstimatedSafeSailDuration(MobileParty mobileParty)
		{
			float num = 0f;
			foreach (Ship ship in mobileParty.Ships)
			{
				float num2 = this.CalculateOpenSeaAttritionDamageForShip(ship) * 0.27f;
				float num3 = ship.HitPoints / num2;
				num += num3;
			}
			return num / (float)mobileParty.Ships.Count;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00090148 File Offset: 0x0008E348
		public override float GetShipDamage(Ship ship, Ship rammingShip, float rawDamage)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber(rawDamage, false, null);
			PartyBase owner = ship.Owner;
			if (owner != null && owner.IsMobile)
			{
				SkillHelper.AddSkillBonusForParty(NavalSkillEffects.ShipDamageReduction, ship.Owner.MobileParty, ref explainedNumber);
			}
			if (rammingShip != null && rammingShip.Figurehead != null && rammingShip.Figurehead == DefaultFigureheads.Ram)
			{
				explainedNumber.AddFactor(rammingShip.Figurehead.EffectAmount, null);
			}
			return Math.Max(0f, explainedNumber.ResultNumber);
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x000901C8 File Offset: 0x0008E3C8
		private float CalculateOpenSeaAttritionDamageForShip(Ship ship)
		{
			int seaWorthiness = ship.SeaWorthiness;
			return MBMath.ClampFloat(Campaign.Current.Models.CampaignShipParametersModel.GetShipSizeWeatherFactor(ship.ShipHull) * (1f - (float)seaWorthiness / 400f) * ((100f - (float)seaWorthiness) / 100f), 1f, 10000f);
		}

		// Token: 0x04000B1A RID: 2842
		private const float MaximumDamageToShip = 10000f;

		// Token: 0x04000B1B RID: 2843
		private const float MinimumDamageToShip = 1f;

		// Token: 0x04000B1C RID: 2844
		private const float AverageBeingOnOpenSeaRatio = 0.27f;
	}
}
