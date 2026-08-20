using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.CustomGame
{
	// Token: 0x02000060 RID: 96
	public class MPCustomGameSortControllerVM : ViewModel
	{
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0001C964 File Offset: 0x0001AB64
		// (set) Token: 0x060008FD RID: 2301 RVA: 0x0001C96C File Offset: 0x0001AB6C
		public MPCustomGameSortControllerVM.CustomServerSortOption? CurrentSortOption { get; private set; }

		// Token: 0x060008FE RID: 2302 RVA: 0x0001C978 File Offset: 0x0001AB78
		public MPCustomGameSortControllerVM(ref MBBindingList<MPCustomGameItemVM> listToControl, MPCustomGameVM.CustomGameMode customGameMode)
		{
			this._listToControl = listToControl;
			this.IsPremadeMatchesList = (customGameMode == MPCustomGameVM.CustomGameMode.PremadeGame);
			this.IsPingInfoAvailable = (MPCustomGameVM.IsPingInfoAvailable && !this.IsPremadeMatchesList);
			this._numberOfSortOptions = 11;
			this._sortComparers = new MPCustomGameSortControllerVM.ItemComparer[this._numberOfSortOptions];
			for (MPCustomGameSortControllerVM.CustomServerSortOption customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.Name; customServerSortOption < MPCustomGameSortControllerVM.CustomServerSortOption.SortOptionsEndExclusive; customServerSortOption++)
			{
				MPCustomGameSortControllerVM.ItemComparer sortComparer = this.GetSortComparer(customServerSortOption);
				if (sortComparer != null)
				{
					this._sortComparers[(int)customServerSortOption] = sortComparer;
				}
				else
				{
					Debug.FailedAssert("No valid comparer for custom server sort option: " + customServerSortOption.ToString(), "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection\\Lobby\\CustomGame\\MPCustomGameSortControllerVM.cs", ".ctor", 59);
				}
			}
			this.RefreshValues();
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0001CA20 File Offset: 0x0001AC20
		private MPCustomGameSortControllerVM.ItemComparer GetSortComparer(MPCustomGameSortControllerVM.CustomServerSortOption option)
		{
			switch (option)
			{
			case MPCustomGameSortControllerVM.CustomServerSortOption.SortOptionsBeginExclusive:
			case MPCustomGameSortControllerVM.CustomServerSortOption.SortOptionsEndExclusive:
				return null;
			case MPCustomGameSortControllerVM.CustomServerSortOption.Name:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.ServerNameComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.GameType:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.GameTypeComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.PlayerCount:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.PlayerCountComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.PasswordProtection:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.PasswordComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.FirstFaction:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.FirstFactionComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.SecondFaction:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.SecondFactionComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.Region:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.RegionComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.PremadeMatchType:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.PremadeMatchTypeComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.Host:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.HostComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.Ping:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.PingComparer();
			case MPCustomGameSortControllerVM.CustomServerSortOption.Favorite:
				return this._sortComparers[(int)option] ?? new MPCustomGameSortControllerVM.FavoriteComparer();
			default:
				return null;
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0001CB37 File Offset: 0x0001AD37
		public void InitializeWithSortState(MPCustomGameSortControllerVM.CustomServerSortOption? sortOption, MPCustomGameSortControllerVM.SortState sortState = MPCustomGameSortControllerVM.SortState.Default)
		{
			this.SetSortOption(sortOption);
			this.CurrentSortState = (int)sortState;
			this.SortByCurrentState();
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001CB50 File Offset: 0x0001AD50
		private void SetSortOption(MPCustomGameSortControllerVM.CustomServerSortOption? sortOption)
		{
			MPCustomGameSortControllerVM.CustomServerSortOption? currentSortOption = this.CurrentSortOption;
			MPCustomGameSortControllerVM.CustomServerSortOption? customServerSortOption = sortOption;
			if (currentSortOption.GetValueOrDefault() == customServerSortOption.GetValueOrDefault() & currentSortOption != null == (customServerSortOption != null))
			{
				return;
			}
			this.CurrentSortOption = sortOption;
			this.RefreshSelectedStates();
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0001CB98 File Offset: 0x0001AD98
		public void SortByCurrentState()
		{
			if (this.CurrentSortOption == null)
			{
				return;
			}
			MPCustomGameSortControllerVM.ItemComparer sortComparer = this.GetSortComparer(this.CurrentSortOption.Value);
			MPCustomGameSortControllerVM.SortState currentSortState = (MPCustomGameSortControllerVM.SortState)this.CurrentSortState;
			if (sortComparer != null)
			{
				sortComparer.SetSortMode(currentSortState != MPCustomGameSortControllerVM.SortState.Descending);
				this._listToControl.Sort(sortComparer);
			}
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0001CBF0 File Offset: 0x0001ADF0
		private void SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption option)
		{
			MPCustomGameSortControllerVM.CustomServerSortOption? currentSortOption = this.CurrentSortOption;
			if (!(option == currentSortOption.GetValueOrDefault() & currentSortOption != null))
			{
				this.CurrentSortState = 1;
			}
			else
			{
				this.CurrentSortState = (this.CurrentSortState + 1) % 3;
			}
			this.SetSortOption(new MPCustomGameSortControllerVM.CustomServerSortOption?(option));
			this.SortByCurrentState();
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0001CC43 File Offset: 0x0001AE43
		public void ExecuteSortByFavorites()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.Favorite);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0001CC4D File Offset: 0x0001AE4D
		public void ExecuteSortByServerName()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.Name);
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001CC56 File Offset: 0x0001AE56
		public void ExecuteSortByGameType()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.GameType);
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0001CC5F File Offset: 0x0001AE5F
		public void ExecuteSortByPlayerCount()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.PlayerCount);
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0001CC68 File Offset: 0x0001AE68
		public void ExecuteSortByPassword()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.PasswordProtection);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0001CC71 File Offset: 0x0001AE71
		public void ExecuteSortByFirstFaction()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.FirstFaction);
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0001CC7A File Offset: 0x0001AE7A
		public void ExecuteSortBySecondFaction()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.SecondFaction);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0001CC83 File Offset: 0x0001AE83
		public void ExecuteSortByRegion()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.Region);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0001CC8C File Offset: 0x0001AE8C
		public void ExecuteSortByPremadeMatchType()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.PremadeMatchType);
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x0001CC95 File Offset: 0x0001AE95
		public void ExecuteSortByHost()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.Host);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0001CC9E File Offset: 0x0001AE9E
		public void ExecuteSortByPing()
		{
			this.SortWithOptionAux(MPCustomGameSortControllerVM.CustomServerSortOption.Ping);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0001CCA8 File Offset: 0x0001AEA8
		private void RefreshSelectedStates()
		{
			MPCustomGameSortControllerVM.CustomServerSortOption? currentSortOption = this.CurrentSortOption;
			MPCustomGameSortControllerVM.CustomServerSortOption customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.Favorite;
			this.IsFavoritesSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.Name;
			this.IsServerNameSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.GameType;
			this.IsGameTypeSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.PlayerCount;
			this.IsPlayerCountSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.PasswordProtection;
			this.IsPasswordSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.FirstFaction;
			this.IsFirstFactionSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.SecondFaction;
			this.IsSecondFactionSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.Region;
			this.IsRegionSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.PremadeMatchType;
			this.IsPremadeMatchTypeSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.Host;
			this.IsHostSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
			currentSortOption = this.CurrentSortOption;
			customServerSortOption = MPCustomGameSortControllerVM.CustomServerSortOption.Ping;
			this.IsPingSelected = (currentSortOption.GetValueOrDefault() == customServerSortOption & currentSortOption != null);
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0001CE22 File Offset: 0x0001B022
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0001CE2A File Offset: 0x0001B02A
		[DataSourceProperty]
		public bool IsPremadeMatchesList
		{
			get
			{
				return this._isPremadeMatchesList;
			}
			set
			{
				if (value != this._isPremadeMatchesList)
				{
					this._isPremadeMatchesList = value;
					base.OnPropertyChanged("IsPremadeMatchesList");
				}
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0001CE47 File Offset: 0x0001B047
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x0001CE4F File Offset: 0x0001B04F
		[DataSourceProperty]
		public bool IsPingInfoAvailable
		{
			get
			{
				return this._isPingInfoAvailable;
			}
			set
			{
				if (value != this._isPingInfoAvailable)
				{
					this._isPingInfoAvailable = value;
					base.OnPropertyChanged("IsPingInfoAvailable");
				}
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x0001CE6C File Offset: 0x0001B06C
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x0001CE74 File Offset: 0x0001B074
		[DataSourceProperty]
		public int CurrentSortState
		{
			get
			{
				return this._currentSortState;
			}
			set
			{
				if (value != this._currentSortState)
				{
					this._currentSortState = value;
					base.OnPropertyChanged("CurrentSortState");
				}
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x0001CE91 File Offset: 0x0001B091
		// (set) Token: 0x06000917 RID: 2327 RVA: 0x0001CE99 File Offset: 0x0001B099
		[DataSourceProperty]
		public bool IsFavoritesSelected
		{
			get
			{
				return this._isFavoritesSelected;
			}
			set
			{
				if (value != this._isFavoritesSelected)
				{
					this._isFavoritesSelected = value;
					base.OnPropertyChanged("IsFavoritesSelected");
				}
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0001CEB6 File Offset: 0x0001B0B6
		// (set) Token: 0x06000919 RID: 2329 RVA: 0x0001CEBE File Offset: 0x0001B0BE
		[DataSourceProperty]
		public bool IsServerNameSelected
		{
			get
			{
				return this._isServerNameSelected;
			}
			set
			{
				if (value != this._isServerNameSelected)
				{
					this._isServerNameSelected = value;
					base.OnPropertyChanged("IsServerNameSelected");
				}
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0001CEDB File Offset: 0x0001B0DB
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0001CEE3 File Offset: 0x0001B0E3
		[DataSourceProperty]
		public bool IsPasswordSelected
		{
			get
			{
				return this._isPasswordSelected;
			}
			set
			{
				if (value != this._isPasswordSelected)
				{
					this._isPasswordSelected = value;
					base.OnPropertyChanged("IsPasswordSelected");
				}
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x0001CF00 File Offset: 0x0001B100
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0001CF08 File Offset: 0x0001B108
		[DataSourceProperty]
		public bool IsPlayerCountSelected
		{
			get
			{
				return this._isPlayerCountSelected;
			}
			set
			{
				if (value != this._isPlayerCountSelected)
				{
					this._isPlayerCountSelected = value;
					base.OnPropertyChanged("IsPlayerCountSelected");
				}
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0001CF25 File Offset: 0x0001B125
		// (set) Token: 0x0600091F RID: 2335 RVA: 0x0001CF2D File Offset: 0x0001B12D
		[DataSourceProperty]
		public bool IsFirstFactionSelected
		{
			get
			{
				return this._isFirstFactionSelected;
			}
			set
			{
				if (value != this._isFirstFactionSelected)
				{
					this._isFirstFactionSelected = value;
					base.OnPropertyChanged("IsFirstFactionSelected");
				}
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001CF4A File Offset: 0x0001B14A
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0001CF52 File Offset: 0x0001B152
		[DataSourceProperty]
		public bool IsGameTypeSelected
		{
			get
			{
				return this._isGameTypeSelected;
			}
			set
			{
				if (value != this._isGameTypeSelected)
				{
					this._isGameTypeSelected = value;
					base.OnPropertyChanged("IsGameTypeSelected");
				}
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0001CF6F File Offset: 0x0001B16F
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0001CF77 File Offset: 0x0001B177
		[DataSourceProperty]
		public bool IsSecondFactionSelected
		{
			get
			{
				return this._isSecondFactionSelected;
			}
			set
			{
				if (value != this._isSecondFactionSelected)
				{
					this._isSecondFactionSelected = value;
					base.OnPropertyChanged("IsSecondFactionSelected");
				}
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x0001CF94 File Offset: 0x0001B194
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x0001CF9C File Offset: 0x0001B19C
		[DataSourceProperty]
		public bool IsRegionSelected
		{
			get
			{
				return this._isRegionSelected;
			}
			set
			{
				if (value != this._isRegionSelected)
				{
					this._isRegionSelected = value;
					base.OnPropertyChanged("IsRegionSelected");
				}
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x0001CFB9 File Offset: 0x0001B1B9
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x0001CFC1 File Offset: 0x0001B1C1
		[DataSourceProperty]
		public bool IsPremadeMatchTypeSelected
		{
			get
			{
				return this._isPremadeMatchTypeSelected;
			}
			set
			{
				if (value != this._isPremadeMatchTypeSelected)
				{
					this._isPremadeMatchTypeSelected = value;
					base.OnPropertyChanged("IsPremadeMatchTypeSelected");
				}
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001CFDE File Offset: 0x0001B1DE
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0001CFE6 File Offset: 0x0001B1E6
		[DataSourceProperty]
		public bool IsHostSelected
		{
			get
			{
				return this._isHostSelected;
			}
			set
			{
				if (value != this._isHostSelected)
				{
					this._isHostSelected = value;
					base.OnPropertyChanged("IsHostSelected");
				}
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0001D003 File Offset: 0x0001B203
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x0001D00B File Offset: 0x0001B20B
		[DataSourceProperty]
		public bool IsPingSelected
		{
			get
			{
				return this._isPingSelected;
			}
			set
			{
				if (value != this._isPingSelected)
				{
					this._isPingSelected = value;
					base.OnPropertyChanged("IsPingSelected");
				}
			}
		}

		// Token: 0x0400042E RID: 1070
		private MBBindingList<MPCustomGameItemVM> _listToControl;

		// Token: 0x04000430 RID: 1072
		private readonly MPCustomGameSortControllerVM.ItemComparer[] _sortComparers;

		// Token: 0x04000431 RID: 1073
		private readonly int _numberOfSortOptions;

		// Token: 0x04000432 RID: 1074
		private bool _isPremadeMatchesList;

		// Token: 0x04000433 RID: 1075
		private bool _isPingInfoAvailable;

		// Token: 0x04000434 RID: 1076
		private int _currentSortState;

		// Token: 0x04000435 RID: 1077
		private bool _isFavoritesSelected;

		// Token: 0x04000436 RID: 1078
		private bool _isServerNameSelected;

		// Token: 0x04000437 RID: 1079
		private bool _isGameTypeSelected;

		// Token: 0x04000438 RID: 1080
		private bool _isPlayerCountSelected;

		// Token: 0x04000439 RID: 1081
		private bool _isPasswordSelected;

		// Token: 0x0400043A RID: 1082
		private bool _isFirstFactionSelected;

		// Token: 0x0400043B RID: 1083
		private bool _isSecondFactionSelected;

		// Token: 0x0400043C RID: 1084
		private bool _isRegionSelected;

		// Token: 0x0400043D RID: 1085
		private bool _isPremadeMatchTypeSelected;

		// Token: 0x0400043E RID: 1086
		private bool _isHostSelected;

		// Token: 0x0400043F RID: 1087
		private bool _isPingSelected;

		// Token: 0x0200012F RID: 303
		public enum SortState
		{
			// Token: 0x04000965 RID: 2405
			Default,
			// Token: 0x04000966 RID: 2406
			Ascending,
			// Token: 0x04000967 RID: 2407
			Descending
		}

		// Token: 0x02000130 RID: 304
		public enum CustomServerSortOption
		{
			// Token: 0x04000969 RID: 2409
			SortOptionsBeginExclusive = -1,
			// Token: 0x0400096A RID: 2410
			Name,
			// Token: 0x0400096B RID: 2411
			GameType,
			// Token: 0x0400096C RID: 2412
			PlayerCount,
			// Token: 0x0400096D RID: 2413
			PasswordProtection,
			// Token: 0x0400096E RID: 2414
			FirstFaction,
			// Token: 0x0400096F RID: 2415
			SecondFaction,
			// Token: 0x04000970 RID: 2416
			Region,
			// Token: 0x04000971 RID: 2417
			PremadeMatchType,
			// Token: 0x04000972 RID: 2418
			Host,
			// Token: 0x04000973 RID: 2419
			Ping,
			// Token: 0x04000974 RID: 2420
			Favorite,
			// Token: 0x04000975 RID: 2421
			SortOptionsEndExclusive
		}

		// Token: 0x02000131 RID: 305
		private abstract class ItemComparer : IComparer<MPCustomGameItemVM>
		{
			// Token: 0x0600121F RID: 4639 RVA: 0x00038CAA File Offset: 0x00036EAA
			public void SetSortMode(bool isAscending)
			{
				this._isAscending = isAscending;
			}

			// Token: 0x06001220 RID: 4640
			public abstract int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y);

			// Token: 0x04000976 RID: 2422
			protected bool _isAscending;
		}

		// Token: 0x02000132 RID: 306
		private class ServerNameComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001222 RID: 4642 RVA: 0x00038CBB File Offset: 0x00036EBB
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.NameText.CompareTo(x.NameText) * -1;
				}
				return y.NameText.CompareTo(x.NameText);
			}
		}

		// Token: 0x02000133 RID: 307
		private class GameTypeComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001224 RID: 4644 RVA: 0x00038CF2 File Offset: 0x00036EF2
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.GameTypeText.CompareTo(x.GameTypeText) * -1;
				}
				return y.GameTypeText.CompareTo(x.GameTypeText);
			}
		}

		// Token: 0x02000134 RID: 308
		private class PlayerCountComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001226 RID: 4646 RVA: 0x00038D2C File Offset: 0x00036F2C
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.PlayerCount.CompareTo(x.PlayerCount) * -1;
				}
				return y.PlayerCount.CompareTo(x.PlayerCount);
			}
		}

		// Token: 0x02000135 RID: 309
		private class PasswordComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001228 RID: 4648 RVA: 0x00038D74 File Offset: 0x00036F74
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.IsPasswordProtected.CompareTo(x.IsPasswordProtected) * -1;
				}
				return y.IsPasswordProtected.CompareTo(x.IsPasswordProtected);
			}
		}

		// Token: 0x02000136 RID: 310
		private class FirstFactionComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x0600122A RID: 4650 RVA: 0x00038DBC File Offset: 0x00036FBC
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.FirstFactionName.CompareTo(x.FirstFactionName) * -1;
				}
				return y.FirstFactionName.CompareTo(x.FirstFactionName);
			}
		}

		// Token: 0x02000137 RID: 311
		private class SecondFactionComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x0600122C RID: 4652 RVA: 0x00038DF3 File Offset: 0x00036FF3
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.SecondFactionName.CompareTo(x.SecondFactionName) * -1;
				}
				return y.SecondFactionName.CompareTo(x.SecondFactionName);
			}
		}

		// Token: 0x02000138 RID: 312
		private class RegionComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x0600122E RID: 4654 RVA: 0x00038E2A File Offset: 0x0003702A
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.RegionName.CompareTo(x.RegionName) * -1;
				}
				return y.RegionName.CompareTo(x.RegionName);
			}
		}

		// Token: 0x02000139 RID: 313
		private class PremadeMatchTypeComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001230 RID: 4656 RVA: 0x00038E61 File Offset: 0x00037061
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (this._isAscending)
				{
					return y.PremadeMatchTypeText.CompareTo(x.PremadeMatchTypeText) * -1;
				}
				return y.PremadeMatchTypeText.CompareTo(x.PremadeMatchTypeText);
			}
		}

		// Token: 0x0200013A RID: 314
		private class HostComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001232 RID: 4658 RVA: 0x00038E98 File Offset: 0x00037098
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				if (!(y.HostText == x.HostText))
				{
					string hostText = y.HostText;
					return ((hostText != null) ? hostText.CompareTo(x.HostText) : -1) * (this._isAscending ? -1 : 1);
				}
				return 0;
			}
		}

		// Token: 0x0200013B RID: 315
		private class PingComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001234 RID: 4660 RVA: 0x00038EDC File Offset: 0x000370DC
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				int num = this._isAscending ? -1 : 1;
				if (y.PingText == x.PingText)
				{
					return 0;
				}
				if (y.PingText == "-" || y.PingText == null)
				{
					return num;
				}
				if (x.PingText == "-" || x.PingText == null)
				{
					return num * -1;
				}
				return (int)(long.Parse(y.PingText) - long.Parse(x.PingText)) * num;
			}
		}

		// Token: 0x0200013C RID: 316
		private class FavoriteComparer : MPCustomGameSortControllerVM.ItemComparer
		{
			// Token: 0x06001236 RID: 4662 RVA: 0x00038F68 File Offset: 0x00037168
			public override int Compare(MPCustomGameItemVM x, MPCustomGameItemVM y)
			{
				return y.IsFavorite.CompareTo(x.IsFavorite) * (this._isAscending ? -1 : 1);
			}
		}
	}
}
