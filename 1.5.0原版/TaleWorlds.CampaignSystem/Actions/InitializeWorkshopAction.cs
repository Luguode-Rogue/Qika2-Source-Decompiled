using System;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Actions
{
	// Token: 0x020004DF RID: 1247
	public static class InitializeWorkshopAction
	{
		// Token: 0x06004DA7 RID: 19879 RVA: 0x0018815C File Offset: 0x0018635C
		public static void ApplyByNewGame(Workshop workshop, Hero workshopOwner, WorkshopType workshopType)
		{
			workshop.InitializeWorkshop(workshopOwner, workshopType);
			TextObject firstName;
			TextObject fullName;
			NameGenerator.Current.GenerateHeroNameAndHeroFullName(workshopOwner, out firstName, out fullName, true);
			workshopOwner.SetName(fullName, firstName);
			CampaignEventDispatcher.Instance.OnWorkshopInitialized(workshop);
		}
	}
}
