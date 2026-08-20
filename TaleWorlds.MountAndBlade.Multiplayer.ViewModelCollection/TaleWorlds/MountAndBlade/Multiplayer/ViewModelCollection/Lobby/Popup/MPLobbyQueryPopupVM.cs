using System;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Popup
{
	// Token: 0x02000041 RID: 65
	public class MPLobbyQueryPopupVM : ViewModel
	{
		// Token: 0x06000634 RID: 1588 RVA: 0x00014534 File Offset: 0x00012734
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject titleObj = this._titleObj;
			this.Title = (((titleObj != null) ? titleObj.ToString() : null) ?? "");
			TextObject messageObj = this._messageObj;
			this.Message = (((messageObj != null) ? messageObj.ToString() : null) ?? "");
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00014589 File Offset: 0x00012789
		public void ShowMessage(TextObject title, TextObject message)
		{
			this.IsEnabled = true;
			this._titleObj = title;
			this._messageObj = message;
			this.RefreshValues();
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000145A6 File Offset: 0x000127A6
		public void ShowInquiry(TextObject title, TextObject message, Action onAccepted, Action onDeclined)
		{
			this.IsEnabled = true;
			this.IsInquiry = true;
			this._titleObj = title;
			this._messageObj = message;
			this._onAccepted = onAccepted;
			this._onDeclined = onDeclined;
			this.RefreshValues();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000145D9 File Offset: 0x000127D9
		public void ExecuteAccept()
		{
			this.IsEnabled = false;
			this.IsInquiry = false;
			Action onAccepted = this._onAccepted;
			if (onAccepted == null)
			{
				return;
			}
			onAccepted();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x000145F9 File Offset: 0x000127F9
		public void ExecuteDecline()
		{
			this.IsEnabled = false;
			this.IsInquiry = false;
			Action onDeclined = this._onDeclined;
			if (onDeclined == null)
			{
				return;
			}
			onDeclined();
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00014619 File Offset: 0x00012819
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00014621 File Offset: 0x00012821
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
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001463F File Offset: 0x0001283F
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x00014647 File Offset: 0x00012847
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
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00014665 File Offset: 0x00012865
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001466D File Offset: 0x0001286D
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

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001468B File Offset: 0x0001288B
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00014693 File Offset: 0x00012893
		[DataSourceProperty]
		public bool IsInquiry
		{
			get
			{
				return this._isInquiry;
			}
			set
			{
				if (value != this._isInquiry)
				{
					this._isInquiry = value;
					base.OnPropertyChangedWithValue(value, "IsInquiry");
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x000146B1 File Offset: 0x000128B1
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x000146B9 File Offset: 0x000128B9
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x000146DC File Offset: 0x000128DC
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x000146E4 File Offset: 0x000128E4
		[DataSourceProperty]
		public string Message
		{
			get
			{
				return this._message;
			}
			set
			{
				if (value != this._message)
				{
					this._message = value;
					base.OnPropertyChangedWithValue<string>(value, "Message");
				}
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00014707 File Offset: 0x00012907
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00014716 File Offset: 0x00012916
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x040002EC RID: 748
		private TextObject _titleObj;

		// Token: 0x040002ED RID: 749
		private TextObject _messageObj;

		// Token: 0x040002EE RID: 750
		private Action _onAccepted;

		// Token: 0x040002EF RID: 751
		private Action _onDeclined;

		// Token: 0x040002F0 RID: 752
		private InputKeyItemVM _doneInputKey;

		// Token: 0x040002F1 RID: 753
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x040002F2 RID: 754
		private bool _isEnabled;

		// Token: 0x040002F3 RID: 755
		private bool _isInquiry;

		// Token: 0x040002F4 RID: 756
		private string _title;

		// Token: 0x040002F5 RID: 757
		private string _message;
	}
}
