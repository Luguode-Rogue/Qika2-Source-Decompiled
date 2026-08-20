using System;
using System.Text;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.CampaignStartingOptions
{
	// Token: 0x0200005F RID: 95
	public class GlobalModifiersCategoryVM : StartingOptionCategoryVM
	{
		// Token: 0x060005CE RID: 1486 RVA: 0x000158EA File Offset: 0x00013AEA
		public GlobalModifiersCategoryVM(string categoryId, TextObject name) : base(categoryId, name)
		{
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000158F4 File Offset: 0x00013AF4
		public override string GetDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < base.Options.Count; i++)
			{
				StartingOptionVM startingOptionVM = base.Options[i];
				if (StartingOptionCategoryVM.IsOptionRelevant(startingOptionVM))
				{
					int optionType = startingOptionVM.OptionType;
					if (optionType != 0)
					{
						if (optionType == 1)
						{
							StartingOptionCategoryVM.AppendEntry(stringBuilder, startingOptionVM.Name + ": " + startingOptionVM.ValueAsString, "\n");
						}
					}
					else if (startingOptionVM.ValueAsBoolean)
					{
						StartingOptionCategoryVM.AppendEntry(stringBuilder, startingOptionVM.Name, "\n");
					}
				}
			}
			return stringBuilder.ToString();
		}
	}
}
