using System;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Clan
{
	// Token: 0x02000073 RID: 115
	public class MPLobbyClanSendPostPopupVM : ViewModel
	{
		// Token: 0x06000B68 RID: 2920 RVA: 0x000227C8 File Offset: 0x000209C8
		public MPLobbyClanSendPostPopupVM(MPLobbyClanSendPostPopupVM.PostPopupMode popupMode)
		{
			this._popupMode = popupMode;
			this.RefreshValues();
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000227E0 File Offset: 0x000209E0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.SendText = new TextObject("{=qTYsYJ9V}Send", null).ToString();
			if (this._popupMode == MPLobbyClanSendPostPopupVM.PostPopupMode.Information)
			{
				this.TitleText = new TextObject("{=zravuI1b}Type Clan Information", null).ToString();
				return;
			}
			if (this._popupMode == MPLobbyClanSendPostPopupVM.PostPopupMode.Announcement)
			{
				this.TitleText = new TextObject("{=g5W32uf4}Type Your Announcement", null).ToString();
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00022847 File Offset: 0x00020A47
		public void ExecuteOpenPopup()
		{
			this.IsSelected = true;
			this.PostData = "";
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0002285B File Offset: 0x00020A5B
		public void ExecuteClosePopup()
		{
			this.IsSelected = false;
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00022864 File Offset: 0x00020A64
		public async void ExecuteSend()
		{
			bool flag;
			if (this._popupMode == MPLobbyClanSendPostPopupVM.PostPopupMode.Information)
			{
				flag = await NetworkMain.GameClient.SetClanInformationText(this.PostData);
			}
			else
			{
				flag = (this._popupMode != MPLobbyClanSendPostPopupVM.PostPopupMode.Announcement || await NetworkMain.GameClient.AddClanAnnouncement(this.PostData));
			}
			if (flag)
			{
				this.ExecuteClosePopup();
			}
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x0002289D File Offset: 0x00020A9D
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

		// Token: 0x06000B6E RID: 2926 RVA: 0x000228C6 File Offset: 0x00020AC6
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x000228D5 File Offset: 0x00020AD5
		public void SetDoneInputKey(HotKey hotKey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x000228E4 File Offset: 0x00020AE4
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x000228EC File Offset: 0x00020AEC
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00022909 File Offset: 0x00020B09
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x00022911 File Offset: 0x00020B11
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0002292E File Offset: 0x00020B2E
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x00022936 File Offset: 0x00020B36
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

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x00022953 File Offset: 0x00020B53
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0002295B File Offset: 0x00020B5B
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0002297D File Offset: 0x00020B7D
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x00022985 File Offset: 0x00020B85
		[DataSourceProperty]
		public string PostData
		{
			get
			{
				return this._postData;
			}
			set
			{
				if (value != this._postData)
				{
					this._postData = value;
					base.OnPropertyChanged("PostData");
				}
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x000229A7 File Offset: 0x00020BA7
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x000229AF File Offset: 0x00020BAF
		[DataSourceProperty]
		public string SendText
		{
			get
			{
				return this._sendText;
			}
			set
			{
				if (value != this._sendText)
				{
					this._sendText = value;
					base.OnPropertyChanged("SendText");
				}
			}
		}

		// Token: 0x0400052E RID: 1326
		private MPLobbyClanSendPostPopupVM.PostPopupMode _popupMode;

		// Token: 0x0400052F RID: 1327
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000530 RID: 1328
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000531 RID: 1329
		private bool _isSelected;

		// Token: 0x04000532 RID: 1330
		private string _titleText;

		// Token: 0x04000533 RID: 1331
		private string _postData;

		// Token: 0x04000534 RID: 1332
		private string _sendText;

		// Token: 0x0200015E RID: 350
		public enum PostPopupMode
		{
			// Token: 0x040009D5 RID: 2517
			Information,
			// Token: 0x040009D6 RID: 2518
			Announcement
		}
	}
}
