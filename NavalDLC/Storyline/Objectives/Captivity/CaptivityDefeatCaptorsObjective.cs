using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000064 RID: 100
	public class CaptivityDefeatCaptorsObjective : MissionObjective
	{
		// Token: 0x060005F3 RID: 1523 RVA: 0x00023504 File Offset: 0x00021704
		public CaptivityDefeatCaptorsObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=Kl4fHd5i}Escape Captivity", null);
			this._description = new TextObject("{=sHQ5b9fV}Defeat your captors.", null);
			this._targetName = new TextObject("{=defeatVerb}Defeat", null);
			this._captivityMissionController = captivityMissionController;
			foreach (Agent agent in this._captivityMissionController.GetCaptorAgents())
			{
				CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget target = new CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget(this._targetName, agent);
				base.AddTarget(target);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x000235AC File Offset: 0x000217AC
		public override string UniqueId
		{
			get
			{
				return "CaptivityDefeatCaptorsObjective";
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000235B3 File Offset: 0x000217B3
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x000235BB File Offset: 0x000217BB
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000235C3 File Offset: 0x000217C3
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000235C6 File Offset: 0x000217C6
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x000235E0 File Offset: 0x000217E0
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000235E8 File Offset: 0x000217E8
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			MBReadOnlyList<CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget> targetsCopy = base.GetTargetsCopy<CaptivityDefeatCaptorsObjective.CaptivityEnemyTarget>();
			this._cachedProgress.CurrentProgressAmount = 0;
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			for (int i = 0; i < targetsCopy.Count; i++)
			{
				if (!targetsCopy[i].Target.IsActive())
				{
					this._cachedProgress.CurrentProgressAmount = this._cachedProgress.CurrentProgressAmount + 1;
				}
			}
		}

		// Token: 0x040002DA RID: 730
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002DB RID: 731
		private readonly TextObject _name;

		// Token: 0x040002DC RID: 732
		private readonly TextObject _description;

		// Token: 0x040002DD RID: 733
		private readonly TextObject _targetName;

		// Token: 0x040002DE RID: 734
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001DF RID: 479
		private class CaptivityEnemyTarget : MissionObjectiveTarget<Agent>
		{
			// Token: 0x06001AD9 RID: 6873 RVA: 0x000B6BB7 File Offset: 0x000B4DB7
			public CaptivityEnemyTarget(TextObject name, Agent agent) : base(agent)
			{
				this._name = name;
			}

			// Token: 0x06001ADA RID: 6874 RVA: 0x000B6BC7 File Offset: 0x000B4DC7
			public override Vec3 GetGlobalPosition()
			{
				if (Agent.Main == null)
				{
					return Vec3.Invalid;
				}
				return base.Target.Position + base.Target.Frame.rotation.u * 1.5f;
			}

			// Token: 0x06001ADB RID: 6875 RVA: 0x000B6C05 File Offset: 0x000B4E05
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x06001ADC RID: 6876 RVA: 0x000B6C0D File Offset: 0x000B4E0D
			public override bool IsActive()
			{
				return base.Target.IsActive();
			}

			// Token: 0x04000DCE RID: 3534
			private readonly TextObject _name;
		}
	}
}
