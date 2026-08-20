using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000307 RID: 775
	public class MissionPeer : PeerComponent
	{
		// Token: 0x1400008D RID: 141
		// (add) Token: 0x06002C3A RID: 11322 RVA: 0x000AA780 File Offset: 0x000A8980
		// (remove) Token: 0x06002C3B RID: 11323 RVA: 0x000AA7B4 File Offset: 0x000A89B4
		public static event MissionPeer.OnUpdateEquipmentSetIndexEventDelegate OnEquipmentIndexRefreshed;

		// Token: 0x1400008E RID: 142
		// (add) Token: 0x06002C3C RID: 11324 RVA: 0x000AA7E8 File Offset: 0x000A89E8
		// (remove) Token: 0x06002C3D RID: 11325 RVA: 0x000AA81C File Offset: 0x000A8A1C
		public static event MissionPeer.OnPerkUpdateEventDelegate OnPerkSelectionUpdated;

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06002C3E RID: 11326 RVA: 0x000AA850 File Offset: 0x000A8A50
		// (remove) Token: 0x06002C3F RID: 11327 RVA: 0x000AA884 File Offset: 0x000A8A84
		public static event MissionPeer.OnTeamChangedDelegate OnPreTeamChanged;

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x06002C40 RID: 11328 RVA: 0x000AA8B8 File Offset: 0x000A8AB8
		// (remove) Token: 0x06002C41 RID: 11329 RVA: 0x000AA8EC File Offset: 0x000A8AEC
		public static event MissionPeer.OnTeamChangedDelegate OnTeamChanged;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x06002C42 RID: 11330 RVA: 0x000AA920 File Offset: 0x000A8B20
		// (remove) Token: 0x06002C43 RID: 11331 RVA: 0x000AA958 File Offset: 0x000A8B58
		private event MissionPeer.OnCultureChangedDelegate OnCultureChanged;

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x06002C44 RID: 11332 RVA: 0x000AA990 File Offset: 0x000A8B90
		// (remove) Token: 0x06002C45 RID: 11333 RVA: 0x000AA9C4 File Offset: 0x000A8BC4
		public static event MissionPeer.OnPlayerKilledDelegate OnPlayerKilled;

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x000AA9F7 File Offset: 0x000A8BF7
		// (set) Token: 0x06002C47 RID: 11335 RVA: 0x000AA9FF File Offset: 0x000A8BFF
		public DateTime JoinTime { get; internal set; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x000AAA08 File Offset: 0x000A8C08
		// (set) Token: 0x06002C49 RID: 11337 RVA: 0x000AAA10 File Offset: 0x000A8C10
		public bool EquipmentUpdatingExpired { get; set; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x000AAA19 File Offset: 0x000A8C19
		// (set) Token: 0x06002C4B RID: 11339 RVA: 0x000AAA21 File Offset: 0x000A8C21
		public bool TeamInitialPerkInfoReady { get; private set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x000AAA2A File Offset: 0x000A8C2A
		// (set) Token: 0x06002C4D RID: 11341 RVA: 0x000AAA32 File Offset: 0x000A8C32
		public bool HasSpawnedAgentVisuals { get; set; }

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06002C4E RID: 11342 RVA: 0x000AAA3B File Offset: 0x000A8C3B
		// (set) Token: 0x06002C4F RID: 11343 RVA: 0x000AAA43 File Offset: 0x000A8C43
		public int SelectedTroopIndex
		{
			get
			{
				return this._selectedTroopIndex;
			}
			set
			{
				if (this._selectedTroopIndex != value)
				{
					this._selectedTroopIndex = value;
					this.ResetSelectedPerks();
					MissionPeer.OnUpdateEquipmentSetIndexEventDelegate onEquipmentIndexRefreshed = MissionPeer.OnEquipmentIndexRefreshed;
					if (onEquipmentIndexRefreshed == null)
					{
						return;
					}
					onEquipmentIndexRefreshed(this, value);
				}
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002C50 RID: 11344 RVA: 0x000AAA6C File Offset: 0x000A8C6C
		// (set) Token: 0x06002C51 RID: 11345 RVA: 0x000AAA74 File Offset: 0x000A8C74
		public int NextSelectedTroopIndex { get; set; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002C52 RID: 11346 RVA: 0x000AAA7D File Offset: 0x000A8C7D
		public MissionRepresentativeBase Representative
		{
			get
			{
				if (this._representative == null)
				{
					this._representative = base.Peer.GetComponent<MissionRepresentativeBase>();
				}
				return this._representative;
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x000AAA9E File Offset: 0x000A8C9E
		public MBReadOnlyList<int[]> Perks
		{
			get
			{
				return this._perks;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06002C54 RID: 11348 RVA: 0x000AAAA8 File Offset: 0x000A8CA8
		public string DisplayedName
		{
			get
			{
				if (GameNetwork.IsDedicatedServer)
				{
					return base.Name;
				}
				if (NetworkMain.CommunityClient.IsInGame)
				{
					return base.Name;
				}
				if (NetworkMain.GameClient.HasUserGeneratedContentPrivilege && (NetworkMain.GameClient.IsKnownPlayer(base.Peer.Id) || !BannerlordConfig.EnableGenericNames))
				{
					VirtualPlayer peer = base.Peer;
					return ((peer != null) ? peer.UserName : null) ?? "";
				}
				if (this.Culture == null || MultiplayerClassDivisions.GetMPHeroClassForPeer(this, false) == null)
				{
					return new TextObject("{=RN6zHak0}Player", null).ToString();
				}
				return MultiplayerClassDivisions.GetMPHeroClassForPeer(this, false).TroopName.ToString();
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x000AAB50 File Offset: 0x000A8D50
		public MBReadOnlyList<MPPerkObject> SelectedPerks
		{
			get
			{
				if (this.SelectedTroopIndex < 0 || this.Team == null || this.Team.Side == BattleSideEnum.None)
				{
					return new MBList<MPPerkObject>();
				}
				if ((this._selectedPerks.Item2 == null || this.SelectedTroopIndex != this._selectedPerks.Item1 || this._selectedPerks.Item2.Count < 3) && !this.RefreshSelectedPerks())
				{
					return new MBReadOnlyList<MPPerkObject>();
				}
				return this._selectedPerks.Item2;
			}
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000AABD0 File Offset: 0x000A8DD0
		public MissionPeer()
		{
			this.SpawnTimer = new Timer(Mission.Current.CurrentTime, 3f, false);
			this._selectedPerks = new ValueTuple<int, MBList<MPPerkObject>>(0, null);
			this._perks = new MBList<int[]>();
			for (int i = 0; i < 16; i++)
			{
				int[] item = new int[3];
				this._perks.Add(item);
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x000AAC5F File Offset: 0x000A8E5F
		// (set) Token: 0x06002C58 RID: 11352 RVA: 0x000AAC67 File Offset: 0x000A8E67
		public Timer SpawnTimer { get; internal set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06002C59 RID: 11353 RVA: 0x000AAC70 File Offset: 0x000A8E70
		// (set) Token: 0x06002C5A RID: 11354 RVA: 0x000AAC78 File Offset: 0x000A8E78
		public bool HasSpawnTimerExpired { get; set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002C5B RID: 11355 RVA: 0x000AAC81 File Offset: 0x000A8E81
		// (set) Token: 0x06002C5C RID: 11356 RVA: 0x000AAC89 File Offset: 0x000A8E89
		public BasicCultureObject VotedForBan { get; private set; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002C5D RID: 11357 RVA: 0x000AAC92 File Offset: 0x000A8E92
		// (set) Token: 0x06002C5E RID: 11358 RVA: 0x000AAC9A File Offset: 0x000A8E9A
		public BasicCultureObject VotedForSelection { get; private set; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x000AACA3 File Offset: 0x000A8EA3
		// (set) Token: 0x06002C60 RID: 11360 RVA: 0x000AACAB File Offset: 0x000A8EAB
		public bool WantsToSpawnAsBot { get; set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06002C61 RID: 11361 RVA: 0x000AACB4 File Offset: 0x000A8EB4
		// (set) Token: 0x06002C62 RID: 11362 RVA: 0x000AACBC File Offset: 0x000A8EBC
		public int SpawnCountThisRound { get; set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002C63 RID: 11363 RVA: 0x000AACC5 File Offset: 0x000A8EC5
		// (set) Token: 0x06002C64 RID: 11364 RVA: 0x000AACCD File Offset: 0x000A8ECD
		public int RequestedKickPollCount { get; private set; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002C65 RID: 11365 RVA: 0x000AACD6 File Offset: 0x000A8ED6
		// (set) Token: 0x06002C66 RID: 11366 RVA: 0x000AACDE File Offset: 0x000A8EDE
		public int KillCount
		{
			get
			{
				return this._killCount;
			}
			internal set
			{
				this._killCount = MBMath.ClampInt(value, -1000, 100000);
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002C67 RID: 11367 RVA: 0x000AACF6 File Offset: 0x000A8EF6
		// (set) Token: 0x06002C68 RID: 11368 RVA: 0x000AACFE File Offset: 0x000A8EFE
		public int AssistCount
		{
			get
			{
				return this._assistCount;
			}
			internal set
			{
				this._assistCount = MBMath.ClampInt(value, -1000, 100000);
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06002C69 RID: 11369 RVA: 0x000AAD16 File Offset: 0x000A8F16
		// (set) Token: 0x06002C6A RID: 11370 RVA: 0x000AAD1E File Offset: 0x000A8F1E
		public int DeathCount
		{
			get
			{
				return this._deathCount;
			}
			internal set
			{
				this._deathCount = MBMath.ClampInt(value, -1000, 100000);
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002C6B RID: 11371 RVA: 0x000AAD36 File Offset: 0x000A8F36
		// (set) Token: 0x06002C6C RID: 11372 RVA: 0x000AAD3E File Offset: 0x000A8F3E
		public int Score
		{
			get
			{
				return this._score;
			}
			internal set
			{
				this._score = MBMath.ClampInt(value, -1000000, 1000000);
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06002C6D RID: 11373 RVA: 0x000AAD56 File Offset: 0x000A8F56
		// (set) Token: 0x06002C6E RID: 11374 RVA: 0x000AAD5E File Offset: 0x000A8F5E
		public int BotsUnderControlAlive
		{
			get
			{
				return this._botsUnderControlAlive;
			}
			set
			{
				if (this._botsUnderControlAlive != value)
				{
					this._botsUnderControlAlive = value;
					MPPerkObject.MPPerkHandler perkHandler = MPPerkObject.GetPerkHandler(this);
					if (perkHandler == null)
					{
						return;
					}
					perkHandler.OnEvent(MPPerkCondition.PerkEventFlags.AliveBotCountChange);
				}
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x000AAD82 File Offset: 0x000A8F82
		// (set) Token: 0x06002C70 RID: 11376 RVA: 0x000AAD8A File Offset: 0x000A8F8A
		public int BotsUnderControlTotal { get; internal set; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x000AAD93 File Offset: 0x000A8F93
		public bool IsControlledAgentActive
		{
			get
			{
				return this.ControlledAgent != null && this.ControlledAgent.IsActive();
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002C72 RID: 11378 RVA: 0x000AADAA File Offset: 0x000A8FAA
		// (set) Token: 0x06002C73 RID: 11379 RVA: 0x000AADB8 File Offset: 0x000A8FB8
		public Agent ControlledAgent
		{
			get
			{
				return this.GetNetworkPeer().ControlledAgent;
			}
			set
			{
				NetworkCommunicator networkPeer = this.GetNetworkPeer();
				if (networkPeer.ControlledAgent != value)
				{
					this.ResetSelectedPerks();
					Agent controlledAgent = networkPeer.ControlledAgent;
					networkPeer.ControlledAgent = value;
					if (controlledAgent != null && controlledAgent.MissionPeer == this && controlledAgent.IsActive())
					{
						controlledAgent.MissionPeer = null;
					}
					if (networkPeer.ControlledAgent != null && networkPeer.ControlledAgent.MissionPeer != this)
					{
						networkPeer.ControlledAgent.MissionPeer = this;
					}
					MissionRepresentativeBase component = networkPeer.VirtualPlayer.GetComponent<MissionRepresentativeBase>();
					if (component != null)
					{
						component.SetAgent(value);
					}
					if (value != null)
					{
						MPPerkObject.MPPerkHandler perkHandler = MPPerkObject.GetPerkHandler(this);
						if (perkHandler == null)
						{
							return;
						}
						perkHandler.OnEvent(value, MPPerkCondition.PerkEventFlags.PeerControlledAgentChange);
					}
				}
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002C74 RID: 11380 RVA: 0x000AAE52 File Offset: 0x000A9052
		// (set) Token: 0x06002C75 RID: 11381 RVA: 0x000AAE5A File Offset: 0x000A905A
		public Agent FollowedAgent
		{
			get
			{
				return this._followedAgent;
			}
			set
			{
				if (this._followedAgent != value)
				{
					this._followedAgent = value;
					if (GameNetwork.IsClient)
					{
						GameNetwork.BeginModuleEventAsClient();
						Agent followedAgent = this._followedAgent;
						GameNetwork.WriteMessage(new SetFollowedAgent((followedAgent != null) ? followedAgent.Index : -1));
						GameNetwork.EndModuleEventAsClient();
					}
				}
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06002C76 RID: 11382 RVA: 0x000AAE99 File Offset: 0x000A9099
		// (set) Token: 0x06002C77 RID: 11383 RVA: 0x000AAEA4 File Offset: 0x000A90A4
		public Team Team
		{
			get
			{
				return this._team;
			}
			set
			{
				if (this._team != value)
				{
					if (MissionPeer.OnPreTeamChanged != null)
					{
						MissionPeer.OnPreTeamChanged(this.GetNetworkPeer(), this._team, value);
					}
					Team team = this._team;
					this._team = value;
					string str = "Set the team to: ";
					Team team2 = this._team;
					Debug.Print(str + (((team2 != null) ? team2.Side.ToString() : null) ?? "null") + ", for peer: " + base.Name, 0, Debug.DebugColor.White, 17592186044416UL);
					this._controlledFormation = null;
					if (this._team != null)
					{
						if (GameNetwork.IsServer)
						{
							MBAPI.IMBPeer.SetTeam(base.Peer.Index, this._team.MBTeam.Index);
							GameNetwork.BeginBroadcastModuleEvent();
							GameNetwork.WriteMessage(new SetPeerTeam(this.GetNetworkPeer(), this._team.TeamIndex));
							GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
						}
						if (MissionPeer.OnTeamChanged != null)
						{
							MissionPeer.OnTeamChanged(this.GetNetworkPeer(), team, this._team);
							return;
						}
					}
					else if (GameNetwork.IsServer)
					{
						MBAPI.IMBPeer.SetTeam(base.Peer.Index, -1);
					}
				}
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002C78 RID: 11384 RVA: 0x000AAFD7 File Offset: 0x000A91D7
		// (set) Token: 0x06002C79 RID: 11385 RVA: 0x000AAFE0 File Offset: 0x000A91E0
		public BasicCultureObject Culture
		{
			get
			{
				return this._culture;
			}
			set
			{
				BasicCultureObject culture = this._culture;
				this._culture = value;
				if (GameNetwork.IsServerOrRecorder)
				{
					this.TeamInitialPerkInfoReady = base.Peer.IsMine;
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new ChangeCulture(this, this._culture));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord, null);
				}
				if (this.OnCultureChanged != null)
				{
					this.OnCultureChanged(this._culture);
				}
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002C7A RID: 11386 RVA: 0x000AB04A File Offset: 0x000A924A
		// (set) Token: 0x06002C7B RID: 11387 RVA: 0x000AB052 File Offset: 0x000A9252
		public Formation ControlledFormation
		{
			get
			{
				return this._controlledFormation;
			}
			set
			{
				if (this._controlledFormation != value)
				{
					this._controlledFormation = value;
				}
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x000AB064 File Offset: 0x000A9264
		public bool IsAgentAliveForChatting
		{
			get
			{
				MissionPeer component = base.GetComponent<MissionPeer>();
				return component != null && (this.IsControlledAgentActive || component.HasSpawnedAgentVisuals);
			}
		}

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06002C7D RID: 11389 RVA: 0x000AB08D File Offset: 0x000A928D
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x000AB095 File Offset: 0x000A9295
		public bool IsMutedFromPlatform { get; private set; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002C7F RID: 11391 RVA: 0x000AB09E File Offset: 0x000A929E
		// (set) Token: 0x06002C80 RID: 11392 RVA: 0x000AB0A6 File Offset: 0x000A92A6
		public bool IsMuted { get; private set; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06002C81 RID: 11393 RVA: 0x000AB0AF File Offset: 0x000A92AF
		public bool IsMutedFromGameOrPlatform
		{
			get
			{
				return this.IsMutedFromPlatform || this.IsMuted;
			}
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000AB0C1 File Offset: 0x000A92C1
		public void SetMutedFromPlatform(bool isMuted)
		{
			this.IsMutedFromPlatform = isMuted;
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000AB0CA File Offset: 0x000A92CA
		public void SetMuted(bool isMuted)
		{
			this.IsMuted = isMuted;
		}

		// Token: 0x06002C84 RID: 11396 RVA: 0x000AB0D3 File Offset: 0x000A92D3
		public void ResetRequestedKickPollCount()
		{
			this.RequestedKickPollCount = 0;
		}

		// Token: 0x06002C85 RID: 11397 RVA: 0x000AB0DC File Offset: 0x000A92DC
		public void IncrementRequestedKickPollCount()
		{
			int requestedKickPollCount = this.RequestedKickPollCount;
			this.RequestedKickPollCount = requestedKickPollCount + 1;
		}

		// Token: 0x06002C86 RID: 11398 RVA: 0x000AB0F9 File Offset: 0x000A92F9
		public int GetSelectedPerkIndexWithPerkListIndex(int troopIndex, int perkListIndex)
		{
			return this._perks[troopIndex][perkListIndex];
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x000AB10C File Offset: 0x000A930C
		public bool SelectPerk(int perkListIndex, int perkIndex, int enforcedSelectedTroopIndex = -1)
		{
			if (this.SelectedTroopIndex >= 0 && enforcedSelectedTroopIndex >= 0 && this.SelectedTroopIndex != enforcedSelectedTroopIndex)
			{
				Debug.Print("SelectedTroopIndex < 0 || enforcedSelectedTroopIndex < 0 || SelectedTroopIndex == enforcedSelectedTroopIndex", 0, Debug.DebugColor.White, 17179869184UL);
				Debug.Print(string.Format("SelectedTroopIndex: {0} enforcedSelectedTroopIndex: {1}", this.SelectedTroopIndex, enforcedSelectedTroopIndex), 0, Debug.DebugColor.White, 17179869184UL);
			}
			int num = (enforcedSelectedTroopIndex >= 0) ? enforcedSelectedTroopIndex : this.SelectedTroopIndex;
			if (perkIndex != this._perks[num][perkListIndex])
			{
				this._perks[num][perkListIndex] = perkIndex;
				if (this.GetNetworkPeer().IsMine)
				{
					List<MultiplayerClassDivisions.MPHeroClass> list = MultiplayerClassDivisions.GetMPHeroClasses(this.Culture).ToList<MultiplayerClassDivisions.MPHeroClass>();
					int count = list.Count;
					for (int i = 0; i < count; i++)
					{
						if (num == i)
						{
							MultiplayerClassDivisions.MPHeroClass currentHeroClass = list[i];
							List<MPPerkSelectionManager.MPPerkSelection> list2 = new List<MPPerkSelectionManager.MPPerkSelection>();
							for (int j = 0; j < 3; j++)
							{
								list2.Add(new MPPerkSelectionManager.MPPerkSelection(this._perks[i][j], j));
							}
							MPPerkSelectionManager.Instance.SetSelectionsForHeroClassTemporarily(currentHeroClass, list2);
							break;
						}
					}
				}
				if (num == this.SelectedTroopIndex)
				{
					this.ResetSelectedPerks();
				}
				MissionPeer.OnPerkUpdateEventDelegate onPerkSelectionUpdated = MissionPeer.OnPerkSelectionUpdated;
				if (onPerkSelectionUpdated != null)
				{
					onPerkSelectionUpdated(this);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002C88 RID: 11400 RVA: 0x000AB248 File Offset: 0x000A9448
		public void HandleVoteChange(CultureVoteTypes voteType, BasicCultureObject culture)
		{
			if (voteType != CultureVoteTypes.Ban)
			{
				if (voteType == CultureVoteTypes.Select)
				{
					this.VotedForSelection = culture;
				}
			}
			else
			{
				this.VotedForBan = culture;
			}
			if (GameNetwork.IsServer)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new CultureVoteServer(this.GetNetworkPeer(), voteType, (voteType == CultureVoteTypes.Ban) ? this.VotedForBan : this.VotedForSelection));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x000AB2A4 File Offset: 0x000A94A4
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (base.IsMine)
			{
				MPPerkSelectionManager.Instance.TryToApplyAndSavePendingChanges();
			}
			this.ResetKillRegistry();
			if (this.HasSpawnedAgentVisuals && Mission.Current != null)
			{
				MultiplayerMissionAgentVisualSpawnComponent missionBehavior = Mission.Current.GetMissionBehavior<MultiplayerMissionAgentVisualSpawnComponent>();
				if (missionBehavior != null)
				{
					missionBehavior.RemoveAgentVisuals(this, false);
				}
				this.HasSpawnedAgentVisuals = false;
				this.OnCultureChanged -= this.CultureChanged;
			}
		}

		// Token: 0x06002C8A RID: 11402 RVA: 0x000AB30E File Offset: 0x000A950E
		public override void OnInitialize()
		{
			base.OnInitialize();
			this.OnCultureChanged += this.CultureChanged;
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000AB328 File Offset: 0x000A9528
		public int GetAmountOfAgentVisualsForPeer()
		{
			return this._visuals.Count((PeerVisualsHolder v) => v != null);
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000AB354 File Offset: 0x000A9554
		public PeerVisualsHolder GetVisuals(int visualIndex)
		{
			if (this._visuals.Count <= 0)
			{
				return null;
			}
			return this._visuals[visualIndex];
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000AB374 File Offset: 0x000A9574
		public void ClearVisuals(int visualIndex)
		{
			if (visualIndex < this._visuals.Count && this._visuals[visualIndex] != null)
			{
				if (!GameNetwork.IsDedicatedServer)
				{
					MBAgentVisuals visuals = this._visuals[visualIndex].AgentVisuals.GetVisuals();
					visuals.ClearVisualComponents(true, true);
					visuals.ClearAllWeaponMeshes();
					visuals.Reset();
					if (this._visuals[visualIndex].MountAgentVisuals != null)
					{
						MBAgentVisuals visuals2 = this._visuals[visualIndex].MountAgentVisuals.GetVisuals();
						visuals2.ClearVisualComponents(true, true);
						visuals2.ClearAllWeaponMeshes();
						visuals2.Reset();
					}
				}
				this._visuals[visualIndex] = null;
			}
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x000AB41C File Offset: 0x000A961C
		public void ClearAllVisuals(bool freeResources = false)
		{
			if (this._visuals != null)
			{
				for (int i = this._visuals.Count - 1; i >= 0; i--)
				{
					if (this._visuals[i] != null)
					{
						this.ClearVisuals(i);
					}
				}
				if (freeResources)
				{
					this._visuals = null;
				}
			}
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000AB468 File Offset: 0x000A9668
		public void OnVisualsSpawned(PeerVisualsHolder visualsHolder, int visualIndex)
		{
			if (visualIndex >= this._visuals.Count)
			{
				int num = visualIndex - this._visuals.Count;
				for (int i = 0; i < num + 1; i++)
				{
					this._visuals.Add(null);
				}
			}
			this._visuals[visualIndex] = visualsHolder;
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x000AB4B8 File Offset: 0x000A96B8
		public IEnumerable<IAgentVisual> GetAllAgentVisualsForPeer()
		{
			int count = this.GetAmountOfAgentVisualsForPeer();
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				yield return this.GetVisuals(i).AgentVisuals;
				num = i;
			}
			yield break;
		}

		// Token: 0x06002C91 RID: 11409 RVA: 0x000AB4C8 File Offset: 0x000A96C8
		public IAgentVisual GetAgentVisualForPeer(int visualsIndex)
		{
			IAgentVisual agentVisual;
			return this.GetAgentVisualForPeer(visualsIndex, out agentVisual);
		}

		// Token: 0x06002C92 RID: 11410 RVA: 0x000AB4E0 File Offset: 0x000A96E0
		public IAgentVisual GetAgentVisualForPeer(int visualsIndex, out IAgentVisual mountAgentVisuals)
		{
			PeerVisualsHolder visuals = this.GetVisuals(visualsIndex);
			mountAgentVisuals = ((visuals != null) ? visuals.MountAgentVisuals : null);
			if (visuals == null)
			{
				return null;
			}
			return visuals.AgentVisuals;
		}

		// Token: 0x06002C93 RID: 11411 RVA: 0x000AB510 File Offset: 0x000A9710
		public void TickInactivityStatus()
		{
			NetworkCommunicator networkPeer = this.GetNetworkPeer();
			if (!networkPeer.IsMine)
			{
				if (this.ControlledAgent != null && this.ControlledAgent.IsActive())
				{
					if (this._lastActiveTime == MissionTime.Zero)
					{
						this._lastActiveTime = MissionTime.Now;
						this._previousActivityStatus = ValueTuple.Create<Agent.MovementControlFlag, Vec2, Vec3>(this.ControlledAgent.MovementFlags, this.ControlledAgent.MovementInputVector, this.ControlledAgent.LookDirection);
						this._inactiveWarningGiven = false;
						return;
					}
					ValueTuple<Agent.MovementControlFlag, Vec2, Vec3> valueTuple = ValueTuple.Create<Agent.MovementControlFlag, Vec2, Vec3>(this.ControlledAgent.MovementFlags, this.ControlledAgent.MovementInputVector, this.ControlledAgent.LookDirection);
					if (this._previousActivityStatus.Item1 != valueTuple.Item1 || this._previousActivityStatus.Item2.DistanceSquared(valueTuple.Item2) > 1E-05f || this._previousActivityStatus.Item3.DistanceSquared(valueTuple.Item3) > 1E-05f)
					{
						this._lastActiveTime = MissionTime.Now;
						this._previousActivityStatus = valueTuple;
						this._inactiveWarningGiven = false;
					}
					if (this._lastActiveTime.ElapsedSeconds > 180f)
					{
						DisconnectInfo disconnectInfo = networkPeer.PlayerConnectionInfo.GetParameter<DisconnectInfo>("DisconnectInfo") ?? new DisconnectInfo();
						disconnectInfo.Type = DisconnectType.Inactivity;
						networkPeer.PlayerConnectionInfo.AddParameter("DisconnectInfo", disconnectInfo);
						GameNetwork.AddNetworkPeerToDisconnectAsServer(networkPeer);
						return;
					}
					if (this._lastActiveTime.ElapsedSeconds > 120f && !this._inactiveWarningGiven)
					{
						MultiplayerGameNotificationsComponent missionBehavior = Mission.Current.GetMissionBehavior<MultiplayerGameNotificationsComponent>();
						if (missionBehavior != null)
						{
							missionBehavior.PlayerIsInactive(this.GetNetworkPeer());
						}
						this._inactiveWarningGiven = true;
						return;
					}
				}
				else
				{
					this._lastActiveTime = MissionTime.Now;
					this._inactiveWarningGiven = false;
				}
			}
		}

		// Token: 0x06002C94 RID: 11412 RVA: 0x000AB6C4 File Offset: 0x000A98C4
		public void OnKillAnotherPeer(MissionPeer victimPeer)
		{
			if (victimPeer != null)
			{
				if (!this._numberOfTimesPeerKilledPerPeer.ContainsKey(victimPeer))
				{
					this._numberOfTimesPeerKilledPerPeer.Add(victimPeer, 1);
				}
				else
				{
					Dictionary<MissionPeer, int> numberOfTimesPeerKilledPerPeer = this._numberOfTimesPeerKilledPerPeer;
					int num = numberOfTimesPeerKilledPerPeer[victimPeer];
					numberOfTimesPeerKilledPerPeer[victimPeer] = num + 1;
				}
				MissionPeer.OnPlayerKilledDelegate onPlayerKilled = MissionPeer.OnPlayerKilled;
				if (onPlayerKilled == null)
				{
					return;
				}
				onPlayerKilled(this, victimPeer);
			}
		}

		// Token: 0x06002C95 RID: 11413 RVA: 0x000AB71C File Offset: 0x000A991C
		public void OverrideCultureWithTeamCulture()
		{
			MultiplayerOptions.OptionType optionType = (this.Team.Side == BattleSideEnum.Attacker) ? MultiplayerOptions.OptionType.CultureTeam1 : MultiplayerOptions.OptionType.CultureTeam2;
			this.Culture = MBObjectManager.Instance.GetObject<BasicCultureObject>(optionType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
		}

		// Token: 0x06002C96 RID: 11414 RVA: 0x000AB755 File Offset: 0x000A9955
		public int GetNumberOfTimesPeerKilledPeer(MissionPeer killedPeer)
		{
			if (this._numberOfTimesPeerKilledPerPeer.ContainsKey(killedPeer))
			{
				return this._numberOfTimesPeerKilledPerPeer[killedPeer];
			}
			return 0;
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x000AB773 File Offset: 0x000A9973
		public void ResetKillRegistry()
		{
			this._numberOfTimesPeerKilledPerPeer.Clear();
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x000AB780 File Offset: 0x000A9980
		public bool RefreshSelectedPerks()
		{
			MBList<MPPerkObject> mblist = new MBList<MPPerkObject>();
			List<List<IReadOnlyPerkObject>> availablePerksForPeer = MultiplayerClassDivisions.GetAvailablePerksForPeer(this);
			if (availablePerksForPeer.Count == 3)
			{
				for (int i = 0; i < 3; i++)
				{
					int num = this._perks[this.SelectedTroopIndex][i];
					if (availablePerksForPeer[i].Count > 0)
					{
						mblist.Add(availablePerksForPeer[i][(num >= 0 && num < availablePerksForPeer[i].Count) ? num : 0].Clone(this));
					}
				}
				this._selectedPerks = new ValueTuple<int, MBList<MPPerkObject>>(this.SelectedTroopIndex, mblist);
				return true;
			}
			return false;
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x000AB818 File Offset: 0x000A9A18
		private void ResetSelectedPerks()
		{
			if (this._selectedPerks.Item2 != null)
			{
				foreach (MPPerkObject mpperkObject in this._selectedPerks.Item2)
				{
					mpperkObject.Reset();
				}
			}
		}

		// Token: 0x06002C9A RID: 11418 RVA: 0x000AB87C File Offset: 0x000A9A7C
		private void CultureChanged(BasicCultureObject newCulture)
		{
			List<MultiplayerClassDivisions.MPHeroClass> list = MultiplayerClassDivisions.GetMPHeroClasses(newCulture).ToList<MultiplayerClassDivisions.MPHeroClass>();
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				MultiplayerClassDivisions.MPHeroClass currentHeroClass = list[i];
				List<MPPerkSelectionManager.MPPerkSelection> selectionsForHeroClass = MPPerkSelectionManager.Instance.GetSelectionsForHeroClass(currentHeroClass);
				if (selectionsForHeroClass != null)
				{
					int count2 = selectionsForHeroClass.Count;
					for (int j = 0; j < count2; j++)
					{
						MPPerkSelectionManager.MPPerkSelection mpperkSelection = selectionsForHeroClass[j];
						this._perks[i][mpperkSelection.ListIndex] = mpperkSelection.Index;
					}
				}
				else
				{
					for (int k = 0; k < 3; k++)
					{
						this._perks[i][k] = 0;
					}
				}
			}
			if (base.IsMine && GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new TeamInitialPerkInfoMessage(this._perks[this.SelectedTroopIndex]));
				GameNetwork.EndModuleEventAsClient();
			}
		}

		// Token: 0x06002C9B RID: 11419 RVA: 0x000AB95C File Offset: 0x000A9B5C
		public void OnTeamInitialPerkInfoReceived(int[] perks)
		{
			for (int i = 0; i < 3; i++)
			{
				this.SelectPerk(i, perks[i], -1);
			}
			this.TeamInitialPerkInfoReady = true;
		}

		// Token: 0x04001175 RID: 4469
		public const int NumberOfPerkLists = 3;

		// Token: 0x04001176 RID: 4470
		public const int MaxNumberOfTroopTypesPerCulture = 16;

		// Token: 0x04001177 RID: 4471
		private const float InactivityKickInSeconds = 180f;

		// Token: 0x04001178 RID: 4472
		private const float InactivityWarnInSeconds = 120f;

		// Token: 0x04001179 RID: 4473
		public const int MinKDACount = -1000;

		// Token: 0x0400117A RID: 4474
		public const int MaxKDACount = 100000;

		// Token: 0x0400117B RID: 4475
		public const int MinScore = -1000000;

		// Token: 0x0400117C RID: 4476
		public const int MaxScore = 1000000;

		// Token: 0x0400117D RID: 4477
		public const int MinSpawnTimer = 3;

		// Token: 0x0400117E RID: 4478
		public int CaptainBeingDetachedThreshold = 125;

		// Token: 0x04001185 RID: 4485
		private List<PeerVisualsHolder> _visuals = new List<PeerVisualsHolder>();

		// Token: 0x04001186 RID: 4486
		private Dictionary<MissionPeer, int> _numberOfTimesPeerKilledPerPeer = new Dictionary<MissionPeer, int>();

		// Token: 0x04001187 RID: 4487
		private MissionTime _lastActiveTime = MissionTime.Zero;

		// Token: 0x04001188 RID: 4488
		private ValueTuple<Agent.MovementControlFlag, Vec2, Vec3> _previousActivityStatus;

		// Token: 0x04001189 RID: 4489
		private bool _inactiveWarningGiven;

		// Token: 0x0400118E RID: 4494
		private int _selectedTroopIndex;

		// Token: 0x04001190 RID: 4496
		private Agent _followedAgent;

		// Token: 0x04001191 RID: 4497
		private Team _team;

		// Token: 0x04001192 RID: 4498
		private BasicCultureObject _culture;

		// Token: 0x04001193 RID: 4499
		private Formation _controlledFormation;

		// Token: 0x04001194 RID: 4500
		private MissionRepresentativeBase _representative;

		// Token: 0x04001195 RID: 4501
		private readonly MBList<int[]> _perks;

		// Token: 0x04001196 RID: 4502
		private int _killCount;

		// Token: 0x04001197 RID: 4503
		private int _assistCount;

		// Token: 0x04001198 RID: 4504
		private int _deathCount;

		// Token: 0x04001199 RID: 4505
		private int _score;

		// Token: 0x0400119A RID: 4506
		private ValueTuple<int, MBList<MPPerkObject>> _selectedPerks;

		// Token: 0x040011A2 RID: 4514
		private int _botsUnderControlAlive;

		// Token: 0x020005E3 RID: 1507
		// (Invoke) Token: 0x06003F2E RID: 16174
		public delegate void OnUpdateEquipmentSetIndexEventDelegate(MissionPeer lobbyPeer, int equipmentSetIndex);

		// Token: 0x020005E4 RID: 1508
		// (Invoke) Token: 0x06003F32 RID: 16178
		public delegate void OnPerkUpdateEventDelegate(MissionPeer peer);

		// Token: 0x020005E5 RID: 1509
		// (Invoke) Token: 0x06003F36 RID: 16182
		public delegate void OnTeamChangedDelegate(NetworkCommunicator peer, Team previousTeam, Team newTeam);

		// Token: 0x020005E6 RID: 1510
		// (Invoke) Token: 0x06003F3A RID: 16186
		public delegate void OnCultureChangedDelegate(BasicCultureObject newCulture);

		// Token: 0x020005E7 RID: 1511
		// (Invoke) Token: 0x06003F3E RID: 16190
		public delegate void OnPlayerKilledDelegate(MissionPeer killerPeer, MissionPeer killedPeer);
	}
}
