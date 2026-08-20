using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200013B RID: 315
	public class NavalDLCShipStatModel : ShipStatModel
	{
		// Token: 0x06001578 RID: 5496 RVA: 0x0009772B File Offset: 0x0009592B
		public override float GetShipFlagshipScore(Ship ship)
		{
			return this.GetShipTierf(ship) * MathF.Max(0.1f, ship.HitPoints / ship.MaxHitPoints);
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x0009774C File Offset: 0x0009594C
		private float GetShipTierf(Ship ship)
		{
			int num = ship.ShipHull.Value;
			foreach (KeyValuePair<string, ShipSlot> keyValuePair in ship.ShipHull.AvailableSlots)
			{
				ShipUpgradePiece pieceAtSlot = ship.GetPieceAtSlot(keyValuePair.Key);
				if (pieceAtSlot != null)
				{
					if (ship.ShipHull.Type == ShipHull.ShipType.Light)
					{
						num += pieceAtSlot.LightValue;
					}
					else if (ship.ShipHull.Type == ShipHull.ShipType.Medium)
					{
						num += pieceAtSlot.MediumValue;
					}
					else
					{
						num += pieceAtSlot.HeavyValue;
					}
				}
			}
			if (ship.Figurehead != null)
			{
				num += 15000;
			}
			return (float)num;
		}
	}
}
