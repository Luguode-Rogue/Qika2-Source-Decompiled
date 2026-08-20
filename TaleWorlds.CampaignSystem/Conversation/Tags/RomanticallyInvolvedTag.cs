using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000272 RID: 626
	public class RomanticallyInvolvedTag : ConversationTag
	{
		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x0009E61B File Offset: 0x0009C81B
		public override string StringId
		{
			get
			{
				return "RomanticallyInvolvedTag";
			}
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x0009E622 File Offset: 0x0009C822
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && Romance.GetRomanticLevel(character.HeroObject, CharacterObject.PlayerCharacter.HeroObject) >= Romance.RomanceLevelEnum.CourtshipStarted;
		}

		// Token: 0x04000AB6 RID: 2742
		public const string Id = "RomanticallyInvolvedTag";
	}
}
