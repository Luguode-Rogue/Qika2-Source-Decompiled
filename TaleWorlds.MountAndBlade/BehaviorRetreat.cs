using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000124 RID: 292
	public class BehaviorRetreat : BehaviorComponent
	{
		// Token: 0x06000E7B RID: 3707 RVA: 0x00022786 File Offset: 0x00020986
		public BehaviorRetreat(Formation formation) : base(formation)
		{
			base.CurrentOrder = MovementOrder.MovementOrderRetreat;
			base.BehaviorCoherence = 0f;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000227A5 File Offset: 0x000209A5
		public override void TickOccasionally()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x000227B8 File Offset: 0x000209B8
		protected override void OnBehaviorActivatedAux()
		{
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x000227BA File Offset: 0x000209BA
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x000227C4 File Offset: 0x000209C4
		protected override float GetAiWeight()
		{
			float casualtyPowerLossOfFormation = Mission.Current.GetMissionBehavior<CasualtyHandler>().GetCasualtyPowerLossOfFormation(base.Formation);
			float num = MathF.Sqrt(casualtyPowerLossOfFormation / (base.Formation.QuerySystem.FormationPower + casualtyPowerLossOfFormation));
			return MBMath.ClampFloat(base.Formation.Team.QuerySystem.TotalPowerRatio, 0.1f, 3f) / MBMath.ClampFloat(base.Formation.Team.QuerySystem.RemainingPowerRatio, 0.1f, 3f) * (0.05f + num);
		}
	}
}
