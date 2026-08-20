using System;
using System.Collections.Generic;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x0200006D RID: 109
	public class MPLobbyClanLeaderboardSortControllerVM : ViewModel
	{
		// Token: 0x06000A95 RID: 2709 RVA: 0x0002087F File Offset: 0x0001EA7F
		public MPLobbyClanLeaderboardSortControllerVM(ref ClanLeaderboardEntry[] listToControl, Action onSorted)
		{
			this._listToControl = listToControl;
			this._winComparer = new MPLobbyClanLeaderboardSortControllerVM.ItemWinComparer();
			this._lossComparer = new MPLobbyClanLeaderboardSortControllerVM.ItemLossComparer();
			this._nameComparer = new MPLobbyClanLeaderboardSortControllerVM.ItemNameComparer();
			this._onSorted = onSorted;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000208B8 File Offset: 0x0001EAB8
		private void ExecuteSortByName()
		{
			int nameState = this.NameState;
			this.SetAllStates(MPLobbyClanLeaderboardSortControllerVM.SortState.Default);
			this.NameState = (nameState + 1) % 3;
			if (this.NameState == 0)
			{
				this.NameState++;
			}
			this._nameComparer.SetSortMode(this.NameState == 1);
			Array.Sort<ClanLeaderboardEntry>(this._listToControl, this._nameComparer);
			this.IsNameSelected = true;
			this._onSorted();
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0002092C File Offset: 0x0001EB2C
		private void ExecuteSortByWin()
		{
			int winState = this.WinState;
			this.SetAllStates(MPLobbyClanLeaderboardSortControllerVM.SortState.Default);
			this.WinState = (winState + 1) % 3;
			if (this.WinState == 0)
			{
				this.WinState++;
			}
			this._winComparer.SetSortMode(this.WinState == 1);
			Array.Sort<ClanLeaderboardEntry>(this._listToControl, this._winComparer);
			this.IsWinSelected = true;
			this._onSorted();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000209A0 File Offset: 0x0001EBA0
		private void ExecuteSortByLoss()
		{
			int lossState = this.LossState;
			this.SetAllStates(MPLobbyClanLeaderboardSortControllerVM.SortState.Default);
			this.LossState = (lossState + 1) % 3;
			if (this.LossState == 0)
			{
				this.LossState++;
			}
			this._lossComparer.SetSortMode(this.LossState == 1);
			Array.Sort<ClanLeaderboardEntry>(this._listToControl, this._lossComparer);
			this.IsLossSelected = true;
			this._onSorted();
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00020A13 File Offset: 0x0001EC13
		private void SetAllStates(MPLobbyClanLeaderboardSortControllerVM.SortState state)
		{
			this.NameState = (int)state;
			this.WinState = (int)state;
			this.LossState = (int)state;
			this.IsNameSelected = false;
			this.IsWinSelected = false;
			this.IsLossSelected = false;
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00020A3F File Offset: 0x0001EC3F
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00020A47 File Offset: 0x0001EC47
		[DataSourceProperty]
		public int NameState
		{
			get
			{
				return this._nameState;
			}
			set
			{
				if (value != this._nameState)
				{
					this._nameState = value;
					base.OnPropertyChangedWithValue(value, "NameState");
				}
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00020A65 File Offset: 0x0001EC65
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00020A6D File Offset: 0x0001EC6D
		[DataSourceProperty]
		public int WinState
		{
			get
			{
				return this._winState;
			}
			set
			{
				if (value != this._winState)
				{
					this._winState = value;
					base.OnPropertyChangedWithValue(value, "WinState");
				}
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x00020A8B File Offset: 0x0001EC8B
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x00020A93 File Offset: 0x0001EC93
		[DataSourceProperty]
		public int LossState
		{
			get
			{
				return this._lossState;
			}
			set
			{
				if (value != this._lossState)
				{
					this._lossState = value;
					base.OnPropertyChangedWithValue(value, "LossState");
				}
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00020AB1 File Offset: 0x0001ECB1
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00020AB9 File Offset: 0x0001ECB9
		[DataSourceProperty]
		public bool IsNameSelected
		{
			get
			{
				return this._isNameSelected;
			}
			set
			{
				if (value != this._isNameSelected)
				{
					this._isNameSelected = value;
					base.OnPropertyChangedWithValue(value, "IsNameSelected");
				}
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00020AD7 File Offset: 0x0001ECD7
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00020ADF File Offset: 0x0001ECDF
		[DataSourceProperty]
		public bool IsWinSelected
		{
			get
			{
				return this._isWinSelected;
			}
			set
			{
				if (value != this._isWinSelected)
				{
					this._isWinSelected = value;
					base.OnPropertyChangedWithValue(value, "IsWinSelected");
				}
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00020AFD File Offset: 0x0001ECFD
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x00020B05 File Offset: 0x0001ED05
		[DataSourceProperty]
		public bool IsLossSelected
		{
			get
			{
				return this._isLossSelected;
			}
			set
			{
				if (value != this._isLossSelected)
				{
					this._isLossSelected = value;
					base.OnPropertyChangedWithValue(value, "IsLossSelected");
				}
			}
		}

		// Token: 0x040004D3 RID: 1235
		private readonly ClanLeaderboardEntry[] _listToControl;

		// Token: 0x040004D4 RID: 1236
		private readonly MPLobbyClanLeaderboardSortControllerVM.ItemNameComparer _nameComparer;

		// Token: 0x040004D5 RID: 1237
		private readonly MPLobbyClanLeaderboardSortControllerVM.ItemWinComparer _winComparer;

		// Token: 0x040004D6 RID: 1238
		private readonly MPLobbyClanLeaderboardSortControllerVM.ItemLossComparer _lossComparer;

		// Token: 0x040004D7 RID: 1239
		private Action _onSorted;

		// Token: 0x040004D8 RID: 1240
		private int _nameState;

		// Token: 0x040004D9 RID: 1241
		private int _winState;

		// Token: 0x040004DA RID: 1242
		private int _lossState;

		// Token: 0x040004DB RID: 1243
		private bool _isNameSelected;

		// Token: 0x040004DC RID: 1244
		private bool _isWinSelected;

		// Token: 0x040004DD RID: 1245
		private bool _isLossSelected;

		// Token: 0x0200014E RID: 334
		private enum SortState
		{
			// Token: 0x040009B5 RID: 2485
			Default,
			// Token: 0x040009B6 RID: 2486
			Ascending,
			// Token: 0x040009B7 RID: 2487
			Descending
		}

		// Token: 0x0200014F RID: 335
		private abstract class ItemComparerBase : IComparer<ClanLeaderboardEntry>
		{
			// Token: 0x0600125D RID: 4701 RVA: 0x00039DDE File Offset: 0x00037FDE
			public void SetSortMode(bool isAcending)
			{
				this._isAcending = isAcending;
			}

			// Token: 0x0600125E RID: 4702
			public abstract int Compare(ClanLeaderboardEntry x, ClanLeaderboardEntry y);

			// Token: 0x040009B8 RID: 2488
			protected bool _isAcending;
		}

		// Token: 0x02000150 RID: 336
		private class ItemNameComparer : MPLobbyClanLeaderboardSortControllerVM.ItemComparerBase
		{
			// Token: 0x06001260 RID: 4704 RVA: 0x00039DEF File Offset: 0x00037FEF
			public override int Compare(ClanLeaderboardEntry x, ClanLeaderboardEntry y)
			{
				if (this._isAcending)
				{
					return y.Name.CompareTo(x.Name) * -1;
				}
				return y.Name.CompareTo(x.Name);
			}
		}

		// Token: 0x02000151 RID: 337
		private class ItemWinComparer : MPLobbyClanLeaderboardSortControllerVM.ItemComparerBase
		{
			// Token: 0x06001262 RID: 4706 RVA: 0x00039E28 File Offset: 0x00038028
			public override int Compare(ClanLeaderboardEntry x, ClanLeaderboardEntry y)
			{
				if (this._isAcending)
				{
					return y.WinCount.CompareTo(x.WinCount) * -1;
				}
				return y.WinCount.CompareTo(x.WinCount);
			}
		}

		// Token: 0x02000152 RID: 338
		private class ItemLossComparer : MPLobbyClanLeaderboardSortControllerVM.ItemComparerBase
		{
			// Token: 0x06001264 RID: 4708 RVA: 0x00039E70 File Offset: 0x00038070
			public override int Compare(ClanLeaderboardEntry x, ClanLeaderboardEntry y)
			{
				if (this._isAcending)
				{
					return y.LossCount.CompareTo(x.LossCount) * -1;
				}
				return y.LossCount.CompareTo(x.LossCount);
			}
		}
	}
}
