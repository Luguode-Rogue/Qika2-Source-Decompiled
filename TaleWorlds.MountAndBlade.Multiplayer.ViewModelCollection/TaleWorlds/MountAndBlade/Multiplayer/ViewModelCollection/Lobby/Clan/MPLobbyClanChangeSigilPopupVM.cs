using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x02000067 RID: 103
	public class MPLobbyClanChangeSigilPopupVM : ViewModel
	{
		// Token: 0x060009DF RID: 2527 RVA: 0x0001EB89 File Offset: 0x0001CD89
		public MPLobbyClanChangeSigilPopupVM()
		{
			this.PrepareSigilIconsList();
			this.CanChangeSigil = false;
			this.RefreshValues();
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0001EBA4 File Offset: 0x0001CDA4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=q7VcSSbp}Choose Sigil", null).ToString();
			this.ApplyText = new TextObject("{=BAaS5Dkc}Apply", null).ToString();
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
		private void PrepareSigilIconsList()
		{
			this.IconsList = new MBBindingList<MPLobbySigilItemVM>();
			this._selectedSigilIcon = null;
			foreach (BannerIconGroup bannerIconGroup in BannerManager.Instance.BannerIconGroups)
			{
				if (!bannerIconGroup.IsPattern)
				{
					foreach (KeyValuePair<int, BannerIconData> keyValuePair in bannerIconGroup.AvailableIcons)
					{
						MPLobbySigilItemVM item = new MPLobbySigilItemVM(keyValuePair.Key, new Action<MPLobbySigilItemVM>(this.OnSigilIconSelection));
						this.IconsList.Add(item);
					}
				}
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0001ECA4 File Offset: 0x0001CEA4
		private void OnSigilIconSelection(MPLobbySigilItemVM sigilIcon)
		{
			if (sigilIcon != this._selectedSigilIcon)
			{
				if (this._selectedSigilIcon != null)
				{
					this._selectedSigilIcon.IsSelected = false;
				}
				this._selectedSigilIcon = sigilIcon;
				if (this._selectedSigilIcon != null)
				{
					this._selectedSigilIcon.IsSelected = true;
					this.CanChangeSigil = true;
				}
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0001ECF0 File Offset: 0x0001CEF0
		public void ExecuteOpenPopup()
		{
			this.IsSelected = true;
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0001ECF9 File Offset: 0x0001CEF9
		public void ExecuteClosePopup()
		{
			this.IsSelected = false;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0001ED04 File Offset: 0x0001CF04
		public async void ExecuteChangeSigil()
		{
			BasicCultureObject @object = Game.Current.ObjectManager.GetObject<BasicCultureObject>(NetworkMain.GameClient.ClanInfo.Faction);
			Banner banner = new Banner(@object.Banner, @object.BackgroundColor1, @object.ForegroundColor1);
			banner.SetIconMeshId(this._selectedSigilIcon.IconID);
			TaskAwaiter<bool> taskAwaiter = NetworkMain.GameClient.ChangeClanSigil(banner.Serialize()).GetAwaiter();
			if (!taskAwaiter.IsCompleted)
			{
				await taskAwaiter;
				TaskAwaiter<bool> taskAwaiter2;
				taskAwaiter = taskAwaiter2;
				taskAwaiter2 = default(TaskAwaiter<bool>);
			}
			if (taskAwaiter.GetResult())
			{
				this.ExecuteClosePopup();
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0001ED3D File Offset: 0x0001CF3D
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

		// Token: 0x060009E7 RID: 2535 RVA: 0x0001ED66 File Offset: 0x0001CF66
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0001ED75 File Offset: 0x0001CF75
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0001ED84 File Offset: 0x0001CF84
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x0001ED8C File Offset: 0x0001CF8C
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

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0001EDA9 File Offset: 0x0001CFA9
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x0001EDB1 File Offset: 0x0001CFB1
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

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x0001EDCE File Offset: 0x0001CFCE
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x0001EDD6 File Offset: 0x0001CFD6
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

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0001EDF3 File Offset: 0x0001CFF3
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x0001EDFB File Offset: 0x0001CFFB
		[DataSourceProperty]
		public bool CanChangeSigil
		{
			get
			{
				return this._canChangeSigil;
			}
			set
			{
				if (value != this._canChangeSigil)
				{
					this._canChangeSigil = value;
					base.OnPropertyChanged("CanChangeSigil");
				}
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0001EE18 File Offset: 0x0001D018
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x0001EE20 File Offset: 0x0001D020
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

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0001EE42 File Offset: 0x0001D042
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0001EE4A File Offset: 0x0001D04A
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

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0001EE6C File Offset: 0x0001D06C
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0001EE74 File Offset: 0x0001D074
		[DataSourceProperty]
		public MBBindingList<MPLobbySigilItemVM> IconsList
		{
			get
			{
				return this._iconsList;
			}
			set
			{
				if (value != this._iconsList)
				{
					this._iconsList = value;
					base.OnPropertyChanged("IconsList");
				}
			}
		}

		// Token: 0x0400048B RID: 1163
		private MPLobbySigilItemVM _selectedSigilIcon;

		// Token: 0x0400048C RID: 1164
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x0400048D RID: 1165
		private InputKeyItemVM _doneInputKey;

		// Token: 0x0400048E RID: 1166
		private bool _isSelected;

		// Token: 0x0400048F RID: 1167
		private bool _canChangeSigil;

		// Token: 0x04000490 RID: 1168
		private string _titleText;

		// Token: 0x04000491 RID: 1169
		private string _applyText;

		// Token: 0x04000492 RID: 1170
		private MBBindingList<MPLobbySigilItemVM> _iconsList;
	}
}
