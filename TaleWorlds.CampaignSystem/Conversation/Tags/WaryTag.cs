using System;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200024D RID: 589
	public class WaryTag : ConversationTag
	{
		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x0009DC5F File Offset: 0x0009BE5F
		public override string StringId
		{
			get
			{
				return "WaryTag";
			}
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x0009DC68 File Offset: 0x0009BE68
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.MapFaction != Hero.MainHero.MapFaction && (Settlement.CurrentSettlement == null || Settlement.CurrentSettlement.SiegeEvent != null) && (Campaign.Current.ConversationManager.CurrentConversationIsFirst || FactionManager.IsAtWarAgainstFaction(character.HeroObject.MapFaction, Hero.MainHero.MapFaction));
		}

		// Token: 0x04000A91 RID: 2705
		public const string Id = "WaryTag";
	}
}
