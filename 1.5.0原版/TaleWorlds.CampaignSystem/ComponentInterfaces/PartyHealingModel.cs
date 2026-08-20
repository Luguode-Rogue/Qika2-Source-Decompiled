using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001A1 RID: 417
	public abstract class PartyHealingModel : MBGameModel<PartyHealingModel>
	{
		// Token: 0x06001D08 RID: 7432
		public abstract float GetSurgeryChance(PartyBase party);

		// Token: 0x06001D09 RID: 7433
		public abstract float GetSurvivalChance(PartyBase party, CharacterObject agentCharacter, DamageTypes damageType, bool canDamageKillEvenIfBlunt, PartyBase enemyParty = null);

		// Token: 0x06001D0A RID: 7434
		public abstract int GetSkillXpFromHealingTroop(PartyBase party);

		// Token: 0x06001D0B RID: 7435
		public abstract ExplainedNumber GetDailyHealingForRegulars(PartyBase partyBase, bool isPrisoner, bool includeDescriptions = false);

		// Token: 0x06001D0C RID: 7436
		public abstract ExplainedNumber GetDailyHealingHpForHeroes(PartyBase partyBase, bool isPrisoners, bool includeDescriptions = false);

		// Token: 0x06001D0D RID: 7437
		public abstract float GetSiegeBombardmentHitSurgeryChance(PartyBase party);

		// Token: 0x06001D0E RID: 7438
		public abstract ExplainedNumber GetBattleEndHealingAmount(PartyBase partyBase, Hero hero);
	}
}
