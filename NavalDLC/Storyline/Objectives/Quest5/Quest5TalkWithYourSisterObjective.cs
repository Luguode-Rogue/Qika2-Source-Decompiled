using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000054 RID: 84
	public class Quest5TalkWithYourSisterObjective : MissionObjective
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0002287D File Offset: 0x00020A7D
		public override string UniqueId
		{
			get
			{
				return "quest_5_talk_with_your_sister_objective";
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00022884 File Offset: 0x00020A84
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=btfAQ47G}Find your sister", null);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00022891 File Offset: 0x00020A91
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=VTjKuGYw}Find your sister in the hold of the prisoner ship.", null);
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0002289E File Offset: 0x00020A9E
		public Quest5TalkWithYourSisterObjective(Mission mission, Agent sister) : base(mission)
		{
			this._target = new Quest5TalkWithYourSisterObjective.TalkWithYourSisterObjectiveTarget(sister);
			base.AddTarget(this._target);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000228BF File Offset: 0x00020ABF
		protected override bool IsActivationRequirementsMet()
		{
			return this._target != null;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000228CA File Offset: 0x00020ACA
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x040002B5 RID: 693
		private Quest5TalkWithYourSisterObjective.TalkWithYourSisterObjectiveTarget _target;

		// Token: 0x020001DE RID: 478
		private class TalkWithYourSisterObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AD5 RID: 6869 RVA: 0x000B6B77 File Offset: 0x000B4D77
			public TalkWithYourSisterObjectiveTarget(Agent sister)
			{
				this.TargetAgent = sister;
			}

			// Token: 0x06001AD6 RID: 6870 RVA: 0x000B6B86 File Offset: 0x000B4D86
			public override TextObject GetName()
			{
				return new TextObject("{=pY5bft0t}Cage for prisoners", null);
			}

			// Token: 0x06001AD7 RID: 6871 RVA: 0x000B6B93 File Offset: 0x000B4D93
			public override Vec3 GetGlobalPosition()
			{
				return this.TargetAgent.GetEyeGlobalPosition();
			}

			// Token: 0x06001AD8 RID: 6872 RVA: 0x000B6BA0 File Offset: 0x000B4DA0
			public override bool IsActive()
			{
				return this.TargetAgent != null && this.TargetAgent.IsActive();
			}

			// Token: 0x04000DCD RID: 3533
			public readonly Agent TargetAgent;
		}
	}
}
