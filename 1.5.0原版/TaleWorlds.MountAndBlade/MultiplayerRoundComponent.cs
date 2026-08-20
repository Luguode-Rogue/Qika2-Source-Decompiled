using System;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002C0 RID: 704
	public class MultiplayerRoundComponent : MissionNetwork, IRoundComponent, IMissionBehavior
	{
		// Token: 0x14000067 RID: 103
		// (add) Token: 0x06002886 RID: 10374 RVA: 0x0009A2BC File Offset: 0x000984BC
		// (remove) Token: 0x06002887 RID: 10375 RVA: 0x0009A2F4 File Offset: 0x000984F4
		public event Action OnRoundStarted;

		// Token: 0x14000068 RID: 104
		// (add) Token: 0x06002888 RID: 10376 RVA: 0x0009A32C File Offset: 0x0009852C
		// (remove) Token: 0x06002889 RID: 10377 RVA: 0x0009A364 File Offset: 0x00098564
		public event Action OnPreparationEnded;

		// Token: 0x14000069 RID: 105
		// (add) Token: 0x0600288A RID: 10378 RVA: 0x0009A39C File Offset: 0x0009859C
		// (remove) Token: 0x0600288B RID: 10379 RVA: 0x0009A3D4 File Offset: 0x000985D4
		public event Action OnPreRoundEnding;

		// Token: 0x1400006A RID: 106
		// (add) Token: 0x0600288C RID: 10380 RVA: 0x0009A40C File Offset: 0x0009860C
		// (remove) Token: 0x0600288D RID: 10381 RVA: 0x0009A444 File Offset: 0x00098644
		public event Action OnRoundEnding;

		// Token: 0x1400006B RID: 107
		// (add) Token: 0x0600288E RID: 10382 RVA: 0x0009A47C File Offset: 0x0009867C
		// (remove) Token: 0x0600288F RID: 10383 RVA: 0x0009A4B4 File Offset: 0x000986B4
		public event Action OnPostRoundEnded;

		// Token: 0x1400006C RID: 108
		// (add) Token: 0x06002890 RID: 10384 RVA: 0x0009A4EC File Offset: 0x000986EC
		// (remove) Token: 0x06002891 RID: 10385 RVA: 0x0009A524 File Offset: 0x00098724
		public event Action OnCurrentRoundStateChanged;

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002892 RID: 10386 RVA: 0x0009A559 File Offset: 0x00098759
		public float RemainingRoundTime
		{
			get
			{
				return this._gameModeClient.TimerComponent.GetRemainingTime(true);
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x0009A56C File Offset: 0x0009876C
		// (set) Token: 0x06002894 RID: 10388 RVA: 0x0009A574 File Offset: 0x00098774
		public float LastRoundEndRemainingTime { get; private set; }

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x0009A57D File Offset: 0x0009877D
		// (set) Token: 0x06002896 RID: 10390 RVA: 0x0009A585 File Offset: 0x00098785
		public MultiplayerRoundState CurrentRoundState { get; private set; }

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002897 RID: 10391 RVA: 0x0009A58E File Offset: 0x0009878E
		// (set) Token: 0x06002898 RID: 10392 RVA: 0x0009A596 File Offset: 0x00098796
		public int RoundCount { get; private set; }

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002899 RID: 10393 RVA: 0x0009A59F File Offset: 0x0009879F
		// (set) Token: 0x0600289A RID: 10394 RVA: 0x0009A5A7 File Offset: 0x000987A7
		public BattleSideEnum RoundWinner { get; private set; }

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x0600289B RID: 10395 RVA: 0x0009A5B0 File Offset: 0x000987B0
		// (set) Token: 0x0600289C RID: 10396 RVA: 0x0009A5B8 File Offset: 0x000987B8
		public RoundEndReason RoundEndReason { get; private set; }

		// Token: 0x0600289D RID: 10397 RVA: 0x0009A5C1 File Offset: 0x000987C1
		public override void AfterStart()
		{
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
			this._gameModeClient = Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBaseClient>();
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x0009A5DA File Offset: 0x000987DA
		protected override void OnUdpNetworkHandlerClose()
		{
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x0009A5E4 File Offset: 0x000987E4
		private void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode mode)
		{
			GameNetwork.NetworkMessageHandlerRegisterer networkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegisterer(mode);
			if (GameNetwork.IsClient)
			{
				networkMessageHandlerRegisterer.Register<RoundStateChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<RoundStateChange>(this.HandleServerEventChangeRoundState));
				networkMessageHandlerRegisterer.Register<RoundCountChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<RoundCountChange>(this.HandleServerEventRoundCountChange));
				networkMessageHandlerRegisterer.Register<RoundWinnerChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<RoundWinnerChange>(this.HandleServerEventRoundWinnerChange));
				networkMessageHandlerRegisterer.Register<RoundEndReasonChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<RoundEndReasonChange>(this.HandleServerEventRoundEndReasonChange));
			}
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x0009A648 File Offset: 0x00098848
		private void HandleServerEventChangeRoundState(RoundStateChange message)
		{
			if (this.CurrentRoundState == MultiplayerRoundState.InProgress)
			{
				this.LastRoundEndRemainingTime = (float)message.RemainingTimeOnPreviousState;
			}
			this.CurrentRoundState = message.RoundState;
			switch (this.CurrentRoundState)
			{
			case MultiplayerRoundState.Preparation:
				this._gameModeClient.TimerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, (float)MultiplayerOptions.OptionType.RoundPreparationTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
				if (this.OnRoundStarted != null)
				{
					this.OnRoundStarted();
				}
				break;
			case MultiplayerRoundState.InProgress:
				this._gameModeClient.TimerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, (float)MultiplayerOptions.OptionType.RoundTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
				if (this.OnPreparationEnded != null)
				{
					this.OnPreparationEnded();
				}
				break;
			case MultiplayerRoundState.Ending:
				this._gameModeClient.TimerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, 3f);
				if (this.OnPreRoundEnding != null)
				{
					this.OnPreRoundEnding();
				}
				if (this.OnRoundEnding != null)
				{
					this.OnRoundEnding();
				}
				break;
			case MultiplayerRoundState.Ended:
				this._gameModeClient.TimerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, 5f);
				if (this.OnPostRoundEnded != null)
				{
					this.OnPostRoundEnded();
				}
				break;
			case MultiplayerRoundState.MatchEnded:
				this._gameModeClient.TimerComponent.StartTimerAsClient(message.StateStartTimeInSeconds, 5f);
				break;
			}
			Action onCurrentRoundStateChanged = this.OnCurrentRoundStateChanged;
			if (onCurrentRoundStateChanged == null)
			{
				return;
			}
			onCurrentRoundStateChanged();
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x0009A7B1 File Offset: 0x000989B1
		private void HandleServerEventRoundCountChange(RoundCountChange message)
		{
			this.RoundCount = message.RoundCount;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x0009A7BF File Offset: 0x000989BF
		private void HandleServerEventRoundWinnerChange(RoundWinnerChange message)
		{
			this.RoundWinner = message.RoundWinner;
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x0009A7CD File Offset: 0x000989CD
		private void HandleServerEventRoundEndReasonChange(RoundEndReasonChange message)
		{
			this.RoundEndReason = message.RoundEndReason;
		}

		// Token: 0x04000F82 RID: 3970
		public const int RoundEndDelayTime = 3;

		// Token: 0x04000F83 RID: 3971
		public const int RoundEndWaitTime = 8;

		// Token: 0x04000F84 RID: 3972
		public const int MatchEndWaitTime = 5;

		// Token: 0x04000F85 RID: 3973
		public const int WarmupEndWaitTime = 30;

		// Token: 0x04000F8C RID: 3980
		private MissionMultiplayerGameModeBaseClient _gameModeClient;
	}
}
