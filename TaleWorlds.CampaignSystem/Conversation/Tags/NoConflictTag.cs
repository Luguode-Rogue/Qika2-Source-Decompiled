using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000269 RID: 617
	public class NoConflictTag : ConversationTag
	{
		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06002401 RID: 9217 RVA: 0x0009E3C4 File Offset: 0x0009C5C4
		public override string StringId
		{
			get
			{
				return "NoConflictTag";
			}
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x0009E3CC File Offset: 0x0009C5CC
		public override bool IsApplicableTo(CharacterObject character)
		{
			bool flag = new HostileRelationshipTag().IsApplicableTo(character);
			bool flag2 = new PlayerIsEnemyTag().IsApplicableTo(character);
			return !flag && !flag2;
		}

		// Token: 0x04000AAD RID: 2733
		public const string Id = "NoConflictTag";
	}
}
