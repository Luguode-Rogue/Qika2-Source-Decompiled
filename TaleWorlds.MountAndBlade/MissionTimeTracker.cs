using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002A5 RID: 677
	public class MissionTimeTracker
	{
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060025AA RID: 9642 RVA: 0x00089319 File Offset: 0x00087519
		// (set) Token: 0x060025AB RID: 9643 RVA: 0x00089321 File Offset: 0x00087521
		public long NumberOfTicks { get; private set; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060025AC RID: 9644 RVA: 0x0008932A File Offset: 0x0008752A
		// (set) Token: 0x060025AD RID: 9645 RVA: 0x00089332 File Offset: 0x00087532
		public long DeltaTimeInTicks { get; private set; }

		// Token: 0x060025AE RID: 9646 RVA: 0x0008933B File Offset: 0x0008753B
		public MissionTimeTracker(MissionTime initialMapTime)
		{
			this.NumberOfTicks = initialMapTime.NumberOfTicks;
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x00089350 File Offset: 0x00087550
		public MissionTimeTracker()
		{
			this.NumberOfTicks = 0L;
		}

		// Token: 0x060025B0 RID: 9648 RVA: 0x00089360 File Offset: 0x00087560
		public void Tick(float seconds)
		{
			this.DeltaTimeInTicks = (long)(seconds * 10000000f);
			this.NumberOfTicks += this.DeltaTimeInTicks;
		}

		// Token: 0x060025B1 RID: 9649 RVA: 0x00089384 File Offset: 0x00087584
		public void UpdateSync(float newValue)
		{
			long num = (long)(newValue * 10000000f);
			this._lastSyncDifference = num - this.NumberOfTicks;
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000893A8 File Offset: 0x000875A8
		public float GetLastSyncDifference()
		{
			return (float)this._lastSyncDifference / 10000000f;
		}

		// Token: 0x04000E8C RID: 3724
		private long _lastSyncDifference;
	}
}
