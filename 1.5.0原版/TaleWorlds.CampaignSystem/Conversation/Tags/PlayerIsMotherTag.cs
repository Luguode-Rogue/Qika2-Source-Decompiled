using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200025A RID: 602
	public class PlayerIsMotherTag : ConversationTag
	{
		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x060023D4 RID: 9172 RVA: 0x0009DFA2 File Offset: 0x0009C1A2
		public override string StringId
		{
			get
			{
				return "PlayerIsMotherTag";
			}
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x0009DFA9 File Offset: 0x0009C1A9
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.Mother == Hero.MainHero;
		}

		// Token: 0x04000A9E RID: 2718
		public const string Id = "PlayerIsMotherTag";
	}
}
