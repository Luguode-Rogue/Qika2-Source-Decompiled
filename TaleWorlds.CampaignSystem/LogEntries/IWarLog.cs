using System;

namespace TaleWorlds.CampaignSystem.LogEntries
{
	// Token: 0x02000369 RID: 873
	public interface IWarLog
	{
		// Token: 0x060033FD RID: 13309
		bool IsRelatedToWar(StanceLink stance, out IFaction effector, out IFaction effected);
	}
}
