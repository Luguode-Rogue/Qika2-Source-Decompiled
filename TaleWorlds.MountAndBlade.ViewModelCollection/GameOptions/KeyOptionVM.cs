using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x0200006F RID: 111
	public abstract class KeyOptionVM : ViewModel
	{
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0001D0CF File Offset: 0x0001B2CF
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0001D0D7 File Offset: 0x0001B2D7
		public Key CurrentKey
		{
			get
			{
				return this._currentKey;
			}
			protected set
			{
				this._currentKey = value;
				this.UpdateIsChanged();
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0001D0E6 File Offset: 0x0001B2E6
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x0001D0EE File Offset: 0x0001B2EE
		public Key Key
		{
			get
			{
				return this._key;
			}
			protected set
			{
				this._key = value;
				this.UpdateIsChanged();
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0001D0FD File Offset: 0x0001B2FD
		public KeyOptionVM(string groupId, string id, Action<KeyOptionVM> onKeybindRequest)
		{
			this._groupId = groupId;
			this._id = id;
			this._onKeybindRequest = onKeybindRequest;
			this.RevertHint = new HintViewModel(new TextObject("{=ftM2TjQ5}Revert changes", null), null);
		}

		// Token: 0x060008A6 RID: 2214
		public abstract void Set(InputKey newKey);

		// Token: 0x060008A7 RID: 2215
		public abstract void Update();

		// Token: 0x060008A8 RID: 2216
		public abstract void OnDone();

		// Token: 0x060008A9 RID: 2217
		public abstract void ExecuteRevert();

		// Token: 0x060008AA RID: 2218
		internal abstract void UpdateIsChanged();

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0001D131 File Offset: 0x0001B331
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0001D139 File Offset: 0x0001B339
		[DataSourceProperty]
		public string OptionValueText
		{
			get
			{
				return this._optionValueText;
			}
			set
			{
				if (value != this._optionValueText)
				{
					this._optionValueText = value;
					base.OnPropertyChangedWithValue<string>(value, "OptionValueText");
				}
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0001D15C File Offset: 0x0001B35C
		// (set) Token: 0x060008AE RID: 2222 RVA: 0x0001D164 File Offset: 0x0001B364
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0001D187 File Offset: 0x0001B387
		// (set) Token: 0x060008B0 RID: 2224 RVA: 0x0001D18F File Offset: 0x0001B38F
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

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0001D1B2 File Offset: 0x0001B3B2
		// (set) Token: 0x060008B2 RID: 2226 RVA: 0x0001D1BA File Offset: 0x0001B3BA
		[DataSourceProperty]
		public bool IsChanged
		{
			get
			{
				return this._isChanged;
			}
			set
			{
				if (value != this._isChanged)
				{
					this._isChanged = value;
					base.OnPropertyChangedWithValue(value, "IsChanged");
				}
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x0001D1D8 File Offset: 0x0001B3D8
		// (set) Token: 0x060008B4 RID: 2228 RVA: 0x0001D1E0 File Offset: 0x0001B3E0
		[DataSourceProperty]
		public HintViewModel RevertHint
		{
			get
			{
				return this._revertHint;
			}
			set
			{
				if (value != this._revertHint)
				{
					this._revertHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "RevertHint");
				}
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0001D1FE File Offset: 0x0001B3FE
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0001D206 File Offset: 0x0001B406
		[DataSourceProperty]
		public string ExtraInformationText
		{
			get
			{
				return this._extraInformationText;
			}
			set
			{
				if (value != this._extraInformationText)
				{
					this._extraInformationText = value;
					base.OnPropertyChangedWithValue<string>(value, "ExtraInformationText");
				}
			}
		}

		// Token: 0x040003DE RID: 990
		private Key _currentKey;

		// Token: 0x040003DF RID: 991
		private Key _key;

		// Token: 0x040003E0 RID: 992
		protected readonly string _groupId;

		// Token: 0x040003E1 RID: 993
		protected readonly string _id;

		// Token: 0x040003E2 RID: 994
		protected readonly Action<KeyOptionVM> _onKeybindRequest;

		// Token: 0x040003E3 RID: 995
		private string _optionValueText;

		// Token: 0x040003E4 RID: 996
		private string _name;

		// Token: 0x040003E5 RID: 997
		private string _description;

		// Token: 0x040003E6 RID: 998
		private string _extraInformationText;

		// Token: 0x040003E7 RID: 999
		private bool _isChanged;

		// Token: 0x040003E8 RID: 1000
		private HintViewModel _revertHint;
	}
}
