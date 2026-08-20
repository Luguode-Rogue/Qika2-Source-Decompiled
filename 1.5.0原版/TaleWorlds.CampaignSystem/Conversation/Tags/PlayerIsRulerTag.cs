using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000261 RID: 609
	public class PlayerIsRulerTag : ConversationTag
	{
		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x060023E9 RID: 9193 RVA: 0x0009E1B7 File Offset: 0x0009C3B7
		public override string StringId
		{
			get
			{
				return "PlayerIsRulerTag";
			}
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x0009E1BE File Offset: 0x0009C3BE
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.Clan.Leader == Hero.MainHero;
		}

		// Token: 0x04000AA5 RID: 2725
		public const string Id = "PlayerIsRulerTag";
	}
}
