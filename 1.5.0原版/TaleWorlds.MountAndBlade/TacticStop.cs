using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000177 RID: 375
	public class TacticStop : TacticComponent
	{
		// Token: 0x06001392 RID: 5010 RVA: 0x00048C2C File Offset: 0x00046E2C
		public TacticStop(Team team) : base(team)
		{
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x00048C38 File Offset: 0x00046E38
		public override void TickOccasionally()
		{
			foreach (Formation formation in base.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.AI.ResetBehaviorWeights();
					formation.AI.SetBehaviorWeight<BehaviorStop>(1f);
				}
			}
			base.TickOccasionally();
		}
	}
}
