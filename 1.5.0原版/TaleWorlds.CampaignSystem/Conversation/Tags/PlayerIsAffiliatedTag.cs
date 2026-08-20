using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000255 RID: 597
	public class PlayerIsAffiliatedTag : ConversationTag
	{
		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x0009DE8E File Offset: 0x0009C08E
		public override string StringId
		{
			get
			{
				return "PlayerIsAffiliatedTag";
			}
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x0009DE95 File Offset: 0x0009C095
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Hero.MainHero.MapFaction.IsKingdomFaction;
		}

		// Token: 0x04000A99 RID: 2713
		public const string Id = "PlayerIsAffiliatedTag";
	}
}
