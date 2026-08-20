using System;
using System.Linq;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200025B RID: 603
	public class PlayerIsBrotherTag : ConversationTag
	{
		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x060023D7 RID: 9175 RVA: 0x0009DFCF File Offset: 0x0009C1CF
		public override string StringId
		{
			get
			{
				return "PlayerIsBrotherTag";
			}
		}

		// Token: 0x060023D8 RID: 9176 RVA: 0x0009DFD6 File Offset: 0x0009C1D6
		public override bool IsApplicableTo(CharacterObject character)
		{
			return !Hero.MainHero.IsFemale && character.IsHero && character.HeroObject.Siblings.Contains(Hero.MainHero);
		}

		// Token: 0x04000A9F RID: 2719
		public const string Id = "PlayerIsBrotherTag";
	}
}
