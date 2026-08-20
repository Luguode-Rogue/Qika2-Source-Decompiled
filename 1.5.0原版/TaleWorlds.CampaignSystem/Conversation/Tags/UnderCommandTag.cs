using System;
using Helpers;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200026E RID: 622
	public class UnderCommandTag : ConversationTag
	{
		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x0009E50E File Offset: 0x0009C70E
		public override string StringId
		{
			get
			{
				return "UnderCommandTag";
			}
		}

		// Token: 0x06002411 RID: 9233 RVA: 0x0009E515 File Offset: 0x0009C715
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.Spouse != Hero.MainHero && HeroHelper.UnderPlayerCommand(character.HeroObject);
		}

		// Token: 0x04000AB2 RID: 2738
		public const string Id = "UnderCommandTag";
	}
}
