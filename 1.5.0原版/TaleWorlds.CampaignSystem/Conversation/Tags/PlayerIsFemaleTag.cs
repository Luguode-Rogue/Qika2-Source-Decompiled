using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000264 RID: 612
	public class PlayerIsFemaleTag : ConversationTag
	{
		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x060023F2 RID: 9202 RVA: 0x0009E20F File Offset: 0x0009C40F
		public override string StringId
		{
			get
			{
				return "PlayerIsFemaleTag";
			}
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x0009E216 File Offset: 0x0009C416
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.IsFemale;
		}

		// Token: 0x04000AA8 RID: 2728
		public const string Id = "PlayerIsFemaleTag";
	}
}
