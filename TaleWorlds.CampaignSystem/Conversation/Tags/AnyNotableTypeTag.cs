using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000280 RID: 640
	public class AnyNotableTypeTag : ConversationTag
	{
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06002446 RID: 9286 RVA: 0x0009E93F File Offset: 0x0009CB3F
		public override string StringId
		{
			get
			{
				return "AnyNotableTypeTag";
			}
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x0009E946 File Offset: 0x0009CB46
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.IsNotable;
		}

		// Token: 0x04000AC5 RID: 2757
		public const string Id = "AnyNotableTypeTag";
	}
}
