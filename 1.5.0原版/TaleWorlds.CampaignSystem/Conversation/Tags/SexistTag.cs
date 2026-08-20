using System;
using System.Linq;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x0200026D RID: 621
	public class SexistTag : ConversationTag
	{
		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x0009E481 File Offset: 0x0009C681
		public override string StringId
		{
			get
			{
				return "SexistTag";
			}
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x0009E488 File Offset: 0x0009C688
		public override bool IsApplicableTo(CharacterObject character)
		{
			bool flag = character.HeroObject.Clan.Heroes.Any((Hero x) => x.IsFemale && x.IsCommander);
			int num = character.GetTraitLevel(DefaultTraits.Calculating) + character.GetTraitLevel(DefaultTraits.Mercy);
			int num2 = character.GetTraitLevel(DefaultTraits.Valor) + character.GetTraitLevel(DefaultTraits.Generosity);
			return num < 0 && num2 <= 0 && !flag;
		}

		// Token: 0x04000AB1 RID: 2737
		public const string Id = "SexistTag";
	}
}
