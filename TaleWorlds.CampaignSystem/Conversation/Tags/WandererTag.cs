using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000281 RID: 641
	public class WandererTag : ConversationTag
	{
		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x0009E965 File Offset: 0x0009CB65
		public override string StringId
		{
			get
			{
				return "WandererTag";
			}
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x0009E96C File Offset: 0x0009CB6C
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.IsWanderer;
		}

		// Token: 0x04000AC6 RID: 2758
		public const string Id = "WandererTag";
	}
}
