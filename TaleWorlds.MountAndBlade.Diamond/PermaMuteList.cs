using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000140 RID: 320
	public static class PermaMuteList
	{
		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0000C94E File Offset: 0x0000AB4E
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0000C955 File Offset: 0x0000AB55
		public static bool HasMutedPlayersLoaded { get; private set; }

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x0000C960 File Offset: 0x0000AB60
		private static PlatformFilePath PermaMuteFilePath
		{
			get
			{
				PlatformDirectoryPath folderPath = new PlatformDirectoryPath(PlatformFileType.User, "Data");
				return new PlatformFilePath(folderPath, "Muted.json");
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0000C988 File Offset: 0x0000AB88
		[TupleElementNames(new string[]
		{
			"Id",
			"Name"
		})]
		public static IReadOnlyList<ValueTuple<string, string>> MutedPlayers
		{
			[return: TupleElementNames(new string[]
			{
				"Id",
				"Name"
			})]
			get
			{
				List<ValueTuple<string, string>> result;
				if (!PermaMuteList.HasMutedPlayersLoaded || !PermaMuteList._mutedPlayers.TryGetValue(PermaMuteList.CurrentPlayerId, out result))
				{
					return new List<ValueTuple<string, string>>();
				}
				return result;
			}
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0000C9C2 File Offset: 0x0000ABC2
		public static void SetPermanentMuteAvailableCallback(Func<bool> getPermanentMuteAvailable)
		{
			PermaMuteList._getPermanentMuteAvailable = getPermanentMuteAvailable;
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0000C9CC File Offset: 0x0000ABCC
		public static async Task LoadMutedPlayers(PlayerId currentPlayerId)
		{
			PermaMuteList.CurrentPlayerId = currentPlayerId.ToString();
			if (FileHelper.FileExists(PermaMuteList.PermaMuteFilePath))
			{
				try
				{
					Dictionary<string, List<ValueTuple<string, string>>> dictionary = JsonConvert.DeserializeObject<Dictionary<string, List<ValueTuple<string, string>>>>(await FileHelper.GetFileContentStringAsync(PermaMuteList.PermaMuteFilePath));
					if (dictionary == null)
					{
						Debug.Print("PermaMuteList: file deserialized to null (corrupted). Deleting.", 0, Debug.DebugColor.White, 17592186044416UL);
						try
						{
							FileHelper.DeleteFile(PermaMuteList.PermaMuteFilePath);
							goto IL_ED;
						}
						catch (Exception ex)
						{
							Debug.Print(string.Format("PermaMuteList: could not delete corrupted file. {0}", ex.Message), 0, Debug.DebugColor.White, 17592186044416UL);
							goto IL_ED;
						}
					}
					PermaMuteList._mutedPlayers = dictionary;
					PermaMuteList.HasMutedPlayersLoaded = true;
					IL_ED:;
				}
				catch (Exception ex2)
				{
					Debug.Print(string.Format("PermaMuteList: could not load muted players. {0}", ex2.Message), 0, Debug.DebugColor.White, 17592186044416UL);
				}
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0000CA14 File Offset: 0x0000AC14
		public static async void SaveMutedPlayers()
		{
			try
			{
				byte[] data = Common.SerializeObjectAsJson(PermaMuteList._mutedPlayers);
				await FileHelper.SaveFileAsync(PermaMuteList.PermaMuteFilePath, data);
			}
			catch (Exception ex)
			{
				Debug.FailedAssert("Could not save muted players. " + ex.Message, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\PermaMuteList.cs", "SaveMutedPlayers", 84);
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0000CA48 File Offset: 0x0000AC48
		public static bool IsPlayerMuted(PlayerId player)
		{
			Func<bool> getPermanentMuteAvailable = PermaMuteList._getPermanentMuteAvailable;
			if ((getPermanentMuteAvailable == null || getPermanentMuteAvailable()) && PermaMuteList.CurrentPlayerId != null)
			{
				string b = player.ToString();
				Dictionary<string, List<ValueTuple<string, string>>> mutedPlayers = PermaMuteList._mutedPlayers;
				lock (mutedPlayers)
				{
					List<ValueTuple<string, string>> list;
					if (!PermaMuteList._mutedPlayers.TryGetValue(PermaMuteList.CurrentPlayerId, out list))
					{
						return false;
					}
					using (List<ValueTuple<string, string>>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.Item1 == b)
							{
								return true;
							}
						}
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0000CB10 File Offset: 0x0000AD10
		public static void MutePlayer(PlayerId player, string name)
		{
			Func<bool> getPermanentMuteAvailable = PermaMuteList._getPermanentMuteAvailable;
			if (getPermanentMuteAvailable == null || getPermanentMuteAvailable())
			{
				Dictionary<string, List<ValueTuple<string, string>>> mutedPlayers = PermaMuteList._mutedPlayers;
				lock (mutedPlayers)
				{
					List<ValueTuple<string, string>> list;
					if (!PermaMuteList._mutedPlayers.TryGetValue(PermaMuteList.CurrentPlayerId, out list))
					{
						list = new List<ValueTuple<string, string>>();
						PermaMuteList._mutedPlayers.Add(PermaMuteList.CurrentPlayerId, list);
					}
					list.Add(new ValueTuple<string, string>(player.ToString(), name));
				}
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0000CBA0 File Offset: 0x0000ADA0
		public static void RemoveMutedPlayer(PlayerId player)
		{
			Func<bool> getPermanentMuteAvailable = PermaMuteList._getPermanentMuteAvailable;
			if (getPermanentMuteAvailable == null || getPermanentMuteAvailable())
			{
				string b = player.ToString();
				Dictionary<string, List<ValueTuple<string, string>>> mutedPlayers = PermaMuteList._mutedPlayers;
				lock (mutedPlayers)
				{
					List<ValueTuple<string, string>> list;
					if (PermaMuteList._mutedPlayers.TryGetValue(PermaMuteList.CurrentPlayerId, out list))
					{
						int num = -1;
						for (int i = 0; i < list.Count; i++)
						{
							if (list[i].Item1 == b)
							{
								num = i;
								break;
							}
						}
						if (num >= 0)
						{
							list.RemoveAt(num);
						}
					}
				}
			}
		}

		// Token: 0x040003B2 RID: 946
		[TupleElementNames(new string[]
		{
			"Id",
			"Name"
		})]
		private static Dictionary<string, List<ValueTuple<string, string>>> _mutedPlayers = new Dictionary<string, List<ValueTuple<string, string>>>();

		// Token: 0x040003B3 RID: 947
		private static string CurrentPlayerId;

		// Token: 0x040003B4 RID: 948
		private static Func<bool> _getPermanentMuteAvailable;
	}
}
