using System;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.MissionRepresentatives;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B6 RID: 694
	public class MissionMultiplayerTeamDeathmatchClient : MissionMultiplayerGameModeBaseClient
	{
		// Token: 0x14000060 RID: 96
		// (add) Token: 0x0600277B RID: 10107 RVA: 0x00092C50 File Offset: 0x00090E50
		// (remove) Token: 0x0600277C RID: 10108 RVA: 0x00092C88 File Offset: 0x00090E88
		public event Action<GoldGain> OnGoldGainEvent;

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x0600277D RID: 10109 RVA: 0x00092CBD File Offset: 0x00090EBD
		public override bool IsGameModeUsingGold
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x0600277E RID: 10110 RVA: 0x00092CC0 File Offset: 0x00090EC0
		public override bool IsGameModeTactical
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x0600277F RID: 10111 RVA: 0x00092CC3 File Offset: 0x00090EC3
		public override bool IsGameModeUsingRoundCountdown
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002780 RID: 10112 RVA: 0x00092CC6 File Offset: 0x00090EC6
		public override MultiplayerGameType GameType
		{
			get
			{
				return MultiplayerGameType.TeamDeathmatch;
			}
		}

		// Token: 0x06002781 RID: 10113 RVA: 0x00092CC9 File Offset: 0x00090EC9
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			base.MissionNetworkComponent.OnMyClientSynchronized += this.OnMyClientSynchronized;
			base.ScoreboardComponent.OnRoundPropertiesChanged += this.OnTeamScoresChanged;
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x00092CFF File Offset: 0x00090EFF
		public override void OnGoldAmountChangedForRepresentative(MissionRepresentativeBase representative, int goldAmount)
		{
			if (representative != null && base.MissionLobbyComponent.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.Ending)
			{
				representative.UpdateGold(goldAmount);
				base.ScoreboardComponent.PlayerPropertiesChanged(representative.MissionPeer);
			}
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x00092D2A File Offset: 0x00090F2A
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.Battle, true);
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x00092D39 File Offset: 0x00090F39
		protected override void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
			if (GameNetwork.IsClient)
			{
				registerer.RegisterBaseHandler<SyncGoldsForSkirmish>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventUpdateGold));
				registerer.RegisterBaseHandler<GoldGain>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventTDMGoldGain));
			}
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x00092D66 File Offset: 0x00090F66
		private void OnMyClientSynchronized()
		{
			this._myRepresentative = GameNetwork.MyPeer.GetComponent<TeamDeathmatchMissionRepresentative>();
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x00092D78 File Offset: 0x00090F78
		private void HandleServerEventUpdateGold(GameNetworkMessage baseMessage)
		{
			SyncGoldsForSkirmish syncGoldsForSkirmish = (SyncGoldsForSkirmish)baseMessage;
			MissionRepresentativeBase component = syncGoldsForSkirmish.VirtualPlayer.GetComponent<MissionRepresentativeBase>();
			this.OnGoldAmountChangedForRepresentative(component, syncGoldsForSkirmish.GoldAmount);
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x00092DA8 File Offset: 0x00090FA8
		private void HandleServerEventTDMGoldGain(GameNetworkMessage baseMessage)
		{
			GoldGain obj = (GoldGain)baseMessage;
			Action<GoldGain> onGoldGainEvent = this.OnGoldGainEvent;
			if (onGoldGainEvent == null)
			{
				return;
			}
			onGoldGainEvent(obj);
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x00092DCD File Offset: 0x00090FCD
		public override int GetGoldAmount()
		{
			return this._myRepresentative.Gold;
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x00092DDA File Offset: 0x00090FDA
		public override void OnRemoveBehavior()
		{
			base.MissionNetworkComponent.OnMyClientSynchronized -= this.OnMyClientSynchronized;
			base.ScoreboardComponent.OnRoundPropertiesChanged -= this.OnTeamScoresChanged;
			base.OnRemoveBehavior();
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x00092E10 File Offset: 0x00091010
		private void OnTeamScoresChanged()
		{
			if (!GameNetwork.IsDedicatedServer && !this._battleEndingNotificationGiven && this._myRepresentative.MissionPeer.Team != null && this._myRepresentative.MissionPeer.Team.Side != BattleSideEnum.None)
			{
				int intValue = MultiplayerOptions.OptionType.MinScoreToWinMatch.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
				float num = (float)(intValue - base.ScoreboardComponent.GetRoundScore(this._myRepresentative.MissionPeer.Team.Side)) / (float)intValue;
				float num2 = (float)(intValue - base.ScoreboardComponent.GetRoundScore(this._myRepresentative.MissionPeer.Team.Side.GetOppositeSide())) / (float)intValue;
				MatrixFrame cameraFrame = Mission.Current.GetCameraFrame();
				Vec3 position = cameraFrame.origin + cameraFrame.rotation.u;
				if (num <= 0.1f && num2 > 0.1f)
				{
					MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/report/battle_winning"), position);
					this._battleEndingNotificationGiven = true;
				}
				if (num2 <= 0.1f && num > 0.1f)
				{
					MBSoundEvent.PlaySound(SoundEvent.GetEventIdFromString("event:/alerts/report/battle_losing"), position);
					this._battleEndingNotificationGiven = true;
				}
			}
		}

		// Token: 0x04000EFD RID: 3837
		private const string BattleWinningSoundEventString = "event:/alerts/report/battle_winning";

		// Token: 0x04000EFE RID: 3838
		private const string BattleLosingSoundEventString = "event:/alerts/report/battle_losing";

		// Token: 0x04000EFF RID: 3839
		private const float BattleWinLoseAlertThreshold = 0.1f;

		// Token: 0x04000F01 RID: 3841
		private TeamDeathmatchMissionRepresentative _myRepresentative;

		// Token: 0x04000F02 RID: 3842
		private bool _battleEndingNotificationGiven;
	}
}
