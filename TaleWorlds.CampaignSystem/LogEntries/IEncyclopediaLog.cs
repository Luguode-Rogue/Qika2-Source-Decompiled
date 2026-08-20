using System;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.LogEntries
{
	// Token: 0x02000368 RID: 872
	public interface IEncyclopediaLog
	{
		// Token: 0x060033FA RID: 13306
		bool IsVisibleInEncyclopediaPageOf(MBObjectBase obj);

		// Token: 0x060033FB RID: 13307
		TextObject GetEncyclopediaText();

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060033FC RID: 13308
		CampaignTime GameTime { get; }
	}
}
