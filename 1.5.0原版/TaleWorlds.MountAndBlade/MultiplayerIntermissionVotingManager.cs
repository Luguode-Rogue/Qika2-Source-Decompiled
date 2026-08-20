using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200030B RID: 779
	public class MultiplayerIntermissionVotingManager
	{
		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06002CB0 RID: 11440 RVA: 0x000ABEE8 File Offset: 0x000AA0E8
		public static MultiplayerIntermissionVotingManager Instance
		{
			get
			{
				MultiplayerIntermissionVotingManager result;
				if ((result = MultiplayerIntermissionVotingManager._instance) == null)
				{
					result = (MultiplayerIntermissionVotingManager._instance = new MultiplayerIntermissionVotingManager());
				}
				return result;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06002CB1 RID: 11441 RVA: 0x000ABEFE File Offset: 0x000AA0FE
		// (set) Token: 0x06002CB2 RID: 11442 RVA: 0x000ABF06 File Offset: 0x000AA106
		public List<IntermissionVoteItem> MapVoteItems { get; private set; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06002CB3 RID: 11443 RVA: 0x000ABF0F File Offset: 0x000AA10F
		// (set) Token: 0x06002CB4 RID: 11444 RVA: 0x000ABF17 File Offset: 0x000AA117
		public List<IntermissionVoteItem> CultureVoteItems { get; private set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000ABF20 File Offset: 0x000AA120
		// (set) Token: 0x06002CB6 RID: 11446 RVA: 0x000ABF28 File Offset: 0x000AA128
		public List<CustomGameUsableMap> UsableMaps { get; private set; }

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x06002CB7 RID: 11447 RVA: 0x000ABF34 File Offset: 0x000AA134
		// (remove) Token: 0x06002CB8 RID: 11448 RVA: 0x000ABF6C File Offset: 0x000AA16C
		public event MultiplayerIntermissionVotingManager.MapItemAddedDelegate OnMapItemAdded;

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x06002CB9 RID: 11449 RVA: 0x000ABFA4 File Offset: 0x000AA1A4
		// (remove) Token: 0x06002CBA RID: 11450 RVA: 0x000ABFDC File Offset: 0x000AA1DC
		public event MultiplayerIntermissionVotingManager.CultureItemAddedDelegate OnCultureItemAdded;

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x06002CBB RID: 11451 RVA: 0x000AC014 File Offset: 0x000AA214
		// (remove) Token: 0x06002CBC RID: 11452 RVA: 0x000AC04C File Offset: 0x000AA24C
		public event MultiplayerIntermissionVotingManager.MapItemVoteCountChangedDelegate OnMapItemVoteCountChanged;

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x06002CBD RID: 11453 RVA: 0x000AC084 File Offset: 0x000AA284
		// (remove) Token: 0x06002CBE RID: 11454 RVA: 0x000AC0BC File Offset: 0x000AA2BC
		public event MultiplayerIntermissionVotingManager.CultureItemVoteCountChangedDelegate OnCultureItemVoteCountChanged;

		// Token: 0x06002CBF RID: 11455 RVA: 0x000AC0F4 File Offset: 0x000AA2F4
		public MultiplayerIntermissionVotingManager()
		{
			this.MapVoteItems = new List<IntermissionVoteItem>();
			this.CultureVoteItems = new List<IntermissionVoteItem>();
			this.UsableMaps = new List<CustomGameUsableMap>();
			this._votesOfPlayers = new Dictionary<PlayerId, List<string>>();
			this.IsMapVoteEnabled = true;
			this.IsCultureVoteEnabled = true;
			this.IsDisableMapVoteOverride = false;
			this.IsDisableCultureVoteOverride = false;
			this.IsMapSelectedByAdmin = false;
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000AC158 File Offset: 0x000AA358
		public void AddMapItem(string mapID)
		{
			if (!this.MapVoteItems.ContainsItem(mapID))
			{
				IntermissionVoteItem intermissionVoteItem = this.MapVoteItems.Add(mapID);
				MultiplayerIntermissionVotingManager.MapItemAddedDelegate onMapItemAdded = this.OnMapItemAdded;
				if (onMapItemAdded != null)
				{
					onMapItemAdded(intermissionVoteItem.Id);
				}
				this.SortVotesAndPickBest();
			}
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000AC19D File Offset: 0x000AA39D
		public void AddUsableMap(CustomGameUsableMap usableMap)
		{
			this.UsableMaps.Add(usableMap);
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000AC1AC File Offset: 0x000AA3AC
		public List<string> GetUsableMaps(string gameType)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < this.UsableMaps.Count; i++)
			{
				if (this.UsableMaps[i].IsCompatibleWithAllGameTypes || this.UsableMaps[i].CompatibleGameTypes.Contains(gameType))
				{
					list.Add(this.UsableMaps[i].Map);
				}
			}
			return list;
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000AC21C File Offset: 0x000AA41C
		public void AddCultureItem(string cultureID)
		{
			if (!this.CultureVoteItems.ContainsItem(cultureID))
			{
				IntermissionVoteItem intermissionVoteItem = this.CultureVoteItems.Add(cultureID);
				MultiplayerIntermissionVotingManager.CultureItemAddedDelegate onCultureItemAdded = this.OnCultureItemAdded;
				if (onCultureItemAdded != null)
				{
					onCultureItemAdded(intermissionVoteItem.Id);
				}
				this.SortVotesAndPickBest();
			}
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000AC264 File Offset: 0x000AA464
		public void AddVote(PlayerId voterID, string itemID, int voteCount)
		{
			if (this.MapVoteItems.ContainsItem(itemID))
			{
				IntermissionVoteItem item = this.MapVoteItems.GetItem(itemID);
				item.IncreaseVoteCount(voteCount);
				MultiplayerIntermissionVotingManager.MapItemVoteCountChangedDelegate onMapItemVoteCountChanged = this.OnMapItemVoteCountChanged;
				if (onMapItemVoteCountChanged != null)
				{
					onMapItemVoteCountChanged(item.Index, item.VoteCount);
				}
			}
			else if (this.CultureVoteItems.ContainsItem(itemID))
			{
				IntermissionVoteItem item2 = this.CultureVoteItems.GetItem(itemID);
				item2.IncreaseVoteCount(voteCount);
				MultiplayerIntermissionVotingManager.CultureItemVoteCountChangedDelegate onCultureItemVoteCountChanged = this.OnCultureItemVoteCountChanged;
				if (onCultureItemVoteCountChanged != null)
				{
					onCultureItemVoteCountChanged(item2.Index, item2.VoteCount);
				}
			}
			else
			{
				Debug.FailedAssert("Item with ID does not exist.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Network\\Gameplay\\MultiplayerIntermissionVotingManager.cs", "AddVote", 120);
			}
			if (!this._votesOfPlayers.ContainsKey(voterID))
			{
				this._votesOfPlayers.Add(voterID, new List<string>());
			}
			if (voteCount == 1)
			{
				this._votesOfPlayers[voterID].Add(itemID);
			}
			else if (voteCount == -1)
			{
				this._votesOfPlayers[voterID].Remove(itemID);
			}
			this.SortVotesAndPickBest();
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000AC35D File Offset: 0x000AA55D
		public void SetVotesOfMap(int mapItemIndex, int voteCount)
		{
			this.MapVoteItems[mapItemIndex].SetVoteCount(voteCount);
			MultiplayerIntermissionVotingManager.MapItemVoteCountChangedDelegate onMapItemVoteCountChanged = this.OnMapItemVoteCountChanged;
			if (onMapItemVoteCountChanged == null)
			{
				return;
			}
			onMapItemVoteCountChanged(mapItemIndex, voteCount);
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000AC383 File Offset: 0x000AA583
		public void SetVotesOfCulture(int cultureItemIndex, int voteCount)
		{
			this.CultureVoteItems[cultureItemIndex].SetVoteCount(voteCount);
			MultiplayerIntermissionVotingManager.CultureItemVoteCountChangedDelegate onCultureItemVoteCountChanged = this.OnCultureItemVoteCountChanged;
			if (onCultureItemVoteCountChanged == null)
			{
				return;
			}
			onCultureItemVoteCountChanged(cultureItemIndex, voteCount);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000AC3AC File Offset: 0x000AA5AC
		public void ClearVotes()
		{
			foreach (IntermissionVoteItem intermissionVoteItem in this.MapVoteItems)
			{
				intermissionVoteItem.SetVoteCount(0);
				MultiplayerIntermissionVotingManager.MapItemVoteCountChangedDelegate onMapItemVoteCountChanged = this.OnMapItemVoteCountChanged;
				if (onMapItemVoteCountChanged != null)
				{
					onMapItemVoteCountChanged(intermissionVoteItem.Index, intermissionVoteItem.VoteCount);
				}
			}
			foreach (IntermissionVoteItem intermissionVoteItem2 in this.CultureVoteItems)
			{
				intermissionVoteItem2.SetVoteCount(0);
				MultiplayerIntermissionVotingManager.CultureItemVoteCountChangedDelegate onCultureItemVoteCountChanged = this.OnCultureItemVoteCountChanged;
				if (onCultureItemVoteCountChanged != null)
				{
					onCultureItemVoteCountChanged(intermissionVoteItem2.Index, intermissionVoteItem2.VoteCount);
				}
			}
			this._votesOfPlayers.Clear();
		}

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000AC488 File Offset: 0x000AA688
		public void ClearItems()
		{
			this.MapVoteItems.Clear();
			this.CultureVoteItems.Clear();
			this._votesOfPlayers.Clear();
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000AC4AB File Offset: 0x000AA6AB
		public bool IsCultureItem(string itemID)
		{
			return this.CultureVoteItems.ContainsItem(itemID);
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000AC4B9 File Offset: 0x000AA6B9
		public bool IsMapItem(string itemID)
		{
			return this.MapVoteItems.ContainsItem(itemID);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000AC4C8 File Offset: 0x000AA6C8
		public void HandlePlayerDisconnect(PlayerId playerID)
		{
			if (this._votesOfPlayers.ContainsKey(playerID))
			{
				foreach (string itemID in this._votesOfPlayers[playerID].ToList<string>())
				{
					this.AddVote(playerID, itemID, -1);
				}
				this._votesOfPlayers.Remove(playerID);
			}
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000AC544 File Offset: 0x000AA744
		public void SelectRandomCultures(MultiplayerOptions.MultiplayerOptionsAccessMode accessMode)
		{
			string[] array = new string[]
			{
				"khuzait",
				"aserai",
				"battania",
				"vlandia",
				"sturgia",
				"empire"
			};
			Random random = new Random();
			string value = array[random.Next(0, array.Length)];
			string value2 = array[random.Next(0, array.Length)];
			MultiplayerOptions.OptionType.CultureTeam1.SetValue(value, accessMode);
			MultiplayerOptions.OptionType.CultureTeam2.SetValue(value2, accessMode);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000AC5BA File Offset: 0x000AA7BA
		public bool IsPeerVotedForItem(NetworkCommunicator peer, string itemID)
		{
			return this._votesOfPlayers.ContainsKey(peer.VirtualPlayer.Id) && this._votesOfPlayers[peer.VirtualPlayer.Id].Contains(itemID);
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000AC5F4 File Offset: 0x000AA7F4
		public void SortVotesAndPickBest()
		{
			if (GameNetwork.IsServer)
			{
				if (this.IsMapVoteEnabled)
				{
					List<IntermissionVoteItem> list = this.MapVoteItems.ToList<IntermissionVoteItem>();
					if (list.Count > 1)
					{
						list.Sort((IntermissionVoteItem m1, IntermissionVoteItem m2) => -m1.VoteCount.CompareTo(m2.VoteCount));
						string id = list[0].Id;
						if (list[0].VoteCount <= 0)
						{
							Random random = new Random();
							id = list[random.Next(0, list.Count)].Id;
						}
						MultiplayerOptions.OptionType.Map.SetValue(id, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					}
					else if (list.Count == 1)
					{
						MultiplayerOptions.OptionType.Map.SetValue(list[0].Id, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					}
				}
				if (this.IsCultureVoteEnabled)
				{
					List<IntermissionVoteItem> list2 = this.CultureVoteItems.ToList<IntermissionVoteItem>();
					if (list2.Count > 2)
					{
						list2.Sort((IntermissionVoteItem c1, IntermissionVoteItem c2) => -c1.VoteCount.CompareTo(c2.VoteCount));
						string id2 = list2[0].Id;
						string id3 = list2[1].Id;
						if (list2[0].VoteCount > 0)
						{
							if (10 * list2[0].VoteCount >= 7 * (from item in list2
							select item.VoteCount).Sum())
							{
								id3 = list2[0].Id;
							}
							MultiplayerOptions.OptionType.CultureTeam1.SetValue(id2, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
							MultiplayerOptions.OptionType.CultureTeam2.SetValue(id3, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
							return;
						}
						this.SelectRandomCultures(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					}
				}
			}
		}

		// Token: 0x040011AA RID: 4522
		public const int MaxAllowedMapCount = 100;

		// Token: 0x040011AB RID: 4523
		private static MultiplayerIntermissionVotingManager _instance;

		// Token: 0x040011AC RID: 4524
		public bool IsAutomatedBattleSwitchingEnabled;

		// Token: 0x040011AD RID: 4525
		public bool IsMapVoteEnabled;

		// Token: 0x040011AE RID: 4526
		public bool IsCultureVoteEnabled;

		// Token: 0x040011AF RID: 4527
		public bool IsDisableMapVoteOverride;

		// Token: 0x040011B0 RID: 4528
		public bool IsDisableCultureVoteOverride;

		// Token: 0x040011B1 RID: 4529
		public bool IsMapSelectedByAdmin;

		// Token: 0x040011B2 RID: 4530
		public string InitialGameType;

		// Token: 0x040011B6 RID: 4534
		private readonly Dictionary<PlayerId, List<string>> _votesOfPlayers;

		// Token: 0x040011B7 RID: 4535
		public MultiplayerIntermissionState CurrentVoteState;

		// Token: 0x020005F0 RID: 1520
		// (Invoke) Token: 0x06003F97 RID: 16279
		public delegate void MapItemAddedDelegate(string mapId);

		// Token: 0x020005F1 RID: 1521
		// (Invoke) Token: 0x06003F9B RID: 16283
		public delegate void CultureItemAddedDelegate(string cultureId);

		// Token: 0x020005F2 RID: 1522
		// (Invoke) Token: 0x06003F9F RID: 16287
		public delegate void MapItemVoteCountChangedDelegate(int mapItemIndex, int voteCount);

		// Token: 0x020005F3 RID: 1523
		// (Invoke) Token: 0x06003FA3 RID: 16291
		public delegate void CultureItemVoteCountChangedDelegate(int cultureItemIndex, int voteCount);
	}
}
