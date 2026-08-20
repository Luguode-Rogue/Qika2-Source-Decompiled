using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.CustomGame
{
	// Token: 0x0200005D RID: 93
	public class MPCustomGameFilterItemVM : ViewModel
	{
		// Token: 0x060008AF RID: 2223 RVA: 0x0001BC21 File Offset: 0x00019E21
		public MPCustomGameFilterItemVM(MPCustomGameFiltersVM.CustomGameFilterType filterType, TextObject description, Func<GameServerEntry, bool> getFilterApplicaple, Action onSelectionChange)
		{
			this._filterType = filterType;
			this._descriptionObj = description;
			this.GetIsApplicaple = getFilterApplicaple;
			this._onSelectionChange = onSelectionChange;
			this.SetInitialState();
			this.RefreshValues();
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0001BC52 File Offset: 0x00019E52
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Description = this._descriptionObj.ToString();
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0001BC6C File Offset: 0x00019E6C
		private void SetInitialState()
		{
			switch (this._filterType)
			{
			case MPCustomGameFiltersVM.CustomGameFilterType.NotFull:
				this.IsSelected = BannerlordConfig.HideFullServers;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.HasPlayers:
				this.IsSelected = BannerlordConfig.HideEmptyServers;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.HasPasswordProtection:
				this.IsSelected = BannerlordConfig.HidePasswordProtectedServers;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.IsOfficial:
				this.IsSelected = BannerlordConfig.HideUnofficialServers;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.ModuleCompatible:
				this.IsSelected = BannerlordConfig.HideModuleIncompatibleServers;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.Favorite:
				this.IsSelected = BannerlordConfig.ShowOnlyFavoriteServers;
				return;
			default:
				return;
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0001BCE8 File Offset: 0x00019EE8
		private void OnToggled()
		{
			this._onSelectionChange();
			switch (this._filterType)
			{
			case MPCustomGameFiltersVM.CustomGameFilterType.NotFull:
				BannerlordConfig.HideFullServers = this.IsSelected;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.HasPlayers:
				BannerlordConfig.HideEmptyServers = this.IsSelected;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.HasPasswordProtection:
				BannerlordConfig.HidePasswordProtectedServers = this.IsSelected;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.IsOfficial:
				BannerlordConfig.HideUnofficialServers = this.IsSelected;
				return;
			case MPCustomGameFiltersVM.CustomGameFilterType.ModuleCompatible:
				BannerlordConfig.HideModuleIncompatibleServers = this.IsSelected;
				return;
			default:
				return;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0001BD5F File Offset: 0x00019F5F
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0001BD67 File Offset: 0x00019F67
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
					this.OnToggled();
				}
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0001BD8B File Offset: 0x00019F8B
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0001BD93 File Offset: 0x00019F93
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x04000406 RID: 1030
		public readonly Func<GameServerEntry, bool> GetIsApplicaple;

		// Token: 0x04000407 RID: 1031
		public readonly Action _onSelectionChange;

		// Token: 0x04000408 RID: 1032
		private readonly TextObject _descriptionObj;

		// Token: 0x04000409 RID: 1033
		private MPCustomGameFiltersVM.CustomGameFilterType _filterType;

		// Token: 0x0400040A RID: 1034
		private bool _isSelected;

		// Token: 0x0400040B RID: 1035
		private string _description;
	}
}
