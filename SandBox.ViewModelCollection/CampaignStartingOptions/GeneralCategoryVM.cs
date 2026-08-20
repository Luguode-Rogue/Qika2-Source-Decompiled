using System;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.CampaignStartingOptions
{
	// Token: 0x0200005E RID: 94
	public class GeneralCategoryVM : StartingOptionCategoryVM
	{
		// Token: 0x060005CC RID: 1484 RVA: 0x000158D9 File Offset: 0x00013AD9
		public GeneralCategoryVM(string categoryId, TextObject name) : base(categoryId, name)
		{
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000158E3 File Offset: 0x00013AE3
		public override string GetDescription()
		{
			return string.Empty;
		}
	}
}
