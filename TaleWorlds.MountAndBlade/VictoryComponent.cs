using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200010A RID: 266
	public class VictoryComponent : AgentComponent
	{
		// Token: 0x06000DA3 RID: 3491 RVA: 0x0001A2BC File Offset: 0x000184BC
		public VictoryComponent(Agent agent, RandomTimer timer) : base(agent)
		{
			this._timer = timer;
		}

		// Token: 0x06000DA4 RID: 3492 RVA: 0x0001A2CC File Offset: 0x000184CC
		public bool CheckTimer()
		{
			return this._timer.Check(Mission.Current.CurrentTime);
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x0001A2E3 File Offset: 0x000184E3
		public void ChangeTimerDuration(float min, float max)
		{
			this._timer.ChangeDuration(min, max);
		}

		// Token: 0x04000315 RID: 789
		private readonly RandomTimer _timer;
	}
}
