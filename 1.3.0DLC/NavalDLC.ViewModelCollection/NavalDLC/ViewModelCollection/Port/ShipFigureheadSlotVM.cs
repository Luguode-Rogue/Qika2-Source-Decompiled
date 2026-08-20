using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.ViewModelCollection.Port
{
	// Token: 0x02000010 RID: 16
	public class ShipFigureheadSlotVM : ShipUpgradeSlotBaseVM
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000120 RID: 288 RVA: 0x00008974 File Offset: 0x00006B74
		// (remove) Token: 0x06000121 RID: 289 RVA: 0x000089A8 File Offset: 0x00006BA8
		public static event ShipFigureheadSlotVM.GetCurrentFigureheadDelegate GetCurrentFigurehead;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000122 RID: 290 RVA: 0x000089DC File Offset: 0x00006BDC
		// (remove) Token: 0x06000123 RID: 291 RVA: 0x00008A10 File Offset: 0x00006C10
		public static event ShipFigureheadSlotVM.GetShipOfFigureheadDelegate GetShipOfFigurehead;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000124 RID: 292 RVA: 0x00008A44 File Offset: 0x00006C44
		// (remove) Token: 0x06000125 RID: 293 RVA: 0x00008A78 File Offset: 0x00006C78
		public static event ShipFigureheadSlotVM.GetIsRightSideDelegate GetIsRightSide;

		// Token: 0x06000126 RID: 294 RVA: 0x00008AAC File Offset: 0x00006CAC
		public ShipFigureheadSlotVM(Ship ship, TextObject slotName, string shipSlotTag, string slotTypeId, Action<ShipUpgradeSlotBaseVM> onSelected) : base(ship, slotName, shipSlotTag, slotTypeId, onSelected)
		{
			this._initialSelectedFigurehead = this.Ship.Figurehead;
			List<Figurehead> list = MBObjectManager.Instance.GetObjectTypeList<Figurehead>().ToList<Figurehead>();
			List<Figurehead> unlockedFigureheadsByMainHero = Campaign.Current.UnlockedFigureheadsByMainHero;
			this._enabledFigureheads = (((unlockedFigureheadsByMainHero != null) ? unlockedFigureheadsByMainHero.ToList<Figurehead>() : null) ?? new List<Figurehead>());
			if (this._initialSelectedFigurehead != null && !list.Contains(this._initialSelectedFigurehead))
			{
				list.Add(this._initialSelectedFigurehead);
			}
			foreach (Figurehead item in this._enabledFigureheads)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				Figurehead figurehead = list[i];
				ShipFigureheadVM shipFigureheadVM = new ShipFigureheadVM(figurehead, new Action<ShipUpgradePieceBaseVM>(this.OnPieceSelected))
				{
					IsDisabled = !this._enabledFigureheads.Contains(figurehead)
				};
				base.AvailablePieces.Add(shipFigureheadVM);
				if (figurehead == this._initialSelectedFigurehead)
				{
					base.SelectedPiece = shipFigureheadVM;
				}
			}
			base.AvailablePieces.Sort(new ShipUpgradeSlotBaseVM.UpgradePieceComparer());
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00008BF4 File Offset: 0x00006DF4
		public override void ResetPieces()
		{
			this.UpdateAvailableFigureheads();
			base.IsChanged = false;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00008C03 File Offset: 0x00006E03
		protected override bool GetIsChanged()
		{
			ShipFigureheadVM shipFigureheadVM = base.SelectedPiece as ShipFigureheadVM;
			return ((shipFigureheadVM != null) ? shipFigureheadVM.Figurehead : null) != this._initialSelectedFigurehead;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00008C28 File Offset: 0x00006E28
		public void UpdateAvailableFigureheads()
		{
			ShipFigureheadSlotVM.<>c__DisplayClass17_0 CS$<>8__locals1 = new ShipFigureheadSlotVM.<>c__DisplayClass17_0();
			ShipFigureheadSlotVM.<>c__DisplayClass17_0 CS$<>8__locals2 = CS$<>8__locals1;
			ShipFigureheadSlotVM.GetCurrentFigureheadDelegate getCurrentFigurehead = ShipFigureheadSlotVM.GetCurrentFigurehead;
			CS$<>8__locals2.currentFigurehead = ((getCurrentFigurehead != null) ? getCurrentFigurehead(this.Ship) : null);
			base.SelectedPiece = base.AvailablePieces.FirstOrDefault(delegate(ShipUpgradePieceBaseVM x)
			{
				ShipFigureheadVM shipFigureheadVM3 = x as ShipFigureheadVM;
				return ((shipFigureheadVM3 != null) ? shipFigureheadVM3.Figurehead : null) == CS$<>8__locals1.currentFigurehead;
			});
			ShipFigureheadSlotVM.GetIsRightSideDelegate getIsRightSide = ShipFigureheadSlotVM.GetIsRightSide;
			bool isRightSide = getIsRightSide == null || getIsRightSide(this.Ship);
			for (int i = 0; i < base.AvailablePieces.Count; i++)
			{
				ShipUpgradePieceBaseVM shipUpgradePieceBaseVM = base.AvailablePieces[i];
				ShipFigureheadVM shipFigureheadVM = shipUpgradePieceBaseVM as ShipFigureheadVM;
				ShipFigureheadVM shipFigureheadVM2 = shipFigureheadVM;
				ShipFigureheadSlotVM.GetShipOfFigureheadDelegate getShipOfFigurehead = ShipFigureheadSlotVM.GetShipOfFigurehead;
				shipFigureheadVM2.EquippedShip = ((getShipOfFigurehead != null) ? getShipOfFigurehead(shipFigureheadVM.Figurehead, isRightSide) : null);
				shipUpgradePieceBaseVM.IsDisabled = ((shipFigureheadVM.EquippedShip != null && shipFigureheadVM.EquippedShip != this.Ship) || (shipFigureheadVM.EquippedShip == null && !this._enabledFigureheads.Contains(shipFigureheadVM.Figurehead)));
				shipUpgradePieceBaseVM.IsHiddenFromPlayer = (shipFigureheadVM.EquippedShip == null && !this._enabledFigureheads.Contains(shipFigureheadVM.Figurehead));
			}
			base.UpdateAnyBetterPiecesAvailable();
		}

		// Token: 0x0400006F RID: 111
		private readonly Figurehead _initialSelectedFigurehead;

		// Token: 0x04000070 RID: 112
		private readonly List<Figurehead> _enabledFigureheads;

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000504 RID: 1284
		public delegate Figurehead GetCurrentFigureheadDelegate(Ship ship);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000508 RID: 1288
		public delegate Ship GetShipOfFigureheadDelegate(Figurehead figurehead, bool isRightSide);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x0600050C RID: 1292
		public delegate bool GetIsRightSideDelegate(Ship ship);
	}
}
