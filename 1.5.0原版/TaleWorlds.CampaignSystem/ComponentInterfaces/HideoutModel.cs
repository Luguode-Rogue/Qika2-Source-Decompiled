using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001BC RID: 444
	public abstract class HideoutModel : MBGameModel<HideoutModel>
	{
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001E02 RID: 7682
		public abstract CampaignTime HideoutHiddenDuration { get; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06001E03 RID: 7683
		public abstract int CanAttackHideoutStartTime { get; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001E04 RID: 7684
		public abstract int CanAttackHideoutEndTime { get; }

		// Token: 0x06001E05 RID: 7685
		public abstract float GetRogueryXpGainAsGhost();

		// Token: 0x06001E06 RID: 7686
		public abstract float GetRogueryXpGainOnHideoutMissionEnd(bool isSucceeded);

		// Token: 0x06001E07 RID: 7687
		public abstract float GetSendTroopsSuccessChance(Hideout hideout);
	}
}
