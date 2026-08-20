using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.AdvancedStartOptions
{
	// Token: 0x02000112 RID: 274
	public class AdvancedStartOptions
	{
		// Token: 0x06000D9A RID: 3482 RVA: 0x0006232F File Offset: 0x0006052F
		public AdvancedStartOptions()
		{
			this._options = new List<AdvancedStartOption>();
		}

		// Token: 0x06000D9B RID: 3483 RVA: 0x00062344 File Offset: 0x00060544
		public void Add(AdvancedStartOption option)
		{
			for (int i = 0; i < this._options.Count; i++)
			{
				if (this._options[i].StringId == option.StringId)
				{
					Debug.Print("Overriding start option id: " + option.StringId, 0, Debug.DebugColor.White, 17592186044416UL);
					this._options[i] = option;
					return;
				}
			}
			this._options.Add(option);
		}

		// Token: 0x06000D9C RID: 3484 RVA: 0x000623C0 File Offset: 0x000605C0
		public bool RemoveOption(string key)
		{
			for (int i = 0; i < this._options.Count; i++)
			{
				if (this._options[i].StringId == key)
				{
					this._options.RemoveAt(i);
					return true;
				}
			}
			Debug.FailedAssert("Trying to remove nonexistent option", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\SandBox\\AdvancedStartOptions\\AdvancedStartOptions.cs", "RemoveOption", 51);
			return false;
		}

		// Token: 0x06000D9D RID: 3485 RVA: 0x00062424 File Offset: 0x00060624
		public AdvancedStartOption GetOption(string key)
		{
			for (int i = 0; i < this._options.Count; i++)
			{
				if (this._options[i].StringId == key)
				{
					return this._options[i];
				}
			}
			return null;
		}

		// Token: 0x06000D9E RID: 3486 RVA: 0x00062470 File Offset: 0x00060670
		public TextObject GetOptionName(string key)
		{
			AdvancedStartOption advancedStartOption;
			if (this.HasValue(key, out advancedStartOption))
			{
				TextObject name = advancedStartOption.Value.GetName(Module.CurrentModule.GlobalTextManager);
				this.SetTextVariables(key, name);
				return name;
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x000624B0 File Offset: 0x000606B0
		public TextObject GetOptionDescription(string key)
		{
			AdvancedStartOption advancedStartOption;
			if (this.HasValue(key, out advancedStartOption))
			{
				TextObject description = advancedStartOption.Value.GetDescription(Module.CurrentModule.GlobalTextManager);
				this.SetTextVariables(key, description);
				return description;
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06000DA0 RID: 3488 RVA: 0x000624F0 File Offset: 0x000606F0
		public TextObject GetItemDescription(string key)
		{
			AdvancedStartOption advancedStartOption;
			ListAdvancedStartOption listAdvancedStartOption;
			if (this.HasValue(key, out advancedStartOption) && (listAdvancedStartOption = (advancedStartOption as ListAdvancedStartOption)) != null)
			{
				TextObject listItemDescription = listAdvancedStartOption.GetListItemDescription(listAdvancedStartOption.GetValue<string>());
				this.SetTextVariables(key, listItemDescription);
				return listItemDescription;
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06000DA1 RID: 3489 RVA: 0x00062530 File Offset: 0x00060730
		public TextObject GetItemName(string key, string identifier)
		{
			AdvancedStartOption advancedStartOption;
			ListAdvancedStartOption listAdvancedStartOption;
			if (this.HasValue(key, out advancedStartOption) && (listAdvancedStartOption = (advancedStartOption as ListAdvancedStartOption)) != null)
			{
				return listAdvancedStartOption.GetListItemName(identifier);
			}
			return TextObject.GetEmpty();
		}

		// Token: 0x06000DA2 RID: 3490 RVA: 0x00062560 File Offset: 0x00060760
		private void SetTextVariables(string key, TextObject text)
		{
			foreach (AdvancedStartOption advancedStartOption in this._options)
			{
				text.SetTextVariable(advancedStartOption.StringId, advancedStartOption.GetItemName());
			}
		}

		// Token: 0x06000DA3 RID: 3491 RVA: 0x000625C0 File Offset: 0x000607C0
		private bool HasValue(string key, out AdvancedStartOption option)
		{
			option = this.GetOption(key);
			return option != null;
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x000625D0 File Offset: 0x000607D0
		public bool HasValue(string key)
		{
			AdvancedStartOption advancedStartOption;
			return this.HasValue(key, out advancedStartOption);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x000625E6 File Offset: 0x000607E6
		public T GetOption<T>(string key) where T : AdvancedStartOption
		{
			return this.GetOption(key) as T;
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x000625FC File Offset: 0x000607FC
		public bool HasAnyChange()
		{
			foreach (AdvancedStartOption advancedStartOption in this._options)
			{
				if (advancedStartOption.HasValueChanged() && !advancedStartOption.GetIsHidden(this))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00062660 File Offset: 0x00060860
		public bool IsEmpty()
		{
			return this._options.Count == 0;
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00062670 File Offset: 0x00060870
		public IReadOnlyList<AdvancedStartOption> GetAllOptions()
		{
			return this._options;
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00062678 File Offset: 0x00060878
		public AdvancedStartOptionsData GetChangedOptions()
		{
			List<AdvancedStartData> list = new List<AdvancedStartData>();
			foreach (AdvancedStartOption advancedStartOption in this._options)
			{
				if (advancedStartOption.HasValueChanged() && !advancedStartOption.GetIsHidden(this))
				{
					list.Add(advancedStartOption.Value);
				}
			}
			return new AdvancedStartOptionsData(list);
		}

		// Token: 0x040005CD RID: 1485
		private readonly List<AdvancedStartOption> _options;
	}
}
