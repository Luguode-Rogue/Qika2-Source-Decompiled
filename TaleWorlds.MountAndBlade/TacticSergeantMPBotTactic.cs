using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000176 RID: 374
	public class TacticSergeantMPBotTactic : TacticComponent
	{
		// Token: 0x06001390 RID: 5008 RVA: 0x00048B43 File Offset: 0x00046D43
		public TacticSergeantMPBotTactic(Team team) : base(team)
		{
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00048B4C File Offset: 0x00046D4C
		public override void TickOccasionally()
		{
			foreach (Formation formation in base.FormationsIncludingEmpty)
			{
				if (formation.CountOfUnits > 0)
				{
					formation.AI.ResetBehaviorWeights();
					formation.AI.SetBehaviorWeight<BehaviorCharge>(1f);
					formation.AI.SetBehaviorWeight<BehaviorTacticalCharge>(1f);
					formation.AI.SetBehaviorWeight<BehaviorSergeantMPInfantry>(1f);
					formation.AI.SetBehaviorWeight<BehaviorSergeantMPRanged>(1f);
					formation.AI.SetBehaviorWeight<BehaviorSergeantMPMounted>(1f);
					formation.AI.SetBehaviorWeight<BehaviorSergeantMPMountedRanged>(1f);
					formation.AI.SetBehaviorWeight<BehaviorSergeantMPLastFlagLastStand>(1f);
				}
			}
		}
	}
}
