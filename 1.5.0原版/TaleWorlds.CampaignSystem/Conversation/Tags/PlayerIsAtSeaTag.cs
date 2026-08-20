using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000294 RID: 660
	public class PlayerIsAtSeaTag : ConversationTag
	{
		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002482 RID: 9346 RVA: 0x0009ECDF File Offset: 0x0009CEDF
		public override string StringId
		{
			get
			{
				return "PlayerIsAtSeaTag";
			}
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0009ECE8 File Offset: 0x0009CEE8
		public override bool IsApplicableTo(CharacterObject character)
		{
			MobileParty mobileParty = Hero.MainHero.IsPrisoner ? Hero.MainHero.PartyBelongedToAsPrisoner.MobileParty : Hero.MainHero.PartyBelongedTo;
			MobileParty mobileParty2 = character.HeroObject.IsPrisoner ? character.HeroObject.PartyBelongedToAsPrisoner.MobileParty : character.HeroObject.PartyBelongedTo;
			return mobileParty.IsCurrentlyAtSea && mobileParty2 != mobileParty;
		}

		// Token: 0x04000AD9 RID: 2777
		public const string Id = "PlayerIsAtSeaTag";
	}
}
