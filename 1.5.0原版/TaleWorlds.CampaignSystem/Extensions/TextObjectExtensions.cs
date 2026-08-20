using System;
using Helpers;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000179 RID: 377
	public static class TextObjectExtensions
	{
		// Token: 0x06001BD9 RID: 7129 RVA: 0x00090185 File Offset: 0x0008E385
		public static void SetCharacterProperties(this TextObject to, string tag, CharacterObject character, bool includeDetails = false)
		{
			StringHelpers.SetCharacterProperties(tag, character, to, includeDetails);
		}

		// Token: 0x06001BDA RID: 7130 RVA: 0x00090194 File Offset: 0x0008E394
		public static void SetSettlementProperties(this TextObject to, Settlement settlement)
		{
			to.SetTextVariable("IS_SETTLEMENT", 1);
			to.SetTextVariable("IS_CASTLE", settlement.IsCastle ? 1 : 0);
			to.SetTextVariable("IS_TOWN", settlement.IsTown ? 1 : 0);
			to.SetTextVariable("IS_HIDEOUT", settlement.IsHideout ? 1 : 0);
		}
	}
}
