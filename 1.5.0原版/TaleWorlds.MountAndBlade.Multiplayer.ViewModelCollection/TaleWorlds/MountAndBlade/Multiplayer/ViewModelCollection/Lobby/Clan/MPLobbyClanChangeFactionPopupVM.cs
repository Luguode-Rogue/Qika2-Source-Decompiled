using System;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x02000066 RID: 102
	public class MPLobbyClanChangeFactionPopupVM : ViewModel
	{
		// Token: 0x060009C7 RID: 2503 RVA: 0x0001E80B File Offset: 0x0001CA0B
		public MPLobbyClanChangeFactionPopupVM()
		{
			this.PrepareFactionsList();
			this.CanChangeFaction = false;
			this.RefreshValues();
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0001E826 File Offset: 0x0001CA26
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=ghjSIyIL}Choose Culture", null).ToString();
			this.ApplyText = new TextObject("{=BAaS5Dkc}Apply", null).ToString();
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0001E85C File Offset: 0x0001CA5C
		private void PrepareFactionsList()
		{
			this._selectedFaction = null;
			this.FactionsList = new MBBindingList<MPCultureItemVM>
			{
				new MPCultureItemVM(Game.Current.ObjectManager.GetObject<BasicCultureObject>("vlandia").StringId, new Action<MPCultureItemVM>(this.OnFactionSelection)),
				new MPCultureItemVM(Game.Current.ObjectManager.GetObject<BasicCultureObject>("sturgia").StringId, new Action<MPCultureItemVM>(this.OnFactionSelection)),
				new MPCultureItemVM(Game.Current.ObjectManager.GetObject<BasicCultureObject>("empire").StringId, new Action<MPCultureItemVM>(this.OnFactionSelection)),
				new MPCultureItemVM(Game.Current.ObjectManager.GetObject<BasicCultureObject>("battania").StringId, new Action<MPCultureItemVM>(this.OnFactionSelection)),
				new MPCultureItemVM(Game.Current.ObjectManager.GetObject<BasicCultureObject>("khuzait").StringId, new Action<MPCultureItemVM>(this.OnFactionSelection)),
				new MPCultureItemVM(Game.Current.ObjectManager.GetObject<BasicCultureObject>("aserai").StringId, new Action<MPCultureItemVM>(this.OnFactionSelection))
			};
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0001E99C File Offset: 0x0001CB9C
		private void OnFactionSelection(MPCultureItemVM faction)
		{
			if (faction != this._selectedFaction)
			{
				if (this._selectedFaction != null)
				{
					this._selectedFaction.IsSelected = false;
				}
				this._selectedFaction = faction;
				if (this._selectedFaction != null)
				{
					this._selectedFaction.IsSelected = true;
					this.CanChangeFaction = true;
				}
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0001E9E8 File Offset: 0x0001CBE8
		public void ExecuteOpenPopup()
		{
			this.IsSelected = true;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0001E9F1 File Offset: 0x0001CBF1
		public void ExecuteClosePopup()
		{
			this.IsSelected = false;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0001E9FC File Offset: 0x0001CBFC
		public async void ExecuteChangeFaction()
		{
			BasicCultureObject @object = Game.Current.ObjectManager.GetObject<BasicCultureObject>(this._selectedFaction.CultureCode);
			Banner banner = new Banner(NetworkMain.GameClient.ClanInfo.Sigil);
			banner.ChangeIconColors(@object.ForegroundColor1);
			banner.ChangePrimaryColor(@object.BackgroundColor1);
			bool flag = await NetworkMain.GameClient.ChangeClanSigil(banner.Serialize());
			bool sigilSuccess = flag;
			bool flag2 = await NetworkMain.GameClient.ChangeClanFaction(this._selectedFaction.CultureCode);
			if (sigilSuccess && flag2)
			{
				this.ExecuteClosePopup();
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0001EA35 File Offset: 0x0001CC35
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey == null)
			{
				return;
			}
			doneInputKey.OnFinalize();
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0001EA5E File Offset: 0x0001CC5E
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0001EA6D File Offset: 0x0001CC6D
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x0001EA84 File Offset: 0x0001CC84
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChanged("CancelInputKey");
				}
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0001EAA1 File Offset: 0x0001CCA1
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x0001EAA9 File Offset: 0x0001CCA9
		[DataSourceProperty]
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChanged("DoneInputKey");
				}
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0001EAC6 File Offset: 0x0001CCC6
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0001EACE File Offset: 0x0001CCCE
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
					base.OnPropertyChanged("IsSelected");
				}
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0001EAEB File Offset: 0x0001CCEB
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x0001EAF3 File Offset: 0x0001CCF3
		[DataSourceProperty]
		public bool CanChangeFaction
		{
			get
			{
				return this._canChangeFaction;
			}
			set
			{
				if (value != this._canChangeFaction)
				{
					this._canChangeFaction = value;
					base.OnPropertyChanged("CanChangeFaction");
				}
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0001EB10 File Offset: 0x0001CD10
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0001EB18 File Offset: 0x0001CD18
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
					base.OnPropertyChanged("TitleText");
				}
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0001EB3A File Offset: 0x0001CD3A
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0001EB42 File Offset: 0x0001CD42
		[DataSourceProperty]
		public string ApplyText
		{
			get
			{
				return this._applyText;
			}
			set
			{
				if (value != this._applyText)
				{
					this._applyText = value;
					base.OnPropertyChanged("ApplyText");
				}
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0001EB64 File Offset: 0x0001CD64
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0001EB6C File Offset: 0x0001CD6C
		[DataSourceProperty]
		public MBBindingList<MPCultureItemVM> FactionsList
		{
			get
			{
				return this._factionsList;
			}
			set
			{
				if (value != this._factionsList)
				{
					this._factionsList = value;
					base.OnPropertyChanged("FactionsList");
				}
			}
		}

		// Token: 0x04000483 RID: 1155
		private MPCultureItemVM _selectedFaction;

		// Token: 0x04000484 RID: 1156
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000485 RID: 1157
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000486 RID: 1158
		private bool _isSelected;

		// Token: 0x04000487 RID: 1159
		private bool _canChangeFaction;

		// Token: 0x04000488 RID: 1160
		private string _titleText;

		// Token: 0x04000489 RID: 1161
		private string _applyText;

		// Token: 0x0400048A RID: 1162
		private MBBindingList<MPCultureItemVM> _factionsList;
	}
}
