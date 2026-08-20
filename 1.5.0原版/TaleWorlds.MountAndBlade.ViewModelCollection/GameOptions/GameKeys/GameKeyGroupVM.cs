using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.GameKeys
{
	// Token: 0x02000077 RID: 119
	public class GameKeyGroupVM : ViewModel
	{
		// Token: 0x0600096F RID: 2415 RVA: 0x0001FF28 File Offset: 0x0001E128
		public GameKeyGroupVM(string categoryId, IEnumerable<GameKey> keys, Action<KeyOptionVM> onKeybindRequest, Action<int, InputKey> setAllKeysOfId, Func<KeyOptionVM, string> getExtraInformation)
		{
			this._onKeybindRequest = onKeybindRequest;
			this._setAllKeysOfId = setAllKeysOfId;
			this._getExtraInformation = getExtraInformation;
			this._categoryId = categoryId;
			this._gameKeys = new MBBindingList<GameKeyOptionVM>();
			this._keys = keys;
			this.PopulateGameKeys();
			this.RefreshValues();
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0001FF78 File Offset: 0x0001E178
		private void PopulateGameKeys()
		{
			this.GameKeys.Clear();
			foreach (GameKey gameKey in this._keys)
			{
				if (Input.IsGamepadActive ? (((gameKey != null) ? gameKey.DefaultControllerKey : null) != null && (gameKey == null || gameKey.DefaultControllerKey.InputKey != InputKey.Invalid)) : (((gameKey != null) ? gameKey.DefaultKeyboardKey : null) != null && (gameKey == null || gameKey.DefaultKeyboardKey.InputKey != InputKey.Invalid)))
				{
					this.GameKeys.Add(new GameKeyOptionVM(gameKey, this._onKeybindRequest, new Action<GameKeyOptionVM, InputKey>(this.SetGameKey), this._getExtraInformation));
				}
			}
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00020060 File Offset: 0x0001E260
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Description = Module.CurrentModule.GlobalTextManager.FindText("str_key_category_name", this._categoryId).ToString();
			this.GameKeys.ApplyActionOnAllItems(delegate(GameKeyOptionVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000200C4 File Offset: 0x0001E2C4
		private void SetGameKey(GameKeyOptionVM option, InputKey newKey)
		{
			InputKey inputKey = option.CurrentKey.InputKey;
			if (newKey != inputKey)
			{
				option.CurrentKey.ChangeKey(newKey);
				option.OptionValueText = Module.CurrentModule.GlobalTextManager.GetHotKeyGameTextFromKeyID(option.CurrentKey.ToString().ToLower()).ToString();
				option.UpdateIsChanged();
				this._setAllKeysOfId(option.CurrentGameKey.Id, newKey);
				GameKeyOptionVM gameKeyOptionVM = this.GameKeys.FirstOrDefault((GameKeyOptionVM k) => k != option && k.CurrentKey.InputKey == option.CurrentKey.InputKey);
				if (gameKeyOptionVM != null)
				{
					gameKeyOptionVM.Set(inputKey);
				}
				if (gameKeyOptionVM != null)
				{
					MBInformationManager.AddQuickInformation(new TextObject("{=gb2S2aRq}Swapped {FIRST_KEY} and {SECOND_KEY}", null).SetTextVariable("FIRST_KEY", option.Name).SetTextVariable("SECOND_KEY", gameKeyOptionVM.Name), -1000, null, null, "");
				}
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000201C8 File Offset: 0x0001E3C8
		internal void Update()
		{
			foreach (GameKeyOptionVM gameKeyOptionVM in this.GameKeys)
			{
				gameKeyOptionVM.Update();
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00020214 File Offset: 0x0001E414
		public void OnDone()
		{
			foreach (GameKeyOptionVM gameKeyOptionVM in this.GameKeys)
			{
				gameKeyOptionVM.OnDone();
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00020260 File Offset: 0x0001E460
		internal bool IsChanged()
		{
			for (int i = 0; i < this.GameKeys.Count; i++)
			{
				if (this.GameKeys[i].IsChanged)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00020299 File Offset: 0x0001E499
		public void OnGamepadActiveStateChanged()
		{
			this.PopulateGameKeys();
			this.Update();
			this.OnDone();
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x000202AD File Offset: 0x0001E4AD
		public void Cancel()
		{
			this.GameKeys.ApplyActionOnAllItems(delegate(GameKeyOptionVM g)
			{
				g.ExecuteRevert();
			});
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000202D9 File Offset: 0x0001E4D9
		public void ApplyValues()
		{
			this.GameKeys.ApplyActionOnAllItems(delegate(GameKeyOptionVM g)
			{
				g.Apply();
			});
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x00020305 File Offset: 0x0001E505
		// (set) Token: 0x0600097A RID: 2426 RVA: 0x0002030D File Offset: 0x0001E50D
		[DataSourceProperty]
		public MBBindingList<GameKeyOptionVM> GameKeys
		{
			get
			{
				return this._gameKeys;
			}
			set
			{
				if (value != this._gameKeys)
				{
					this._gameKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<GameKeyOptionVM>>(value, "GameKeys");
				}
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x0002032B File Offset: 0x0001E52B
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x00020333 File Offset: 0x0001E533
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

		// Token: 0x04000439 RID: 1081
		private readonly Action<KeyOptionVM> _onKeybindRequest;

		// Token: 0x0400043A RID: 1082
		private readonly Action<int, InputKey> _setAllKeysOfId;

		// Token: 0x0400043B RID: 1083
		private readonly Func<KeyOptionVM, string> _getExtraInformation;

		// Token: 0x0400043C RID: 1084
		private readonly string _categoryId;

		// Token: 0x0400043D RID: 1085
		private IEnumerable<GameKey> _keys;

		// Token: 0x0400043E RID: 1086
		private string _description;

		// Token: 0x0400043F RID: 1087
		private MBBindingList<GameKeyOptionVM> _gameKeys;
	}
}
