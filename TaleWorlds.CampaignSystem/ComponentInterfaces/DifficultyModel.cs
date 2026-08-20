using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001F9 RID: 505
	public abstract class DifficultyModel : MBGameModel<DifficultyModel>
	{
		// Token: 0x06001FDA RID: 8154
		public abstract float GetPlayerTroopsReceivedDamageMultiplier();

		// Token: 0x06001FDB RID: 8155
		public abstract int GetPlayerRecruitSlotBonus();

		// Token: 0x06001FDC RID: 8156
		public abstract float GetPlayerMapMovementSpeedBonusMultiplier();

		// Token: 0x06001FDD RID: 8157
		public abstract float GetCombatAIDifficultyMultiplier();

		// Token: 0x06001FDE RID: 8158
		public abstract float GetPersuasionBonusChance();

		// Token: 0x06001FDF RID: 8159
		public abstract float GetClanMemberDeathChanceMultiplier();

		// Token: 0x06001FE0 RID: 8160
		public abstract float GetStealthDifficultyMultiplier();

		// Token: 0x06001FE1 RID: 8161
		public abstract float GetDisguiseDifficultyMultiplier();
	}
}
