using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000067 RID: 103
	public class CaptivitySaveTheCrewmenObjective : MissionObjective
	{
		// Token: 0x0600060A RID: 1546 RVA: 0x00023828 File Offset: 0x00021A28
		public CaptivitySaveTheCrewmenObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=tvGCC1BF}Save the Crewmen", null);
			this._description = new TextObject("{=Ed0TIDfv}Steer the ship to save the crewmen in the water.", null);
			this._targetName = new TextObject("{=i0ELqRca}Rescue", null);
			this._captivityMissionController = captivityMissionController;
			foreach (Agent agent in this._captivityMissionController.GetScatteredCrewmen())
			{
				CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget target = new CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget(this._targetName, agent);
				base.AddTarget(target);
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x000238D0 File Offset: 0x00021AD0
		public override string UniqueId
		{
			get
			{
				return "CaptivitySaveTheCrewmenObjective";
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000238D7 File Offset: 0x00021AD7
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000238DF File Offset: 0x00021ADF
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x000238E7 File Offset: 0x00021AE7
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000238EA File Offset: 0x00021AEA
		protected override bool IsCompletionRequirementsMet()
		{
			return this._cachedProgress.CurrentProgressAmount == this._cachedProgress.RequiredProgressAmount;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00023904 File Offset: 0x00021B04
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0002390C File Offset: 0x00021B0C
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			MBReadOnlyList<CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget> targetsCopy = base.GetTargetsCopy<CaptivitySaveTheCrewmenObjective.CaptivityCrewmenTarget>();
			this._cachedProgress.CurrentProgressAmount = 0;
			this._cachedProgress.RequiredProgressAmount = targetsCopy.Count;
			for (int i = 0; i < targetsCopy.Count; i++)
			{
				if (targetsCopy[i].Target.IsOnLand())
				{
					this._cachedProgress.CurrentProgressAmount = this._cachedProgress.CurrentProgressAmount + 1;
				}
			}
		}

		// Token: 0x040002E8 RID: 744
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002E9 RID: 745
		private readonly TextObject _name;

		// Token: 0x040002EA RID: 746
		private readonly TextObject _description;

		// Token: 0x040002EB RID: 747
		private readonly TextObject _targetName;

		// Token: 0x040002EC RID: 748
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001E1 RID: 481
		private class CaptivityCrewmenTarget : MissionObjectiveTarget<Agent>
		{
			// Token: 0x06001AE1 RID: 6881 RVA: 0x000B6C9A File Offset: 0x000B4E9A
			public CaptivityCrewmenTarget(TextObject name, Agent agent) : base(agent)
			{
				this._name = name;
			}

			// Token: 0x06001AE2 RID: 6882 RVA: 0x000B6CAA File Offset: 0x000B4EAA
			public override Vec3 GetGlobalPosition()
			{
				if (Agent.Main == null)
				{
					return Vec3.Invalid;
				}
				return base.Target.Position + base.Target.Frame.rotation.u * 1.5f;
			}

			// Token: 0x06001AE3 RID: 6883 RVA: 0x000B6CE8 File Offset: 0x000B4EE8
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x06001AE4 RID: 6884 RVA: 0x000B6CF0 File Offset: 0x000B4EF0
			public override bool IsActive()
			{
				return !base.Target.IsOnLand();
			}

			// Token: 0x04000DD0 RID: 3536
			private readonly TextObject _name;
		}
	}
}
