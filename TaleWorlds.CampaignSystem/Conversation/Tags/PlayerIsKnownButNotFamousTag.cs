using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200025F RID: 607
	public class PlayerIsKnownButNotFamousTag : ConversationTag
	{
		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x060023E3 RID: 9187 RVA: 0x0009E0E3 File Offset: 0x0009C2E3
		public override string StringId
		{
			get
			{
				return "PlayerIsKnownButNotFamousTag";
			}
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x0009E0EC File Offset: 0x0009C2EC
		public override bool IsApplicableTo(CharacterObject character)
		{
			int baseRelation = Campaign.Current.Models.DiplomacyModel.GetBaseRelation(Hero.MainHero, Hero.OneToOneConversationHero);
			if (Hero.OneToOneConversationHero.Clan != null && baseRelation == 0)
			{
				baseRelation = Campaign.Current.Models.DiplomacyModel.GetBaseRelation(Hero.MainHero, Hero.OneToOneConversationHero.Clan.Leader);
			}
			return baseRelation != 0 && Clan.PlayerClan.Renown < 50f && Campaign.Current.ConversationManager.CurrentConversationIsFirst;
		}

		// Token: 0x04000AA3 RID: 2723
		public const string Id = "PlayerIsKnownButNotFamousTag";
	}
}
