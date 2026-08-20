using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x0200018E RID: 398
	public abstract class CharacterStatsModel : MBGameModel<CharacterStatsModel>
	{
		// Token: 0x06001C78 RID: 7288
		public abstract ExplainedNumber MaxHitpoints(CharacterObject character, bool includeDescriptions = false);

		// Token: 0x06001C79 RID: 7289
		public abstract int GetTier(CharacterObject character);

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001C7A RID: 7290
		public abstract int MaxCharacterTier { get; }

		// Token: 0x06001C7B RID: 7291
		public abstract int WoundedHitPointLimit(Hero hero);
	}
}
