using System;
using System.Linq;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200025C RID: 604
	public class PlayerIsSisterTag : ConversationTag
	{
		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x060023DA RID: 9178 RVA: 0x0009E00B File Offset: 0x0009C20B
		public override string StringId
		{
			get
			{
				return "PlayerIsSisterTag";
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x0009E012 File Offset: 0x0009C212
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.IsFemale && character.IsHero && character.HeroObject.Siblings.Contains(Hero.MainHero);
		}

		// Token: 0x04000AA0 RID: 2720
		public const string Id = "PlayerIsSisterTag";
	}
}
