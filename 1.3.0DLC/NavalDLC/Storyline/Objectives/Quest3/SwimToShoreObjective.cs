using System;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000060 RID: 96
	internal class SwimToShoreObjective : MissionObjective
	{
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x0002329C File Offset: 0x0002149C
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_3_reach_horses_objective";
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x000232A3 File Offset: 0x000214A3
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=h8HcPYjn}Swim to shore", null);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x000232B0 File Offset: 0x000214B0
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=dBQj9VSX}Swim to shore and reach your horses.", null);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x000232C0 File Offset: 0x000214C0
		internal SwimToShoreObjective(Mission mission, Agent gunnarAgent) : base(mission)
		{
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
			foreach (Agent agent in base.Mission.AllAgents)
			{
				if (agent.IsActive() && agent.IsMount)
				{
					base.AddTarget(new AgentObjectiveTarget(agent));
				}
			}
			if (gunnarAgent != null && gunnarAgent.IsActive())
			{
				base.AddTarget(new AgentObjectiveTarget(gunnarAgent));
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0002335C File Offset: 0x0002155C
		protected override bool IsActivationRequirementsMet()
		{
			return this._controller.CurrentPhase == BlockedEstuaryMissionController.BattlePhase.Phase2;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0002336C File Offset: 0x0002156C
		protected override bool IsCompletionRequirementsMet()
		{
			return this._controller.CurrentPhase != BlockedEstuaryMissionController.BattlePhase.Phase2;
		}

		// Token: 0x040002CD RID: 717
		private BlockedEstuaryMissionController _controller;
	}
}
