using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200025E RID: 606
	public class PlayerIsFamousTag : ConversationTag
	{
		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x060023E0 RID: 9184 RVA: 0x0009E0BE File Offset: 0x0009C2BE
		public override string StringId
		{
			get
			{
				return "PlayerIsFamousTag";
			}
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x0009E0C5 File Offset: 0x0009C2C5
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Clan.PlayerClan.Renown >= 50f;
		}

		// Token: 0x04000AA2 RID: 2722
		public const string Id = "PlayerIsFamousTag";
	}
}
