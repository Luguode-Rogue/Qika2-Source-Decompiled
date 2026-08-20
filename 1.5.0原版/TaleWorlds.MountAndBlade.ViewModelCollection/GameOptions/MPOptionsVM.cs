using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x02000070 RID: 112
	public class MPOptionsVM : OptionsVM
	{
		// Token: 0x060008B7 RID: 2231 RVA: 0x0001D229 File Offset: 0x0001B429
		public MPOptionsVM(bool autoHandleClose, Action onChangeBrightnessRequest, Action onChangeExposureRequest, Action<KeyOptionVM> onKeybindRequest) : base(autoHandleClose, OptionsVM.OptionsMode.Multiplayer, onKeybindRequest, onChangeBrightnessRequest, onChangeExposureRequest)
		{
			this.RefreshValues();
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0001D25F File Offset: 0x0001B45F
		public MPOptionsVM(Action onClose, Action<KeyOptionVM> onKeybindRequest) : base(OptionsVM.OptionsMode.Multiplayer, onClose, onKeybindRequest, null, null)
		{
			this.RefreshValues();
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0001D294 File Offset: 0x0001B494
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ApplyText = new TextObject("{=BAaS5Dkc}Apply", null).ToString();
			this.RevertText = new TextObject("{=Npqlj5Ln}Revert Changes", null).ToString();
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0001D2C8 File Offset: 0x0001B4C8
		public new void ExecuteCancel()
		{
			base.ExecuteCancel();
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0001D2D0 File Offset: 0x0001B4D0
		public void ExecuteApply()
		{
			bool flag = base.IsOptionsChanged();
			base.OnDone();
			InformationManager.DisplayMessage(new InformationMessage(flag ? this._changesAppliedTextObject.ToString() : this._noChangesMadeTextObject.ToString()));
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0001D302 File Offset: 0x0001B502
		public void ForceCancel()
		{
			base.HandleCancel(false);
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060008BD RID: 2237 RVA: 0x0001D30B File Offset: 0x0001B50B
		// (set) Token: 0x060008BE RID: 2238 RVA: 0x0001D313 File Offset: 0x0001B513
		[DataSourceProperty]
		public bool AreHotkeysEnabled
		{
			get
			{
				return this._areHotkeysEnabled;
			}
			set
			{
				if (value != this._areHotkeysEnabled)
				{
					this._areHotkeysEnabled = value;
					base.OnPropertyChangedWithValue(value, "AreHotkeysEnabled");
				}
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0001D331 File Offset: 0x0001B531
		// (set) Token: 0x060008C0 RID: 2240 RVA: 0x0001D339 File Offset: 0x0001B539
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

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060008C1 RID: 2241 RVA: 0x0001D357 File Offset: 0x0001B557
		// (set) Token: 0x060008C2 RID: 2242 RVA: 0x0001D35F File Offset: 0x0001B55F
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
					base.OnPropertyChangedWithValue<string>(value, "ApplyText");
				}
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060008C3 RID: 2243 RVA: 0x0001D382 File Offset: 0x0001B582
		// (set) Token: 0x060008C4 RID: 2244 RVA: 0x0001D38A File Offset: 0x0001B58A
		[DataSourceProperty]
		public string RevertText
		{
			get
			{
				return this._revertText;
			}
			set
			{
				if (value != this._revertText)
				{
					this._revertText = value;
					base.OnPropertyChangedWithValue<string>(value, "RevertText");
				}
			}
		}

		// Token: 0x040003E9 RID: 1001
		private TextObject _changesAppliedTextObject = new TextObject("{=SfsnlbyK}Changes applied.", null);

		// Token: 0x040003EA RID: 1002
		private TextObject _noChangesMadeTextObject = new TextObject("{=jS5rrX8M}There are no changes to apply.", null);

		// Token: 0x040003EB RID: 1003
		private bool _areHotkeysEnabled;

		// Token: 0x040003EC RID: 1004
		private bool _isEnabled;

		// Token: 0x040003ED RID: 1005
		private string _applyText;

		// Token: 0x040003EE RID: 1006
		private string _revertText;
	}
}
