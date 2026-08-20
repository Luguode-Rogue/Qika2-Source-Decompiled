using System;
using System.Linq;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000130 RID: 304
	public class BehaviorShootFromSiegeTower : BehaviorComponent
	{
		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002581B File Offset: 0x00023A1B
		public BehaviorShootFromSiegeTower(Formation formation) : base(formation)
		{
			this._behaviorSide = formation.AI.Side;
			this._siegeTower = Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeTower>().FirstOrDefault((SiegeTower st) => st.WeaponSide == this._behaviorSide);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0002585C File Offset: 0x00023A5C
		public override void TickOccasionally()
		{
			base.TickOccasionally();
			if (base.Formation.AI.Side != this._behaviorSide)
			{
				this._behaviorSide = base.Formation.AI.Side;
				this._siegeTower = Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeTower>().FirstOrDefault((SiegeTower st) => st.WeaponSide == this._behaviorSide);
			}
			if (this._siegeTower == null || this._siegeTower.IsDestroyed)
			{
				return;
			}
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x000258EA File Offset: 0x00023AEA
		protected override float GetAiWeight()
		{
			return 0f;
		}

		// Token: 0x04000393 RID: 915
		private SiegeTower _siegeTower;
	}
}
