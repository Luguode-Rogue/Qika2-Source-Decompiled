using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000257 RID: 599
	public class PlayerIsDaughterTag : ConversationTag
	{
		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x0009DEDB File Offset: 0x0009C0DB
		public override string StringId
		{
			get
			{
				return "PlayerIsDaughterTag";
			}
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x0009DEE2 File Offset: 0x0009C0E2
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && Hero.MainHero.IsFemale && (Hero.MainHero.Father == character.HeroObject || Hero.MainHero.Mother == character.HeroObject);
		}

		// Token: 0x04000A9B RID: 2715
		public const string Id = "PlayerIsDaughterTag";
	}
}
