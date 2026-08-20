using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;

namespace NavalDLC.CustomBattle.CustomBattle
{
	// Token: 0x02000015 RID: 21
	public class NavalCustomBattleShipSelectionGroupVM : ViewModel
	{
		// Token: 0x060000F9 RID: 249 RVA: 0x000064B4 File Offset: 0x000046B4
		public NavalCustomBattleShipSelectionGroupVM(bool isPlayerSide, NavalCustomBattleShipSelectionPopUpVM shipSelectionPopUp, Action onShipSelectedOrUpgraded, Action<NavalCustomBattleShipItemVM> onShipFocused)
		{
			this._onShipSelectedOrUpgraded = onShipSelectedOrUpgraded;
			this.ShipSelectionItems = new MBBindingList<NavalCustomBattleShipSelectionItemVM>();
			for (int i = 0; i < 8; i++)
			{
				this.ShipSelectionItems.Add(new NavalCustomBattleShipSelectionItemVM(isPlayerSide, shipSelectionPopUp, new Action(this.OnShipSelectedOrUpgraded), onShipFocused));
			}
			this.ShipSelectionItems[0].SelectedItem = new NavalCustomBattleShipItemVM(NavalCustomBattleData.ShipHulls.ElementAt(0), isPlayerSide, new Action(this.OnShipSelectedOrUpgraded));
			this.UpdateCanShipsBecomeEmpty();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006539 File Offset: 0x00004739
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ShipSelectionItems.ApplyActionOnAllItems(delegate(NavalCustomBattleShipSelectionItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000656C File Offset: 0x0000476C
		public void ExecuteRandomize(int targetDeckSize)
		{
			List<ShipHull> source = new List<ShipHull>();
			int num = int.MaxValue;
			for (int i = 0; i < 20; i++)
			{
				int num2;
				List<ShipHull> list = this.CreateRandomFleet(targetDeckSize, out num2);
				int num3 = Math.Abs(targetDeckSize - num2);
				if (num3 < num)
				{
					num = num3;
					source = list;
					if (num3 == 0)
					{
						break;
					}
				}
			}
			for (int j = 0; j < this.ShipSelectionItems.Count; j++)
			{
				this.ShipSelectionItems[j].SetHull(source.ElementAtOrDefault(j));
				NavalCustomBattleShipItemVM selectedItem = this.ShipSelectionItems[j].SelectedItem;
				if (selectedItem != null)
				{
					selectedItem.RandomizeUpgrades();
				}
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006608 File Offset: 0x00004808
		private List<ShipHull> CreateRandomFleet(int targetDeckSize, out int deckSize)
		{
			List<ShipHull> list = new List<ShipHull>();
			deckSize = 0;
			int num = 0;
			for (;;)
			{
				if (num >= this.ShipSelectionItems.Count((NavalCustomBattleShipSelectionItemVM x) => x.IsRelevant))
				{
					break;
				}
				ShipHull shipHull;
				if (!this.IsRaid)
				{
					shipHull = NavalCustomBattleData.ShipHulls.GetRandomElementInefficiently<ShipHull>();
				}
				else
				{
					shipHull = NavalCustomBattleData.ShipHulls.ToArray<ShipHull>().GetRandomElementWithPredicate((ShipHull x) => NavalCustomBattleHelper.CanShipHullBeUsedInRaid(x));
				}
				ShipHull shipHull2 = shipHull;
				list.Add(shipHull2);
				deckSize += shipHull2.MainDeckCrewCapacity;
				if (deckSize >= targetDeckSize)
				{
					break;
				}
				num++;
			}
			return list;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000066B4 File Offset: 0x000048B4
		public List<IShipOrigin> GetSelectedShips()
		{
			List<IShipOrigin> list = new List<IShipOrigin>();
			foreach (NavalCustomBattleShipSelectionItemVM navalCustomBattleShipSelectionItemVM in this.ShipSelectionItems)
			{
				if (navalCustomBattleShipSelectionItemVM.IsRelevant && navalCustomBattleShipSelectionItemVM.HasSelectedItem)
				{
					list.Add(navalCustomBattleShipSelectionItemVM.SelectedItem.Ship);
				}
			}
			return list;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006724 File Offset: 0x00004924
		private void OnShipSelectedOrUpgraded()
		{
			Action onShipSelectedOrUpgraded = this._onShipSelectedOrUpgraded;
			if (onShipSelectedOrUpgraded != null)
			{
				onShipSelectedOrUpgraded();
			}
			this.UpdateCanShipsBecomeEmpty();
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006740 File Offset: 0x00004940
		private void UpdateCanShipsBecomeEmpty()
		{
			int totalSelectedItemCount = this.ShipSelectionItems.Count((NavalCustomBattleShipSelectionItemVM x) => x.IsRelevant && x.HasSelectedItem);
			this.ShipSelectionItems.ApplyActionOnAllItems(delegate(NavalCustomBattleShipSelectionItemVM x)
			{
				x.CanBecomeEmpty = (x.HasSelectedItem && totalSelectedItemCount > 1);
			});
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000679A File Offset: 0x0000499A
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.ShipSelectionItems.ApplyActionOnAllItems(delegate(NavalCustomBattleShipSelectionItemVM x)
			{
				x.OnFinalize();
			});
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000067CC File Offset: 0x000049CC
		public void SetCycleTierInputKey(HotKey hotkey)
		{
			foreach (NavalCustomBattleShipSelectionItemVM navalCustomBattleShipSelectionItemVM in this.ShipSelectionItems)
			{
				navalCustomBattleShipSelectionItemVM.SetCycleTierInputKey(hotkey);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00006818 File Offset: 0x00004A18
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00006820 File Offset: 0x00004A20
		[DataSourceProperty]
		public bool IsRaid
		{
			get
			{
				return this._isRaid;
			}
			set
			{
				if (value != this._isRaid)
				{
					this._isRaid = value;
					base.OnPropertyChangedWithValue(value, "IsRaid");
					for (int i = 0; i < this.ShipSelectionItems.Count; i++)
					{
						this.ShipSelectionItems[i].IsRaid = value;
						this.ShipSelectionItems[i].IsRelevant = (!value || i < 3);
					}
				}
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000104 RID: 260 RVA: 0x0000688C File Offset: 0x00004A8C
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00006894 File Offset: 0x00004A94
		[DataSourceProperty]
		public MBBindingList<NavalCustomBattleShipSelectionItemVM> ShipSelectionItems
		{
			get
			{
				return this._shipSelectionItems;
			}
			set
			{
				if (value != this._shipSelectionItems)
				{
					this._shipSelectionItems = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalCustomBattleShipSelectionItemVM>>(value, "ShipSelectionItems");
				}
			}
		}

		// Token: 0x0400008A RID: 138
		private readonly Action _onShipSelectedOrUpgraded;

		// Token: 0x0400008B RID: 139
		private bool _isRaid;

		// Token: 0x0400008C RID: 140
		private MBBindingList<NavalCustomBattleShipSelectionItemVM> _shipSelectionItems;
	}
}
