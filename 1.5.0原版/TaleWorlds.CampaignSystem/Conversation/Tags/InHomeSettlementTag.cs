using System;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000282 RID: 642
	public class InHomeSettlementTag : ConversationTag
	{
		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600244C RID: 9292 RVA: 0x0009E98B File Offset: 0x0009CB8B
		public override string StringId
		{
			get
			{
				return "InHomeSettlementTag";
			}
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x0009E994 File Offset: 0x0009CB94
		public override bool IsApplicableTo(CharacterObject character)
		{
			return (character.IsHero && Settlement.CurrentSettlement != null && character.HeroObject.HomeSettlement == Settlement.CurrentSettlement) || (character.IsHero && Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.OwnerClan.Leader == character.HeroObject);
		}

		// Token: 0x04000AC7 RID: 2759
		public const string Id = "InHomeSettlementTag";
	}
}
