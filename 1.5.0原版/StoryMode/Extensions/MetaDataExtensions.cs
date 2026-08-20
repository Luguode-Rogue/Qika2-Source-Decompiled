using System;
using TaleWorlds.SaveSystem;

namespace StoryMode.Extensions
{
	// Token: 0x02000059 RID: 89
	public static class MetaDataExtensions
	{
		// Token: 0x0600058D RID: 1421 RVA: 0x00020298 File Offset: 0x0001E498
		public static bool HasStoryMode(this MetaData metaData)
		{
			bool result = false;
			string text;
			if (metaData != null && metaData.TryGetValue("Modules", out text))
			{
				string[] array = text.Split(new char[]
				{
					';'
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (string.Equals(array[i], "StoryMode", StringComparison.OrdinalIgnoreCase))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000202F0 File Offset: 0x0001E4F0
		public static bool AreAchievementsDisabled(this MetaData metaData)
		{
			string s;
			int num;
			return metaData != null && metaData.TryGetValue("AchievementsDisabled", out s) && int.TryParse(s, out num) && num == 1;
		}
	}
}
