using System;
using Helpers;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000254 RID: 596
	public class AlliedLordTag : ConversationTag
	{
		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x060023C2 RID: 9154 RVA: 0x0009DE59 File Offset: 0x0009C059
		public override string StringId
		{
			get
			{
				return "PlayerIsAlliedTag";
			}
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x0009DE60 File Offset: 0x0009C060
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && DiplomacyHelper.IsSameFactionAndNotEliminated(character.HeroObject.MapFaction, Hero.MainHero.MapFaction);
		}

		// Token: 0x04000A98 RID: 2712
		public const string Id = "PlayerIsAlliedTag";
	}
}
