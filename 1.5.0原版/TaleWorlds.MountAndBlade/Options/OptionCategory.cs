using System;
using System.Collections.Generic;
using TaleWorlds.Engine.Options;

namespace TaleWorlds.MountAndBlade.Options
{
	// Token: 0x0200039A RID: 922
	public class OptionCategory
	{
		// Token: 0x0600350E RID: 13582 RVA: 0x000DB637 File Offset: 0x000D9837
		public OptionCategory(IEnumerable<IOptionData> baseOptions, IEnumerable<OptionGroup> groups)
		{
			this.BaseOptions = baseOptions;
			this.Groups = groups;
		}

		// Token: 0x0400168C RID: 5772
		public readonly IEnumerable<IOptionData> BaseOptions;

		// Token: 0x0400168D RID: 5773
		public readonly IEnumerable<OptionGroup> Groups;
	}
}
