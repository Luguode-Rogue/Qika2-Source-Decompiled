using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000253 RID: 595
	public class PlayerIsEnemyTag : ConversationTag
	{
		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x0009DE24 File Offset: 0x0009C024
		public override string StringId
		{
			get
			{
				return "PlayerIsEnemyTag";
			}
		}

		// Token: 0x060023C0 RID: 9152 RVA: 0x0009DE2B File Offset: 0x0009C02B
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && FactionManager.IsAtWarAgainstFaction(character.HeroObject.MapFaction, Hero.MainHero.MapFaction);
		}

		// Token: 0x04000A97 RID: 2711
		public const string Id = "PlayerIsEnemyTag";
	}
}
