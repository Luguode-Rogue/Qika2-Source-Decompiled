using System;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002C3 RID: 707
	public class MultiplayerRoundController : MissionNetwork, IRoundComponent, IMissionBehavior
	{
		// Token: 0x1400006D RID: 109
		// (add) Token: 0x060028A5 RID: 10405 RVA: 0x0009A7E4 File Offset: 0x000989E4
		// (remove) Token: 0x060028A6 RID: 10406 RVA: 0x0009A81C File Offset: 0x00098A1C
		public event Action OnRoundStarted;

		// Token: 0x1400006E RID: 110
		// (add) Token: 0x060028A7 RID: 10407 RVA: 0x0009A854 File Offset: 0x00098A54
		// (remove) Token: 0x060028A8 RID: 10408 RVA: 0x0009A88C File Offset: 0x00098A8C
		public event Action OnPreparationEnded;

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x060028A9 RID: 10409 RVA: 0x0009A8C4 File Offset: 0x00098AC4
		// (remove) Token: 0x060028AA RID: 10410 RVA: 0x0009A8FC File Offset: 0x00098AFC
		public event Action OnPreRoundEnding;

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x060028AB RID: 10411 RVA: 0x0009A934 File Offset: 0x00098B34
		// (remove) Token: 0x060028AC RID: 10412 RVA: 0x0009A96C File Offset: 0x00098B6C
		public event Action OnRoundEnding;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x060028AD RID: 10413 RVA: 0x0009A9A4 File Offset: 0x00098BA4
		// (remove) Token: 0x060028AE RID: 10414 RVA: 0x0009A9DC File Offset: 0x00098BDC
		public event Action OnPostRoundEnded;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x060028AF RID: 10415 RVA: 0x0009AA14 File Offset: 0x00098C14
		// (remove) Token: 0x060028B0 RID: 10416 RVA: 0x0009AA4C File Offset: 0x00098C4C
		public event Action OnCurrentRoundStateChanged;

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x0009AA81 File Offset: 0x00098C81
		// (set) Token: 0x060028B2 RID: 10418 RVA: 0x0009AA89 File Offset: 0x00098C89
		public int RoundCount
		{
			get
			{
				return this._roundCount;
			}
			set
			{
				if (this._roundCount != value)
				{
					this._roundCount = value;
					if (GameNetwork.IsServer)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new RoundCountChange(this._roundCount));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
				}
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x060028B3 RID: 10419 RVA: 0x0009AABE File Offset: 0x00098CBE
		// (set) Token: 0x060028B4 RID: 10420 RVA: 0x0009AAC6 File Offset: 0x00098CC6
		public BattleSideEnum RoundWinner
		{
			get
			{
				return this._roundWinner;
			}
			set
			{
				if (this._roundWinner != value)
				{
					this._roundWinner = value;
					if (GameNetwork.IsServer)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new RoundWinnerChange(value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
				}
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060028B5 RID: 10421 RVA: 0x0009AAF6 File Offset: 0x00098CF6
		// (set) Token: 0x060028B6 RID: 10422 RVA: 0x0009AAFE File Offset: 0x00098CFE
		public RoundEndReason RoundEndReason
		{
			get
			{
				return this._roundEndReason;
			}
			set
			{
				if (this._roundEndReason != value)
				{
					this._roundEndReason = value;
					if (GameNetwork.IsServer)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new RoundEndReasonChange(value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
				}
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060028B7 RID: 10423 RVA: 0x0009AB2E File Offset: 0x00098D2E
		// (set) Token: 0x060028B8 RID: 10424 RVA: 0x0009AB36 File Offset: 0x00098D36
		public bool IsMatchEnding { get; private set; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x0009AB3F File Offset: 0x00098D3F
		// (set) Token: 0x060028BA RID: 10426 RVA: 0x0009AB47 File Offset: 0x00098D47
		public float LastRoundEndRemainingTime { get; private set; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060028BB RID: 10427 RVA: 0x0009AB50 File Offset: 0x00098D50
		public float RemainingRoundTime
		{
			get
			{
				return this._gameModeServer.TimerComponent.GetRemainingTime(false);
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x060028BC RID: 10428 RVA: 0x0009AB63 File Offset: 0x00098D63
		// (set) Token: 0x060028BD RID: 10429 RVA: 0x0009AB6B File Offset: 0x00098D6B
		public MultiplayerRoundState CurrentRoundState { get; private set; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x060028BE RID: 10430 RVA: 0x0009AB74 File Offset: 0x00098D74
		public bool IsRoundInProgress
		{
			get
			{
				return this.CurrentRoundState == MultiplayerRoundState.InProgress;
			}
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x0009AB7F File Offset: 0x00098D7F
		public void EnableEquipmentUpdate()
		{
			this._equipmentUpdateDisabled = false;
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x0009AB88 File Offset: 0x00098D88
		public override void AfterStart()
		{
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
			if (GameNetwork.IsServerOrRecorder)
			{
				this._gameModeServer = Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBase>();
			}
			this._missionLobbyComponent = Mission.Current.GetMissionBehavior<MissionLobbyComponent>();
			this._roundCount = 0;
			this._gameModeServer.TimerComponent.StartTimerAsServer(8f);
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x0009ABE0 File Offset: 0x00098DE0
		private void EndRound()
		{
			if (this.OnPreRoundEnding != null)
			{
				this.OnPreRoundEnding();
			}
			this.ChangeRoundState(MultiplayerRoundState.Ending);
			this._gameModeServer.TimerComponent.StartTimerAsServer(3f);
			this._roundTimeOver = false;
			if (this.OnRoundEnding != null)
			{
				this.OnRoundEnding();
			}
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x0009AC36 File Offset: 0x00098E36
		private bool CheckPostEndRound()
		{
			return this._gameModeServer.TimerComponent.CheckIfTimerPassed();
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x0009AC48 File Offset: 0x00098E48
		private bool CheckPostMatchEnd()
		{
			return this._gameModeServer.TimerComponent.CheckIfTimerPassed();
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x0009AC5C File Offset: 0x00098E5C
		private void PostRoundEnd()
		{
			this._gameModeServer.TimerComponent.StartTimerAsServer(5f);
			this.ChangeRoundState(MultiplayerRoundState.Ended);
			if (this._roundCount == MultiplayerOptions.OptionType.RoundTotal.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) || this.CheckForMatchEndEarly() || !this.HasEnoughCharactersOnBothSides())
			{
				this.IsMatchEnding = true;
			}
			if (this.OnPostRoundEnded != null)
			{
				this.OnPostRoundEnded();
			}
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x0009ACBF File Offset: 0x00098EBF
		private void PostMatchEnd()
		{
			this._gameModeServer.TimerComponent.StartTimerAsServer(5f);
			this.ChangeRoundState(MultiplayerRoundState.MatchEnded);
			this._missionLobbyComponent.SetStateEndingAsServer();
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x0009ACE8 File Offset: 0x00098EE8
		public override void OnRemoveBehavior()
		{
			GameNetwork.RemoveNetworkHandler(this);
			base.OnRemoveBehavior();
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x0009ACF8 File Offset: 0x00098EF8
		private void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode mode)
		{
			GameNetwork.NetworkMessageHandlerRegisterer networkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegisterer(mode);
			if (!GameNetwork.IsClient && GameNetwork.IsServer)
			{
				networkMessageHandlerRegisterer.Register<CultureVoteClient>(new GameNetworkMessage.ClientMessageHandlerDelegate<CultureVoteClient>(this.HandleClientEventCultureSelect));
			}
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x0009AD2C File Offset: 0x00098F2C
		protected override void OnUdpNetworkHandlerClose()
		{
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x0009AD38 File Offset: 0x00098F38
		public override void OnPreDisplayMissionTick(float dt)
		{
			if (GameNetwork.IsServer)
			{
				if (this._missionLobbyComponent.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.WaitingFirstPlayers)
				{
					if (!this.IsMatchEnding && this._missionLobbyComponent.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Ending && (this.CurrentRoundState == MultiplayerRoundState.WaitingForPlayers || this.CurrentRoundState == MultiplayerRoundState.Ended))
					{
						if (this.CheckForNewRound())
						{
							this.BeginNewRound();
							return;
						}
						if (this.IsMatchEnding)
						{
							this.PostMatchEnd();
							return;
						}
					}
					else if (this.CurrentRoundState == MultiplayerRoundState.Preparation)
					{
						if (this.CheckForPreparationEnd())
						{
							this.EndPreparation();
							this.StartSpawning(this._equipmentUpdateDisabled);
							return;
						}
					}
					else if (this.CurrentRoundState == MultiplayerRoundState.InProgress)
					{
						if (this.CheckForRoundEnd())
						{
							this.EndRound();
							return;
						}
					}
					else if (this.CurrentRoundState == MultiplayerRoundState.Ending)
					{
						if (this.CheckPostEndRound())
						{
							this.PostRoundEnd();
							return;
						}
					}
					else if (this.CurrentRoundState == MultiplayerRoundState.Ended && this.IsMatchEnding && this.CheckPostMatchEnd())
					{
						this.PostMatchEnd();
						return;
					}
				}
			}
			else
			{
				this._gameModeServer.TimerComponent.CheckIfTimerPassed();
			}
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x0009AE2C File Offset: 0x0009902C
		private void ChangeRoundState(MultiplayerRoundState newRoundState)
		{
			if (this.CurrentRoundState != newRoundState)
			{
				if (this.CurrentRoundState == MultiplayerRoundState.InProgress)
				{
					this.LastRoundEndRemainingTime = this.RemainingRoundTime;
				}
				this.CurrentRoundState = newRoundState;
				this._currentRoundStateStartTime = MissionTime.Now;
				Action onCurrentRoundStateChanged = this.OnCurrentRoundStateChanged;
				if (onCurrentRoundStateChanged != null)
				{
					onCurrentRoundStateChanged();
				}
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new RoundStateChange(newRoundState, this._currentRoundStateStartTime.NumberOfTicks, MathF.Ceiling(this.LastRoundEndRemainingTime)));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x0009AEA7 File Offset: 0x000990A7
		protected override void HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x0009AEA9 File Offset: 0x000990A9
		public bool HandleClientEventCultureSelect(NetworkCommunicator peer, CultureVoteClient message)
		{
			peer.GetComponent<MissionPeer>().HandleVoteChange(message.VotedType, message.VotedCulture);
			return true;
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x0009AEC4 File Offset: 0x000990C4
		private bool CheckForRoundEnd()
		{
			if (!this._roundTimeOver)
			{
				this._roundTimeOver = this._gameModeServer.TimerComponent.CheckIfTimerPassed();
			}
			return (!this._gameModeServer.CheckIfOvertime() && this._roundTimeOver) || this._gameModeServer.CheckForRoundEnd();
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x0009AF14 File Offset: 0x00099114
		private bool CheckForNewRound()
		{
			if (this.CurrentRoundState != MultiplayerRoundState.WaitingForPlayers && !this._gameModeServer.TimerComponent.CheckIfTimerPassed())
			{
				return false;
			}
			int[] array = new int[2];
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
			{
				MissionPeer component = networkCommunicator.GetComponent<MissionPeer>();
				if (networkCommunicator.IsSynchronized && ((component != null) ? component.Team : null) != null && component.Team.Side != BattleSideEnum.None)
				{
					array[(int)component.Team.Side]++;
				}
			}
			if (array.Sum() < MultiplayerOptions.OptionType.MinNumberOfPlayersForMatchStart.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) && this.RoundCount == 0)
			{
				this.IsMatchEnding = true;
				return false;
			}
			return true;
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x0009AFEC File Offset: 0x000991EC
		private bool HasEnoughCharactersOnBothSides()
		{
			bool flag;
			if (MultiplayerOptions.OptionType.NumberOfBotsTeam1.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) <= 0)
			{
				flag = (GameNetwork.NetworkPeers.Count((NetworkCommunicator q) => q.GetComponent<MissionPeer>() != null && q.GetComponent<MissionPeer>().Team == Mission.Current.AttackerTeam) > 0);
			}
			else
			{
				flag = true;
			}
			bool flag2;
			if (MultiplayerOptions.OptionType.NumberOfBotsTeam2.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) <= 0)
			{
				flag2 = (GameNetwork.NetworkPeers.Count((NetworkCommunicator q) => q.GetComponent<MissionPeer>() != null && q.GetComponent<MissionPeer>().Team == Mission.Current.DefenderTeam) > 0);
			}
			else
			{
				flag2 = true;
			}
			bool flag3 = flag2;
			return flag && flag3;
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x0009B070 File Offset: 0x00099270
		private void BeginNewRound()
		{
			if (this.CurrentRoundState == MultiplayerRoundState.WaitingForPlayers)
			{
				this._gameModeServer.ClearPeerCounts();
			}
			this.ChangeRoundState(MultiplayerRoundState.Preparation);
			int roundCount = this.RoundCount;
			this.RoundCount = roundCount + 1;
			Mission.Current.ResetMission();
			this._gameModeServer.MultiplayerTeamSelectComponent.BalanceTeams();
			this._gameModeServer.TimerComponent.StartTimerAsServer((float)MultiplayerOptions.OptionType.RoundPreparationTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			Action onRoundStarted = this.OnRoundStarted;
			if (onRoundStarted != null)
			{
				onRoundStarted();
			}
			this._gameModeServer.SpawnComponent.ToggleUpdatingSpawnEquipment(true);
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x0009B0FC File Offset: 0x000992FC
		private bool CheckForPreparationEnd()
		{
			return this.CurrentRoundState == MultiplayerRoundState.Preparation && this._gameModeServer.TimerComponent.CheckIfTimerPassed();
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x0009B119 File Offset: 0x00099319
		private void EndPreparation()
		{
			if (this.OnPreparationEnded != null)
			{
				this.OnPreparationEnded();
			}
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0009B12E File Offset: 0x0009932E
		private void StartSpawning(bool disableEquipmentUpdate = true)
		{
			this._gameModeServer.TimerComponent.StartTimerAsServer((float)MultiplayerOptions.OptionType.RoundTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			if (disableEquipmentUpdate)
			{
				this._gameModeServer.SpawnComponent.ToggleUpdatingSpawnEquipment(false);
			}
			this.ChangeRoundState(MultiplayerRoundState.InProgress);
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x0009B164 File Offset: 0x00099364
		private bool CheckForMatchEndEarly()
		{
			bool result = false;
			MissionScoreboardComponent missionBehavior = Mission.Current.GetMissionBehavior<MissionScoreboardComponent>();
			if (missionBehavior != null)
			{
				for (int i = 0; i < 2; i++)
				{
					if (missionBehavior.GetRoundScore((BattleSideEnum)i) > MultiplayerOptions.OptionType.RoundTotal.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) / 2)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x0009B1A8 File Offset: 0x000993A8
		protected override void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			if (!networkPeer.IsServerPeer)
			{
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new RoundStateChange(this.CurrentRoundState, this._currentRoundStateStartTime.NumberOfTicks, MathF.Ceiling(this.LastRoundEndRemainingTime)));
				GameNetwork.EndModuleEventAsServer();
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new RoundWinnerChange(this.RoundWinner));
				GameNetwork.EndModuleEventAsServer();
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new RoundCountChange(this.RoundCount));
				GameNetwork.EndModuleEventAsServer();
			}
		}

		// Token: 0x04000FA5 RID: 4005
		private MissionMultiplayerGameModeBase _gameModeServer;

		// Token: 0x04000FA6 RID: 4006
		private int _roundCount;

		// Token: 0x04000FA7 RID: 4007
		private BattleSideEnum _roundWinner;

		// Token: 0x04000FA8 RID: 4008
		private RoundEndReason _roundEndReason;

		// Token: 0x04000FA9 RID: 4009
		private MissionLobbyComponent _missionLobbyComponent;

		// Token: 0x04000FAB RID: 4011
		private bool _roundTimeOver;

		// Token: 0x04000FAD RID: 4013
		private MissionTime _currentRoundStateStartTime;

		// Token: 0x04000FAF RID: 4015
		private bool _equipmentUpdateDisabled = true;
	}
}
