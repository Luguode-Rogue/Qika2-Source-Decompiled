using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E8 RID: 488
	public class BasicTimer
	{
		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001CBA RID: 7354 RVA: 0x00062190 File Offset: 0x00060390
		public float ElapsedTime
		{
			get
			{
				return MBCommon.GetApplicationTime() - this._startTime;
			}
		}

		// Token: 0x06001CBB RID: 7355 RVA: 0x0006219E File Offset: 0x0006039E
		public BasicTimer()
		{
			this._startTime = MBCommon.GetApplicationTime();
		}

		// Token: 0x06001CBC RID: 7356 RVA: 0x000621B1 File Offset: 0x000603B1
		public void Reset()
		{
			this._startTime = MBCommon.GetApplicationTime();
		}

		// Token: 0x06001CBD RID: 7357 RVA: 0x000621BE File Offset: 0x000603BE
		public void Set(float newElapsedTime)
		{
			this._startTime = MBCommon.GetApplicationTime() - newElapsedTime;
		}

		// Token: 0x040009A5 RID: 2469
		private float _startTime;
	}
}
