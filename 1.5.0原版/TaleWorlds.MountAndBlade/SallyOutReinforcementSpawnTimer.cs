using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200029C RID: 668
	public class SallyOutReinforcementSpawnTimer : ICustomReinforcementSpawnTimer
	{
		// Token: 0x06002533 RID: 9523 RVA: 0x00087CD1 File Offset: 0x00085ED1
		public SallyOutReinforcementSpawnTimer(float besiegedInterval, float besiegerInterval, float besiegerIntervalChange, int besiegerIntervalChangeCount)
		{
			this._besiegedSideTimer = new BasicMissionTimer();
			this._besiegedInterval = besiegedInterval;
			this._besiegerSideTimer = new BasicMissionTimer();
			this._besiegerInterval = besiegerInterval;
			this._besiegerIntervalChange = besiegerIntervalChange;
			this._besiegerRemainingIntervalChanges = besiegerIntervalChangeCount;
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x00087D0C File Offset: 0x00085F0C
		public bool Check(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				if (this._besiegerSideTimer.ElapsedTime >= this._besiegerInterval)
				{
					if (this._besiegerRemainingIntervalChanges > 0)
					{
						this._besiegerInterval -= this._besiegerIntervalChange;
						this._besiegerRemainingIntervalChanges--;
					}
					this._besiegerSideTimer.Reset();
					return true;
				}
			}
			else if (side == BattleSideEnum.Defender && this._besiegedSideTimer.ElapsedTime >= this._besiegedInterval)
			{
				this._besiegedSideTimer.Reset();
				return true;
			}
			return false;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x00087D8B File Offset: 0x00085F8B
		public void ResetTimer(BattleSideEnum side)
		{
			if (side == BattleSideEnum.Attacker)
			{
				this._besiegerSideTimer.Reset();
				return;
			}
			if (side == BattleSideEnum.Defender)
			{
				this._besiegedSideTimer.Reset();
			}
		}

		// Token: 0x04000E6E RID: 3694
		private BasicMissionTimer _besiegedSideTimer;

		// Token: 0x04000E6F RID: 3695
		private BasicMissionTimer _besiegerSideTimer;

		// Token: 0x04000E70 RID: 3696
		private float _besiegedInterval;

		// Token: 0x04000E71 RID: 3697
		private float _besiegerInterval;

		// Token: 0x04000E72 RID: 3698
		private float _besiegerIntervalChange;

		// Token: 0x04000E73 RID: 3699
		private int _besiegerRemainingIntervalChanges;
	}
}
