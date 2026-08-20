using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.AuxiliaryKeys
{
	// Token: 0x0200007B RID: 123
	public class AuxiliaryKeyOptionVM : KeyOptionVM
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0002153C File Offset: 0x0001F73C
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x00021544 File Offset: 0x0001F744
		public HotKey CurrentHotKey { get; private set; }

		// Token: 0x060009AE RID: 2478 RVA: 0x00021550 File Offset: 0x0001F750
		public AuxiliaryKeyOptionVM(HotKey hotKey, Action<KeyOptionVM> onKeybindRequest, Action<AuxiliaryKeyOptionVM, InputKey> onKeySet, Func<AuxiliaryKeyOptionVM, string> getExtraInformation) : base(hotKey.GroupId, hotKey.Id, onKeybindRequest)
		{
			this._onKeySet = onKeySet;
			this._getExtraInformation = getExtraInformation;
			this.CurrentHotKey = hotKey;
			Key key;
			if (!Input.IsGamepadActive)
			{
				key = this.CurrentHotKey.Keys.FirstOrDefault((Key x) => !x.IsControllerInput);
			}
			else
			{
				key = this.CurrentHotKey.Keys.FirstOrDefault((Key x) => x.IsControllerInput);
			}
			base.Key = key;
			if (base.Key == null)
			{
				base.Key = new Key(InputKey.Invalid);
			}
			base.CurrentKey = new Key(base.Key.InputKey);
			this.RefreshValues();
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0002162C File Offset: 0x0001F82C
		public override void RefreshValues()
		{
			base.RefreshValues();
			string name = this.CurrentHotKey.Id;
			TextObject textObject;
			if (Module.CurrentModule.GlobalTextManager.TryGetText("str_hotkey_name", this._groupId + "_" + this._id, out textObject))
			{
				name = textObject.ToString();
			}
			base.Name = name;
			string variable = "";
			TextObject textObject2;
			if (Module.CurrentModule.GlobalTextManager.TryGetText("str_hotkey_description", this._groupId + "_" + this._id, out textObject2))
			{
				variable = textObject2.ToString();
			}
			GameTextManager globalTextManager = Module.CurrentModule.GlobalTextManager;
			base.OptionValueText = globalTextManager.GetHotKeyGameTextFromKeyID(base.CurrentKey.ToString().ToLower()).ToString();
			string text = base.OptionValueText;
			foreach (HotKey.Modifiers modifier in new List<HotKey.Modifiers>
			{
				HotKey.Modifiers.Alt,
				HotKey.Modifiers.Shift,
				HotKey.Modifiers.Control
			})
			{
				if (this.CurrentHotKey.HasModifier(modifier))
				{
					MBTextManager.SetTextVariable("KEY", text, false);
					MBTextManager.SetTextVariable("MODIFIER", globalTextManager.GetHotKeyGameTextFromKeyID("any" + modifier.ToString().ToLower()).ToString(), false);
					text = globalTextManager.FindText("str_hot_key_with_modifier", null).ToString();
				}
			}
			TextObject textObject3 = new TextObject("{=ol0rBSrb}{STR1}{newline}{STR2}", null);
			textObject3.SetTextVariable("STR1", text);
			textObject3.SetTextVariable("STR2", variable);
			textObject3.SetTextVariable("newline", "\n \n");
			base.Description = textObject3.ToString();
			Func<AuxiliaryKeyOptionVM, string> getExtraInformation = this._getExtraInformation;
			base.ExtraInformationText = ((getExtraInformation != null) ? getExtraInformation(this) : null);
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00021814 File Offset: 0x0001FA14
		private void ExecuteKeybindRequest()
		{
			this._onKeybindRequest(this);
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00021822 File Offset: 0x0001FA22
		public override void Set(InputKey newKey)
		{
			this._onKeySet(this, newKey);
			this.RefreshValues();
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00021838 File Offset: 0x0001FA38
		public override void Update()
		{
			Key key;
			if (!Input.IsGamepadActive)
			{
				key = this.CurrentHotKey.Keys.FirstOrDefault((Key x) => !x.IsControllerInput);
			}
			else
			{
				key = this.CurrentHotKey.Keys.FirstOrDefault((Key x) => x.IsControllerInput);
			}
			base.Key = key;
			if (base.Key == null)
			{
				base.Key = new Key(InputKey.Invalid);
			}
			base.CurrentKey = new Key(base.Key.InputKey);
			this.UpdateIsChanged();
			this.RefreshValues();
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000218EE File Offset: 0x0001FAEE
		public override void OnDone()
		{
			base.Key.ChangeKey(base.CurrentKey.InputKey);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00021906 File Offset: 0x0001FB06
		internal override void UpdateIsChanged()
		{
			base.IsChanged = (base.CurrentKey != base.Key);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002191F File Offset: 0x0001FB1F
		public override void ExecuteRevert()
		{
			this.Set(base.Key.InputKey);
		}

		// Token: 0x04000454 RID: 1108
		private readonly Action<AuxiliaryKeyOptionVM, InputKey> _onKeySet;

		// Token: 0x04000455 RID: 1109
		private readonly Func<AuxiliaryKeyOptionVM, string> _getExtraInformation;
	}
}
