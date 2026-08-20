using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200024C RID: 588
	public class IncrementalTimer
	{
		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x00077726 File Offset: 0x00075926
		// (set) Token: 0x060021F7 RID: 8695 RVA: 0x0007772E File Offset: 0x0007592E
		public float TimerCounter { get; private set; }

		// Token: 0x060021F8 RID: 8696 RVA: 0x00077738 File Offset: 0x00075938
		public IncrementalTimer(float totalDuration, float tickInterval)
		{
			this._tickInterval = MathF.Max(tickInterval, 0.01f);
			this._totalDuration = MathF.Max(totalDuration, 0.01f);
			this.TimerCounter = 0f;
			this._timer = new Timer(Mission.Current.CurrentTime, this._tickInterval, true);
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x00077794 File Offset: 0x00075994
		public bool Check()
		{
			if (this._timer.Check(Mission.Current.CurrentTime))
			{
				this.TimerCounter += this._tickInterval / this._totalDuration;
				return true;
			}
			return false;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000777CA File Offset: 0x000759CA
		public bool HasEnded()
		{
			return this.TimerCounter >= 1f;
		}

		// Token: 0x04000D0E RID: 3342
		private readonly float _totalDuration;

		// Token: 0x04000D0F RID: 3343
		private readonly float _tickInterval;

		// Token: 0x04000D10 RID: 3344
		private readonly Timer _timer;
	}
}
