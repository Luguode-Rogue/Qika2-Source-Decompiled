using System;

namespace TaleWorlds.Engine.Options
{
	// Token: 0x020000A4 RID: 164
	public interface INumericOptionData : IOptionData
	{
		// Token: 0x06000F4D RID: 3917
		float GetMinValue();

		// Token: 0x06000F4E RID: 3918
		float GetMaxValue();

		// Token: 0x06000F4F RID: 3919
		bool GetIsDiscrete();

		// Token: 0x06000F50 RID: 3920
		int GetDiscreteIncrementInterval();

		// Token: 0x06000F51 RID: 3921
		bool GetShouldUpdateContinuously();
	}
}
