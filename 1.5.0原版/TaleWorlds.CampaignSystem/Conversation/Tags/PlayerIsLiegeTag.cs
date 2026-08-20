using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000279 RID: 633
	public class PlayerIsLiegeTag : ConversationTag
	{
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x0009E7FF File Offset: 0x0009C9FF
		public override string StringId
		{
			get
			{
				return "PlayerIsLiegeTag";
			}
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x0009E808 File Offset: 0x0009CA08
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.MapFaction.IsKingdomFaction && character.HeroObject.MapFaction == Hero.MainHero.MapFaction && Hero.MainHero.MapFaction.Leader == Hero.MainHero;
		}

		// Token: 0x04000ABE RID: 2750
		public const string Id = "PlayerIsLiegeTag";
	}
}
