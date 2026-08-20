using System;
using System.Linq;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000260 RID: 608
	public class PlayerIsNobleTag : ConversationTag
	{
		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x060023E6 RID: 9190 RVA: 0x0009E17D File Offset: 0x0009C37D
		public override string StringId
		{
			get
			{
				return "PlayerIsNobleTag";
			}
		}

		// Token: 0x060023E7 RID: 9191 RVA: 0x0009E184 File Offset: 0x0009C384
		public override bool IsApplicableTo(CharacterObject character)
		{
			return Settlement.All.Any((Settlement x) => x.OwnerClan == Hero.MainHero.Clan);
		}

		// Token: 0x04000AA4 RID: 2724
		public const string Id = "PlayerIsNobleTag";
	}
}
