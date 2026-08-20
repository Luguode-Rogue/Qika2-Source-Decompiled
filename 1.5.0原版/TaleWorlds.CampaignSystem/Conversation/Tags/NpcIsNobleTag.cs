using System;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000266 RID: 614
	public class NpcIsNobleTag : ConversationTag
	{
		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x060023F8 RID: 9208 RVA: 0x0009E248 File Offset: 0x0009C448
		public override string StringId
		{
			get
			{
				return "NpcIsNobleTag";
			}
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x0009E250 File Offset: 0x0009C450
		public override bool IsApplicableTo(CharacterObject character)
		{
			Hero heroObject = character.HeroObject;
			if (heroObject == null)
			{
				return false;
			}
			Clan clan = heroObject.Clan;
			bool? flag = (clan != null) ? new bool?(clan.IsNoble) : null;
			bool flag2 = true;
			return flag.GetValueOrDefault() == flag2 & flag != null;
		}

		// Token: 0x04000AAA RID: 2730
		public const string Id = "NpcIsNobleTag";
	}
}
