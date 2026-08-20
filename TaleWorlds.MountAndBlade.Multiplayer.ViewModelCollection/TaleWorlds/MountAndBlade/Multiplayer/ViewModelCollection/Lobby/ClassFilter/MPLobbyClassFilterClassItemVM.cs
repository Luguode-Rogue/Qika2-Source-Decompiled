using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.ClassFilter
{
	// Token: 0x02000063 RID: 99
	public class MPLobbyClassFilterClassItemVM : ViewModel
	{
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x0001E0BF File Offset: 0x0001C2BF
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0001E0C7 File Offset: 0x0001C2C7
		public MultiplayerClassDivisions.MPHeroClass HeroClass { get; private set; }

		// Token: 0x06000999 RID: 2457 RVA: 0x0001E0D0 File Offset: 0x0001C2D0
		public MPLobbyClassFilterClassItemVM(BasicCultureObject culture, MultiplayerClassDivisions.MPHeroClass heroClass, Action<MPLobbyClassFilterClassItemVM> onSelect)
		{
			this.HeroClass = heroClass;
			this._onSelect = onSelect;
			this.CultureColor = Color.FromUint(culture.Color);
			this.IconType = this.HeroClass.IconType.ToString();
			this.RefreshValues();
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0001E127 File Offset: 0x0001C327
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.HeroClass.HeroName.ToString();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0001E145 File Offset: 0x0001C345
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.HeroClass = null;
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0001E154 File Offset: 0x0001C354
		private void ExecuteSelect()
		{
			if (this._onSelect != null)
			{
				this._onSelect(this);
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x0001E16A File Offset: 0x0001C36A
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x0001E172 File Offset: 0x0001C372
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0001E190 File Offset: 0x0001C390
		// (set) Token: 0x060009A0 RID: 2464 RVA: 0x0001E198 File Offset: 0x0001C398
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
				}
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0001E1B6 File Offset: 0x0001C3B6
		// (set) Token: 0x060009A2 RID: 2466 RVA: 0x0001E1BE File Offset: 0x0001C3BE
		[DataSourceProperty]
		public Color CultureColor
		{
			get
			{
				return this._cultureColor;
			}
			set
			{
				if (value != this._cultureColor)
				{
					this._cultureColor = value;
					base.OnPropertyChangedWithValue(value, "CultureColor");
				}
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x0001E1E1 File Offset: 0x0001C3E1
		// (set) Token: 0x060009A4 RID: 2468 RVA: 0x0001E1E9 File Offset: 0x0001C3E9
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0001E20C File Offset: 0x0001C40C
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x0001E214 File Offset: 0x0001C414
		[DataSourceProperty]
		public string IconType
		{
			get
			{
				return this._iconType;
			}
			set
			{
				if (value != this._iconType)
				{
					this._iconType = value;
					base.OnPropertyChangedWithValue<string>(value, "IconType");
				}
			}
		}

		// Token: 0x0400046B RID: 1131
		private Action<MPLobbyClassFilterClassItemVM> _onSelect;

		// Token: 0x0400046D RID: 1133
		private bool _isEnabled;

		// Token: 0x0400046E RID: 1134
		private bool _isSelected;

		// Token: 0x0400046F RID: 1135
		private Color _cultureColor;

		// Token: 0x04000470 RID: 1136
		private string _name;

		// Token: 0x04000471 RID: 1137
		private string _iconType;
	}
}
