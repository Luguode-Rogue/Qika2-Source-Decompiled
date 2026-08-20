using System;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.UsableMachineAIs
{
	// Token: 0x020000EB RID: 235
	public sealed class ShipBallistaAI : BallistaAI
	{
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x00085289 File Offset: 0x00083489
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x00085291 File Offset: 0x00083491
		public bool IsUnderDirectControl { get; private set; }

		// Token: 0x0600124E RID: 4686 RVA: 0x0008529A File Offset: 0x0008349A
		public ShipBallistaAI(Ballista ballista) : base(ballista)
		{
			this.IsUnderDirectControl = false;
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x000852B1 File Offset: 0x000834B1
		protected override void UpdateAim(RangedSiegeWeapon rangedSiegeWeapon, float dt)
		{
			if (!this.IsUnderDirectControl && this._canAiUpdateAim)
			{
				base.UpdateAim(rangedSiegeWeapon, dt);
			}
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x000852CB File Offset: 0x000834CB
		public void SetCanAiUpdateAim(bool canAiUpdateAim)
		{
			this._canAiUpdateAim = canAiUpdateAim;
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000852D4 File Offset: 0x000834D4
		public void SetIsUnderDirectControl(bool value)
		{
			this.IsUnderDirectControl = value;
		}

		// Token: 0x04000A75 RID: 2677
		private bool _canAiUpdateAim = true;
	}
}
