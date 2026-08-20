using System;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001EC RID: 492
	public abstract class MilitaryPowerModel : MBGameModel<MilitaryPowerModel>
	{
		// Token: 0x06001F6E RID: 8046
		public abstract float GetTroopPower(CharacterObject troop, BattleSideEnum side, MapEvent.PowerCalculationContext context, float leaderModifier);

		// Token: 0x06001F6F RID: 8047
		public abstract float GetPowerOfParty(PartyBase party, BattleSideEnum side, MapEvent.PowerCalculationContext context);

		// Token: 0x06001F70 RID: 8048
		public abstract float GetContextModifier(CharacterObject troop, BattleSideEnum battleSideEnum, MapEvent.PowerCalculationContext context);

		// Token: 0x06001F71 RID: 8049
		public abstract float GetContextModifier(Ship ship, BattleSideEnum battleSideEnum, MapEvent.PowerCalculationContext context);

		// Token: 0x06001F72 RID: 8050
		public abstract MapEvent.PowerCalculationContext GetContextForPosition(CampaignVec2 position);

		// Token: 0x06001F73 RID: 8051
		public abstract float GetDefaultTroopPower(CharacterObject troop);

		// Token: 0x06001F74 RID: 8052
		public abstract float GetPowerModifierOfHero(Hero leaderHero);
	}
}
