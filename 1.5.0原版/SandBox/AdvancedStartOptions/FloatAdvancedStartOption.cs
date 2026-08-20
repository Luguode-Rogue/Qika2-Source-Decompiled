using System;
using TaleWorlds.CampaignSystem.AdvancedStartOptions;
using TaleWorlds.Library;

namespace SandBox.AdvancedStartOptions
{
	// Token: 0x02000115 RID: 277
	public class FloatAdvancedStartOption : AdvancedStartOption
	{
		// Token: 0x06000DAE RID: 3502 RVA: 0x00062909 File Offset: 0x00060B09
		public override bool HasValueChanged()
		{
			return !base.GetValue<float>().ApproximatelyEqualsTo(base.GetDefaultValue<float>(), 1E-05f);
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x00062924 File Offset: 0x00060B24
		public FloatAdvancedStartOption(string stringId, string categoryId, float minValue, float maxValue, AdvancedStartOption.AdvancedStartOptionCondition onCondition, float defaultValue = 0f) : base(new AdvancedStartData<float>(stringId, categoryId, defaultValue), onCondition)
		{
			this.MinValue = minValue;
			this.MaxValue = maxValue;
		}

		// Token: 0x040005CF RID: 1487
		public readonly float MinValue;

		// Token: 0x040005D0 RID: 1488
		public readonly float MaxValue;
	}
}
