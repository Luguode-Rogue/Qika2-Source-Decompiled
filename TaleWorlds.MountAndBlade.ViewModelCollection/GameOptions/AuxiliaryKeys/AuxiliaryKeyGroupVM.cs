using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.AuxiliaryKeys
{
	// Token: 0x0200007A RID: 122
	public class AuxiliaryKeyGroupVM : ViewModel
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x0002118B File Offset: 0x0001F38B
		public AuxiliaryKeyGroupVM(string categoryId, IEnumerable<HotKey> keys, Action<KeyOptionVM> onKeybindRequest, Func<KeyOptionVM, string> getExtraInformation)
		{
			this._onKeybindRequest = onKeybindRequest;
			this._getExtraInformation = getExtraInformation;
			this._categoryId = categoryId;
			this._hotKeys = new MBBindingList<AuxiliaryKeyOptionVM>();
			this._keys = keys;
			this.PopulateHotKeys();
			this.RefreshValues();
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000211C8 File Offset: 0x0001F3C8
		private void PopulateHotKeys()
		{
			this.HotKeys.Clear();
			foreach (HotKey hotKey in this._keys)
			{
				bool flag;
				if (!Input.IsGamepadActive)
				{
					if (hotKey == null)
					{
						flag = false;
					}
					else
					{
						flag = hotKey.DefaultKeys.Any((Key x) => x != null && x.IsKeyboardInput && x.InputKey != InputKey.Invalid);
					}
				}
				else if (hotKey == null)
				{
					flag = false;
				}
				else
				{
					flag = hotKey.DefaultKeys.Any((Key x) => x != null && x.IsControllerInput && x.InputKey != InputKey.Invalid);
				}
				if (flag)
				{
					this.HotKeys.Add(new AuxiliaryKeyOptionVM(hotKey, this._onKeybindRequest, new Action<AuxiliaryKeyOptionVM, InputKey>(this.SetHotKey), this._getExtraInformation));
				}
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x000212B4 File Offset: 0x0001F4B4
		public override void RefreshValues()
		{
			base.RefreshValues();
			string description = this._categoryId;
			TextObject textObject;
			if (Module.CurrentModule.GlobalTextManager.TryGetText("str_hotkey_category_name", this._categoryId, out textObject))
			{
				description = textObject.ToString();
			}
			this.Description = description;
			this.HotKeys.ApplyActionOnAllItems(delegate(AuxiliaryKeyOptionVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00021324 File Offset: 0x0001F524
		private void SetHotKey(AuxiliaryKeyOptionVM option, InputKey newKey)
		{
			InputKey inputKey = option.CurrentKey.InputKey;
			if (newKey != inputKey)
			{
				option.CurrentKey.ChangeKey(newKey);
				option.OptionValueText = Module.CurrentModule.GlobalTextManager.GetHotKeyGameTextFromKeyID(option.CurrentKey.ToString().ToLower()).ToString();
				option.UpdateIsChanged();
				AuxiliaryKeyOptionVM auxiliaryKeyOptionVM = this.HotKeys.FirstOrDefault((AuxiliaryKeyOptionVM k) => k != option && k.CurrentKey.InputKey == option.CurrentKey.InputKey && k.CurrentHotKey.HasSameModifiers(option.CurrentHotKey));
				if (auxiliaryKeyOptionVM != null)
				{
					auxiliaryKeyOptionVM.Set(inputKey);
				}
				if (auxiliaryKeyOptionVM != null)
				{
					MBInformationManager.AddQuickInformation(new TextObject("{=gb2S2aRq}Swapped {FIRST_KEY} and {SECOND_KEY}", null).SetTextVariable("FIRST_KEY", option.Name).SetTextVariable("SECOND_KEY", auxiliaryKeyOptionVM.Name), -1000, null, null, "");
				}
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002140C File Offset: 0x0001F60C
		internal void Update()
		{
			foreach (AuxiliaryKeyOptionVM auxiliaryKeyOptionVM in this.HotKeys)
			{
				auxiliaryKeyOptionVM.Update();
			}
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00021458 File Offset: 0x0001F658
		public void OnDone()
		{
			foreach (AuxiliaryKeyOptionVM auxiliaryKeyOptionVM in this.HotKeys)
			{
				auxiliaryKeyOptionVM.OnDone();
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000214A4 File Offset: 0x0001F6A4
		internal bool IsChanged()
		{
			for (int i = 0; i < this.HotKeys.Count; i++)
			{
				if (this.HotKeys[i].IsChanged)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000214DD File Offset: 0x0001F6DD
		public void OnGamepadActiveStateChanged()
		{
			this.Update();
			this.OnDone();
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x000214EB File Offset: 0x0001F6EB
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x000214F3 File Offset: 0x0001F6F3
		[DataSourceProperty]
		public MBBindingList<AuxiliaryKeyOptionVM> HotKeys
		{
			get
			{
				return this._hotKeys;
			}
			set
			{
				if (value != this._hotKeys)
				{
					this._hotKeys = value;
					base.OnPropertyChangedWithValue<MBBindingList<AuxiliaryKeyOptionVM>>(value, "HotKeys");
				}
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00021511 File Offset: 0x0001F711
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x00021519 File Offset: 0x0001F719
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

		// Token: 0x0400044D RID: 1101
		private readonly Action<KeyOptionVM> _onKeybindRequest;

		// Token: 0x0400044E RID: 1102
		private readonly Func<KeyOptionVM, string> _getExtraInformation;

		// Token: 0x0400044F RID: 1103
		private readonly string _categoryId;

		// Token: 0x04000450 RID: 1104
		private IEnumerable<HotKey> _keys;

		// Token: 0x04000451 RID: 1105
		private string _description;

		// Token: 0x04000452 RID: 1106
		private MBBindingList<AuxiliaryKeyOptionVM> _hotKeys;
	}
}
