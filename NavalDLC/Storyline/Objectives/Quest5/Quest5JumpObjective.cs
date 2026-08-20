using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000050 RID: 80
	public class Quest5JumpObjective : MissionObjective
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0002267D File Offset: 0x0002087D
		public override string UniqueId
		{
			get
			{
				return "quest_5_jump_objective";
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00022684 File Offset: 0x00020884
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=tbHD7j4G}Follow Gunnar into the water", null);
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00022691 File Offset: 0x00020891
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=bNX3b3Ry}Jump off the ship, following Gunnar into the water.", null);
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002269E File Offset: 0x0002089E
		public Quest5JumpObjective(Mission mission, Agent targetAgent) : base(mission)
		{
			this._target = new Quest5JumpObjective.JumpObjectiveTarget(targetAgent);
			base.AddTarget(this._target);
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000226BF File Offset: 0x000208BF
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x000226CA File Offset: 0x000208CA
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._target != null)
			{
				Agent main = Agent.Main;
				if (main != null && main.IsActive())
				{
					return Agent.Main.IsInWater();
				}
			}
			return false;
		}

		// Token: 0x040002AF RID: 687
		private Quest5JumpObjective.JumpObjectiveTarget _target;

		// Token: 0x020001DB RID: 475
		private class JumpObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AC9 RID: 6857 RVA: 0x000B6AAA File Offset: 0x000B4CAA
			public JumpObjectiveTarget(Agent target)
			{
				this._target = target;
			}

			// Token: 0x06001ACA RID: 6858 RVA: 0x000B6AB9 File Offset: 0x000B4CB9
			public override TextObject GetName()
			{
				return this._target.Character.Name;
			}

			// Token: 0x06001ACB RID: 6859 RVA: 0x000B6ACB File Offset: 0x000B4CCB
			public override Vec3 GetGlobalPosition()
			{
				return this._target.Position + Vec3.Up * 2f;
			}

			// Token: 0x06001ACC RID: 6860 RVA: 0x000B6AEC File Offset: 0x000B4CEC
			public override bool IsActive()
			{
				return true;
			}

			// Token: 0x04000DCB RID: 3531
			private readonly Agent _target;
		}
	}
}
