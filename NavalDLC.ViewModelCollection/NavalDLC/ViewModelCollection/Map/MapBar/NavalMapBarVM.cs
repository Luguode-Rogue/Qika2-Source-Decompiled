using System;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.MapBar;

namespace NavalDLC.ViewModelCollection.Map.MapBar
{
	// Token: 0x02000032 RID: 50
	public class NavalMapBarVM : MapBarVM
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x0001466A File Offset: 0x0001286A
		protected override MapInfoVM CreateInfoVM()
		{
			return new NavalMapInfoVM();
		}
	}
}
