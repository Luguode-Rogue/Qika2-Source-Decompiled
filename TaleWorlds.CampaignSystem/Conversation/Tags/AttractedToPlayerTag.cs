using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000273 RID: 627
	public class AttractedToPlayerTag : ConversationTag
	{
		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x0009E651 File Offset: 0x0009C851
		public override string StringId
		{
			get
			{
				return "AttractedToPlayerTag";
			}
		}

		// Token: 0x06002420 RID: 9248 RVA: 0x0009E658 File Offset: 0x0009C858
		public override bool IsApplicableTo(CharacterObject character)
		{
			Hero heroObject = character.HeroObject;
			return heroObject != null && Hero.MainHero.IsFemale != heroObject.IsFemale && !FactionManager.IsAtWarAgainstFaction(heroObject.MapFaction, Hero.MainHero.MapFaction) && Campaign.Current.Models.RomanceModel.GetAttractionValuePercentage(heroObject, Hero.MainHero) > 70 && heroObject.Spouse == null && Hero.MainHero.Spouse == null;
		}

		// Token: 0x04000AB7 RID: 2743
		public const string Id = "AttractedToPlayerTag";

		// Token: 0x04000AB8 RID: 2744
		private const int MinimumFlirtPercentageForComment = 70;
	}
}
