using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200011F RID: 287
	public class BehaviorProtectGeneral : BehaviorComponent
	{
		// Token: 0x06000E56 RID: 3670 RVA: 0x00021400 File Offset: 0x0001F600
		public BehaviorProtectGeneral(Formation formation) : base(formation)
		{
			base.CurrentOrder = MovementOrder.MovementOrderFollow((formation.Team.GeneralsFormation != null && formation.Team.GeneralsFormation.CountOfUnits > 0) ? formation.Team.GeneralsFormation.GetFirstUnit() : Mission.Current.MainAgent);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0002145B File Offset: 0x0001F65B
		public override void TickOccasionally()
		{
			base.Formation.SetMovementOrder(base.CurrentOrder);
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0002146E File Offset: 0x0001F66E
		public override float NavmeshlessTargetPositionPenalty
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x00021478 File Offset: 0x0001F678
		protected override float GetAiWeight()
		{
			if ((base.Formation.Team.GeneralsFormation != null && base.Formation.Team.GeneralsFormation.CountOfUnits > 0) || (base.Formation.Team.IsPlayerTeam && base.Formation.Team.IsPlayerGeneral && Mission.Current.MainAgent != null))
			{
				return 1f;
			}
			return 0f;
		}

		// Token: 0x06000E5A RID: 3674 RVA: 0x000214EC File Offset: 0x0001F6EC
		public override void OnAgentRemoved(Agent agent)
		{
			if (base.CurrentOrder._targetAgent == agent)
			{
				base.CurrentOrder = MovementOrder.MovementOrderNull;
			}
		}
	}
}
