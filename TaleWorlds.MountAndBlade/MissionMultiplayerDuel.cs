using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade.MissionRepresentatives;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B7 RID: 695
	public class MissionMultiplayerDuel : MissionMultiplayerGameModeBase
	{
		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x00092F3B File Offset: 0x0009113B
		public override bool IsGameModeHidingAllAgentVisuals
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x0600278D RID: 10125 RVA: 0x00092F3E File Offset: 0x0009113E
		public override bool IsGameModeUsingOpposingTeams
		{
			get
			{
				return false;
			}
		}

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x0600278E RID: 10126 RVA: 0x00092F44 File Offset: 0x00091144
		// (remove) Token: 0x0600278F RID: 10127 RVA: 0x00092F7C File Offset: 0x0009117C
		public event MissionMultiplayerDuel.OnDuelEndedDelegate OnDuelEnded;

		// Token: 0x06002790 RID: 10128 RVA: 0x00092FB1 File Offset: 0x000911B1
		public override MultiplayerGameType GetMissionType()
		{
			return MultiplayerGameType.Duel;
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x00092FB4 File Offset: 0x000911B4
		public override void AfterStart()
		{
			base.AfterStart();
			Mission.Current.SetMissionCorpseFadeOutTimeInSeconds(1f);
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			BasicCultureObject object2 = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			MultiplayerBattleColors multiplayerBattleColors = MultiplayerBattleColors.CreateWith(@object, object2);
			Banner banner = new Banner(@object.Banner, multiplayerBattleColors.AttackerColors.BannerBackgroundColorUint, multiplayerBattleColors.AttackerColors.BannerForegroundColorUint);
			base.Mission.Teams.Add(BattleSideEnum.Attacker, multiplayerBattleColors.AttackerColors.BannerBackgroundColorUint, multiplayerBattleColors.AttackerColors.BannerForegroundColorUint, banner, false, false, true);
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x00093050 File Offset: 0x00091250
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._duelAreaFlags.AddRange(Mission.Current.Scene.FindEntitiesWithTagExpression("area_flag(_\\d+)*"));
			List<GameEntity> list = new List<GameEntity>();
			list.AddRange(Mission.Current.Scene.FindEntitiesWithTagExpression("area_box(_\\d+)*"));
			this._cachedSelectedAreaFlags = new KeyValuePair<int, TroopType>[this._duelAreaFlags.Count];
			for (int i = 0; i < list.Count; i++)
			{
				VolumeBox firstScriptOfType = list[i].GetFirstScriptOfType<VolumeBox>();
				this._areaBoxes.Add(firstScriptOfType);
			}
			this._cachedSelectedVolumeBoxes = new VolumeBox[this._areaBoxes.Count];
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000930F8 File Offset: 0x000912F8
		protected override void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
			registerer.RegisterBaseHandler<NetworkMessages.FromClient.DuelRequest>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventDuelRequest));
			registerer.RegisterBaseHandler<DuelResponse>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventDuelRequestAccepted));
			registerer.RegisterBaseHandler<RequestChangePreferredTroopType>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventDuelRequestChangePreferredTroopType));
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x00093130 File Offset: 0x00091330
		protected override void HandleEarlyNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
			networkPeer.AddComponent<DuelMissionRepresentative>();
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x0009313C File Offset: 0x0009133C
		protected override void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			MissionPeer component = networkPeer.GetComponent<MissionPeer>();
			component.Team = base.Mission.AttackerTeam;
			this._peersAndSelections.Add(new KeyValuePair<MissionPeer, TroopType>(component, TroopType.Invalid));
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x00093174 File Offset: 0x00091374
		private bool HandleClientEventDuelRequest(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			NetworkMessages.FromClient.DuelRequest duelRequest = (NetworkMessages.FromClient.DuelRequest)baseMessage;
			MissionPeer missionPeer = (peer != null) ? peer.GetComponent<MissionPeer>() : null;
			if (missionPeer != null)
			{
				Agent agentFromIndex = Mission.MissionNetworkHelper.GetAgentFromIndex(duelRequest.RequestedAgentIndex, false);
				if (agentFromIndex != null && agentFromIndex.IsActive())
				{
					this.DuelRequestReceived(missionPeer, agentFromIndex.MissionPeer);
				}
			}
			return true;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000931C0 File Offset: 0x000913C0
		private bool HandleClientEventDuelRequestAccepted(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			DuelResponse duelResponse = (DuelResponse)baseMessage;
			if (((peer != null) ? peer.GetComponent<MissionPeer>() : null) != null && peer.GetComponent<MissionPeer>().ControlledAgent != null)
			{
				NetworkCommunicator peer2 = duelResponse.Peer;
				if (((peer2 != null) ? peer2.GetComponent<MissionPeer>() : null) != null && duelResponse.Peer.GetComponent<MissionPeer>().ControlledAgent != null)
				{
					this.DuelRequestAccepted(duelResponse.Peer.GetComponent<DuelMissionRepresentative>().ControlledAgent, peer.GetComponent<DuelMissionRepresentative>().ControlledAgent);
				}
			}
			return true;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x00093238 File Offset: 0x00091438
		private bool HandleClientEventDuelRequestChangePreferredTroopType(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			RequestChangePreferredTroopType requestChangePreferredTroopType = (RequestChangePreferredTroopType)baseMessage;
			this.OnPeerSelectedPreferredTroopType(peer.GetComponent<MissionPeer>(), requestChangePreferredTroopType.TroopType);
			return true;
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x00093260 File Offset: 0x00091460
		public override bool CheckIfPlayerCanDespawn(MissionPeer missionPeer)
		{
			for (int i = 0; i < this._activeDuels.Count; i++)
			{
				if (this._activeDuels[i].IsPeerInThisDuel(missionPeer))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x0009329A File Offset: 0x0009149A
		public void OnPlayerDespawn(MissionPeer missionPeer)
		{
			missionPeer.GetComponent<DuelMissionRepresentative>();
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000932A4 File Offset: 0x000914A4
		public void DuelRequestReceived(MissionPeer requesterPeer, MissionPeer requesteePeer)
		{
			if (!this.IsThereARequestBetweenPeers(requesterPeer, requesteePeer) && !this.IsHavingDuel(requesterPeer) && !this.IsHavingDuel(requesteePeer))
			{
				MissionMultiplayerDuel.DuelInfo duelInfo = new MissionMultiplayerDuel.DuelInfo(requesterPeer, requesteePeer, this.GetNextAvailableDuelAreaIndex(requesterPeer.ControlledAgent));
				this._duelRequests.Add(duelInfo);
				(requesteePeer.Representative as DuelMissionRepresentative).DuelRequested(requesterPeer.ControlledAgent, duelInfo.DuelAreaTroopType);
			}
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x0009330C File Offset: 0x0009150C
		private KeyValuePair<int, TroopType> GetNextAvailableDuelAreaIndex(Agent requesterAgent)
		{
			TroopType troopType = TroopType.Invalid;
			for (int i = 0; i < this._peersAndSelections.Count; i++)
			{
				if (this._peersAndSelections[i].Key == requesterAgent.MissionPeer)
				{
					troopType = this._peersAndSelections[i].Value;
					break;
				}
			}
			if (troopType == TroopType.Invalid)
			{
				troopType = this.GetAgentTroopType(requesterAgent);
			}
			bool flag = false;
			int num = 0;
			for (int j = 0; j < this._duelAreaFlags.Count; j++)
			{
				GameEntity gameEntity = this._duelAreaFlags[j];
				int num2 = int.Parse(gameEntity.Tags.Single((string ft) => ft.StartsWith("area_flag_")).Replace("area_flag_", ""));
				int flagIndex = num2 - 1;
				if (this._activeDuels.All((MissionMultiplayerDuel.DuelInfo ad) => ad.DuelAreaIndex != flagIndex) && this._restartingDuels.All((MissionMultiplayerDuel.DuelInfo ad) => ad.DuelAreaIndex != flagIndex) && this._restartPreparationDuels.All((MissionMultiplayerDuel.DuelInfo ad) => ad.DuelAreaIndex != flagIndex))
				{
					TroopType troopType2 = gameEntity.HasTag("flag_infantry") ? TroopType.Infantry : (gameEntity.HasTag("flag_archery") ? TroopType.Ranged : TroopType.Cavalry);
					if (!flag && troopType2 == troopType)
					{
						flag = true;
						num = 0;
					}
					if (!flag || troopType2 == troopType)
					{
						this._cachedSelectedAreaFlags[num] = new KeyValuePair<int, TroopType>(flagIndex, troopType2);
						num++;
					}
				}
			}
			return this._cachedSelectedAreaFlags[MBRandom.RandomInt(num)];
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000934B4 File Offset: 0x000916B4
		public void DuelRequestAccepted(Agent requesterAgent, Agent requesteeAgent)
		{
			MissionMultiplayerDuel.DuelInfo duelInfo = this._duelRequests.FirstOrDefault((MissionMultiplayerDuel.DuelInfo dr) => dr.IsPeerInThisDuel(requesterAgent.MissionPeer) && dr.IsPeerInThisDuel(requesteeAgent.MissionPeer));
			if (duelInfo != null)
			{
				this.PrepareDuel(duelInfo);
			}
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000934F7 File Offset: 0x000916F7
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			this.CheckRestartPreparationDuels();
			this.CheckForRestartingDuels();
			this.CheckDuelsToStart();
			this.CheckDuelRequestTimeouts();
			this.CheckEndedDuels();
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x00093520 File Offset: 0x00091720
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (!affectedAgent.IsHuman)
			{
				return;
			}
			if (affectedAgent.MissionPeer.Team.IsDefender)
			{
				MissionMultiplayerDuel.DuelInfo duelInfo = null;
				for (int i = 0; i < this._activeDuels.Count; i++)
				{
					if (this._activeDuels[i].IsPeerInThisDuel(affectedAgent.MissionPeer))
					{
						duelInfo = this._activeDuels[i];
					}
				}
				if (duelInfo != null && !this._endingDuels.Contains(duelInfo))
				{
					duelInfo.OnDuelEnding();
					this._endingDuels.Add(duelInfo);
					return;
				}
			}
			else
			{
				for (int j = this._duelRequests.Count - 1; j >= 0; j--)
				{
					if (this._duelRequests[j].IsPeerInThisDuel(affectedAgent.MissionPeer))
					{
						this._duelRequests.RemoveAt(j);
					}
				}
			}
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000935E7 File Offset: 0x000917E7
		private Team ActivateAndGetDuelTeam()
		{
			if (this._deactiveDuelTeams.Count <= 0)
			{
				return base.Mission.Teams.Add(BattleSideEnum.Defender, uint.MaxValue, uint.MaxValue, null, true, false, false);
			}
			return this._deactiveDuelTeams.Dequeue();
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x0009361A File Offset: 0x0009181A
		private void DeactivateDuelTeam(Team team)
		{
			this._deactiveDuelTeams.Enqueue(team);
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x00093628 File Offset: 0x00091828
		private bool IsHavingDuel(MissionPeer peer)
		{
			return this._activeDuels.AnyQ((MissionMultiplayerDuel.DuelInfo d) => d.IsPeerInThisDuel(peer));
		}

		// Token: 0x060027A3 RID: 10147 RVA: 0x0009365C File Offset: 0x0009185C
		private bool IsThereARequestBetweenPeers(MissionPeer requesterAgent, MissionPeer requesteeAgent)
		{
			for (int i = 0; i < this._duelRequests.Count; i++)
			{
				if (this._duelRequests[i].IsPeerInThisDuel(requesterAgent) && this._duelRequests[i].IsPeerInThisDuel(requesteeAgent))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060027A4 RID: 10148 RVA: 0x000936AC File Offset: 0x000918AC
		private void CheckDuelsToStart()
		{
			for (int i = this._activeDuels.Count - 1; i >= 0; i--)
			{
				MissionMultiplayerDuel.DuelInfo duelInfo = this._activeDuels[i];
				if (!duelInfo.Started && duelInfo.Timer.IsPast && duelInfo.IsDuelStillValid(false))
				{
					this.StartDuel(duelInfo);
				}
			}
		}

		// Token: 0x060027A5 RID: 10149 RVA: 0x00093708 File Offset: 0x00091908
		private void CheckDuelRequestTimeouts()
		{
			for (int i = this._duelRequests.Count - 1; i >= 0; i--)
			{
				MissionMultiplayerDuel.DuelInfo duelInfo = this._duelRequests[i];
				if (duelInfo.Timer.IsPast)
				{
					this._duelRequests.Remove(duelInfo);
				}
			}
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x00093758 File Offset: 0x00091958
		private void CheckForRestartingDuels()
		{
			for (int i = this._restartingDuels.Count - 1; i >= 0; i--)
			{
				if (!this._restartingDuels[i].IsDuelStillValid(true))
				{
					Debug.Print("!_restartingDuels[i].IsDuelStillValid(true)", 0, Debug.DebugColor.White, 17592186044416UL);
				}
				this._duelRequests.Add(this._restartingDuels[i]);
				this.PrepareDuel(this._restartingDuels[i]);
				this._restartingDuels.RemoveAt(i);
			}
		}

		// Token: 0x060027A7 RID: 10151 RVA: 0x000937DC File Offset: 0x000919DC
		private void CheckEndedDuels()
		{
			for (int i = this._endingDuels.Count - 1; i >= 0; i--)
			{
				MissionMultiplayerDuel.DuelInfo duelInfo = this._endingDuels[i];
				if (duelInfo.Timer.IsPast)
				{
					this.EndDuel(duelInfo);
					this._endingDuels.RemoveAt(i);
					if (!duelInfo.ChallengeEnded)
					{
						this._restartPreparationDuels.Add(duelInfo);
					}
				}
			}
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x00093848 File Offset: 0x00091A48
		private void CheckRestartPreparationDuels()
		{
			for (int i = this._restartPreparationDuels.Count - 1; i >= 0; i--)
			{
				MissionMultiplayerDuel.DuelInfo duelInfo = this._restartPreparationDuels[i];
				Agent controlledAgent = duelInfo.RequesterPeer.ControlledAgent;
				Agent controlledAgent2 = duelInfo.RequesteePeer.ControlledAgent;
				if ((controlledAgent == null || controlledAgent.IsActive()) && (controlledAgent2 == null || controlledAgent2.IsActive()))
				{
					this._restartPreparationDuels.RemoveAt(i);
					this._restartingDuels.Add(duelInfo);
				}
			}
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x000938C0 File Offset: 0x00091AC0
		private void PrepareDuel(MissionMultiplayerDuel.DuelInfo duel)
		{
			this._duelRequests.Remove(duel);
			if (!this.IsHavingDuel(duel.RequesteePeer) && !this.IsHavingDuel(duel.RequesterPeer))
			{
				this._activeDuels.Add(duel);
				Team duelTeam = duel.Started ? duel.DuelingTeam : this.ActivateAndGetDuelTeam();
				duel.OnDuelPreparation(duelTeam);
				for (int i = 0; i < this._duelRequests.Count; i++)
				{
					if (this._duelRequests[i].DuelAreaIndex == duel.DuelAreaIndex)
					{
						this._duelRequests[i].UpdateDuelAreaIndex(this.GetNextAvailableDuelAreaIndex(this._duelRequests[i].RequesterPeer.ControlledAgent));
					}
				}
				return;
			}
			Debug.FailedAssert("IsHavingDuel(duel.RequesteePeer) || IsHavingDuel(duel.RequesterPeer)", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\MissionNetworkLogics\\MultiplayerGameModeLogics\\ServerGameModeLogics\\MissionMultiplayerDuel.cs", "PrepareDuel", 714);
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x0009399C File Offset: 0x00091B9C
		private void StartDuel(MissionMultiplayerDuel.DuelInfo duel)
		{
			duel.OnDuelStarted();
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x000939A4 File Offset: 0x00091BA4
		private void EndDuel(MissionMultiplayerDuel.DuelInfo duel)
		{
			this._activeDuels.Remove(duel);
			duel.OnDuelEnded();
			this.CleanSpawnedEntitiesInDuelArea(duel.DuelAreaIndex);
			if (duel.ChallengeEnded)
			{
				TroopType troopType = TroopType.Invalid;
				MissionPeer challengeWinnerPeer = duel.ChallengeWinnerPeer;
				if (((challengeWinnerPeer != null) ? challengeWinnerPeer.ControlledAgent : null) != null)
				{
					troopType = this.GetAgentTroopType(challengeWinnerPeer.ControlledAgent);
				}
				MissionMultiplayerDuel.OnDuelEndedDelegate onDuelEnded = this.OnDuelEnded;
				if (onDuelEnded != null)
				{
					onDuelEnded(challengeWinnerPeer, troopType);
				}
				this.DeactivateDuelTeam(duel.DuelingTeam);
				this.HandleEndedChallenge(duel);
			}
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x00093A24 File Offset: 0x00091C24
		private TroopType GetAgentTroopType(Agent requesterAgent)
		{
			TroopType result = TroopType.Invalid;
			switch (requesterAgent.Character.DefaultFormationClass)
			{
			case FormationClass.Infantry:
			case FormationClass.HeavyInfantry:
				result = TroopType.Infantry;
				break;
			case FormationClass.Ranged:
				result = TroopType.Ranged;
				break;
			case FormationClass.Cavalry:
			case FormationClass.HorseArcher:
			case FormationClass.LightCavalry:
			case FormationClass.HeavyCavalry:
				result = TroopType.Cavalry;
				break;
			}
			return result;
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x00093A74 File Offset: 0x00091C74
		private void CleanSpawnedEntitiesInDuelArea(int duelAreaIndex)
		{
			int num = duelAreaIndex + 1;
			int num2 = 0;
			for (int i = 0; i < this._areaBoxes.Count; i++)
			{
				if (this._areaBoxes[i].GameEntity.HasTag(string.Format("{0}_{1}", "area_box", num)))
				{
					this._cachedSelectedVolumeBoxes[num2] = this._areaBoxes[i];
					num2++;
				}
			}
			for (int j = 0; j < Mission.Current.ActiveMissionObjects.Count; j++)
			{
				SpawnedItemEntity spawnedItemEntity;
				if ((spawnedItemEntity = (Mission.Current.ActiveMissionObjects[j] as SpawnedItemEntity)) != null && !spawnedItemEntity.IsDeactivated)
				{
					for (int k = 0; k < num2; k++)
					{
						if (this._cachedSelectedVolumeBoxes[k].IsPointIn(spawnedItemEntity.GameEntity.GlobalPosition))
						{
							spawnedItemEntity.RequestDeletionOnNextTick();
							break;
						}
					}
				}
			}
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x00093B60 File Offset: 0x00091D60
		private void HandleEndedChallenge(MissionMultiplayerDuel.DuelInfo duel)
		{
			MissionPeer challengeWinnerPeer = duel.ChallengeWinnerPeer;
			MissionPeer challengeLoserPeer = duel.ChallengeLoserPeer;
			if (challengeWinnerPeer != null)
			{
				DuelMissionRepresentative component = challengeWinnerPeer.GetComponent<DuelMissionRepresentative>();
				DuelMissionRepresentative component2 = challengeLoserPeer.GetComponent<DuelMissionRepresentative>();
				MultiplayerClassDivisions.MPHeroClass mpheroClassForPeer = MultiplayerClassDivisions.GetMPHeroClassForPeer(challengeWinnerPeer, true);
				MultiplayerClassDivisions.MPHeroClass mpheroClassForPeer2 = MultiplayerClassDivisions.GetMPHeroClassForPeer(challengeLoserPeer, true);
				float gainedScore = (float)MathF.Max(100, component2.Bounty) * MathF.Max(1f, (float)mpheroClassForPeer.TroopCasualCost / (float)mpheroClassForPeer2.TroopCasualCost) * MathF.Pow(2.7182817f, (float)component.NumberOfWins / 10f);
				component.OnDuelWon(gainedScore);
				if (challengeWinnerPeer.Peer.Communicator.IsConnectionActive)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new DuelPointsUpdateMessage(component));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
				component2.ResetBountyAndNumberOfWins();
				if (challengeLoserPeer.Peer.Communicator.IsConnectionActive)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new DuelPointsUpdateMessage(component2));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
			}
			PeerComponent peerComponent = challengeWinnerPeer ?? duel.RequesterPeer;
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new DuelEnded(peerComponent.GetNetworkPeer()));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x00093C6C File Offset: 0x00091E6C
		public int GetDuelAreaIndexIfDuelTeam(Team team)
		{
			if (team.IsDefender)
			{
				return this._activeDuels.FirstOrDefaultQ((MissionMultiplayerDuel.DuelInfo ad) => ad.DuelingTeam == team).DuelAreaIndex;
			}
			return -1;
		}

		// Token: 0x060027B0 RID: 10160 RVA: 0x00093CB4 File Offset: 0x00091EB4
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			if (agent.IsHuman && agent.Team != null && agent.Team.IsDefender)
			{
				for (int i = 0; i < this._activeDuels.Count; i++)
				{
					if (this._activeDuels[i].IsPeerInThisDuel(agent.MissionPeer))
					{
						this._activeDuels[i].OnAgentBuild(agent);
						return;
					}
				}
			}
		}

		// Token: 0x060027B1 RID: 10161 RVA: 0x00093D20 File Offset: 0x00091F20
		protected override void HandleLateNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			if (!networkPeer.IsServerPeer)
			{
				foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
				{
					DuelMissionRepresentative component = networkCommunicator.GetComponent<DuelMissionRepresentative>();
					if (component != null)
					{
						GameNetwork.BeginModuleEventAsServer(networkPeer);
						GameNetwork.WriteMessage(new DuelPointsUpdateMessage(component));
						GameNetwork.EndModuleEventAsServer();
					}
					if (networkPeer != networkCommunicator)
					{
						MissionPeer component2 = networkCommunicator.GetComponent<MissionPeer>();
						if (component2 != null)
						{
							GameNetwork.BeginModuleEventAsServer(networkPeer);
							GameNetwork.WriteMessage(new SyncPerksForCurrentlySelectedTroop(networkCommunicator, component2.Perks[component2.SelectedTroopIndex]));
							GameNetwork.EndModuleEventAsServer();
						}
					}
				}
				for (int i = 0; i < this._activeDuels.Count; i++)
				{
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new DuelPreparationStartedForTheFirstTime(this._activeDuels[i].RequesterPeer.GetNetworkPeer(), this._activeDuels[i].RequesteePeer.GetNetworkPeer(), this._activeDuels[i].DuelAreaIndex));
					GameNetwork.EndModuleEventAsServer();
				}
			}
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x00093E3C File Offset: 0x0009203C
		protected override void HandleEarlyPlayerDisconnect(NetworkCommunicator networkPeer)
		{
			MissionPeer component = networkPeer.GetComponent<MissionPeer>();
			for (int i = 0; i < this._peersAndSelections.Count; i++)
			{
				if (this._peersAndSelections[i].Key == component)
				{
					this._peersAndSelections.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x00093E8C File Offset: 0x0009208C
		protected override void HandlePlayerDisconnect(NetworkCommunicator networkPeer)
		{
			MissionPeer component = networkPeer.GetComponent<MissionPeer>();
			if (component != null)
			{
				component.Team = null;
			}
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x00093EAC File Offset: 0x000920AC
		private void OnPeerSelectedPreferredTroopType(MissionPeer missionPeer, TroopType troopType)
		{
			for (int i = 0; i < this._peersAndSelections.Count; i++)
			{
				if (this._peersAndSelections[i].Key == missionPeer)
				{
					this._peersAndSelections[i] = new KeyValuePair<MissionPeer, TroopType>(missionPeer, troopType);
					return;
				}
			}
		}

		// Token: 0x04000F03 RID: 3843
		public const float DuelRequestTimeOutInSeconds = 10f;

		// Token: 0x04000F04 RID: 3844
		private const int MinBountyGain = 100;

		// Token: 0x04000F05 RID: 3845
		private const string AreaBoxTagPrefix = "area_box";

		// Token: 0x04000F06 RID: 3846
		private const string AreaFlagTagPrefix = "area_flag";

		// Token: 0x04000F07 RID: 3847
		public const int NumberOfDuelAreas = 16;

		// Token: 0x04000F08 RID: 3848
		public const float DuelEndInSeconds = 2f;

		// Token: 0x04000F09 RID: 3849
		private const float DuelRequestTimeOutServerToleranceInSeconds = 0.5f;

		// Token: 0x04000F0A RID: 3850
		private const float CorpseFadeOutTimeInSeconds = 1f;

		// Token: 0x04000F0C RID: 3852
		private List<GameEntity> _duelAreaFlags = new List<GameEntity>();

		// Token: 0x04000F0D RID: 3853
		private List<VolumeBox> _areaBoxes = new List<VolumeBox>();

		// Token: 0x04000F0E RID: 3854
		private List<MissionMultiplayerDuel.DuelInfo> _duelRequests = new List<MissionMultiplayerDuel.DuelInfo>();

		// Token: 0x04000F0F RID: 3855
		private List<MissionMultiplayerDuel.DuelInfo> _activeDuels = new List<MissionMultiplayerDuel.DuelInfo>();

		// Token: 0x04000F10 RID: 3856
		private List<MissionMultiplayerDuel.DuelInfo> _endingDuels = new List<MissionMultiplayerDuel.DuelInfo>();

		// Token: 0x04000F11 RID: 3857
		private List<MissionMultiplayerDuel.DuelInfo> _restartingDuels = new List<MissionMultiplayerDuel.DuelInfo>();

		// Token: 0x04000F12 RID: 3858
		private List<MissionMultiplayerDuel.DuelInfo> _restartPreparationDuels = new List<MissionMultiplayerDuel.DuelInfo>();

		// Token: 0x04000F13 RID: 3859
		private readonly Queue<Team> _deactiveDuelTeams = new Queue<Team>();

		// Token: 0x04000F14 RID: 3860
		private List<KeyValuePair<MissionPeer, TroopType>> _peersAndSelections = new List<KeyValuePair<MissionPeer, TroopType>>();

		// Token: 0x04000F15 RID: 3861
		private VolumeBox[] _cachedSelectedVolumeBoxes;

		// Token: 0x04000F16 RID: 3862
		private KeyValuePair<int, TroopType>[] _cachedSelectedAreaFlags;

		// Token: 0x02000593 RID: 1427
		private class DuelInfo
		{
			// Token: 0x17000A81 RID: 2689
			// (get) Token: 0x06003E04 RID: 15876 RVA: 0x000F6028 File Offset: 0x000F4228
			public MissionPeer RequesterPeer
			{
				get
				{
					return this._challengers[0].MissionPeer;
				}
			}

			// Token: 0x17000A82 RID: 2690
			// (get) Token: 0x06003E05 RID: 15877 RVA: 0x000F603B File Offset: 0x000F423B
			public MissionPeer RequesteePeer
			{
				get
				{
					return this._challengers[1].MissionPeer;
				}
			}

			// Token: 0x17000A83 RID: 2691
			// (get) Token: 0x06003E06 RID: 15878 RVA: 0x000F604E File Offset: 0x000F424E
			// (set) Token: 0x06003E07 RID: 15879 RVA: 0x000F6056 File Offset: 0x000F4256
			public int DuelAreaIndex { get; private set; }

			// Token: 0x17000A84 RID: 2692
			// (get) Token: 0x06003E08 RID: 15880 RVA: 0x000F605F File Offset: 0x000F425F
			// (set) Token: 0x06003E09 RID: 15881 RVA: 0x000F6067 File Offset: 0x000F4267
			public TroopType DuelAreaTroopType { get; private set; }

			// Token: 0x17000A85 RID: 2693
			// (get) Token: 0x06003E0A RID: 15882 RVA: 0x000F6070 File Offset: 0x000F4270
			// (set) Token: 0x06003E0B RID: 15883 RVA: 0x000F6078 File Offset: 0x000F4278
			public MissionTime Timer { get; private set; }

			// Token: 0x17000A86 RID: 2694
			// (get) Token: 0x06003E0C RID: 15884 RVA: 0x000F6081 File Offset: 0x000F4281
			// (set) Token: 0x06003E0D RID: 15885 RVA: 0x000F6089 File Offset: 0x000F4289
			public Team DuelingTeam { get; private set; }

			// Token: 0x17000A87 RID: 2695
			// (get) Token: 0x06003E0E RID: 15886 RVA: 0x000F6092 File Offset: 0x000F4292
			// (set) Token: 0x06003E0F RID: 15887 RVA: 0x000F609A File Offset: 0x000F429A
			public bool Started { get; private set; }

			// Token: 0x17000A88 RID: 2696
			// (get) Token: 0x06003E10 RID: 15888 RVA: 0x000F60A3 File Offset: 0x000F42A3
			// (set) Token: 0x06003E11 RID: 15889 RVA: 0x000F60AB File Offset: 0x000F42AB
			public bool ChallengeEnded { get; private set; }

			// Token: 0x17000A89 RID: 2697
			// (get) Token: 0x06003E12 RID: 15890 RVA: 0x000F60B4 File Offset: 0x000F42B4
			public MissionPeer ChallengeWinnerPeer
			{
				get
				{
					if (this._winnerChallengerType != MissionMultiplayerDuel.DuelInfo.ChallengerType.None)
					{
						return this._challengers[(int)this._winnerChallengerType].MissionPeer;
					}
					return null;
				}
			}

			// Token: 0x17000A8A RID: 2698
			// (get) Token: 0x06003E13 RID: 15891 RVA: 0x000F60D7 File Offset: 0x000F42D7
			public MissionPeer ChallengeLoserPeer
			{
				get
				{
					if (this._winnerChallengerType != MissionMultiplayerDuel.DuelInfo.ChallengerType.None)
					{
						return this._challengers[(this._winnerChallengerType == MissionMultiplayerDuel.DuelInfo.ChallengerType.Requester) ? 1 : 0].MissionPeer;
					}
					return null;
				}
			}

			// Token: 0x06003E14 RID: 15892 RVA: 0x000F6100 File Offset: 0x000F4300
			public DuelInfo(MissionPeer requesterPeer, MissionPeer requesteePeer, KeyValuePair<int, TroopType> duelAreaPair)
			{
				this.DuelAreaIndex = duelAreaPair.Key;
				this.DuelAreaTroopType = duelAreaPair.Value;
				this._challengers = new MissionMultiplayerDuel.DuelInfo.Challenger[2];
				this._challengers[0] = new MissionMultiplayerDuel.DuelInfo.Challenger(requesterPeer);
				this._challengers[1] = new MissionMultiplayerDuel.DuelInfo.Challenger(requesteePeer);
				this.Timer = MissionTime.Now + MissionTime.Seconds(10.5f);
			}

			// Token: 0x06003E15 RID: 15893 RVA: 0x000F6180 File Offset: 0x000F4380
			private void DecideRoundWinner()
			{
				bool isConnectionActive = this._challengers[0].MissionPeer.Peer.Communicator.IsConnectionActive;
				bool isConnectionActive2 = this._challengers[1].MissionPeer.Peer.Communicator.IsConnectionActive;
				if (!this.Started)
				{
					if (isConnectionActive == isConnectionActive2)
					{
						this.ChallengeEnded = true;
					}
					else
					{
						this._winnerChallengerType = (isConnectionActive ? MissionMultiplayerDuel.DuelInfo.ChallengerType.Requester : MissionMultiplayerDuel.DuelInfo.ChallengerType.Requestee);
					}
				}
				else
				{
					Agent duelingAgent = this._challengers[0].DuelingAgent;
					Agent duelingAgent2 = this._challengers[1].DuelingAgent;
					if (duelingAgent.IsActive())
					{
						this._winnerChallengerType = MissionMultiplayerDuel.DuelInfo.ChallengerType.Requester;
					}
					else if (duelingAgent2.IsActive())
					{
						this._winnerChallengerType = MissionMultiplayerDuel.DuelInfo.ChallengerType.Requestee;
					}
					else
					{
						if (!isConnectionActive && !isConnectionActive2)
						{
							this.ChallengeEnded = true;
						}
						this._winnerChallengerType = MissionMultiplayerDuel.DuelInfo.ChallengerType.None;
					}
				}
				if (this._winnerChallengerType != MissionMultiplayerDuel.DuelInfo.ChallengerType.None)
				{
					this._challengers[(int)this._winnerChallengerType].IncreaseWinCount();
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new DuelRoundEnded(this._challengers[(int)this._winnerChallengerType].NetworkPeer));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					if (this._challengers[(int)this._winnerChallengerType].KillCountInDuel == MultiplayerOptions.OptionType.MinScoreToWinDuel.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) || !isConnectionActive || !isConnectionActive2)
					{
						this.ChallengeEnded = true;
					}
				}
			}

			// Token: 0x06003E16 RID: 15894 RVA: 0x000F62C4 File Offset: 0x000F44C4
			public void OnDuelPreparation(Team duelTeam)
			{
				if (!this.Started)
				{
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new DuelPreparationStartedForTheFirstTime(this._challengers[0].MissionPeer.GetNetworkPeer(), this._challengers[1].MissionPeer.GetNetworkPeer(), this.DuelAreaIndex));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
				this.Started = false;
				this.DuelingTeam = duelTeam;
				this._winnerChallengerType = MissionMultiplayerDuel.DuelInfo.ChallengerType.None;
				for (int i = 0; i < 2; i++)
				{
					this._challengers[i].OnDuelPreparation(this.DuelingTeam);
					this._challengers[i].MissionPeer.GetComponent<DuelMissionRepresentative>().OnDuelPreparation(this._challengers[0].MissionPeer, this._challengers[1].MissionPeer);
				}
				this.Timer = MissionTime.Now + MissionTime.Seconds(3f);
			}

			// Token: 0x06003E17 RID: 15895 RVA: 0x000F63B0 File Offset: 0x000F45B0
			public void OnDuelStarted()
			{
				this.Started = true;
				this.DuelingTeam.SetIsEnemyOf(this.DuelingTeam, true);
			}

			// Token: 0x06003E18 RID: 15896 RVA: 0x000F63CB File Offset: 0x000F45CB
			public void OnDuelEnding()
			{
				this.Timer = MissionTime.Now + MissionTime.Seconds(2f);
			}

			// Token: 0x06003E19 RID: 15897 RVA: 0x000F63E8 File Offset: 0x000F45E8
			public void OnDuelEnded()
			{
				if (this.Started)
				{
					this.DuelingTeam.SetIsEnemyOf(this.DuelingTeam, false);
				}
				this.DecideRoundWinner();
				for (int i = 0; i < 2; i++)
				{
					this._challengers[i].OnDuelEnded();
					Agent agent = this._challengers[i].DuelingAgent ?? this._challengers[i].MissionPeer.ControlledAgent;
					if (this.ChallengeEnded && agent != null && agent.IsActive())
					{
						agent.FadeOut(true, false);
					}
					this._challengers[i].MissionPeer.HasSpawnedAgentVisuals = true;
				}
				for (int j = 0; j < 2; j++)
				{
					if (this._challengers[j].MountAgent != null && this._challengers[j].MountAgent.IsActive() && (this.ChallengeEnded || this._challengers[j].MountAgent.RiderAgent == null))
					{
						this._challengers[j].MountAgent.FadeOut(true, false);
					}
				}
			}

			// Token: 0x06003E1A RID: 15898 RVA: 0x000F6500 File Offset: 0x000F4700
			public void OnAgentBuild(Agent agent)
			{
				for (int i = 0; i < 2; i++)
				{
					if (this._challengers[i].MissionPeer == agent.MissionPeer)
					{
						this._challengers[i].SetAgents(agent);
						return;
					}
				}
			}

			// Token: 0x06003E1B RID: 15899 RVA: 0x000F6548 File Offset: 0x000F4748
			public bool IsDuelStillValid(bool doNotCheckAgent = false)
			{
				for (int i = 0; i < 2; i++)
				{
					if (!this._challengers[i].MissionPeer.Peer.Communicator.IsConnectionActive || (!doNotCheckAgent && !this._challengers[i].MissionPeer.IsControlledAgentActive))
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x06003E1C RID: 15900 RVA: 0x000F65A4 File Offset: 0x000F47A4
			public bool IsPeerInThisDuel(MissionPeer peer)
			{
				for (int i = 0; i < 2; i++)
				{
					if (this._challengers[i].MissionPeer == peer)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06003E1D RID: 15901 RVA: 0x000F65D4 File Offset: 0x000F47D4
			public void UpdateDuelAreaIndex(KeyValuePair<int, TroopType> duelAreaPair)
			{
				this.DuelAreaIndex = duelAreaPair.Key;
				this.DuelAreaTroopType = duelAreaPair.Value;
			}

			// Token: 0x04001EB6 RID: 7862
			private const float DuelStartCountdown = 3f;

			// Token: 0x04001EB7 RID: 7863
			private readonly MissionMultiplayerDuel.DuelInfo.Challenger[] _challengers;

			// Token: 0x04001EB8 RID: 7864
			private MissionMultiplayerDuel.DuelInfo.ChallengerType _winnerChallengerType = MissionMultiplayerDuel.DuelInfo.ChallengerType.None;

			// Token: 0x020006C5 RID: 1733
			private enum ChallengerType
			{
				// Token: 0x04002378 RID: 9080
				None = -1,
				// Token: 0x04002379 RID: 9081
				Requester,
				// Token: 0x0400237A RID: 9082
				Requestee,
				// Token: 0x0400237B RID: 9083
				NumChallengerType
			}

			// Token: 0x020006C6 RID: 1734
			private struct Challenger
			{
				// Token: 0x17000B1C RID: 2844
				// (get) Token: 0x060042AA RID: 17066 RVA: 0x000FF70D File Offset: 0x000FD90D
				// (set) Token: 0x060042AB RID: 17067 RVA: 0x000FF715 File Offset: 0x000FD915
				public Agent DuelingAgent { get; private set; }

				// Token: 0x17000B1D RID: 2845
				// (get) Token: 0x060042AC RID: 17068 RVA: 0x000FF71E File Offset: 0x000FD91E
				// (set) Token: 0x060042AD RID: 17069 RVA: 0x000FF726 File Offset: 0x000FD926
				public Agent MountAgent { get; private set; }

				// Token: 0x17000B1E RID: 2846
				// (get) Token: 0x060042AE RID: 17070 RVA: 0x000FF72F File Offset: 0x000FD92F
				// (set) Token: 0x060042AF RID: 17071 RVA: 0x000FF737 File Offset: 0x000FD937
				public int KillCountInDuel { get; private set; }

				// Token: 0x060042B0 RID: 17072 RVA: 0x000FF740 File Offset: 0x000FD940
				public Challenger(MissionPeer missionPeer)
				{
					this.MissionPeer = missionPeer;
					MissionPeer missionPeer2 = this.MissionPeer;
					this.NetworkPeer = ((missionPeer2 != null) ? missionPeer2.GetNetworkPeer() : null);
					this.DuelingAgent = null;
					this.MountAgent = null;
					this.KillCountInDuel = 0;
				}

				// Token: 0x060042B1 RID: 17073 RVA: 0x000FF776 File Offset: 0x000FD976
				public void OnDuelPreparation(Team duelingTeam)
				{
					Agent controlledAgent = this.MissionPeer.ControlledAgent;
					if (controlledAgent != null)
					{
						controlledAgent.FadeOut(true, true);
					}
					this.MissionPeer.Team = duelingTeam;
					this.MissionPeer.HasSpawnedAgentVisuals = true;
				}

				// Token: 0x060042B2 RID: 17074 RVA: 0x000FF7A8 File Offset: 0x000FD9A8
				public void OnDuelEnded()
				{
					if (this.MissionPeer.Peer.Communicator.IsConnectionActive)
					{
						this.MissionPeer.Team = Mission.Current.AttackerTeam;
					}
				}

				// Token: 0x060042B3 RID: 17075 RVA: 0x000FF7D8 File Offset: 0x000FD9D8
				public void IncreaseWinCount()
				{
					int killCountInDuel = this.KillCountInDuel;
					this.KillCountInDuel = killCountInDuel + 1;
				}

				// Token: 0x060042B4 RID: 17076 RVA: 0x000FF7F5 File Offset: 0x000FD9F5
				public void SetAgents(Agent agent)
				{
					this.DuelingAgent = agent;
					this.MountAgent = this.DuelingAgent.MountAgent;
				}

				// Token: 0x0400237C RID: 9084
				public readonly MissionPeer MissionPeer;

				// Token: 0x0400237D RID: 9085
				public readonly NetworkCommunicator NetworkPeer;
			}
		}

		// Token: 0x02000594 RID: 1428
		// (Invoke) Token: 0x06003E1F RID: 15903
		public delegate void OnDuelEndedDelegate(MissionPeer winnerPeer, TroopType troopType);
	}
}
