using System;
using System.Linq;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000278 RID: 632
	public class PlayerBesiegingTag : ConversationTag
	{
		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600242E RID: 9262 RVA: 0x0009E792 File Offset: 0x0009C992
		public override string StringId
		{
			get
			{
				return "PlayerBesiegingTag";
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x0009E79C File Offset: 0x0009C99C
		public override bool IsApplicableTo(CharacterObject character)
		{
			if (Settlement.CurrentSettlement != null && Settlement.CurrentSettlement.SiegeEvent != null)
			{
				return Settlement.CurrentSettlement.SiegeEvent.BesiegerCamp.GetInvolvedPartiesForEventType(MapEvent.BattleTypes.Siege).Any((PartyBase party) => party.MobileParty == Hero.MainHero.PartyBelongedTo);
			}
			return false;
		}

		// Token: 0x04000ABD RID: 2749
		public const string Id = "PlayerBesiegingTag";
	}
}
