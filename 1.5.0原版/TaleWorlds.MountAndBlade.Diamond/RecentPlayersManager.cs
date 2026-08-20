using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000156 RID: 342
	public static class RecentPlayersManager
	{
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x0000DFEC File Offset: 0x0000C1EC
		private static PlatformFilePath RecentPlayerFilePath
		{
			get
			{
				PlatformDirectoryPath folderPath = new PlatformDirectoryPath(PlatformFileType.User, "Data");
				return new PlatformFilePath(folderPath, "RecentPlayers.json");
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0000E011 File Offset: 0x0000C211
		public static MBReadOnlyList<RecentPlayerInfo> RecentPlayers
		{
			get
			{
				return RecentPlayersManager._recentPlayers;
			}
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x0000E018 File Offset: 0x0000C218
		static RecentPlayersManager()
		{
			RecentPlayersManager._recentPlayers = new MBList<RecentPlayerInfo>();
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0000E084 File Offset: 0x0000C284
		public static async void Initialize()
		{
			await RecentPlayersManager.LoadRecentPlayers();
			RecentPlayersManager.DecayPlayers();
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0000E0B8 File Offset: 0x0000C2B8
		private static async Task LoadRecentPlayers()
		{
			if (RecentPlayersManager.IsRecentPlayersCacheDirty)
			{
				if (Common.PlatformFileHelper.FileExists(RecentPlayersManager.RecentPlayerFilePath))
				{
					try
					{
						TaskAwaiter<string> taskAwaiter = FileHelper.GetFileContentStringAsync(RecentPlayersManager.RecentPlayerFilePath).GetAwaiter();
						if (!taskAwaiter.IsCompleted)
						{
							await taskAwaiter;
							TaskAwaiter<string> taskAwaiter2;
							taskAwaiter = taskAwaiter2;
							taskAwaiter2 = default(TaskAwaiter<string>);
						}
						RecentPlayersManager._recentPlayers = JsonConvert.DeserializeObject<MBList<RecentPlayerInfo>>(taskAwaiter.GetResult());
						if (RecentPlayersManager._recentPlayers == null)
						{
							RecentPlayersManager._recentPlayers = new MBList<RecentPlayerInfo>();
							throw new Exception("_recentPlayers were null.");
						}
					}
					catch (Exception ex)
					{
						Debug.FailedAssert("Could not recent players. " + ex.Message, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\RecentPlayersManager.cs", "LoadRecentPlayers", 83);
						try
						{
							FileHelper.DeleteFile(RecentPlayersManager.RecentPlayerFilePath);
						}
						catch (Exception ex2)
						{
							Debug.FailedAssert("Could not delete recent players file. " + ex2.Message, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\RecentPlayersManager.cs", "LoadRecentPlayers", 90);
						}
					}
				}
				RecentPlayersManager.IsRecentPlayersCacheDirty = false;
			}
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x0000E0F8 File Offset: 0x0000C2F8
		public static async Task<MBReadOnlyList<RecentPlayerInfo>> GetRecentPlayerInfos()
		{
			await RecentPlayersManager.LoadRecentPlayers();
			return RecentPlayersManager.RecentPlayers;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0000E135 File Offset: 0x0000C335
		public static PlayerId[] GetRecentPlayerIds()
		{
			return (from p in RecentPlayersManager._recentPlayers
			select PlayerId.FromString(p.PlayerId)).ToArray<PlayerId>();
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x0000E168 File Offset: 0x0000C368
		public static void AddOrUpdatePlayerEntry(PlayerId playerId, string playerName, InteractionType interactionType, int forcedIndex)
		{
			if (forcedIndex == -1)
			{
				object lockObject = RecentPlayersManager._lockObject;
				lock (lockObject)
				{
					RecentPlayersManager.InteractionTypeInfo interactionTypeInfo = RecentPlayersManager.InteractionTypeScoreDictionary[interactionType];
					RecentPlayerInfo recentPlayerInfo = RecentPlayersManager.TryGetPlayer(playerId);
					if (recentPlayerInfo != null)
					{
						if (interactionTypeInfo.ProcessType == RecentPlayersManager.InteractionTypeInfo.InteractionProcessType.Cumulative)
						{
							recentPlayerInfo.ImportanceScore += interactionTypeInfo.Score;
						}
						else if (interactionTypeInfo.ProcessType == RecentPlayersManager.InteractionTypeInfo.InteractionProcessType.Fixed)
						{
							recentPlayerInfo.ImportanceScore += Math.Max(interactionTypeInfo.Score, recentPlayerInfo.ImportanceScore);
						}
						recentPlayerInfo.PlayerName = playerName;
						recentPlayerInfo.InteractionTime = DateTime.Now;
					}
					else
					{
						recentPlayerInfo = new RecentPlayerInfo();
						recentPlayerInfo.PlayerId = playerId.ToString();
						recentPlayerInfo.ImportanceScore = interactionTypeInfo.Score;
						recentPlayerInfo.InteractionTime = DateTime.Now;
						recentPlayerInfo.PlayerName = playerName;
						RecentPlayersManager._recentPlayers.Add(recentPlayerInfo);
					}
					Action<PlayerId, InteractionType> onRecentPlayerInteraction = RecentPlayersManager.OnRecentPlayerInteraction;
					if (onRecentPlayerInteraction != null)
					{
						onRecentPlayerInteraction(playerId, interactionType);
					}
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000993 RID: 2451 RVA: 0x0000E26C File Offset: 0x0000C46C
		// (remove) Token: 0x06000994 RID: 2452 RVA: 0x0000E2A0 File Offset: 0x0000C4A0
		public static event Action<PlayerId, InteractionType> OnRecentPlayerInteraction;

		// Token: 0x06000995 RID: 2453 RVA: 0x0000E2D4 File Offset: 0x0000C4D4
		private static void DecayPlayers()
		{
			object lockObject = RecentPlayersManager._lockObject;
			lock (lockObject)
			{
				List<RecentPlayerInfo> list = new List<RecentPlayerInfo>();
				DateTime now = DateTime.Now;
				foreach (RecentPlayerInfo recentPlayerInfo in RecentPlayersManager._recentPlayers)
				{
					recentPlayerInfo.ImportanceScore -= (int)(now - recentPlayerInfo.InteractionTime).TotalHours;
					if (recentPlayerInfo.ImportanceScore <= 0)
					{
						list.Add(recentPlayerInfo);
					}
				}
				foreach (RecentPlayerInfo item in list)
				{
					RecentPlayersManager._recentPlayers.Remove(item);
				}
			}
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0000E3D0 File Offset: 0x0000C5D0
		public static void TrimPlayers()
		{
			if (RecentPlayersManager._recentPlayers.Count > 200)
			{
				object lockObject = RecentPlayersManager._lockObject;
				lock (lockObject)
				{
					List<RecentPlayerInfo> collection = (from p in RecentPlayersManager._recentPlayers
					orderby p.ImportanceScore descending
					select p).Take(160).ToList<RecentPlayerInfo>();
					RecentPlayersManager._recentPlayers.Clear();
					RecentPlayersManager._recentPlayers.AddRange(collection);
				}
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0000E468 File Offset: 0x0000C668
		public static void Serialize()
		{
			try
			{
				byte[] data = Common.SerializeObjectAsJson(RecentPlayersManager._recentPlayers);
				FileHelper.SaveFile(RecentPlayersManager.RecentPlayerFilePath, data);
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		public static IEnumerable<PlayerId> GetPlayersOrdered()
		{
			return from p in RecentPlayersManager._recentPlayers
			orderby p.InteractionTime descending
			select PlayerId.FromString(p.PlayerId);
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0000E504 File Offset: 0x0000C704
		private static RecentPlayerInfo TryGetPlayer(PlayerId playerId)
		{
			string b = playerId.ToString();
			foreach (RecentPlayerInfo recentPlayerInfo in RecentPlayersManager._recentPlayers)
			{
				if (recentPlayerInfo.PlayerId == b)
				{
					return recentPlayerInfo;
				}
			}
			return null;
		}

		// Token: 0x04000415 RID: 1045
		private const string RecentPlayersDirectoryName = "Data";

		// Token: 0x04000416 RID: 1046
		private const string RecentPlayersFileName = "RecentPlayers.json";

		// Token: 0x04000417 RID: 1047
		private const int MaxRecentPlayersSize = 200;

		// Token: 0x04000418 RID: 1048
		private const int DownsizedRecentPlayersSize = 160;

		// Token: 0x04000419 RID: 1049
		private static bool IsRecentPlayersCacheDirty = true;

		// Token: 0x0400041A RID: 1050
		private static readonly object _lockObject = new object();

		// Token: 0x0400041B RID: 1051
		private static MBList<RecentPlayerInfo> _recentPlayers;

		// Token: 0x0400041C RID: 1052
		private static readonly Dictionary<InteractionType, RecentPlayersManager.InteractionTypeInfo> InteractionTypeScoreDictionary = new Dictionary<InteractionType, RecentPlayersManager.InteractionTypeInfo>
		{
			{
				InteractionType.Killed,
				new RecentPlayersManager.InteractionTypeInfo(5, RecentPlayersManager.InteractionTypeInfo.InteractionProcessType.Cumulative)
			},
			{
				InteractionType.KilledBy,
				new RecentPlayersManager.InteractionTypeInfo(5, RecentPlayersManager.InteractionTypeInfo.InteractionProcessType.Cumulative)
			},
			{
				InteractionType.InGameTogether,
				new RecentPlayersManager.InteractionTypeInfo(24, RecentPlayersManager.InteractionTypeInfo.InteractionProcessType.Fixed)
			},
			{
				InteractionType.InPartyTogether,
				new RecentPlayersManager.InteractionTypeInfo(48, RecentPlayersManager.InteractionTypeInfo.InteractionProcessType.Fixed)
			}
		};

		// Token: 0x020001DA RID: 474
		private class InteractionTypeInfo
		{
			// Token: 0x17000364 RID: 868
			// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0001764E File Offset: 0x0001584E
			// (set) Token: 0x06000B6B RID: 2923 RVA: 0x00017656 File Offset: 0x00015856
			public int Score { get; private set; }

			// Token: 0x17000365 RID: 869
			// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0001765F File Offset: 0x0001585F
			// (set) Token: 0x06000B6D RID: 2925 RVA: 0x00017667 File Offset: 0x00015867
			public RecentPlayersManager.InteractionTypeInfo.InteractionProcessType ProcessType { get; private set; }

			// Token: 0x06000B6E RID: 2926 RVA: 0x00017670 File Offset: 0x00015870
			public InteractionTypeInfo(int score, RecentPlayersManager.InteractionTypeInfo.InteractionProcessType type)
			{
				this.Score = score;
				this.ProcessType = type;
			}

			// Token: 0x020001E9 RID: 489
			public enum InteractionProcessType
			{
				// Token: 0x0400073B RID: 1851
				Cumulative,
				// Token: 0x0400073C RID: 1852
				Fixed
			}
		}
	}
}
