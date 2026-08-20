using System;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.Input
{
	// Token: 0x020000A0 RID: 160
	public class InputKeyItemVM : ViewModel
	{
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x0003F378 File Offset: 0x0003D578
		// (set) Token: 0x06000F22 RID: 3874 RVA: 0x0003F380 File Offset: 0x0003D580
		public GameKey GameKey { get; private set; }

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x0003F389 File Offset: 0x0003D589
		// (set) Token: 0x06000F24 RID: 3876 RVA: 0x0003F391 File Offset: 0x0003D591
		public HotKey HotKey { get; private set; }

		// Token: 0x06000F25 RID: 3877 RVA: 0x0003F39A File Offset: 0x0003D59A
		private InputKeyItemVM()
		{
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			HotKeyManager.OnKeybindsChanged += this.OnKeybindsChanged;
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x0003F3D3 File Offset: 0x0003D5D3
		public override void OnFinalize()
		{
			base.OnFinalize();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			HotKeyManager.OnKeybindsChanged -= this.OnKeybindsChanged;
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x0003F40C File Offset: 0x0003D60C
		private void OnGamepadActiveStateChanged()
		{
			this.ForceRefresh();
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x0003F414 File Offset: 0x0003D614
		private void OnKeybindsChanged()
		{
			this.ForceRefresh();
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x0003F41C File Offset: 0x0003D61C
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ForceRefresh();
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x0003F42A File Offset: 0x0003D62A
		public void SetForcedVisibility(bool? isVisible)
		{
			this._forcedVisibility = isVisible;
			this.UpdateVisibility();
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0003F43C File Offset: 0x0003D63C
		private void ForceRefresh()
		{
			this.UpdateVisibility();
			this.KeyID = string.Empty;
			this.KeyName = string.Empty;
			if (this._forcedID != null)
			{
				this.KeyID = this._forcedID;
				TextObject forcedName = this._forcedName;
				this.KeyName = (((forcedName != null) ? forcedName.ToString() : null) ?? string.Empty);
				return;
			}
			this.KeyID = this.GetKeyId();
			this.KeyName = this.GetKeyName().ToString();
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x0003F4B8 File Offset: 0x0003D6B8
		private string GetKeyId()
		{
			if (Input.IsGamepadActive)
			{
				if (this.GameKey != null)
				{
					Key controllerKey = this.GameKey.ControllerKey;
					if (controllerKey == null)
					{
						return null;
					}
					return controllerKey.InputKey.ToString();
				}
				else if (this.HotKey != null)
				{
					Key key = this.HotKey.Keys.Find((Key k) => k.IsControllerInput);
					if (key == null)
					{
						return null;
					}
					return key.InputKey.ToString();
				}
			}
			if (this.GameKey != null)
			{
				Key keyboardKey = this.GameKey.KeyboardKey;
				if (keyboardKey == null)
				{
					return null;
				}
				return keyboardKey.InputKey.ToString();
			}
			else
			{
				if (this.HotKey == null)
				{
					return string.Empty;
				}
				Key key2 = this.HotKey.Keys.Find((Key k) => !k.IsControllerInput);
				if (key2 == null)
				{
					return null;
				}
				return key2.InputKey.ToString();
			}
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x0003F5D0 File Offset: 0x0003D7D0
		private TextObject GetKeyName()
		{
			if (this._forcedName != null)
			{
				return this._forcedName;
			}
			if (Game.Current != null)
			{
				if (this.HotKey != null)
				{
					return Game.Current.GameTextManager.FindText("str_key_name", this.HotKey.GroupId + "_" + this.HotKey.Id);
				}
				if (this.GameKey != null)
				{
					return Game.Current.GameTextManager.FindText("str_key_name", this.GameKey.GroupId + "_" + this.GameKey.StringId);
				}
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x0003F678 File Offset: 0x0003D878
		private void UpdateVisibility()
		{
			this.IsVisible = (this._forcedVisibility ?? (!this._isVisibleToConsoleOnly || Input.IsGamepadActive));
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x0003F6B4 File Offset: 0x0003D8B4
		public static InputKeyItemVM CreateFromGameKey(GameKey gameKey, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.GameKey = gameKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x0003F6CF File Offset: 0x0003D8CF
		public static InputKeyItemVM CreateFromHotKey(HotKey hotKey, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.HotKey = hotKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x0003F6EA File Offset: 0x0003D8EA
		public static InputKeyItemVM CreateFromHotKeyWithForcedName(HotKey hotKey, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.HotKey = hotKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x0003F70C File Offset: 0x0003D90C
		public static InputKeyItemVM CreateFromGameKeyWithForcedName(GameKey gameKey, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.GameKey = gameKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x0003F72E File Offset: 0x0003D92E
		public static InputKeyItemVM CreateFromForcedID(string forcedID, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM._forcedID = forcedID;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0003F750 File Offset: 0x0003D950
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x0003F758 File Offset: 0x0003D958
		[DataSourceProperty]
		public string KeyID
		{
			get
			{
				return this._keyID;
			}
			set
			{
				if (value != this._keyID)
				{
					this._keyID = value;
					base.OnPropertyChangedWithValue<string>(value, "KeyID");
				}
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0003F77B File Offset: 0x0003D97B
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x0003F783 File Offset: 0x0003D983
		[DataSourceProperty]
		public string KeyName
		{
			get
			{
				return this._keyName;
			}
			set
			{
				if (value != this._keyName)
				{
					this._keyName = value;
					base.OnPropertyChangedWithValue<string>(value, "KeyName");
				}
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0003F7A6 File Offset: 0x0003D9A6
		// (set) Token: 0x06000F39 RID: 3897 RVA: 0x0003F7AE File Offset: 0x0003D9AE
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				if (value != this._isVisible)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x040006CE RID: 1742
		private bool _isVisibleToConsoleOnly;

		// Token: 0x040006CF RID: 1743
		private TextObject _forcedName;

		// Token: 0x040006D0 RID: 1744
		private string _forcedID;

		// Token: 0x040006D1 RID: 1745
		private bool? _forcedVisibility;

		// Token: 0x040006D2 RID: 1746
		private string _keyID;

		// Token: 0x040006D3 RID: 1747
		private string _keyName;

		// Token: 0x040006D4 RID: 1748
		private bool _isVisible;
	}
}
