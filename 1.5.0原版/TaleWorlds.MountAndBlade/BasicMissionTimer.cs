using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E7 RID: 487
	public class BasicMissionTimer
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001CB6 RID: 7350 RVA: 0x0006213F File Offset: 0x0006033F
		public float ElapsedTime
		{
			get
			{
				return Mission.Current.CurrentTime - this._startTime;
			}
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x00062152 File Offset: 0x00060352
		public BasicMissionTimer()
		{
			this._startTime = Mission.Current.CurrentTime;
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x0006216A File Offset: 0x0006036A
		public void Reset()
		{
			this._startTime = Mission.Current.CurrentTime;
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x0006217C File Offset: 0x0006037C
		public void Set(float newElapsedTime)
		{
			this._startTime = Mission.Current.CurrentTime - newElapsedTime;
		}

		// Token: 0x040009A4 RID: 2468
		private float _startTime;
	}
}
