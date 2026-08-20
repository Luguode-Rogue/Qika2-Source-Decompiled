using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000256 RID: 598
	public class PlayerIsSpouseTag : ConversationTag
	{
		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060023C8 RID: 9160 RVA: 0x0009DEAE File Offset: 0x0009C0AE
		public override string StringId
		{
			get
			{
				return "PlayerIsSpouseTag";
			}
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x0009DEB5 File Offset: 0x0009C0B5
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && Hero.MainHero.Spouse == character.HeroObject;
		}

		// Token: 0x04000A9A RID: 2714
		public const string Id = "PlayerIsSpouseTag";
	}
}
