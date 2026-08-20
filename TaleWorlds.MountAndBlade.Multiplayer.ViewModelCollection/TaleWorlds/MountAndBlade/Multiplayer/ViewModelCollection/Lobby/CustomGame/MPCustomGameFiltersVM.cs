using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Diamond.Lobby;
using TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.CustomGame
{
	// Token: 0x0200005E RID: 94
	public class MPCustomGameFiltersVM : ViewModel
	{
		// Token: 0x060008B7 RID: 2231 RVA: 0x0001BDB8 File Offset: 0x00019FB8
		public MPCustomGameFiltersVM()
		{
			this.SearchText = string.Empty;
			MBBindingList<MPCustomGameFilterItemVM> mbbindingList = new MBBindingList<MPCustomGameFilterItemVM>();
			mbbindingList.Add(new MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType.IsOfficial, new TextObject("{=Tlc2buKG}Is Official", null), (GameServerEntry x) => x.IsOfficial, new Action(this.OnAnyFilterChange)));
			mbbindingList.Add(new MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType.HasPlayers, new TextObject("{=aB4Md0if}Has players", null), (GameServerEntry x) => x.PlayerCount > 0, new Action(this.OnAnyFilterChange)));
			mbbindingList.Add(new MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType.HasPasswordProtection, new TextObject("{=v6J8ILV3}No password", null), (GameServerEntry x) => !x.PasswordProtected, new Action(this.OnAnyFilterChange)));
			mbbindingList.Add(new MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType.NotFull, new TextObject("{=W4DLzPSb}Server not full", null), (GameServerEntry x) => x.MaxPlayerCount - x.PlayerCount > 0, new Action(this.OnAnyFilterChange)));
			mbbindingList.Add(new MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType.ModuleCompatible, new TextObject("{=CNR4cZwZ}Modules compatible", null), new Func<GameServerEntry, bool>(this.FilterByCompatibleModules), new Action(this.OnAnyFilterChange)));
			mbbindingList.Add(new MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType.Favorite, new TextObject("{=BDdVhfuJ}Favorite", null), new Func<GameServerEntry, bool>(this.FilterByFavorites), new Action(this.OnAnyFilterChange)));
			this.Items = mbbindingList;
			this.RefreshValues();
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001BF50 File Offset: 0x0001A150
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=OwqFpPwa}Filters", null).ToString();
			this.SearchInitialText = new TextObject("{=NLKmdNbt}Search", null).ToString();
			this.Items.ApplyActionOnAllItems(delegate(MPCustomGameFilterItemVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0001BFBC File Offset: 0x0001A1BC
		public List<GameServerEntry> GetFilteredServerList(IEnumerable<GameServerEntry> unfilteredList)
		{
			List<GameServerEntry> list = unfilteredList.ToList<GameServerEntry>();
			IEnumerable<MPCustomGameFilterItemVM> enabledFilterItems = from filterItem in this.Items
			where filterItem.IsSelected
			select filterItem;
			if (enabledFilterItems.Any<MPCustomGameFilterItemVM>())
			{
				list.RemoveAll((GameServerEntry s) => enabledFilterItems.Any((MPCustomGameFilterItemVM fi) => !fi.GetIsApplicaple(s)));
			}
			if (!string.IsNullOrEmpty(this.SearchText))
			{
				list = (from i in list
				where i.ServerName.IndexOf(this.SearchText, StringComparison.OrdinalIgnoreCase) >= 0
				select i).ToList<GameServerEntry>();
			}
			return list;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0001C053 File Offset: 0x0001A253
		private bool FilterByCompatibleModules(GameServerEntry serverEntry)
		{
			return NetworkMain.GameClient.LoadedUnofficialModules.IsCompatibleWith(serverEntry.LoadedModules, serverEntry.AllowsOptionalModules);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0001C070 File Offset: 0x0001A270
		private bool FilterByFavorites(GameServerEntry serverEntry)
		{
			FavoriteServerData favoriteServerData;
			return MultiplayerLocalDataManager.Instance.FavoriteServers.TryGetServerData(serverEntry, out favoriteServerData);
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0001C08F File Offset: 0x0001A28F
		private void OnAnyFilterChange()
		{
			Action onFiltersApplied = this.OnFiltersApplied;
			if (onFiltersApplied == null)
			{
				return;
			}
			onFiltersApplied();
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0001C0A1 File Offset: 0x0001A2A1
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0001C0A9 File Offset: 0x0001A2A9
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0001C0CC File Offset: 0x0001A2CC
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0001C0D4 File Offset: 0x0001A2D4
		[DataSourceProperty]
		public string SearchInitialText
		{
			get
			{
				return this._searchInitialText;
			}
			set
			{
				if (value != this._searchInitialText)
				{
					this._searchInitialText = value;
					base.OnPropertyChangedWithValue<string>(value, "SearchInitialText");
				}
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0001C0F7 File Offset: 0x0001A2F7
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0001C0FF File Offset: 0x0001A2FF
		[DataSourceProperty]
		public string SearchText
		{
			get
			{
				return this._searchText;
			}
			set
			{
				if (value != this._searchText)
				{
					this._searchText = value;
					base.OnPropertyChangedWithValue<string>(value, "SearchText");
					this.OnAnyFilterChange();
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0001C128 File Offset: 0x0001A328
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0001C130 File Offset: 0x0001A330
		[DataSourceProperty]
		public MBBindingList<MPCustomGameFilterItemVM> Items
		{
			get
			{
				return this._items;
			}
			set
			{
				if (value != this._items)
				{
					this._items = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPCustomGameFilterItemVM>>(value, "Items");
				}
			}
		}

		// Token: 0x0400040C RID: 1036
		public Action OnFiltersApplied;

		// Token: 0x0400040D RID: 1037
		private string _titleText;

		// Token: 0x0400040E RID: 1038
		private string _searchInitialText;

		// Token: 0x0400040F RID: 1039
		private string _searchText;

		// Token: 0x04000410 RID: 1040
		private MBBindingList<MPCustomGameFilterItemVM> _items;

		// Token: 0x02000129 RID: 297
		public enum CustomGameFilterType
		{
			// Token: 0x0400094B RID: 2379
			Name,
			// Token: 0x0400094C RID: 2380
			NotFull,
			// Token: 0x0400094D RID: 2381
			HasPlayers,
			// Token: 0x0400094E RID: 2382
			HasPasswordProtection,
			// Token: 0x0400094F RID: 2383
			IsOfficial,
			// Token: 0x04000950 RID: 2384
			ModuleCompatible,
			// Token: 0x04000951 RID: 2385
			Favorite
		}
	}
}
