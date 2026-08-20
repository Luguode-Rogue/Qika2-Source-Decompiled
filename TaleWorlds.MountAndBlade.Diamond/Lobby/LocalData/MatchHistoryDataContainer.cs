using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x02000177 RID: 375
	public class MatchHistoryDataContainer : MultiplayerLocalDataContainer<MatchHistoryData>
	{
		// Token: 0x06000A81 RID: 2689 RVA: 0x000110C7 File Offset: 0x0000F2C7
		public MatchHistoryDataContainer()
		{
			this._matchesToRemove = new List<MatchHistoryData>();
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000110DA File Offset: 0x0000F2DA
		protected override string GetSaveDirectoryName()
		{
			return "Data";
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000110E1 File Offset: 0x0000F2E1
		protected override string GetSaveFileName()
		{
			return "History.json";
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000110E8 File Offset: 0x0000F2E8
		protected override void OnBeforeRemoveEntry(MatchHistoryData item, out bool canRemoveEntry)
		{
			base.OnBeforeRemoveEntry(item, out canRemoveEntry);
			this._matchesToRemove.Remove(item);
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00011100 File Offset: 0x0000F300
		protected override void OnBeforeAddEntry(MatchHistoryData item, out bool canAddEntry)
		{
			bool flag;
			base.OnBeforeAddEntry(item, out flag);
			MBReadOnlyList<MatchHistoryData> entries = base.GetEntries();
			bool flag2 = false;
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i].MatchId == item.MatchId)
				{
					MatchHistoryDataContainer.PrintDebugLog("Found existing match with id trying to replace: " + entries[i].MatchId);
					base.RemoveEntry(entries[i]);
					this._matchesToRemove.Add(entries[i]);
					base.InsertEntry(item, i);
					MatchHistoryDataContainer.PrintDebugLog("Replaced existing match: (" + entries[i].MatchId + ") with: " + item.MatchId);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				int num = this.GetEntryCountOfMatchType(item.MatchType) + 1 - 10;
				if (num > 0)
				{
					MatchHistoryDataContainer.PrintDebugLog(string.Format("Max match count is reached, removing ({0}) matches with type: {1}", num, item.MatchType));
					List<MatchHistoryData> oldestMatches = this.GetOldestMatches(item.MatchType, num);
					for (int j = 0; j < oldestMatches.Count; j++)
					{
						if (!this._matchesToRemove.Contains(oldestMatches[j]))
						{
							base.RemoveEntry(oldestMatches[j]);
							this._matchesToRemove.Add(oldestMatches[j]);
						}
					}
				}
			}
			canAddEntry = !flag2;
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0001125C File Offset: 0x0000F45C
		protected override List<MatchHistoryData> DeserializeInCompatibilityMode(string serializedJson)
		{
			List<MatchHistoryData> list = new List<MatchHistoryData>();
			try
			{
				MBList<MatchHistoryData> mblist = JsonConvert.DeserializeObject<MBList<MatchHistoryData>>(serializedJson);
				for (int i = 0; i < mblist.Count; i++)
				{
					list.Add(mblist[i]);
				}
			}
			catch
			{
				Debug.FailedAssert("Failed to resolve match history in compatibility mode. Resetting the file.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\LocalData\\MatchHistoryDataContainer.cs", "DeserializeInCompatibilityMode", 228);
			}
			return list;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000112C4 File Offset: 0x0000F4C4
		public bool TryGetHistoryData(string matchId, out MatchHistoryData historyData)
		{
			historyData = null;
			MBReadOnlyList<MatchHistoryData> entries = base.GetEntries();
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i].MatchId == matchId)
				{
					historyData = entries[i];
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0001130C File Offset: 0x0000F50C
		private List<MatchHistoryData> GetOldestMatches(string matchType, int count = 1)
		{
			DateTime maxValue = DateTime.MaxValue;
			List<MatchHistoryData> list = new List<MatchHistoryData>();
			MBReadOnlyList<MatchHistoryData> entries = base.GetEntries();
			from e in entries
			orderby e.MatchDate
			select e;
			int num = 0;
			foreach (MatchHistoryData matchHistoryData in entries)
			{
				if (matchHistoryData == null)
				{
					Debug.FailedAssert("Trying to remove null match history data", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\LocalData\\MatchHistoryDataContainer.cs", "GetOldestMatches", 267);
				}
				else
				{
					if (matchHistoryData.MatchType == matchType)
					{
						list.Add(matchHistoryData);
						num++;
					}
					if (num == count)
					{
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000113CC File Offset: 0x0000F5CC
		private int GetEntryCountOfMatchType(string matchType)
		{
			int num = 0;
			using (List<MatchHistoryData>.Enumerator enumerator = base.GetEntries().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.MatchType == matchType)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0001142C File Offset: 0x0000F62C
		private static void PrintDebugLog(string text)
		{
			Debug.Print("[MATCH_HISTORY]: " + text, 0, Debug.DebugColor.Yellow, 17592186044416UL);
		}

		// Token: 0x04000532 RID: 1330
		private const int MaxMatchCountPerMatchType = 10;

		// Token: 0x04000533 RID: 1331
		private List<MatchHistoryData> _matchesToRemove;
	}
}
