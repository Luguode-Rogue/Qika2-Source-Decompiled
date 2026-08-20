using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004C8 RID: 1224
	public static class ChangeRomanticStateAction
	{
		// Token: 0x06004D38 RID: 19768 RVA: 0x00186874 File Offset: 0x00184A74
		private static void ApplyInternal(Hero hero1, Hero hero2, Romance.RomanceLevelEnum toWhat)
		{
			Romance.SetRomanticState(hero1, hero2, toWhat);
			CampaignEventDispatcher.Instance.OnRomanticStateChanged(hero1, hero2, toWhat);
		}

		// Token: 0x06004D39 RID: 19769 RVA: 0x0018688B File Offset: 0x00184A8B
		public static void Apply(Hero person1, Hero person2, Romance.RomanceLevelEnum toWhat)
		{
			ChangeRomanticStateAction.ApplyInternal(person1, person2, toWhat);
		}
	}
}
