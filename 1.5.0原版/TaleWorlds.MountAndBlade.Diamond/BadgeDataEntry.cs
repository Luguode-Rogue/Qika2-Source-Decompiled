using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x020000EE RID: 238
	[Serializable]
	public class BadgeDataEntry
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00005298 File Offset: 0x00003498
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000052A0 File Offset: 0x000034A0
		[JsonProperty]
		public PlayerId PlayerId { get; set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000052A9 File Offset: 0x000034A9
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x000052B1 File Offset: 0x000034B1
		[JsonProperty]
		public string BadgeId { get; set; }

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x000052BA File Offset: 0x000034BA
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x000052C2 File Offset: 0x000034C2
		[JsonProperty]
		public string ConditionId { get; set; }

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x000052CB File Offset: 0x000034CB
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x000052D3 File Offset: 0x000034D3
		[JsonProperty]
		public int Count { get; set; }

		// Token: 0x06000493 RID: 1171 RVA: 0x000052E4 File Offset: 0x000034E4
		public static Dictionary<ValueTuple<PlayerId, string, string>, int> ToDictionary(List<BadgeDataEntry> entries)
		{
			Dictionary<ValueTuple<PlayerId, string, string>, int> dictionary = new Dictionary<ValueTuple<PlayerId, string, string>, int>();
			if (entries != null)
			{
				foreach (BadgeDataEntry badgeDataEntry in entries)
				{
					dictionary.Add(new ValueTuple<PlayerId, string, string>(badgeDataEntry.PlayerId, badgeDataEntry.BadgeId, badgeDataEntry.ConditionId), badgeDataEntry.Count);
				}
			}
			return dictionary;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00005358 File Offset: 0x00003558
		public static List<BadgeDataEntry> ToList(Dictionary<ValueTuple<PlayerId, string, string>, int> dictionary)
		{
			List<BadgeDataEntry> list = new List<BadgeDataEntry>();
			if (dictionary != null)
			{
				foreach (KeyValuePair<ValueTuple<PlayerId, string, string>, int> keyValuePair in dictionary)
				{
					list.Add(new BadgeDataEntry
					{
						PlayerId = keyValuePair.Key.Item1,
						BadgeId = keyValuePair.Key.Item2,
						ConditionId = keyValuePair.Key.Item3,
						Count = keyValuePair.Value
					});
				}
			}
			return list;
		}
	}
}
