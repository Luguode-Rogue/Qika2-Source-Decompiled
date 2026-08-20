using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200027C RID: 636
	public class HeadmanNotableTypeTag : ConversationTag
	{
		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x0009E8AB File Offset: 0x0009CAAB
		public override string StringId
		{
			get
			{
				return "HeadmanNotableTypeTag";
			}
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x0009E8B2 File Offset: 0x0009CAB2
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.Occupation == Occupation.Headman;
		}

		// Token: 0x04000AC1 RID: 2753
		public const string Id = "HeadmanNotableTypeTag";
	}
}
