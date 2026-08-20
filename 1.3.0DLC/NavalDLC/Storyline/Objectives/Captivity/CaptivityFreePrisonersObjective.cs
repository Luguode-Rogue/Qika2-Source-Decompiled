using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000066 RID: 102
	public class CaptivityFreePrisonersObjective : MissionObjective
	{
		// Token: 0x06000602 RID: 1538 RVA: 0x000236D8 File Offset: 0x000218D8
		public CaptivityFreePrisonersObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=Kl4fHd5i}Escape Captivity", null);
			this._description = new TextObject("{=57iHCBz9}Set all prisoners on the ship free.", null);
			this._targetName = new TextObject("{=mx9zqEzQ}Unchain", null);
			this._captivityMissionController = captivityMissionController;
			foreach (AgentBindsMachine agentBindMachine in this._captivityMissionController.GetMarkedAgentBinds())
			{
				CaptivityFreePrisonersObjective.CaptivityPrisonerTarget target = new CaptivityFreePrisonersObjective.CaptivityPrisonerTarget(this._targetName, agentBindMachine);
				base.AddTarget(target);
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00023780 File Offset: 0x00021980
		public override string UniqueId
		{
			get
			{
				return "CaptivityFreePrisonersObjective";
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00023787 File Offset: 0x00021987
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0002378F File Offset: 0x0002198F
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00023797 File Offset: 0x00021997
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0002379A File Offset: 0x0002199A
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x000237B4 File Offset: 0x000219B4
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000237BC File Offset: 0x000219BC
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			MBReadOnlyList<CaptivityFreePrisonersObjective.CaptivityPrisonerTarget> targetsCopy = base.GetTargetsCopy<CaptivityFreePrisonersObjective.CaptivityPrisonerTarget>();
			this._cachedProgress.CurrentProgressAmount = 0;
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			for (int i = 0; i < targetsCopy.Count; i++)
			{
				if (!targetsCopy[i].Target.HasCaptive)
				{
					this._cachedProgress.CurrentProgressAmount = this._cachedProgress.CurrentProgressAmount + 1;
				}
			}
		}

		// Token: 0x040002E3 RID: 739
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002E4 RID: 740
		private readonly TextObject _name;

		// Token: 0x040002E5 RID: 741
		private readonly TextObject _description;

		// Token: 0x040002E6 RID: 742
		private readonly TextObject _targetName;

		// Token: 0x040002E7 RID: 743
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001E0 RID: 480
		private class CaptivityPrisonerTarget : MissionObjectiveTarget<AgentBindsMachine>
		{
			// Token: 0x06001ADD RID: 6877 RVA: 0x000B6C1A File Offset: 0x000B4E1A
			public CaptivityPrisonerTarget(TextObject name, AgentBindsMachine agentBindMachine) : base(agentBindMachine)
			{
				this._name = name;
			}

			// Token: 0x06001ADE RID: 6878 RVA: 0x000B6C2C File Offset: 0x000B4E2C
			public override Vec3 GetGlobalPosition()
			{
				if (Agent.Main == null)
				{
					return Vec3.Invalid;
				}
				return base.Target.GameEntity.GlobalPosition + base.Target.GameEntity.GetGlobalFrame().rotation.u * 1.5f;
			}

			// Token: 0x06001ADF RID: 6879 RVA: 0x000B6C85 File Offset: 0x000B4E85
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x06001AE0 RID: 6880 RVA: 0x000B6C8D File Offset: 0x000B4E8D
			public override bool IsActive()
			{
				return base.Target.HasCaptive;
			}

			// Token: 0x04000DCF RID: 3535
			private readonly TextObject _name;
		}
	}
}
