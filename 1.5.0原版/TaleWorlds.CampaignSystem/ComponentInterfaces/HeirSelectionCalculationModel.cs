using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001DF RID: 479
	public abstract class HeirSelectionCalculationModel : MBGameModel<HeirSelectionCalculationModel>
	{
		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001F28 RID: 7976
		public abstract int HighestSkillPoint { get; }

		// Token: 0x06001F29 RID: 7977
		public abstract int CalculateHeirSelectionPoint(Hero candidateHeir, Hero deadHero, ref Hero maxSkillHero);
	}
}
