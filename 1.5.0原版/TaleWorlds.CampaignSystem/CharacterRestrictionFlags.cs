using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000083 RID: 131
	[Flags]
	public enum CharacterRestrictionFlags : uint
	{
		// Token: 0x040004F2 RID: 1266
		None = 0U,
		// Token: 0x040004F3 RID: 1267
		NotTransferableInPartyScreen = 1U,
		// Token: 0x040004F4 RID: 1268
		CanNotGoInHideout = 2U
	}
}
