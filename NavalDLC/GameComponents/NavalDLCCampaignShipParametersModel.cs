using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000112 RID: 274
	public class NavalDLCCampaignShipParametersModel : CampaignShipParametersModel
	{
		// Token: 0x060013F0 RID: 5104 RVA: 0x0009022C File Offset: 0x0008E42C
		public override float GetDefaultCombatFactor(ShipHull shipHull)
		{
			switch (shipHull.Type)
			{
			case ShipHull.ShipType.Light:
				return 1f;
			case ShipHull.ShipType.Medium:
				return 1.2f;
			case ShipHull.ShipType.Heavy:
				return 1.4f;
			default:
				Debug.FailedAssert("Unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCampaignShipParametersModel.cs", "GetDefaultCombatFactor", 25);
				return 1f;
			}
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00090284 File Offset: 0x0008E484
		public override float GetShipSizeWeatherFactor(ShipHull shipHull)
		{
			switch (shipHull.Type)
			{
			case ShipHull.ShipType.Light:
				return 35f;
			case ShipHull.ShipType.Medium:
				return 70f;
			case ShipHull.ShipType.Heavy:
				return 105f;
			default:
				Debug.FailedAssert("Unhandled ship type", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCCampaignShipParametersModel.cs", "GetShipSizeWeatherFactor", 41);
				return 0.1f;
			}
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x000902DC File Offset: 0x0008E4DC
		public override float GetCampaignSpeedBonusFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null && pieceAtSlot.CampaignSpeedBonusMultiplier > 0f)
				{
					num += pieceAtSlot.CampaignSpeedBonusMultiplier;
				}
			}
			if (ship.Figurehead != null && ship.Figurehead == DefaultFigureheads.Horse)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00090380 File Offset: 0x0008E580
		public override float GetCrewCapacityBonusFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.CrewCapacityBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x000903F4 File Offset: 0x0008E5F4
		public override float GetShipWeightFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.ShipWeightBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00090468 File Offset: 0x0008E668
		public override float GetForwardDragFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.DecreaseForwardDragMultiplier;
				}
			}
			return -num;
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x000904DC File Offset: 0x0008E6DC
		public override float GetCrewShieldHitPointsFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.CrewShieldHitPointsBonusMultiplier;
				}
			}
			if (ship.Figurehead == DefaultFigureheads.Turtle)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0009056C File Offset: 0x0008E76C
		public override int GetAdditionalAmmoBonus(Ship ship)
		{
			int num = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.AdditionalAmmoBonus;
				}
			}
			return num;
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x000905DC File Offset: 0x0008E7DC
		public override float GetMaxOarPowerFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.MaxOarPowerBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x00090650 File Offset: 0x0008E850
		public override float GetMaxOarForceFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.MaxOarForceBonusMultiplier;
				}
			}
			if (ship.Figurehead == DefaultFigureheads.Deer)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x000906E0 File Offset: 0x0008E8E0
		public override float GetSailForceFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.SailForceBonusMultiplier;
				}
			}
			if (ship.Figurehead == DefaultFigureheads.Swan)
			{
				num += ship.Figurehead.EffectAmount;
			}
			return num;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x00090770 File Offset: 0x0008E970
		public override float GetCrewMeleeDamageFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.CrewMeleeDamageBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x000907E4 File Offset: 0x0008E9E4
		public override int GetAdditionalArcherQuivers(Ship ship)
		{
			int num = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.ArcherQuiverBonus;
				}
			}
			return num;
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00090854 File Offset: 0x0008EA54
		public override int GetAdditionalThrowingWeaponStack(Ship ship)
		{
			int num = 0;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.ThrowingWeaponStackBonus;
				}
			}
			return num;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x000908C4 File Offset: 0x0008EAC4
		public override float GetSailRotationSpeedFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.SailRotationSpeedBonusMultiplier;
				}
			}
			return num;
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00090938 File Offset: 0x0008EB38
		public override float GetFurlUnfurlSpeedFactor(Ship ship)
		{
			float num = 0f;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					num += pieceAtSlot.FurlUnfurlSpeedBonusMultiplier;
				}
			}
			return num;
		}
	}
}
