using System;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000277 RID: 631
	public class OnTheRoadTag : ConversationTag
	{
		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x0009E779 File Offset: 0x0009C979
		public override string StringId
		{
			get
			{
				return "OnTheRoadTag";
			}
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x0009E780 File Offset: 0x0009C980
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Settlement.CurrentSettlement == null;
		}

		// Token: 0x04000ABC RID: 2748
		public const string Id = "OnTheRoadTag";
	}
}
