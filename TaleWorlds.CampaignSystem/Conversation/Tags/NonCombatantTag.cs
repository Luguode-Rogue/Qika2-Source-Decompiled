using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200024B RID: 587
	public class NonCombatantTag : ConversationTag
	{
		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x0009DC10 File Offset: 0x0009BE10
		public override string StringId
		{
			get
			{
				return "NonCombatantTag";
			}
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x0009DC17 File Offset: 0x0009BE17
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.IsNoncombatant;
		}

		// Token: 0x04000A8F RID: 2703
		public const string Id = "NonCombatantTag";
	}
}
