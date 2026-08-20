using System;
using System.Linq;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200025D RID: 605
	public class PlayerIsKinTag : ConversationTag
	{
		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x060023DD RID: 9181 RVA: 0x0009E047 File Offset: 0x0009C247
		public override string StringId
		{
			get
			{
				return "PlayerIsKinTag";
			}
		}

		// Token: 0x060023DE RID: 9182 RVA: 0x0009E050 File Offset: 0x0009C250
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && (character.HeroObject.Siblings.Contains(Hero.MainHero) || character.HeroObject.Mother == Hero.MainHero || character.HeroObject.Father == Hero.MainHero || character.HeroObject.Spouse == Hero.MainHero);
		}

		// Token: 0x04000AA1 RID: 2721
		public const string Id = "PlayerIsKinTag";
	}
}
