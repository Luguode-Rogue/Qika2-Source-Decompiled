using System;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000116 RID: 278
	[AttributeUsage(AttributeTargets.Method, Inherited = false)]
	public class Feature : Attribute
	{
		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x00007FBE File Offset: 0x000061BE
		// (set) Token: 0x0600061E RID: 1566 RVA: 0x00007FC6 File Offset: 0x000061C6
		public Features FeatureFlag { get; private set; }

		// Token: 0x0600061F RID: 1567 RVA: 0x00007FCF File Offset: 0x000061CF
		public Feature(Features flag)
		{
			this.FeatureFlag = flag;
		}
	}
}
