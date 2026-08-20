using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200024A RID: 586
	public class NpcIsLiegeTag : ConversationTag
	{
		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x0009DBEA File Offset: 0x0009BDEA
		public override string StringId
		{
			get
			{
				return "NpcIsLiegeTag";
			}
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x0009DBF1 File Offset: 0x0009BDF1
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.HeroObject.IsKingdomLeader;
		}

		// Token: 0x04000A8E RID: 2702
		public const string Id = "NpcIsLiegeTag";
	}
}
