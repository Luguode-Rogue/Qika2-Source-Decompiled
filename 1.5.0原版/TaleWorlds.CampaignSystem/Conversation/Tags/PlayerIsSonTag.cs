using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000258 RID: 600
	public class PlayerIsSonTag : ConversationTag
	{
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x0009DF28 File Offset: 0x0009C128
		public override string StringId
		{
			get
			{
				return "PlayerIsSonTag";
			}
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x0009DF2F File Offset: 0x0009C12F
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && !Hero.MainHero.IsFemale && (Hero.MainHero.Father == character.HeroObject || Hero.MainHero.Mother == character.HeroObject);
		}

		// Token: 0x04000A9C RID: 2716
		public const string Id = "PlayerIsSonTag";
	}
}
