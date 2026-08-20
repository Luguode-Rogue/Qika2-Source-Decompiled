using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.GameKeys
{
	// Token: 0x02000079 RID: 121
	public class GameKeyOptionVM : KeyOptionVM
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x00020EAC File Offset: 0x0001F0AC
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x00020EB4 File Offset: 0x0001F0B4
		public GameKey CurrentGameKey { get; private set; }

		// Token: 0x06000997 RID: 2455 RVA: 0x00020EC0 File Offset: 0x0001F0C0
		public GameKeyOptionVM(GameKey gameKey, Action<KeyOptionVM> onKeybindRequest, Action<GameKeyOptionVM, InputKey> onKeySet, Func<GameKeyOptionVM, string> getExtraInformation) : base(gameKey.GroupId, ((GameKeyDefinition)gameKey.Id).ToString(), onKeybindRequest)
		{
			this._onKeySet = onKeySet;
			this._getExtraInformation = getExtraInformation;
			this.CurrentGameKey = gameKey;
			base.Key = (Input.IsGamepadActive ? this.CurrentGameKey.ControllerKey : this.CurrentGameKey.KeyboardKey);
			if (base.Key == null)
			{
				base.Key = new Key(InputKey.Invalid);
			}
			this._initalKey = base.Key.InputKey;
			base.CurrentKey = new Key(base.Key.InputKey);
			this.RefreshValues();
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00020F70 File Offset: 0x0001F170
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.Name = Module.CurrentModule.GlobalTextManager.FindText("str_key_name", this._groupId + "_" + this._id).ToString();
			base.Description = Module.CurrentModule.GlobalTextManager.FindText("str_key_description", this._groupId + "_" + this._id).ToString();
			base.OptionValueText = Module.CurrentModule.GlobalTextManager.GetHotKeyGameTextFromKeyID(base.CurrentKey.ToString().ToLower()).ToString();
			Func<GameKeyOptionVM, string> getExtraInformation = this._getExtraInformation;
			base.ExtraInformationText = ((getExtraInformation != null) ? getExtraInformation(this) : null);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00021030 File Offset: 0x0001F230
		private void ExecuteKeybindRequest()
		{
			this._onKeybindRequest(this);
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002103E File Offset: 0x0001F23E
		public override void Set(InputKey newKey)
		{
			this._onKeySet(this, newKey);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00021050 File Offset: 0x0001F250
		public override void Update()
		{
			base.Key = (Input.IsGamepadActive ? this.CurrentGameKey.ControllerKey : this.CurrentGameKey.KeyboardKey);
			if (base.Key == null)
			{
				base.Key = new Key(InputKey.Invalid);
			}
			base.CurrentKey = new Key(base.Key.InputKey);
			base.OptionValueText = Module.CurrentModule.GlobalTextManager.GetHotKeyGameTextFromKeyID(base.CurrentKey.ToString().ToLower()).ToString();
			this.UpdateIsChanged();
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x000210E2 File Offset: 0x0001F2E2
		public override void OnDone()
		{
			Key key = base.Key;
			if (key != null)
			{
				key.ChangeKey(base.CurrentKey.InputKey);
			}
			this._initalKey = base.CurrentKey.InputKey;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00021114 File Offset: 0x0001F314
		internal override void UpdateIsChanged()
		{
			Key currentKey = base.CurrentKey;
			InputKey? inputKey = (currentKey != null) ? new InputKey?(currentKey.InputKey) : null;
			InputKey initalKey = this._initalKey;
			base.IsChanged = !(inputKey.GetValueOrDefault() == initalKey & inputKey != null);
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00021163 File Offset: 0x0001F363
		public override void ExecuteRevert()
		{
			this.Set(this._initalKey);
			this.Update();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00021177 File Offset: 0x0001F377
		public void Apply()
		{
			this.OnDone();
			base.CurrentKey = base.Key;
		}

		// Token: 0x04000449 RID: 1097
		private InputKey _initalKey;

		// Token: 0x0400044B RID: 1099
		private readonly Action<GameKeyOptionVM, InputKey> _onKeySet;

		// Token: 0x0400044C RID: 1100
		private readonly Func<GameKeyOptionVM, string> _getExtraInformation;
	}
}
