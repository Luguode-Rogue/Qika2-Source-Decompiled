using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B2 RID: 690
	public abstract class MissionMultiplayerGameModeBaseClient : MissionNetwork, ICameraModeLogic
	{
		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x000909FB File Offset: 0x0008EBFB
		// (set) Token: 0x060026EF RID: 9967 RVA: 0x00090A03 File Offset: 0x0008EC03
		public MissionLobbyComponent MissionLobbyComponent { get; private set; }

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x060026F0 RID: 9968 RVA: 0x00090A0C File Offset: 0x0008EC0C
		// (set) Token: 0x060026F1 RID: 9969 RVA: 0x00090A14 File Offset: 0x0008EC14
		public MissionNetworkComponent MissionNetworkComponent { get; private set; }

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x060026F2 RID: 9970 RVA: 0x00090A1D File Offset: 0x0008EC1D
		// (set) Token: 0x060026F3 RID: 9971 RVA: 0x00090A25 File Offset: 0x0008EC25
		public MissionScoreboardComponent ScoreboardComponent { get; private set; }

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x060026F4 RID: 9972 RVA: 0x00090A2E File Offset: 0x0008EC2E
		// (set) Token: 0x060026F5 RID: 9973 RVA: 0x00090A36 File Offset: 0x0008EC36
		public MultiplayerGameNotificationsComponent NotificationsComponent { get; private set; }

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x00090A3F File Offset: 0x0008EC3F
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x00090A47 File Offset: 0x0008EC47
		public MultiplayerWarmupComponent WarmupComponent { get; private set; }

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x00090A50 File Offset: 0x0008EC50
		// (set) Token: 0x060026F9 RID: 9977 RVA: 0x00090A58 File Offset: 0x0008EC58
		public IRoundComponent RoundComponent { get; private set; }

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x00090A61 File Offset: 0x0008EC61
		// (set) Token: 0x060026FB RID: 9979 RVA: 0x00090A69 File Offset: 0x0008EC69
		public MultiplayerTimerComponent TimerComponent { get; private set; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x060026FC RID: 9980
		public abstract bool IsGameModeUsingGold { get; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060026FD RID: 9981
		public abstract bool IsGameModeTactical { get; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x00090A72 File Offset: 0x0008EC72
		public virtual bool IsGameModeUsingCasualGold
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x060026FF RID: 9983
		public abstract bool IsGameModeUsingRoundCountdown { get; }

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06002700 RID: 9984 RVA: 0x00090A75 File Offset: 0x0008EC75
		public virtual bool IsGameModeUsingAllowCultureChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x00090A78 File Offset: 0x0008EC78
		public virtual bool IsGameModeUsingAllowTroopChange
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002702 RID: 9986
		public abstract MultiplayerGameType GameType { get; }

		// Token: 0x06002703 RID: 9987
		public abstract int GetGoldAmount();

		// Token: 0x06002704 RID: 9988 RVA: 0x00090A7B File Offset: 0x0008EC7B
		public virtual SpectatorCameraTypes GetMissionCameraLockMode(bool lockedToMainPlayer)
		{
			return SpectatorCameraTypes.Invalid;
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x00090A7E File Offset: 0x0008EC7E
		public bool IsRoundInProgress
		{
			get
			{
				IRoundComponent roundComponent = this.RoundComponent;
				return roundComponent != null && roundComponent.CurrentRoundState == MultiplayerRoundState.InProgress;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x00090A94 File Offset: 0x0008EC94
		public bool IsInWarmup
		{
			get
			{
				return this.MissionLobbyComponent.IsInWarmup;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x00090AA1 File Offset: 0x0008ECA1
		public float RemainingTime
		{
			get
			{
				return this.TimerComponent.GetRemainingTime(GameNetwork.IsClientOrReplay);
			}
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x00090AB4 File Offset: 0x0008ECB4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this.MissionLobbyComponent = base.Mission.GetMissionBehavior<MissionLobbyComponent>();
			this.MissionNetworkComponent = base.Mission.GetMissionBehavior<MissionNetworkComponent>();
			this.ScoreboardComponent = base.Mission.GetMissionBehavior<MissionScoreboardComponent>();
			this.NotificationsComponent = base.Mission.GetMissionBehavior<MultiplayerGameNotificationsComponent>();
			this.WarmupComponent = base.Mission.GetMissionBehavior<MultiplayerWarmupComponent>();
			this.RoundComponent = base.Mission.GetMissionBehavior<IRoundComponent>();
			this.TimerComponent = base.Mission.GetMissionBehavior<MultiplayerTimerComponent>();
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x00090B3E File Offset: 0x0008ED3E
		public override void EarlyStart()
		{
			this.MissionLobbyComponent.MissionType = this.GameType;
		}

		// Token: 0x0600270A RID: 9994 RVA: 0x00090B54 File Offset: 0x0008ED54
		public bool CheckTimer(out int remainingTime, out int remainingWarningTime, bool forceUpdate = false)
		{
			bool flag = false;
			float f = 0f;
			if (this.WarmupComponent != null && this.MissionLobbyComponent.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.WaitingFirstPlayers)
			{
				flag = !this.WarmupComponent.IsInWarmup;
			}
			else if (this.RoundComponent != null)
			{
				flag = !this.RoundComponent.CurrentRoundState.StateHasVisualTimer();
				f = this.RoundComponent.LastRoundEndRemainingTime;
			}
			if (forceUpdate || !flag)
			{
				if (flag)
				{
					remainingTime = MathF.Ceiling(f);
				}
				else
				{
					remainingTime = MathF.Ceiling(this.RemainingTime);
				}
				remainingWarningTime = this.GetWarningTimer();
				return true;
			}
			remainingTime = 0;
			remainingWarningTime = 0;
			return false;
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x00090BE8 File Offset: 0x0008EDE8
		protected virtual int GetWarningTimer()
		{
			return 0;
		}

		// Token: 0x0600270C RID: 9996
		public abstract void OnGoldAmountChangedForRepresentative(MissionRepresentativeBase representative, int goldAmount);

		// Token: 0x0600270D RID: 9997 RVA: 0x00090BEB File Offset: 0x0008EDEB
		public virtual bool CanRequestTroopChange()
		{
			return false;
		}

		// Token: 0x0600270E RID: 9998 RVA: 0x00090BEE File Offset: 0x0008EDEE
		public virtual bool CanRequestCultureChange()
		{
			return false;
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x00090BF4 File Offset: 0x0008EDF4
		public bool IsClassAvailable(MultiplayerClassDivisions.MPHeroClass heroClass)
		{
			FormationClass formationClass;
			if (Enum.TryParse<FormationClass>(heroClass.ClassGroup.StringId, out formationClass))
			{
				return this.MissionLobbyComponent.IsClassAvailable(formationClass);
			}
			Debug.FailedAssert("\"" + heroClass.ClassGroup.StringId + "\" does not match with any FormationClass.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\MissionNetworkLogics\\MultiplayerGameModeLogics\\ClientGameModeLogics\\MissionMultiplayerGameModeBaseClient.cs", "IsClassAvailable", 116);
			return false;
		}
	}
}
