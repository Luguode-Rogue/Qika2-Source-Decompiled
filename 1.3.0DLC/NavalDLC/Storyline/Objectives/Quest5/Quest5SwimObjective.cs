using System;
using System.Linq;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;
using TaleWorlds.MountAndBlade.Objects.Usables;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000053 RID: 83
	public class Quest5SwimObjective : MissionObjective
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x000227F9 File Offset: 0x000209F9
		public override string UniqueId
		{
			get
			{
				return "quest_5_swim_objective";
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00022800 File Offset: 0x00020A00
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=zcQhNQ7i}Reach the prisoner ship", null);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0002280D File Offset: 0x00020A0D
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=lXv922C6}Swim with Gunnar to the ship where the captives are held.", null);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0002281A File Offset: 0x00020A1A
		public Quest5SwimObjective(Mission mission, Agent targetAgent, MissionShip targetShip) : base(mission)
		{
			this._targetShip = targetShip;
			this._target = new Quest5SwimObjective.SwimObjectiveTarget(targetShip);
			base.AddTarget(this._target);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00022842 File Offset: 0x00020A42
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0002284D File Offset: 0x00020A4D
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._target != null)
			{
				Agent main = Agent.Main;
				if (main != null && main.IsActive())
				{
					return this._targetShip.GetIsAgentOnShip(Agent.Main, false);
				}
			}
			return false;
		}

		// Token: 0x040002B3 RID: 691
		private Quest5SwimObjective.SwimObjectiveTarget _target;

		// Token: 0x040002B4 RID: 692
		private MissionShip _targetShip;

		// Token: 0x020001DD RID: 477
		private class SwimObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AD1 RID: 6865 RVA: 0x000B6B24 File Offset: 0x000B4D24
			public SwimObjectiveTarget(MissionShip target)
			{
				this._target = target;
			}

			// Token: 0x06001AD2 RID: 6866 RVA: 0x000B6B33 File Offset: 0x000B4D33
			public override TextObject GetName()
			{
				return new TextObject("{=4hW7wMrj}Prisoner ship", null);
			}

			// Token: 0x06001AD3 RID: 6867 RVA: 0x000B6B40 File Offset: 0x000B4D40
			public override Vec3 GetGlobalPosition()
			{
				return this._target.ClimbingMachines.First<ClimbingMachine>().GameEntity.GlobalPosition + Vec3.Up;
			}

			// Token: 0x06001AD4 RID: 6868 RVA: 0x000B6B74 File Offset: 0x000B4D74
			public override bool IsActive()
			{
				return true;
			}

			// Token: 0x04000DCC RID: 3532
			private readonly MissionShip _target;
		}
	}
}
