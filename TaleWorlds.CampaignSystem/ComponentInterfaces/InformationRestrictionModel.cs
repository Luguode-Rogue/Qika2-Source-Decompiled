using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000196 RID: 406
	public abstract class InformationRestrictionModel : MBGameModel<InformationRestrictionModel>
	{
		// Token: 0x06001CC7 RID: 7367
		public abstract bool DoesPlayerKnowDetailsOf(Settlement settlement);

		// Token: 0x06001CC8 RID: 7368
		public abstract bool DoesPlayerKnowDetailsOf(Hero hero);
	}
}
