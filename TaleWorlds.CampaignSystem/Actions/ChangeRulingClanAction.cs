using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004C9 RID: 1225
	public class ChangeRulingClanAction
	{
		// Token: 0x06004D3A RID: 19770 RVA: 0x00186898 File Offset: 0x00184A98
		private static void ApplyInternal(Kingdom kingdom, Clan newRulerClan)
		{
			Clan rulingClan = kingdom.RulingClan;
			kingdom.RulingClan = newRulerClan;
			CampaignEventDispatcher.Instance.OnRulingClanChanged(kingdom, rulingClan);
		}

		// Token: 0x06004D3B RID: 19771 RVA: 0x001868BF File Offset: 0x00184ABF
		public static void Apply(Kingdom kingdom, Clan clan)
		{
			ChangeRulingClanAction.ApplyInternal(kingdom, clan);
		}
	}
}
