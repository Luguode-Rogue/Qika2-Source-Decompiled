using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002C5 RID: 709
	public class MultiplayerTimerComponent : MissionNetwork
	{
		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060028F2 RID: 10482 RVA: 0x0009BEB0 File Offset: 0x0009A0B0
		// (set) Token: 0x060028F3 RID: 10483 RVA: 0x0009BEB8 File Offset: 0x0009A0B8
		public bool IsTimerRunning { get; private set; }

		// Token: 0x060028F4 RID: 10484 RVA: 0x0009BEC1 File Offset: 0x0009A0C1
		public void StartTimerAsServer(float duration)
		{
			this._missionTimer = new MissionTimer(duration);
			this.IsTimerRunning = true;
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x0009BED6 File Offset: 0x0009A0D6
		public void StartTimerAsClient(float startTime, float duration)
		{
			this._missionTimer = MissionTimer.CreateSynchedTimerClient(startTime, duration);
			this.IsTimerRunning = true;
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x0009BEEC File Offset: 0x0009A0EC
		public float GetRemainingTime(bool isSynched)
		{
			if (!this.IsTimerRunning)
			{
				return 0f;
			}
			float remainingTimeInSeconds = this._missionTimer.GetRemainingTimeInSeconds(isSynched);
			if (isSynched)
			{
				return MathF.Min(remainingTimeInSeconds, this._missionTimer.GetTimerDuration());
			}
			return remainingTimeInSeconds;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x0009BF2A File Offset: 0x0009A12A
		public bool CheckIfTimerPassed()
		{
			return this.IsTimerRunning && this._missionTimer.Check(false);
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x0009BF42 File Offset: 0x0009A142
		public MissionTime GetCurrentTimerStartTime()
		{
			return this._missionTimer.GetStartTime();
		}

		// Token: 0x04000FBA RID: 4026
		private MissionTimer _missionTimer;
	}
}
