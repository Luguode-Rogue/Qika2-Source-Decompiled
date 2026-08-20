using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000175 RID: 373
	public static class Attributes
	{
		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001BD5 RID: 7125 RVA: 0x00090159 File Offset: 0x0008E359
		public static MBReadOnlyList<CharacterAttribute> All
		{
			get
			{
				return Campaign.Current.AllCharacterAttributes;
			}
		}
	}
}
