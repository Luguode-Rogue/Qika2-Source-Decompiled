using System;
using Helpers;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000276 RID: 630
	public class AttackingTag : ConversationTag
	{
		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06002428 RID: 9256 RVA: 0x0009E731 File Offset: 0x0009C931
		public override string StringId
		{
			get
			{
				return "AttackingTag";
			}
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x0009E738 File Offset: 0x0009C938
		public override bool IsApplicableTo(CharacterObject character)
		{
			return HeroHelper.WillLordAttack() || (Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.SiegeEvent != null && Settlement.CurrentSettlement.Parties.Contains(Hero.MainHero.PartyBelongedTo));
		}

		// Token: 0x04000ABB RID: 2747
		public const string Id = "AttackingTag";
	}
}
