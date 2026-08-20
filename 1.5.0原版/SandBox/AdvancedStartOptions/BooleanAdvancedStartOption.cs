using System;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;

namespace SandBox.AdvancedStartOptions
{
	// Token: 0x02000114 RID: 276
	public class BooleanAdvancedStartOption : AdvancedStartOption
	{
		// Token: 0x06000DAD RID: 3501 RVA: 0x000628F7 File Offset: 0x00060AF7
		public BooleanAdvancedStartOption(string stringId, string categoryId, AdvancedStartOption.AdvancedStartOptionCondition onCondition, bool defaultValue = false) : base(new AdvancedStartData<bool>(stringId, categoryId, defaultValue), onCondition)
		{
		}
	}
}
