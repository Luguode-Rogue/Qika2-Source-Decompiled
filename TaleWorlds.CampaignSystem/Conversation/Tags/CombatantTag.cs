using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200024C RID: 588
	public class CombatantTag : ConversationTag
	{
		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060023AA RID: 9130 RVA: 0x0009DC36 File Offset: 0x0009BE36
		public override string StringId
		{
			get
			{
				return "CombatantTag";
			}
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x0009DC3D File Offset: 0x0009BE3D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return !character.IsHero || !character.HeroObject.IsNoncombatant;
		}

		// Token: 0x04000A90 RID: 2704
		public const string Id = "CombatantTag";
	}
}
