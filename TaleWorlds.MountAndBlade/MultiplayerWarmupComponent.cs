using System;
using System.Collections.Generic;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002C6 RID: 710
	public class MultiplayerWarmupComponent : MissionNetwork
	{
		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060028FA RID: 10490 RVA: 0x0009BF57 File Offset: 0x0009A157
		public static float TotalWarmupDuration
		{
			get
			{
				return (float)MultiplayerOptions.OptionType.WarmupTimeLimitInSeconds.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			}
		}

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x060028FB RID: 10491 RVA: 0x0009BF64 File Offset: 0x0009A164
		// (remove) Token: 0x060028FC RID: 10492 RVA: 0x0009BF9C File Offset: 0x0009A19C
		public event Action OnWarmupEnding;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x060028FD RID: 10493 RVA: 0x0009BFD4 File Offset: 0x0009A1D4
		// (remove) Token: 0x060028FE RID: 10494 RVA: 0x0009C00C File Offset: 0x0009A20C
		public event Action OnWarmupEnded;

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060028FF RID: 10495 RVA: 0x0009C041 File Offset: 0x0009A241
		public bool IsInWarmup
		{
			get
			{
				return this.WarmupState != MultiplayerWarmupComponent.WarmupStates.Ended;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002900 RID: 10496 RVA: 0x0009C04F File Offset: 0x0009A24F
		// (set) Token: 0x06002901 RID: 10497 RVA: 0x0009C058 File Offset: 0x0009A258
		private MultiplayerWarmupComponent.WarmupStates WarmupState
		{
			get
			{
				return this._warmupState;
			}
			set
			{
				this._warmupState = value;
				if (GameNetwork.IsServer)
				{
					this._currentStateStartTime = MissionTime.Now;
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new WarmupStateChange(this._warmupState, this._currentStateStartTime.NumberOfTicks));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
			}
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0009C0A5 File Offset: 0x0009A2A5
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._gameMode = base.Mission.GetMissionBehavior<MissionMultiplayerGameModeBase>();
			this._timerComponent = base.Mission.GetMissionBehavior<MultiplayerTimerComponent>();
			this._lobbyComponent = base.Mission.GetMissionBehavior<MissionLobbyComponent>();
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x0009C0E0 File Offset: 0x0009A2E0
		public override void AfterStart()
		{
			base.AfterStart();
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x0009C0EF File Offset: 0x0009A2EF
		protected override void OnUdpNetworkHandlerClose()
		{
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x0009C0F8 File Offset: 0x0009A2F8
		private void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode mode)
		{
			GameNetwork.NetworkMessageHandlerRegisterer networkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegisterer(mode);
			if (GameNetwork.IsClient)
			{
				networkMessageHandlerRegisterer.Register<WarmupStateChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<WarmupStateChange>(this.HandleServerEventWarmupStateChange));
			}
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x0009C125 File Offset: 0x0009A325
		public bool CheckForWarmupProgressEnd()
		{
			return this._gameMode.CheckForWarmupEnd() || this._timerComponent.GetRemainingTime(false) <= 30f;
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x0009C14C File Offset: 0x0009A34C
		public override void OnPreDisplayMissionTick(float dt)
		{
			if (GameNetwork.IsServer && this._lobbyComponent.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Ending)
			{
				switch (this.WarmupState)
				{
				case MultiplayerWarmupComponent.WarmupStates.WaitingForPlayers:
					this.BeginWarmup();
					return;
				case MultiplayerWarmupComponent.WarmupStates.InProgress:
					if (this.CheckForWarmupProgressEnd())
					{
						this.EndWarmupProgress();
						return;
					}
					break;
				case MultiplayerWarmupComponent.WarmupStates.Ending:
					if (this._timerComponent.CheckIfTimerPassed())
					{
						this.EndWarmup();
						return;
					}
					break;
				case MultiplayerWarmupComponent.WarmupStates.Ended:
					if (this._timerComponent.CheckIfTimerPassed())
					{
						base.Mission.RemoveMissionBehavior(this);
						return;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
		private void BeginWarmup()
		{
			this.WarmupState = MultiplayerWarmupComponent.WarmupStates.InProgress;
			Mission.Current.ResetMission();
			this._gameMode.MultiplayerTeamSelectComponent.BalanceTeams();
			this._timerComponent.StartTimerAsServer(MultiplayerWarmupComponent.TotalWarmupDuration);
			this._gameMode.SpawnComponent.SpawningBehavior.Clear();
			SpawnComponent.SetWarmupSpawningBehavior();
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x0009C230 File Offset: 0x0009A430
		public void EndWarmupProgress()
		{
			this.WarmupState = MultiplayerWarmupComponent.WarmupStates.Ending;
			this._timerComponent.StartTimerAsServer(30f);
			Action onWarmupEnding = this.OnWarmupEnding;
			if (onWarmupEnding == null)
			{
				return;
			}
			onWarmupEnding();
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x0009C25C File Offset: 0x0009A45C
		private void EndWarmup()
		{
			this.WarmupState = MultiplayerWarmupComponent.WarmupStates.Ended;
			this._timerComponent.StartTimerAsServer(3f);
			Action onWarmupEnded = this.OnWarmupEnded;
			if (onWarmupEnded != null)
			{
				onWarmupEnded();
			}
			if (!GameNetwork.IsDedicatedServer)
			{
				this.PlayBattleStartingSound();
			}
			Mission.Current.ResetMission();
			this._gameMode.MultiplayerTeamSelectComponent.BalanceTeams();
			this._gameMode.SpawnComponent.SpawningBehavior.Clear();
			SpawnComponent.SetSpawningBehaviorForCurrentGameType(this._gameMode.GetMissionType());
			if (!this.CanMatchStartAfterWarmup())
			{
				this._lobbyComponent.SetStateEndingAsServer();
			}
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x0009C2F0 File Offset: 0x0009A4F0
		public bool CanMatchStartAfterWarmup()
		{
			bool[] array = new bool[2];
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeers)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (((component != null) ? component.Team : null) != null && component.Team.Side != BattleSideEnum.None)
				{
					array[(int)component.Team.Side] = true;
				}
				if (array[1] && array[0])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0009C384 File Offset: 0x0009A584
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			this.OnWarmupEnding = null;
			this.OnWarmupEnded = null;
			if (GameNetwork.IsServer && !this._gameMode.UseRoundController() && this._lobbyComponent.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Ending)
			{
				this._gameMode.SpawnComponent.SpawningBehavior.RequestStartSpawnSession();
			}
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x0009C3DC File Offset: 0x0009A5DC
		protected override void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			if (this.IsInWarmup && !networkPeer.IsServerPeer)
			{
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new WarmupStateChange(this._warmupState, this._currentStateStartTime.NumberOfTicks));
				GameNetwork.EndModuleEventAsServer();
			}
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x0009C414 File Offset: 0x0009A614
		private void HandleServerEventWarmupStateChange(WarmupStateChange message)
		{
			this.WarmupState = message.WarmupState;
			switch (this.WarmupState)
			{
			case MultiplayerWarmupComponent.WarmupStates.InProgress:
				this._timerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, MultiplayerWarmupComponent.TotalWarmupDuration);
				return;
			case MultiplayerWarmupComponent.WarmupStates.Ending:
			{
				this._timerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, 30f);
				Action onWarmupEnding = this.OnWarmupEnding;
				if (onWarmupEnding == null)
				{
					return;
				}
				onWarmupEnding();
				return;
			}
			case MultiplayerWarmupComponent.WarmupStates.Ended:
			{
				this._timerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, 3f);
				Action onWarmupEnded = this.OnWarmupEnded;
				if (onWarmupEnded != null)
				{
					onWarmupEnded();
				}
				this.PlayBattleStartingSound();
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x0009C4B4 File Offset: 0x0009A6B4
		private void PlayBattleStartingSound()
		{
			MatrixFrame cameraFrame = Mission.Current.GetCameraFrame();
			Vec3 position = cameraFrame.origin + cameraFrame.rotation.u;
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			if (((missionPeer != null) ? missionPeer.Team : null) != null)
			{
				string text = (missionPeer.Team.Side == BattleSideEnum.Attacker) ? MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) : MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
				MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/rally/" + text.ToLower()), position);
				return;
			}
			MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/rally/generic"), position);
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x0009C554 File Offset: 0x0009A754
		[CommandLineFunctionality.CommandLineArgumentFunction("end_warmup", "mp_host")]
		public static string CommandEndWarmup(List<string> strings)
		{
			if (Mission.Current == null)
			{
				return "end_warmup can only be called within a mission.";
			}
			if (!GameNetwork.IsServer)
			{
				return "end_warmup can only be called by the server.";
			}
			MultiplayerWarmupComponent missionBehavior = Mission.Current.GetMissionBehavior<MultiplayerWarmupComponent>();
			if (missionBehavior == null)
			{
				return "end_warmup can only be called when the game is in warmup.";
			}
			missionBehavior.EndWarmupProgress();
			return "Success";
		}

		// Token: 0x04000FBB RID: 4027
		public const int RespawnPeriodInWarmup = 3;

		// Token: 0x04000FBC RID: 4028
		public const int WarmupEndWaitTime = 30;

		// Token: 0x04000FBF RID: 4031
		private MissionMultiplayerGameModeBase _gameMode;

		// Token: 0x04000FC0 RID: 4032
		private MultiplayerTimerComponent _timerComponent;

		// Token: 0x04000FC1 RID: 4033
		private MissionLobbyComponent _lobbyComponent;

		// Token: 0x04000FC2 RID: 4034
		private MissionTime _currentStateStartTime;

		// Token: 0x04000FC3 RID: 4035
		private MultiplayerWarmupComponent.WarmupStates _warmupState;

		// Token: 0x020005B3 RID: 1459
		public enum WarmupStates
		{
			// Token: 0x04001F1B RID: 7963
			WaitingForPlayers,
			// Token: 0x04001F1C RID: 7964
			InProgress,
			// Token: 0x04001F1D RID: 7965
			Ending,
			// Token: 0x04001F1E RID: 7966
			Ended
		}
	}
}
