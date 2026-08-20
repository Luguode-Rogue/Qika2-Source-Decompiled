using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x0200015F RID: 351
	[Serializable]
	public class SupportedFeatures
	{
		// Token: 0x060009B9 RID: 2489 RVA: 0x0000F20C File Offset: 0x0000D40C
		public SupportedFeatures()
		{
			this.Features = -1;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0000F21B File Offset: 0x0000D41B
		public SupportedFeatures(int features)
		{
			this.Features = features;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0000F22C File Offset: 0x0000D42C
		public bool SupportsFeatures(Features feature)
		{
			return (this.Features & (int)feature) == (int)feature;
		}

		// Token: 0x040004C7 RID: 1223
		public int Features;
	}
}
