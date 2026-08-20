using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Diamond.Lobby.LocalData
{
	// Token: 0x0200017A RID: 378
	public class TauntSlotDataContainer : MultiplayerLocalDataContainer<TauntSlotData>
	{
		// Token: 0x06000A9A RID: 2714 RVA: 0x000115A6 File Offset: 0x0000F7A6
		protected override string GetSaveDirectoryName()
		{
			return "Data";
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x000115AD File Offset: 0x0000F7AD
		protected override string GetSaveFileName()
		{
			return "TauntSlots.json";
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000115B4 File Offset: 0x0000F7B4
		protected override PlatformFilePath GetCompatibilityFilePath()
		{
			return new PlatformFilePath(new PlatformDirectoryPath(PlatformFileType.User, "Data"), "Taunts.json");
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000115CC File Offset: 0x0000F7CC
		protected override List<TauntSlotData> DeserializeInCompatibilityMode(string serializedJson)
		{
			List<TauntSlotData> list = new List<TauntSlotData>();
			try
			{
				Dictionary<string, List<ValueTuple<string, int>>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, List<ValueTuple<string, int>>>>(serializedJson);
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, List<ValueTuple<string, int>>> keyValuePair in dictionary)
					{
						string key = keyValuePair.Key;
						List<TauntIndexData> list2 = new List<TauntIndexData>();
						if (keyValuePair.Value != null)
						{
							foreach (ValueTuple<string, int> valueTuple in keyValuePair.Value)
							{
								if (string.IsNullOrEmpty(valueTuple.Item1))
								{
									Debug.FailedAssert("Taunt id is null when trying to load in compatibility mode", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\LocalData\\TauntSlotDataContainer.cs", "DeserializeInCompatibilityMode", 120);
								}
								else
								{
									for (int i = 0; i < list2.Count; i++)
									{
										if (list2[i].TauntIndex == valueTuple.Item2)
										{
											Debug.FailedAssert("Taunt index used for multiple taunts", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\LocalData\\TauntSlotDataContainer.cs", "DeserializeInCompatibilityMode", 128);
										}
									}
									list2.Add(new TauntIndexData(valueTuple.Item1, valueTuple.Item2));
								}
							}
						}
						list.Add(new TauntSlotData(key)
						{
							TauntIndices = list2
						});
					}
				}
			}
			catch
			{
				Debug.FailedAssert("Failed to resolve taunt slot data in compatibility mode. Resetting local data.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\Lobby\\LocalData\\TauntSlotDataContainer.cs", "DeserializeInCompatibilityMode", 145);
			}
			return list;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00011780 File Offset: 0x0000F980
		public MBReadOnlyList<TauntIndexData> GetTauntIndicesForPlayer(string playerId)
		{
			MBReadOnlyList<TauntSlotData> entries = base.GetEntries();
			for (int i = 0; i < entries.Count; i++)
			{
				if (entries[i].PlayerId == playerId)
				{
					return new MBReadOnlyList<TauntIndexData>(entries[i].TauntIndices);
				}
			}
			return null;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x000117CC File Offset: 0x0000F9CC
		public void SetTauntIndicesForPlayer(string playerId, List<TauntIndexData> tauntIndices)
		{
			MBReadOnlyList<TauntSlotData> entries = base.GetEntries();
			TauntSlotData tauntSlotData = null;
			int index = -1;
			for (int i = 0; i < entries.Count; i++)
			{
				TauntSlotData tauntSlotData2 = entries[i];
				if (tauntSlotData2.PlayerId == playerId)
				{
					tauntSlotData = tauntSlotData2;
					index = i;
					break;
				}
			}
			TauntSlotData tauntSlotData3 = new TauntSlotData(playerId);
			tauntSlotData3.TauntIndices = tauntIndices.ToList<TauntIndexData>();
			if (tauntSlotData != null)
			{
				base.RemoveEntry(tauntSlotData);
				base.InsertEntry(tauntSlotData3, index);
				return;
			}
			base.AddEntry(tauntSlotData3);
		}
	}
}
