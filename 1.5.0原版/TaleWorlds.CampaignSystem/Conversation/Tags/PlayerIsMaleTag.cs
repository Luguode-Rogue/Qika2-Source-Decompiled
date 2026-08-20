using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000265 RID: 613
	public class PlayerIsMaleTag : ConversationTag
	{
		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x060023F5 RID: 9205 RVA: 0x0009E22A File Offset: 0x0009C42A
		public override string StringId
		{
			get
			{
				return "PlayerIsMaleTag";
			}
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x0009E231 File Offset: 0x0009C431
		public override bool IsApplicableTo(CharacterObject character)
		{
			return !Hero.MainHero.IsFemale;
		}

		// Token: 0x04000AA9 RID: 2729
		public const string Id = "PlayerIsMaleTag";
	}
}
