using System;
using System.Linq;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.GamepadOptions
{
	// Token: 0x02000076 RID: 118
	public class GamepadOptionKeyItemVM : ViewModel
	{
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0001FBA1 File Offset: 0x0001DDA1
		public GameKey GamepadKey { get; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x0001FBA9 File Offset: 0x0001DDA9
		public HotKey GamepadHotKey { get; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0001FBB1 File Offset: 0x0001DDB1
		public InputKey? Key { get; }

		// Token: 0x06000965 RID: 2405 RVA: 0x0001FBBC File Offset: 0x0001DDBC
		public GamepadOptionKeyItemVM(GameKey gamepadGameKey)
		{
			this.GamepadKey = gamepadGameKey;
			this.Action = Module.CurrentModule.GlobalTextManager.FindText("str_key_name", this.GamepadKey.GroupId + "_" + this.GamepadKey.StringId).ToString();
			this.Key = new InputKey?(gamepadGameKey.ControllerKey.InputKey);
			this.KeyId = (int)this.Key.Value;
			string text;
			if (gamepadGameKey == null)
			{
				text = null;
			}
			else
			{
				Key controllerKey = gamepadGameKey.ControllerKey;
				text = ((controllerKey != null) ? controllerKey.InputKey.ToString() : null);
			}
			this.KeyIdAsString = (text ?? string.Empty);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0001FC74 File Offset: 0x0001DE74
		public GamepadOptionKeyItemVM(HotKey gamepadHotKey)
		{
			this.GamepadHotKey = gamepadHotKey;
			this.Action = Module.CurrentModule.GlobalTextManager.FindText("str_key_name", this.GamepadHotKey.GroupId + "_" + this.GamepadHotKey.Id).ToString();
			Key key = gamepadHotKey.Keys.FirstOrDefault((Key k) => k.IsControllerInput);
			InputKey? inputKey;
			InputKey? inputKey2;
			if (key == null)
			{
				inputKey = null;
				inputKey2 = inputKey;
			}
			else
			{
				inputKey2 = new InputKey?(key.InputKey);
			}
			this.Key = inputKey2;
			inputKey = this.Key;
			this.KeyId = (int)inputKey.Value;
			inputKey = this.Key;
			this.KeyIdAsString = (((inputKey != null) ? inputKey.GetValueOrDefault().ToString() : null) ?? string.Empty);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0001FD64 File Offset: 0x0001DF64
		public GamepadOptionKeyItemVM(InputKey key, TextObject name)
		{
			this.Key = new InputKey?(key);
			InputKey? key2 = this.Key;
			this.KeyId = (int)key2.Value;
			key2 = this.Key;
			this.KeyIdAsString = (((key2 != null) ? key2.GetValueOrDefault().ToString() : null) ?? string.Empty);
			this._nameObject = name;
			this.Action = this._nameObject.ToString();
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0001FDE8 File Offset: 0x0001DFE8
		public override void RefreshValues()
		{
			base.RefreshValues();
			if (this.GamepadKey != null)
			{
				this.Action = Module.CurrentModule.GlobalTextManager.FindText("str_key_name", this.GamepadKey.GroupId + "_" + this.GamepadKey.StringId).ToString();
				return;
			}
			if (this.GamepadHotKey != null)
			{
				this.Action = Module.CurrentModule.GlobalTextManager.FindText("str_key_name", this.GamepadHotKey.GroupId + "_" + this.GamepadHotKey.Id).ToString();
				return;
			}
			if (this._nameObject != null)
			{
				this.Action = this._nameObject.ToString();
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x0001FEAA File Offset: 0x0001E0AA
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x0001FEB2 File Offset: 0x0001E0B2
		[DataSourceProperty]
		public string Action
		{
			get
			{
				return this._action;
			}
			set
			{
				if (value != this._action)
				{
					this._action = value;
					base.OnPropertyChangedWithValue<string>(value, "Action");
				}
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x0001FED5 File Offset: 0x0001E0D5
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x0001FEDD File Offset: 0x0001E0DD
		[DataSourceProperty]
		public int KeyId
		{
			get
			{
				return this._keyId;
			}
			set
			{
				if (value != this._keyId)
				{
					this._keyId = value;
					base.OnPropertyChangedWithValue(value, "KeyId");
				}
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600096D RID: 2413 RVA: 0x0001FEFB File Offset: 0x0001E0FB
		// (set) Token: 0x0600096E RID: 2414 RVA: 0x0001FF03 File Offset: 0x0001E103
		[DataSourceProperty]
		public string KeyIdAsString
		{
			get
			{
				return this._keyIdAsString;
			}
			set
			{
				if (value != this._keyIdAsString)
				{
					this._keyIdAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "KeyIdAsString");
				}
			}
		}

		// Token: 0x04000434 RID: 1076
		private TextObject _nameObject;

		// Token: 0x04000436 RID: 1078
		private string _action;

		// Token: 0x04000437 RID: 1079
		private string _keyIdAsString;

		// Token: 0x04000438 RID: 1080
		private int _keyId;
	}
}
