using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000274 RID: 628
	public class EngagedToPlayerTag : ConversationTag
	{
		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x0009E6D5 File Offset: 0x0009C8D5
		public override string StringId
		{
			get
			{
				return "EngagedToPlayerTag";
			}
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x0009E6DC File Offset: 0x0009C8DC
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && Romance.GetRomanticLevel(character.HeroObject, Hero.MainHero) == Romance.RomanceLevelEnum.CoupleAgreedOnMarriage;
		}

		// Token: 0x04000AB9 RID: 2745
		public const string Id = "EngagedToPlayerTag";
	}
}
