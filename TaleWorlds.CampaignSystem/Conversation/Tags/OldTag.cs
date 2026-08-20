using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000275 RID: 629
	public class OldTag : ConversationTag
	{
		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x0009E703 File Offset: 0x0009C903
		public override string StringId
		{
			get
			{
				return "OldTag";
			}
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x0009E70A File Offset: 0x0009C90A
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.Age > (float)Campaign.Current.Models.AgeModel.BecomeOldAge;
		}

		// Token: 0x04000ABA RID: 2746
		public const string Id = "OldTag";
	}
}
