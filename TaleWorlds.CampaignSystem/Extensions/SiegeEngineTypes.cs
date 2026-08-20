using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000177 RID: 375
	public static class SiegeEngineTypes
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x00090171 File Offset: 0x0008E371
		public static MBReadOnlyList<SiegeEngineType> All
		{
			get
			{
				return Campaign.Current.AllSiegeEngineTypes;
			}
		}
	}
}
