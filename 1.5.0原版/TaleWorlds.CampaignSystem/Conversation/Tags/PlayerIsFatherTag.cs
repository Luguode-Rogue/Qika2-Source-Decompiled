using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000259 RID: 601
	public class PlayerIsFatherTag : ConversationTag
	{
		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060023D1 RID: 9169 RVA: 0x0009DF75 File Offset: 0x0009C175
		public override string StringId
		{
			get
			{
				return "PlayerIsFatherTag";
			}
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x0009DF7C File Offset: 0x0009C17C
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.Father == Hero.MainHero;
		}

		// Token: 0x04000A9D RID: 2717
		public const string Id = "PlayerIsFatherTag";
	}
}
