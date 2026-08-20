using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.AuxiliaryKeys;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.GameKeys
{
	// Token: 0x02000078 RID: 120
	public class GameKeyOptionCategoryVM : ViewModel
	{
		// Token: 0x0600097D RID: 2429 RVA: 0x00020358 File Offset: 0x0001E558
		public GameKeyOptionCategoryVM(Action<KeyOptionVM> onKeybindRequest, IEnumerable<string> gameKeyCategories, IEnumerable<int> hiddenGameKeys)
		{
			this._gameKeyCategories = new Dictionary<string, List<GameKey>>();
			foreach (string key in gameKeyCategories)
			{
				this._gameKeyCategories.Add(key, new List<GameKey>());
			}
			this._onKeybindRequest = onKeybindRequest;
			this.GameKeyGroups = new MBBindingList<GameKeyGroupVM>();
			this._auxiliaryKeyCategories = new Dictionary<string, List<HotKey>>();
			this.AuxiliaryKeyGroups = new MBBindingList<AuxiliaryKeyGroupVM>();
			foreach (GameKeyContext gameKeyContext in HotKeyManager.GetAllCategories())
			{
				if (gameKeyContext.Type == GameKeyContext.GameKeyContextType.AuxiliarySerializedAndShownInOptions)
				{
					this._auxiliaryKeyCategories.Add(gameKeyContext.GameKeyCategoryId, new List<HotKey>());
					using (Dictionary<string, HotKey>.ValueCollection.Enumerator enumerator3 = gameKeyContext.RegisteredHotKeys.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							HotKey hotKey = enumerator3.Current;
							List<HotKey> list;
							if (hotKey != null && this._auxiliaryKeyCategories.TryGetValue(hotKey.GroupId, out list) && !list.Contains(hotKey))
							{
								list.Add(hotKey);
							}
						}
						continue;
					}
				}
				if (gameKeyContext.Type == GameKeyContext.GameKeyContextType.Default)
				{
					foreach (GameKey gameKey in gameKeyContext.RegisteredGameKeys)
					{
						List<GameKey> list2;
						if (gameKey != null && !hiddenGameKeys.Contains(gameKey.Id) && this._gameKeyCategories.TryGetValue(gameKey.MainCategoryId, out list2) && !list2.Contains(gameKey))
						{
							list2.Add(gameKey);
						}
					}
				}
			}
			foreach (KeyValuePair<string, List<GameKey>> keyValuePair in this._gameKeyCategories)
			{
				if (keyValuePair.Value.Count > 0)
				{
					this.GameKeyGroups.Add(new GameKeyGroupVM(keyValuePair.Key, keyValuePair.Value, this._onKeybindRequest, new Action<int, InputKey>(this.UpdateKeysOfGamekeysWithID), new Func<KeyOptionVM, string>(this.GetExtraInformationText)));
				}
			}
			foreach (KeyValuePair<string, List<HotKey>> keyValuePair2 in this._auxiliaryKeyCategories)
			{
				if (keyValuePair2.Value.Count > 0)
				{
					this.AuxiliaryKeyGroups.Add(new AuxiliaryKeyGroupVM(keyValuePair2.Key, keyValuePair2.Value, this._onKeybindRequest, new Func<KeyOptionVM, string>(this.GetExtraInformationText)));
				}
			}
			this.RefreshValues();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			this.IsEnabled = !Input.IsGamepadActive;
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000206C0 File Offset: 0x0001E8C0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = new TextObject("{=qmNeO8FG}Keybindings", null).ToString();
			this.ResetText = new TextObject("{=RVIKFCno}Reset to Defaults", null).ToString();
			this.GameKeyGroups.ApplyActionOnAllItems(delegate(GameKeyGroupVM x)
			{
				x.RefreshValues();
			});
			this.AuxiliaryKeyGroups.ApplyActionOnAllItems(delegate(AuxiliaryKeyGroupVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00020754 File Offset: 0x0001E954
		private void OnGamepadActiveStateChanged()
		{
			MBBindingList<GameKeyGroupVM> gameKeyGroups = this.GameKeyGroups;
			if (gameKeyGroups != null)
			{
				gameKeyGroups.ApplyActionOnAllItems(delegate(GameKeyGroupVM g)
				{
					g.OnGamepadActiveStateChanged();
				});
			}
			this.AuxiliaryKeyGroups.ApplyActionOnAllItems(delegate(AuxiliaryKeyGroupVM x)
			{
				x.OnGamepadActiveStateChanged();
			});
			this.IsEnabled = !Input.IsGamepadActive;
			Debug.Print("KEYBINDS TAB ENABLED: " + this.IsEnabled.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x000207F4 File Offset: 0x0001E9F4
		public bool IsChanged()
		{
			if (this.GameKeyGroups != null)
			{
				for (int i = 0; i < this.GameKeyGroups.Count; i++)
				{
					if (this.GameKeyGroups[i].IsChanged())
					{
						return true;
					}
				}
			}
			if (this.AuxiliaryKeyGroups != null)
			{
				for (int j = 0; j < this.AuxiliaryKeyGroups.Count; j++)
				{
					if (this.AuxiliaryKeyGroups[j].IsChanged())
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00020868 File Offset: 0x0001EA68
		public void ExecuteResetToDefault()
		{
			InformationManager.ShowInquiry(new InquiryData(new TextObject("{=4gCU2ykB}Reset all keys to default", null).ToString(), new TextObject("{=YjbNtFcw}This will reset ALL keys to their default states. You won't be able to undo this action. {newline} {newline}Are you sure?", null).ToString(), true, true, new TextObject("{=aeouhelq}Yes", null).ToString(), new TextObject("{=8OkPHu4f}No", null).ToString(), delegate()
			{
				this.ResetToDefault();
			}, null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000208E0 File Offset: 0x0001EAE0
		public void OnDone()
		{
			this.GameKeyGroups.ApplyActionOnAllItems(delegate(GameKeyGroupVM x)
			{
				x.OnDone();
			});
			this.AuxiliaryKeyGroups.ApplyActionOnAllItems(delegate(AuxiliaryKeyGroupVM x)
			{
				x.OnDone();
			});
			foreach (KeyValuePair<GameKey, InputKey> keyValuePair in this._keysToChangeOnDone)
			{
				Key key = this.FindValidInputKey(keyValuePair.Key);
				if (key != null)
				{
					key.ChangeKey(keyValuePair.Value);
				}
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000209A0 File Offset: 0x0001EBA0
		private void ResetToDefault()
		{
			HotKeyManager.Reset();
			this.GameKeyGroups.ApplyActionOnAllItems(delegate(GameKeyGroupVM x)
			{
				x.Update();
			});
			this.AuxiliaryKeyGroups.ApplyActionOnAllItems(delegate(AuxiliaryKeyGroupVM x)
			{
				x.Update();
			});
			this._keysToChangeOnDone.Clear();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00020A11 File Offset: 0x0001EC11
		public override void OnFinalize()
		{
			base.OnFinalize();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00020A39 File Offset: 0x0001EC39
		private Key FindValidInputKey(GameKey gameKey)
		{
			if (!Input.IsGamepadActive)
			{
				return gameKey.KeyboardKey;
			}
			return gameKey.ControllerKey;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00020A50 File Offset: 0x0001EC50
		private void UpdateKeysOfGamekeysWithID(int givenId, InputKey newKey)
		{
			Func<GameKey, bool> <>9__0;
			foreach (GameKeyContext gameKeyContext in HotKeyManager.GetAllCategories())
			{
				if (gameKeyContext.Type == GameKeyContext.GameKeyContextType.Default)
				{
					IEnumerable<GameKey> registeredGameKeys = gameKeyContext.RegisteredGameKeys;
					Func<GameKey, bool> predicate;
					if ((predicate = <>9__0) == null)
					{
						predicate = (<>9__0 = ((GameKey k) => k != null && k.Id == givenId));
					}
					foreach (GameKey key in registeredGameKeys.Where(predicate))
					{
						if (this._keysToChangeOnDone.ContainsKey(key))
						{
							this._keysToChangeOnDone[key] = newKey;
						}
						else
						{
							this._keysToChangeOnDone.Add(key, newKey);
						}
					}
				}
			}
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00020B48 File Offset: 0x0001ED48
		private string GetExtraInformationText(KeyOptionVM keyVM)
		{
			List<ValueTuple<string, string>> list = new List<ValueTuple<string, string>>();
			foreach (GameKeyGroupVM gameKeyGroupVM in this.GameKeyGroups)
			{
				foreach (GameKeyOptionVM gameKeyOptionVM in gameKeyGroupVM.GameKeys)
				{
					if (gameKeyOptionVM != keyVM && gameKeyOptionVM.CurrentKey == keyVM.CurrentKey)
					{
						list.Add(new ValueTuple<string, string>(gameKeyOptionVM.Name, gameKeyGroupVM.Description));
					}
				}
			}
			foreach (AuxiliaryKeyGroupVM auxiliaryKeyGroupVM in this.AuxiliaryKeyGroups)
			{
				foreach (AuxiliaryKeyOptionVM auxiliaryKeyOptionVM in auxiliaryKeyGroupVM.HotKeys)
				{
					if (auxiliaryKeyOptionVM != keyVM && auxiliaryKeyOptionVM.CurrentKey == keyVM.CurrentKey)
					{
						list.Add(new ValueTuple<string, string>(auxiliaryKeyOptionVM.Name, auxiliaryKeyGroupVM.Description));
					}
				}
			}
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ValueTuple<string, string> valueTuple in list)
				{
					string item = valueTuple.Item1;
					string item2 = valueTuple.Item2;
					stringBuilder.AppendLine(string.Concat(new string[]
					{
						"- ",
						item,
						" (",
						item2,
						")"
					}));
				}
				return new TextObject("{=Wp6pM9ea}[{CURRENT_KEY}] also used as:{newline}{KEYS}", null).SetTextVariable("CURRENT_KEY", keyVM.OptionValueText).SetTextVariable("newline", "\n").SetTextVariable("KEYS", stringBuilder.ToString().TrimEnd(Array.Empty<char>())).ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00020D84 File Offset: 0x0001EF84
		public void Cancel()
		{
			this.GameKeyGroups.ApplyActionOnAllItems(delegate(GameKeyGroupVM g)
			{
				g.Cancel();
			});
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00020DB0 File Offset: 0x0001EFB0
		public void ApplyValues()
		{
			this.GameKeyGroups.ApplyActionOnAllItems(delegate(GameKeyGroupVM g)
			{
				g.ApplyValues();
			});
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00020DDC File Offset: 0x0001EFDC
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x00020DE4 File Offset: 0x0001EFE4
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

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x00020E07 File Offset: 0x0001F007
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x00020E0F File Offset: 0x0001F00F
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

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x00020E2D File Offset: 0x0001F02D
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x00020E35 File Offset: 0x0001F035
		[DataSourceProperty]
		public string ResetText
		{
			get
			{
				return this._resetText;
			}
			set
			{
				if (value != this._resetText)
				{
					this._resetText = value;
					base.OnPropertyChangedWithValue<string>(value, "ResetText");
				}
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x00020E58 File Offset: 0x0001F058
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x00020E60 File Offset: 0x0001F060
		[DataSourceProperty]
		public MBBindingList<GameKeyGroupVM> GameKeyGroups
		{
			get
			{
				return this._gameKeyGroups;
			}
			set
			{
				if (value != this._gameKeyGroups)
				{
					this._gameKeyGroups = value;
					base.OnPropertyChangedWithValue<MBBindingList<GameKeyGroupVM>>(value, "GameKeyGroups");
				}
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x00020E7E File Offset: 0x0001F07E
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x00020E86 File Offset: 0x0001F086
		[DataSourceProperty]
		public MBBindingList<AuxiliaryKeyGroupVM> AuxiliaryKeyGroups
		{
			get
			{
				return this._auxiliaryKeyGroups;
			}
			set
			{
				if (value != this._auxiliaryKeyGroups)
				{
					this._auxiliaryKeyGroups = value;
					base.OnPropertyChangedWithValue<MBBindingList<AuxiliaryKeyGroupVM>>(value, "AuxiliaryKeyGroups");
				}
			}
		}

		// Token: 0x04000440 RID: 1088
		private readonly Action<KeyOptionVM> _onKeybindRequest;

		// Token: 0x04000441 RID: 1089
		private Dictionary<string, List<GameKey>> _gameKeyCategories;

		// Token: 0x04000442 RID: 1090
		private Dictionary<string, List<HotKey>> _auxiliaryKeyCategories;

		// Token: 0x04000443 RID: 1091
		private Dictionary<GameKey, InputKey> _keysToChangeOnDone = new Dictionary<GameKey, InputKey>();

		// Token: 0x04000444 RID: 1092
		private string _name;

		// Token: 0x04000445 RID: 1093
		private string _resetText;

		// Token: 0x04000446 RID: 1094
		private bool _isEnabled;

		// Token: 0x04000447 RID: 1095
		private MBBindingList<GameKeyGroupVM> _gameKeyGroups;

		// Token: 0x04000448 RID: 1096
		private MBBindingList<AuxiliaryKeyGroupVM> _auxiliaryKeyGroups;
	}
}
