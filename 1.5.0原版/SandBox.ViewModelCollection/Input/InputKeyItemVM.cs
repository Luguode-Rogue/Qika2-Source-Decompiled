using System;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.Input
{
	// Token: 0x02000056 RID: 86
	public class InputKeyItemVM : ViewModel
	{
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x000147EB File Offset: 0x000129EB
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x000147F3 File Offset: 0x000129F3
		public GameKey GameKey { get; private set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x000147FC File Offset: 0x000129FC
		// (set) Token: 0x06000564 RID: 1380 RVA: 0x00014804 File Offset: 0x00012A04
		public HotKey HotKey { get; private set; }

		// Token: 0x06000565 RID: 1381 RVA: 0x0001480D File Offset: 0x00012A0D
		private InputKeyItemVM()
		{
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			HotKeyManager.OnKeybindsChanged += this.OnKeybindsChanged;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00014846 File Offset: 0x00012A46
		public override void OnFinalize()
		{
			base.OnFinalize();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			HotKeyManager.OnKeybindsChanged -= this.OnKeybindsChanged;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001487F File Offset: 0x00012A7F
		private void OnGamepadActiveStateChanged()
		{
			this.ForceRefresh();
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00014887 File Offset: 0x00012A87
		private void OnKeybindsChanged()
		{
			this.ForceRefresh();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001488F File Offset: 0x00012A8F
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ForceRefresh();
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001489D File Offset: 0x00012A9D
		public void SetForcedVisibility(bool? isVisible)
		{
			this._forcedVisibility = isVisible;
			this.UpdateVisibility();
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000148AC File Offset: 0x00012AAC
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

		// Token: 0x0600056C RID: 1388 RVA: 0x00014928 File Offset: 0x00012B28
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

		// Token: 0x0600056D RID: 1389 RVA: 0x00014A40 File Offset: 0x00012C40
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

		// Token: 0x0600056E RID: 1390 RVA: 0x00014AE8 File Offset: 0x00012CE8
		private void UpdateVisibility()
		{
			this.IsVisible = (this._forcedVisibility ?? (!this._isVisibleToConsoleOnly || Input.IsGamepadActive));
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00014B24 File Offset: 0x00012D24
		public static InputKeyItemVM CreateFromGameKey(GameKey gameKey, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.GameKey = gameKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x00014B3F File Offset: 0x00012D3F
		public static InputKeyItemVM CreateFromHotKey(HotKey hotKey, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.HotKey = hotKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00014B5A File Offset: 0x00012D5A
		public static InputKeyItemVM CreateFromHotKeyWithForcedName(HotKey hotKey, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.HotKey = hotKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00014B7C File Offset: 0x00012D7C
		public static InputKeyItemVM CreateFromGameKeyWithForcedName(GameKey gameKey, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.GameKey = gameKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00014B9E File Offset: 0x00012D9E
		public static InputKeyItemVM CreateFromForcedID(string forcedID, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM._forcedID = forcedID;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00014BC0 File Offset: 0x00012DC0
		// (set) Token: 0x06000575 RID: 1397 RVA: 0x00014BC8 File Offset: 0x00012DC8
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00014BEB File Offset: 0x00012DEB
		// (set) Token: 0x06000577 RID: 1399 RVA: 0x00014BF3 File Offset: 0x00012DF3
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000578 RID: 1400 RVA: 0x00014C16 File Offset: 0x00012E16
		// (set) Token: 0x06000579 RID: 1401 RVA: 0x00014C1E File Offset: 0x00012E1E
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

		// Token: 0x040002B6 RID: 694
		private bool _isVisibleToConsoleOnly;

		// Token: 0x040002B7 RID: 695
		private TextObject _forcedName;

		// Token: 0x040002B8 RID: 696
		private string _forcedID;

		// Token: 0x040002B9 RID: 697
		private bool? _forcedVisibility;

		// Token: 0x040002BA RID: 698
		private string _keyID;

		// Token: 0x040002BB RID: 699
		private string _keyName;

		// Token: 0x040002BC RID: 700
		private bool _isVisible;
	}
}
