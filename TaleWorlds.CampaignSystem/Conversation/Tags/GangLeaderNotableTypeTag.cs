using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200027D RID: 637
	public class GangLeaderNotableTypeTag : ConversationTag
	{
		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x0600243D RID: 9277 RVA: 0x0009E8D0 File Offset: 0x0009CAD0
		public override string StringId
		{
			get
			{
				return "GangLeaderNotableTypeTag";
			}
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x0009E8D7 File Offset: 0x0009CAD7
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.Occupation == Occupation.GangLeader;
		}

		// Token: 0x04000AC2 RID: 2754
		public const string Id = "GangLeaderNotableTypeTag";
	}
}
