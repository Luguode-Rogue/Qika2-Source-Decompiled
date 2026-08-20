using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A4 RID: 676
	public class MissionTimer
	{
		// Token: 0x060025A0 RID: 9632 RVA: 0x00089209 File Offset: 0x00087409
		private MissionTimer()
		{
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x00089211 File Offset: 0x00087411
		public MissionTimer(float duration)
		{
			this._startTime = MissionTime.Now;
			this._duration = duration;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x0008922B File Offset: 0x0008742B
		public MissionTime GetStartTime()
		{
			return this._startTime;
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x00089233 File Offset: 0x00087433
		public float GetTimerDuration()
		{
			return this._duration;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x0008923C File Offset: 0x0008743C
		public float GetRemainingTimeInSeconds(bool synched = false)
		{
			if (this._duration < 0f)
			{
				return 0f;
			}
			float num = this._duration - this._startTime.ElapsedSeconds;
			if (synched && GameNetwork.IsClientOrReplay)
			{
				num -= Mission.Current.MissionTimeTracker.GetLastSyncDifference();
			}
			if (num <= 0f)
			{
				return 0f;
			}
			return num;
		}

		// Token: 0x060025A5 RID: 9637 RVA: 0x0008929A File Offset: 0x0008749A
		public bool Check(bool reset = false)
		{
			bool flag = this.GetRemainingTimeInSeconds(false) <= 0f;
			if (flag && reset)
			{
				this._startTime = MissionTime.Now;
			}
			return flag;
		}

		// Token: 0x060025A6 RID: 9638 RVA: 0x000892BD File Offset: 0x000874BD
		public void Reset()
		{
			this._startTime = MissionTime.Now;
		}

		// Token: 0x060025A7 RID: 9639 RVA: 0x000892CA File Offset: 0x000874CA
		public void Set(float timeInSeconds)
		{
			this._startTime = new MissionTime(Mission.Current.MissionTimeTracker.NumberOfTicks + (long)(timeInSeconds * 10000000f));
		}

		// Token: 0x060025A8 RID: 9640 RVA: 0x000892EF File Offset: 0x000874EF
		public void SetDuration(float duration)
		{
			this._duration = duration;
		}

		// Token: 0x060025A9 RID: 9641 RVA: 0x000892F8 File Offset: 0x000874F8
		public static MissionTimer CreateSynchedTimerClient(float startTimeInSeconds, float duration)
		{
			return new MissionTimer
			{
				_startTime = new MissionTime((long)(startTimeInSeconds * 10000000f)),
				_duration = duration
			};
		}

		// Token: 0x04000E88 RID: 3720
		private MissionTime _startTime;

		// Token: 0x04000E89 RID: 3721
		private float _duration;
	}
}
