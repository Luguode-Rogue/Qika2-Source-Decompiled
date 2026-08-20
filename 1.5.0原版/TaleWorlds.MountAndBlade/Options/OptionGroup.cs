using System;
using System.Collections.Generic;
using TaleWorlds.Engine.Options;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Options
{
	// Token: 0x0200039B RID: 923
	public class OptionGroup
	{
		// Token: 0x0600350F RID: 13583 RVA: 0x000DB64D File Offset: 0x000D984D
		public OptionGroup(TextObject groupName, IEnumerable<IOptionData> options)
		{
			this.GroupName = groupName;
			this.Options = options;
		}

		// Token: 0x0400168E RID: 5774
		public readonly TextObject GroupName;

		// Token: 0x0400168F RID: 5775
		public readonly IEnumerable<IOptionData> Options;
	}
}
