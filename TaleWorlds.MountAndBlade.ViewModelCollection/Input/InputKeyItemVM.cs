using System;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Input
{
	// Token: 0x02000049 RID: 73
	public class InputKeyItemVM : ViewModel
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x00016700 File Offset: 0x00014900
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x00016708 File Offset: 0x00014908
		public GameKey GameKey { get; private set; }

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x00016711 File Offset: 0x00014911
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x00016719 File Offset: 0x00014919
		public HotKey HotKey { get; private set; }

		// Token: 0x06000616 RID: 1558 RVA: 0x00016722 File Offset: 0x00014922
		private InputKeyItemVM()
		{
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			HotKeyManager.OnKeybindsChanged += this.OnKeybindsChanged;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x0001675B File Offset: 0x0001495B
		public override void OnFinalize()
		{
			base.OnFinalize();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			HotKeyManager.OnKeybindsChanged -= this.OnKeybindsChanged;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00016794 File Offset: 0x00014994
		private void OnGamepadActiveStateChanged()
		{
			this.ForceRefresh();
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x0001679C File Offset: 0x0001499C
		private void OnKeybindsChanged()
		{
			this.ForceRefresh();
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000167A4 File Offset: 0x000149A4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.ForceRefresh();
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x000167B2 File Offset: 0x000149B2
		public void SetForcedVisibility(bool? isVisible)
		{
			this._forcedVisibility = isVisible;
			this.UpdateVisibility();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x000167C4 File Offset: 0x000149C4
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

		// Token: 0x0600061D RID: 1565 RVA: 0x00016840 File Offset: 0x00014A40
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

		// Token: 0x0600061E RID: 1566 RVA: 0x00016958 File Offset: 0x00014B58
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

		// Token: 0x0600061F RID: 1567 RVA: 0x00016A00 File Offset: 0x00014C00
		private void UpdateVisibility()
		{
			this.IsVisible = (this._forcedVisibility ?? (!this._isVisibleToConsoleOnly || Input.IsGamepadActive));
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00016A3C File Offset: 0x00014C3C
		public static InputKeyItemVM CreateFromGameKey(GameKey gameKey, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.GameKey = gameKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00016A57 File Offset: 0x00014C57
		public static InputKeyItemVM CreateFromHotKey(HotKey hotKey, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.HotKey = hotKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00016A72 File Offset: 0x00014C72
		public static InputKeyItemVM CreateFromHotKeyWithForcedName(HotKey hotKey, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.HotKey = hotKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00016A94 File Offset: 0x00014C94
		public static InputKeyItemVM CreateFromGameKeyWithForcedName(GameKey gameKey, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM.GameKey = gameKey;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00016AB6 File Offset: 0x00014CB6
		public static InputKeyItemVM CreateFromForcedID(string forcedID, TextObject forcedName, bool isConsoleOnly)
		{
			InputKeyItemVM inputKeyItemVM = new InputKeyItemVM();
			inputKeyItemVM._forcedID = forcedID;
			inputKeyItemVM._forcedName = forcedName;
			inputKeyItemVM._isVisibleToConsoleOnly = isConsoleOnly;
			inputKeyItemVM.ForceRefresh();
			return inputKeyItemVM;
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00016AD8 File Offset: 0x00014CD8
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x00016AE0 File Offset: 0x00014CE0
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

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x00016B03 File Offset: 0x00014D03
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x00016B0B File Offset: 0x00014D0B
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

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x00016B2E File Offset: 0x00014D2E
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x00016B36 File Offset: 0x00014D36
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

		// Token: 0x040002BC RID: 700
		private bool _isVisibleToConsoleOnly;

		// Token: 0x040002BD RID: 701
		private TextObject _forcedName;

		// Token: 0x040002BE RID: 702
		private string _forcedID;

		// Token: 0x040002BF RID: 703
		private bool? _forcedVisibility;

		// Token: 0x040002C0 RID: 704
		private string _keyID;

		// Token: 0x040002C1 RID: 705
		private string _keyName;

		// Token: 0x040002C2 RID: 706
		private bool _isVisible;
	}
}
