using System;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004E5 RID: 1253
	public static class MakePregnantAction
	{
		// Token: 0x06004DC0 RID: 19904 RVA: 0x00188F74 File Offset: 0x00187174
		private static void ApplyInternal(Hero mother)
		{
			mother.IsPregnant = true;
			CampaignEventDispatcher.Instance.OnChildConceived(mother);
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x00188F88 File Offset: 0x00187188
		public static void Apply(Hero mother)
		{
			MakePregnantAction.ApplyInternal(mother);
		}
	}
}
