using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Extensions
{
	// Token: 0x02000174 RID: 372
	public static class Skills
	{
		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001BD3 RID: 7123 RVA: 0x00090140 File Offset: 0x0008E340
		public static MBReadOnlyList<SkillObject> All
		{
			get
			{
				return Campaign.Current.AllSkills;
			}
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x0009014C File Offset: 0x0008E34C
		public static SkillObject GetSkill(int i)
		{
			return Skills.All[i];
		}
	}
}
