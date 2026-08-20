using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C0 RID: 448
	public abstract class RansomValueCalculationModel : MBGameModel<RansomValueCalculationModel>
	{
		// Token: 0x06001E2D RID: 7725
		public abstract int PrisonerRansomValue(CharacterObject prisoner, Hero sellerHero = null);
	}
}
