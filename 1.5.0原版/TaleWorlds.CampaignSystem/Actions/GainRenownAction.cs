using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004DA RID: 1242
	public static class GainRenownAction
	{
		// Token: 0x06004D95 RID: 19861 RVA: 0x00187CE7 File Offset: 0x00185EE7
		private static void ApplyInternal(Hero hero, float gainedRenown, bool doNotNotify)
		{
			if (gainedRenown > 0f)
			{
				hero.Clan.AddRenown(gainedRenown, true);
				CampaignEventDispatcher.Instance.OnRenownGained(hero, (int)gainedRenown, doNotNotify);
			}
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x00187D0C File Offset: 0x00185F0C
		public static void Apply(Hero hero, float renownValue, bool doNotNotify = false)
		{
			GainRenownAction.ApplyInternal(hero, renownValue, doNotNotify);
		}
	}
}
