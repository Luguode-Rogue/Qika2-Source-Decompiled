using System;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;

namespace SandBox.AdvancedStartOptions
{
	// Token: 0x02000116 RID: 278
	public class IntAdvancedStartOption : AdvancedStartOption
	{
		// Token: 0x06000DB0 RID: 3504 RVA: 0x00062946 File Offset: 0x00060B46
		public IntAdvancedStartOption(string stringId, string categoryId, int minValue, int maxValue, AdvancedStartOption.AdvancedStartOptionCondition onCondition, int defaultValue = 0) : base(new AdvancedStartData<int>(stringId, categoryId, defaultValue), onCondition)
		{
			this.MinValue = minValue;
			this.MaxValue = maxValue;
		}

		// Token: 0x040005D1 RID: 1489
		public readonly int MinValue;

		// Token: 0x040005D2 RID: 1490
		public readonly int MaxValue;
	}
}
