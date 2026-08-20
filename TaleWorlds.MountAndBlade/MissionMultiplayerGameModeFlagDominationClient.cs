using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.MissionRepresentatives;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.MountAndBlade.Objects;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B4 RID: 692
	public class MissionMultiplayerGameModeFlagDominationClient : MissionMultiplayerGameModeBaseClient, ICommanderInfo, IMissionBehavior
	{
		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002723 RID: 10019 RVA: 0x00090DFE File Offset: 0x0008EFFE
		public override bool IsGameModeUsingGold
		{
			get
			{
				return this.GameType != MultiplayerGameType.Captain;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002724 RID: 10020 RVA: 0x00090E0C File Offset: 0x0008F00C
		public override bool IsGameModeTactical
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002725 RID: 10021 RVA: 0x00090E0F File Offset: 0x0008F00F
		public override bool IsGameModeUsingRoundCountdown
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002726 RID: 10022 RVA: 0x00090E12 File Offset: 0x0008F012
		public override MultiplayerGameType GameType
		{
			get
			{
				return this._currentGameType;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002727 RID: 10023 RVA: 0x00090E1A File Offset: 0x0008F01A
		public override bool IsGameModeUsingCasualGold
		{
			get
			{
				return false;
			}
		}

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06002728 RID: 10024 RVA: 0x00090E20 File Offset: 0x0008F020
		// (remove) Token: 0x06002729 RID: 10025 RVA: 0x00090E58 File Offset: 0x0008F058
		public event Action<NetworkCommunicator> OnBotsControlledChangedEvent;

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x0600272A RID: 10026 RVA: 0x00090E90 File Offset: 0x0008F090
		// (remove) Token: 0x0600272B RID: 10027 RVA: 0x00090EC8 File Offset: 0x0008F0C8
		public event Action<BattleSideEnum, float> OnTeamPowerChangedEvent;

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600272C RID: 10028 RVA: 0x00090F00 File Offset: 0x0008F100
		// (remove) Token: 0x0600272D RID: 10029 RVA: 0x00090F38 File Offset: 0x0008F138
		public event Action<BattleSideEnum, float> OnMoraleChangedEvent;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x0600272E RID: 10030 RVA: 0x00090F70 File Offset: 0x0008F170
		// (remove) Token: 0x0600272F RID: 10031 RVA: 0x00090FA8 File Offset: 0x0008F1A8
		public event Action OnFlagNumberChangedEvent;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x06002730 RID: 10032 RVA: 0x00090FE0 File Offset: 0x0008F1E0
		// (remove) Token: 0x06002731 RID: 10033 RVA: 0x00091018 File Offset: 0x0008F218
		public event Action<FlagCapturePoint, Team> OnCapturePointOwnerChangedEvent;

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x06002732 RID: 10034 RVA: 0x00091050 File Offset: 0x0008F250
		// (remove) Token: 0x06002733 RID: 10035 RVA: 0x00091088 File Offset: 0x0008F288
		public event Action<GoldGain> OnGoldGainEvent;

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x000910BD File Offset: 0x0008F2BD
		// (set) Token: 0x06002735 RID: 10037 RVA: 0x000910C5 File Offset: 0x0008F2C5
		public IEnumerable<FlagCapturePoint> AllCapturePoints { get; private set; }

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06002736 RID: 10038 RVA: 0x000910CE File Offset: 0x0008F2CE
		public bool AreMoralesIndependent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x000910D4 File Offset: 0x0008F2D4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._scoreboardComponent = Mission.Current.GetMissionBehavior<MissionScoreboardComponent>();
			if (MultiplayerOptions.OptionType.SingleSpawn.GetBoolValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions))
			{
				this._currentGameType = ((MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) > 0) ? MultiplayerGameType.Captain : MultiplayerGameType.Battle);
			}
			else
			{
				this._currentGameType = MultiplayerGameType.Skirmish;
			}
			this.ResetTeamPowers(1f);
			this._capturePointOwners = new Team[3];
			this.AllCapturePoints = Mission.Current.MissionObjects.FindAllWithType<FlagCapturePoint>();
			base.RoundComponent.OnPreparationEnded += this.OnPreparationEnded;
			base.MissionNetworkComponent.OnMyClientSynchronized += this.OnMyClientSynchronized;
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x00091179 File Offset: 0x0008F379
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			base.RoundComponent.OnPreparationEnded -= this.OnPreparationEnded;
			base.MissionNetworkComponent.OnMyClientSynchronized -= this.OnMyClientSynchronized;
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x000911AF File Offset: 0x0008F3AF
		private void OnMyClientSynchronized()
		{
			this._myRepresentative = GameNetwork.MyPeer.GetComponent<FlagDominationMissionRepresentative>();
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x000911C1 File Offset: 0x0008F3C1
		public override void AfterStart()
		{
			Mission.Current.SetMissionMode(MissionMode.Battle, true);
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x000911D0 File Offset: 0x0008F3D0
		protected override void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
			if (GameNetwork.IsClient)
			{
				registerer.RegisterBaseHandler<BotsControlledChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventBotsControlledChangeEvent));
				registerer.RegisterBaseHandler<FlagDominationMoraleChangeMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleMoraleChangedMessage));
				registerer.RegisterBaseHandler<SyncGoldsForSkirmish>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventUpdateGold));
				registerer.RegisterBaseHandler<FlagDominationFlagsRemovedMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleFlagsRemovedMessage));
				registerer.RegisterBaseHandler<FlagDominationCapturePointMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventPointCapturedMessage));
				registerer.RegisterBaseHandler<FormationWipedMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventFormationWipedMessage));
				registerer.RegisterBaseHandler<GoldGain>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventPersonalGoldGain));
			}
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x00091264 File Offset: 0x0008F464
		public void OnPreparationEnded()
		{
			this.AllCapturePoints = Mission.Current.MissionObjects.FindAllWithType<FlagCapturePoint>();
			Action onFlagNumberChangedEvent = this.OnFlagNumberChangedEvent;
			if (onFlagNumberChangedEvent != null)
			{
				onFlagNumberChangedEvent();
			}
			foreach (FlagCapturePoint arg in this.AllCapturePoints)
			{
				Action<FlagCapturePoint, Team> onCapturePointOwnerChangedEvent = this.OnCapturePointOwnerChangedEvent;
				if (onCapturePointOwnerChangedEvent != null)
				{
					onCapturePointOwnerChangedEvent(arg, null);
				}
			}
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x000912E4 File Offset: 0x0008F4E4
		public override SpectatorCameraTypes GetMissionCameraLockMode(bool lockedToMainPlayer)
		{
			SpectatorCameraTypes result = SpectatorCameraTypes.Invalid;
			MissionPeer missionPeer = GameNetwork.IsMyPeerReady ? GameNetwork.MyPeer.GetComponent<MissionPeer>() : null;
			if (!lockedToMainPlayer && missionPeer != null)
			{
				if (missionPeer.Team != base.Mission.SpectatorTeam)
				{
					if (this.GameType == MultiplayerGameType.Captain && base.IsRoundInProgress)
					{
						Formation controlledFormation = missionPeer.ControlledFormation;
						if (controlledFormation != null)
						{
							if (controlledFormation.HasUnitsWithCondition((Agent agent) => !agent.IsPlayerControlled && agent.IsActive()))
							{
								result = SpectatorCameraTypes.LockToPlayerFormation;
							}
						}
					}
				}
				else
				{
					result = SpectatorCameraTypes.Free;
				}
			}
			return result;
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x0009136C File Offset: 0x0008F56C
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (base.IsRoundInProgress && !affectedAgent.IsMount)
			{
				Team team = affectedAgent.Team;
				if (this.IsGameModeUsingGold)
				{
					this.UpdateTeamPowerBasedOnGold(team);
					return;
				}
				this.UpdateTeamPowerBasedOnTroopCount(team);
			}
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x000913A8 File Offset: 0x0008F5A8
		public override void OnClearScene()
		{
			this._informedAboutFlagRemoval = false;
			this.AllCapturePoints = Mission.Current.MissionObjects.FindAllWithType<FlagCapturePoint>();
			foreach (FlagCapturePoint flagCapturePoint in this.AllCapturePoints)
			{
				this._capturePointOwners[flagCapturePoint.FlagIndex] = null;
			}
			this.ResetTeamPowers(1f);
			if (this._bellSoundEvent != null)
			{
				this._remainingTimeForBellSoundToStop = float.MinValue;
				this._bellSoundEvent.Stop();
				this._bellSoundEvent = null;
			}
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x00091448 File Offset: 0x0008F648
		protected override int GetWarningTimer()
		{
			int result = 0;
			if (base.IsRoundInProgress)
			{
				float num = -1f;
				switch (this.GameType)
				{
				case MultiplayerGameType.Battle:
					num = 210f;
					break;
				case MultiplayerGameType.Captain:
					num = 180f;
					break;
				case MultiplayerGameType.Skirmish:
					num = 120f;
					break;
				default:
					Debug.FailedAssert("A flag domination mode cannot be " + this.GameType + ".", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\MissionNetworkLogics\\MultiplayerGameModeLogics\\ClientGameModeLogics\\MissionMultiplayerGameModeFlagDominationClient.cs", "GetWarningTimer", 207);
					break;
				}
				float num2 = (float)MultiplayerOptions.OptionType.RoundTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) - num;
				float num3 = num2 + 30f;
				if (base.RoundComponent.RemainingRoundTime <= num3 && base.RoundComponent.RemainingRoundTime > num2)
				{
					result = MathF.Ceiling(30f - (num3 - base.RoundComponent.RemainingRoundTime));
					if (!this._informedAboutFlagRemoval)
					{
						this._informedAboutFlagRemoval = true;
						base.NotificationsComponent.FlagsWillBeRemovedInXSeconds(30);
					}
				}
			}
			return result;
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x00091533 File Offset: 0x0008F733
		public Team GetFlagOwner(FlagCapturePoint flag)
		{
			return this._capturePointOwners[flag.FlagIndex];
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x00091544 File Offset: 0x0008F744
		private void HandleServerEventBotsControlledChangeEvent(GameNetworkMessage baseMessage)
		{
			BotsControlledChange botsControlledChange = (BotsControlledChange)baseMessage;
			MissionPeer component = botsControlledChange.Peer.GetComponent<MissionPeer>();
			this.OnBotsControlledChanged(component, botsControlledChange.AliveCount, botsControlledChange.TotalCount);
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x00091578 File Offset: 0x0008F778
		private void HandleMoraleChangedMessage(GameNetworkMessage baseMessage)
		{
			FlagDominationMoraleChangeMessage flagDominationMoraleChangeMessage = (FlagDominationMoraleChangeMessage)baseMessage;
			this.OnMoraleChanged(flagDominationMoraleChangeMessage.Morale);
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x00091598 File Offset: 0x0008F798
		private void HandleServerEventUpdateGold(GameNetworkMessage baseMessage)
		{
			SyncGoldsForSkirmish syncGoldsForSkirmish = (SyncGoldsForSkirmish)baseMessage;
			FlagDominationMissionRepresentative component = syncGoldsForSkirmish.VirtualPlayer.GetComponent<FlagDominationMissionRepresentative>();
			this.OnGoldAmountChangedForRepresentative(component, syncGoldsForSkirmish.GoldAmount);
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x000915C5 File Offset: 0x0008F7C5
		private void HandleFlagsRemovedMessage(GameNetworkMessage baseMessage)
		{
			this.OnNumberOfFlagsChanged();
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x000915D0 File Offset: 0x0008F7D0
		private void HandleServerEventPointCapturedMessage(GameNetworkMessage baseMessage)
		{
			FlagDominationCapturePointMessage flagDominationCapturePointMessage = (FlagDominationCapturePointMessage)baseMessage;
			foreach (FlagCapturePoint flagCapturePoint in this.AllCapturePoints)
			{
				if (flagCapturePoint.FlagIndex == flagDominationCapturePointMessage.FlagIndex)
				{
					this.OnCapturePointOwnerChanged(flagCapturePoint, Mission.MissionNetworkHelper.GetTeamFromTeamIndex(flagDominationCapturePointMessage.OwnerTeamIndex));
					break;
				}
			}
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x00091640 File Offset: 0x0008F840
		private void HandleServerEventFormationWipedMessage(GameNetworkMessage baseMessage)
		{
			MatrixFrame cameraFrame = Mission.Current.GetCameraFrame();
			Vec3 position = cameraFrame.origin + cameraFrame.rotation.u;
			MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/report/squad_wiped"), position);
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x00091680 File Offset: 0x0008F880
		private void HandleServerEventPersonalGoldGain(GameNetworkMessage baseMessage)
		{
			GoldGain obj = (GoldGain)baseMessage;
			Action<GoldGain> onGoldGainEvent = this.OnGoldGainEvent;
			if (onGoldGainEvent == null)
			{
				return;
			}
			onGoldGainEvent(obj);
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x000916A5 File Offset: 0x0008F8A5
		public void OnTeamPowerChanged(BattleSideEnum teamSide, float power)
		{
			Action<BattleSideEnum, float> onTeamPowerChangedEvent = this.OnTeamPowerChangedEvent;
			if (onTeamPowerChangedEvent == null)
			{
				return;
			}
			onTeamPowerChangedEvent(teamSide, power);
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x000916BC File Offset: 0x0008F8BC
		public void OnMoraleChanged(float morale)
		{
			for (int i = 0; i < 2; i++)
			{
				float num = (morale + 1f) / 2f;
				if (i == 0)
				{
					Action<BattleSideEnum, float> onMoraleChangedEvent = this.OnMoraleChangedEvent;
					if (onMoraleChangedEvent != null)
					{
						onMoraleChangedEvent(BattleSideEnum.Defender, 1f - num);
					}
				}
				else if (i == 1)
				{
					Action<BattleSideEnum, float> onMoraleChangedEvent2 = this.OnMoraleChangedEvent;
					if (onMoraleChangedEvent2 != null)
					{
						onMoraleChangedEvent2(BattleSideEnum.Attacker, num);
					}
				}
			}
			FlagDominationMissionRepresentative myRepresentative = this._myRepresentative;
			if (((myRepresentative != null) ? myRepresentative.MissionPeer.Team : null) != null && this._myRepresentative.MissionPeer.Team.Side != BattleSideEnum.None)
			{
				float num2 = MathF.Abs(morale);
				if (this._remainingTimeForBellSoundToStop < 0f)
				{
					if (num2 >= 0.6f && num2 < 1f)
					{
						this._remainingTimeForBellSoundToStop = float.MaxValue;
					}
					else
					{
						this._remainingTimeForBellSoundToStop = float.MinValue;
					}
					if (this._remainingTimeForBellSoundToStop > 0f)
					{
						BattleSideEnum side = this._myRepresentative.MissionPeer.Team.Side;
						if ((side == BattleSideEnum.Defender && morale >= 0.6f) || (side == BattleSideEnum.Attacker && morale <= -0.6f))
						{
							this._bellSoundEvent = SoundEvent.CreateEventFromString("event:/multiplayer/warning_bells_defender", base.Mission.Scene);
						}
						else
						{
							this._bellSoundEvent = SoundEvent.CreateEventFromString("event:/multiplayer/warning_bells_attacker", base.Mission.Scene);
						}
						MatrixFrame globalFrame = (from cp in this.AllCapturePoints
						where !cp.IsDeactivated
						select cp).GetRandomElementInefficiently<FlagCapturePoint>().GameEntity.GetGlobalFrame();
						this._bellSoundEvent.PlayInPosition(globalFrame.origin + globalFrame.rotation.u * 3f);
						return;
					}
				}
				else if (num2 >= 1f || num2 < 0.6f)
				{
					this._remainingTimeForBellSoundToStop = float.MinValue;
				}
			}
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x0009188C File Offset: 0x0008FA8C
		public override void OnGoldAmountChangedForRepresentative(MissionRepresentativeBase representative, int goldAmount)
		{
			if (representative != null)
			{
				MissionPeer component = representative.GetComponent<MissionPeer>();
				if (component != null)
				{
					representative.UpdateGold(goldAmount);
					this._scoreboardComponent.PlayerPropertiesChanged(component);
					if (this.IsGameModeUsingGold && base.IsRoundInProgress && component.Team != null && component.Team.Side != BattleSideEnum.None)
					{
						this.UpdateTeamPowerBasedOnGold(component.Team);
					}
				}
			}
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x000918EB File Offset: 0x0008FAEB
		public void OnNumberOfFlagsChanged()
		{
			Action onFlagNumberChangedEvent = this.OnFlagNumberChangedEvent;
			if (onFlagNumberChangedEvent == null)
			{
				return;
			}
			onFlagNumberChangedEvent();
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x000918FD File Offset: 0x0008FAFD
		public void OnBotsControlledChanged(MissionPeer missionPeer, int botAliveCount, int botTotalCount)
		{
			missionPeer.BotsUnderControlAlive = botAliveCount;
			missionPeer.BotsUnderControlTotal = botTotalCount;
			Action<NetworkCommunicator> onBotsControlledChangedEvent = this.OnBotsControlledChangedEvent;
			if (onBotsControlledChangedEvent == null)
			{
				return;
			}
			onBotsControlledChangedEvent(missionPeer.GetNetworkPeer());
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x00091924 File Offset: 0x0008FB24
		public void OnCapturePointOwnerChanged(FlagCapturePoint flagCapturePoint, Team ownerTeam)
		{
			this._capturePointOwners[flagCapturePoint.FlagIndex] = ownerTeam;
			Action<FlagCapturePoint, Team> onCapturePointOwnerChangedEvent = this.OnCapturePointOwnerChangedEvent;
			if (onCapturePointOwnerChangedEvent != null)
			{
				onCapturePointOwnerChangedEvent(flagCapturePoint, ownerTeam);
			}
			if (this._myRepresentative != null && this._myRepresentative.MissionPeer.Team != null)
			{
				MatrixFrame cameraFrame = Mission.Current.GetCameraFrame();
				Vec3 position = cameraFrame.origin + cameraFrame.rotation.u;
				if (this._myRepresentative.MissionPeer.Team == ownerTeam)
				{
					MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/report/flag_captured"), position);
					return;
				}
				MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/report/flag_lost"), position);
			}
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x000919C4 File Offset: 0x0008FBC4
		public void OnRequestForfeitSpawn()
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new RequestForfeitSpawn());
				GameNetwork.EndModuleEventAsClient();
				return;
			}
			Mission.Current.GetMissionBehavior<MissionMultiplayerFlagDomination>().ForfeitSpawning(GameNetwork.MyPeer);
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x000919F6 File Offset: 0x0008FBF6
		private void ResetTeamPowers(float value = 1f)
		{
			Action<BattleSideEnum, float> onTeamPowerChangedEvent = this.OnTeamPowerChangedEvent;
			if (onTeamPowerChangedEvent != null)
			{
				onTeamPowerChangedEvent(BattleSideEnum.Attacker, value);
			}
			Action<BattleSideEnum, float> onTeamPowerChangedEvent2 = this.OnTeamPowerChangedEvent;
			if (onTeamPowerChangedEvent2 == null)
			{
				return;
			}
			onTeamPowerChangedEvent2(BattleSideEnum.Defender, value);
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x00091A20 File Offset: 0x0008FC20
		private void UpdateTeamPowerBasedOnGold(Team team)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeers)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (((component != null) ? component.Team : null) != null && component.Team.Side == team.Side)
				{
					int gold = component.GetComponent<FlagDominationMissionRepresentative>().Gold;
					if (gold >= 100)
					{
						num2 += gold;
					}
					if (component.ControlledAgent != null && component.ControlledAgent.IsActive())
					{
						MultiplayerClassDivisions.MPHeroClass mpheroClassForCharacter = MultiplayerClassDivisions.GetMPHeroClassForCharacter(component.ControlledAgent.Character);
						num2 += ((this._currentGameType == MultiplayerGameType.Battle) ? mpheroClassForCharacter.TroopBattleCost : mpheroClassForCharacter.TroopCost);
					}
					num++;
				}
			}
			if (this._currentGameType == MultiplayerGameType.Battle)
			{
				num3 = 120;
			}
			else
			{
				num3 = 300;
			}
			num += ((team.Side == BattleSideEnum.Attacker) ? MultiplayerOptions.OptionType.NumberOfBotsTeam1.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) : MultiplayerOptions.OptionType.NumberOfBotsTeam2.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			using (List<Agent>.Enumerator enumerator2 = team.ActiveAgents.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.MissionPeer == null)
					{
						num2 += num3;
					}
				}
			}
			int num4 = num * num3;
			float num5 = (num4 == 0) ? 0f : ((float)num2 / (float)num4);
			num5 = MathF.Min(1f, num5);
			Action<BattleSideEnum, float> onTeamPowerChangedEvent = this.OnTeamPowerChangedEvent;
			if (onTeamPowerChangedEvent == null)
			{
				return;
			}
			onTeamPowerChangedEvent(team.Side, num5);
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x00091BB8 File Offset: 0x0008FDB8
		private void UpdateTeamPowerBasedOnTroopCount(Team team)
		{
			int count = team.ActiveAgents.Count;
			int num = count + team.QuerySystem.DeathCount;
			float arg = (float)count / (float)num;
			Action<BattleSideEnum, float> onTeamPowerChangedEvent = this.OnTeamPowerChangedEvent;
			if (onTeamPowerChangedEvent == null)
			{
				return;
			}
			onTeamPowerChangedEvent(team.Side, arg);
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x00091BFC File Offset: 0x0008FDFC
		public override List<CompassItemUpdateParams> GetCompassTargets()
		{
			List<CompassItemUpdateParams> list = new List<CompassItemUpdateParams>();
			if (!GameNetwork.IsMyPeerReady || !base.IsRoundInProgress)
			{
				return list;
			}
			MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
			if (component == null || component.Team == null || component.Team.Side == BattleSideEnum.None)
			{
				return list;
			}
			foreach (FlagCapturePoint flagCapturePoint in from cp in this.AllCapturePoints
			where !cp.IsDeactivated
			select cp)
			{
				int targetType = 17 + flagCapturePoint.FlagIndex;
				list.Add(new CompassItemUpdateParams(flagCapturePoint, (TargetIconType)targetType, flagCapturePoint.Position, flagCapturePoint.GetFlagColor(), flagCapturePoint.GetFlagColor2()));
			}
			bool flag = true;
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeers)
			{
				MissionPeer component2 = networkPeer.GetComponent<MissionPeer>();
				if (((component2 != null) ? component2.Team : null) != null && component2.Team.Side != BattleSideEnum.None)
				{
					bool flag2 = component2.ControlledFormation != null;
					if (!flag2)
					{
						flag = false;
					}
					if (flag || component2.Team == component.Team)
					{
						MultiplayerClassDivisions.MPHeroClass mpheroClassForPeer = MultiplayerClassDivisions.GetMPHeroClassForPeer(component2, false);
						if (flag2)
						{
							Formation controlledFormation = component2.ControlledFormation;
							if (controlledFormation.CountOfUnits != 0)
							{
								WorldPosition cachedMedianPosition = controlledFormation.CachedMedianPosition;
								Vec2 vec = controlledFormation.SmoothedAverageUnitPosition;
								if (!vec.IsValid)
								{
									vec = controlledFormation.CachedAveragePosition;
								}
								cachedMedianPosition.SetVec2(vec);
								Banner banner = null;
								bool isAttacker = false;
								bool isAlly = false;
								if (controlledFormation.Team != null)
								{
									if (controlledFormation.Banner == null)
									{
										controlledFormation.Banner = new Banner(controlledFormation.BannerCode, controlledFormation.Team.Color, controlledFormation.Team.Color2);
									}
									isAttacker = controlledFormation.Team.IsAttacker;
									isAlly = controlledFormation.Team.IsPlayerAlly;
									banner = controlledFormation.Banner;
								}
								TargetIconType targetType2 = (mpheroClassForPeer != null) ? mpheroClassForPeer.IconType : TargetIconType.None;
								list.Add(new CompassItemUpdateParams(controlledFormation, targetType2, cachedMedianPosition.GetNavMeshVec3(), banner, isAttacker, isAlly));
							}
						}
						else
						{
							Agent controlledAgent = component2.ControlledAgent;
							if (controlledAgent != null && controlledAgent.IsActive() && controlledAgent.Controller != AgentControllerType.Player)
							{
								Banner banner2 = new Banner(component2.Peer.BannerCode, component2.Team.Color, component2.Team.Color2);
								list.Add(new CompassItemUpdateParams(controlledAgent, mpheroClassForPeer.IconType, controlledAgent.Position, banner2, component2.Team.IsAttacker, component2.Team.IsPlayerAlly));
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x00091EF4 File Offset: 0x000900F4
		public override int GetGoldAmount()
		{
			if (this._myRepresentative != null)
			{
				return this._myRepresentative.Gold;
			}
			return 0;
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x00091F0C File Offset: 0x0009010C
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			if (this._remainingTimeForBellSoundToStop > 0f)
			{
				this._remainingTimeForBellSoundToStop -= dt;
			}
			if (this._bellSoundEvent != null && (this._remainingTimeForBellSoundToStop <= 0f || base.MissionLobbyComponent.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Playing))
			{
				this._remainingTimeForBellSoundToStop = float.MinValue;
				this._bellSoundEvent.Stop();
				this._bellSoundEvent = null;
			}
		}

		// Token: 0x04000EDA RID: 3802
		private const float MySideMoraleDropThreshold = 0.4f;

		// Token: 0x04000EDB RID: 3803
		private float _remainingTimeForBellSoundToStop = float.MinValue;

		// Token: 0x04000EDC RID: 3804
		private SoundEvent _bellSoundEvent;

		// Token: 0x04000EDD RID: 3805
		private FlagDominationMissionRepresentative _myRepresentative;

		// Token: 0x04000EDE RID: 3806
		private MissionScoreboardComponent _scoreboardComponent;

		// Token: 0x04000EDF RID: 3807
		private MultiplayerGameType _currentGameType;

		// Token: 0x04000EE0 RID: 3808
		private Team[] _capturePointOwners;

		// Token: 0x04000EE2 RID: 3810
		private bool _informedAboutFlagRemoval;
	}
}
