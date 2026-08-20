using System;
using System.Linq;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000137 RID: 311
	public class BehaviorUseMurderHole : BehaviorComponent
	{
		// Token: 0x06000F0F RID: 3855 RVA: 0x00027D88 File Offset: 0x00025F88
		public BehaviorUseMurderHole(Formation formation) : base(formation)
		{
			this._behaviorSide = formation.AI.Side;
			WorldPosition position = new WorldPosition(base.Formation.Team.Mission.Scene, UIntPtr.Zero, (formation.Team.TeamAI as TeamAISiegeDefender).MurderHolePosition, false);
			this._outerGate = (formation.Team.TeamAI as TeamAISiegeDefender).OuterGate;
			this._innerGate = (formation.Team.TeamAI as TeamAISiegeDefender).InnerGate;
			this._batteringRam = base.Formation.Team.Mission.ActiveMissionObjects.FindAllWithType<BatteringRam>().FirstOrDefault<BatteringRam>();
			base.CurrentOrder = MovementOrder.MovementOrderMove(position);
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00027E56 File Offset: 0x00026056
		public override void TickOccasionally()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x00027E6C File Offset: 0x0002606C
		public bool IsMurderHoleActive()
		{
			return (this._batteringRam != null && this._batteringRam.HasArrivedAtTarget && !this._innerGate.IsDestroyed) || (this._outerGate.IsDestroyed && !this._innerGate.IsDestroyed);
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00027EBA File Offset: 0x000260BA
		protected override float GetAiWeight()
		{
			return 10f * (this.IsMurderHoleActive() ? 1f : 0f);
		}

		// Token: 0x040003A9 RID: 937
		private readonly CastleGate _outerGate;

		// Token: 0x040003AA RID: 938
		private readonly CastleGate _innerGate;

		// Token: 0x040003AB RID: 939
		private readonly BatteringRam _batteringRam;
	}
}
