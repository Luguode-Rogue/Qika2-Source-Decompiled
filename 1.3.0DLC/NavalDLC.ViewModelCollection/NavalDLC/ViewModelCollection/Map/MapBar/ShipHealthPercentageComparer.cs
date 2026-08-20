using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Map.MapBar
{
	// Token: 0x02000034 RID: 52
	public class ShipHealthPercentageComparer : IComparer<Ship>
	{
		// Token: 0x0600046A RID: 1130 RVA: 0x00014934 File Offset: 0x00012B34
		public int Compare(Ship x, Ship y)
		{
			int num = MathF.Ceiling(y.GetHealthPercent()).CompareTo(MathF.Ceiling(x.GetHealthPercent()));
			if (num != 0)
			{
				return num;
			}
			return this.ResolveEquality(x, y);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001496D File Offset: 0x00012B6D
		private int ResolveEquality(Ship x, Ship y)
		{
			return x.Name.ToString().CompareTo(y.Name.ToString());
		}
	}
}
