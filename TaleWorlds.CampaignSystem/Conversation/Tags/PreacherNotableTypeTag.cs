using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200027B RID: 635
	public class PreacherNotableTypeTag : ConversationTag
	{
		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06002437 RID: 9271 RVA: 0x0009E886 File Offset: 0x0009CA86
		public override string StringId
		{
			get
			{
				return "PreacherNotableTypeTag";
			}
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x0009E88D File Offset: 0x0009CA8D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.Occupation == Occupation.Preacher;
		}

		// Token: 0x04000AC0 RID: 2752
		public const string Id = "PreacherNotableTypeTag";
	}
}
