using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000049 RID: 73
	public class Quest5ClearGuardsObjective : MissionObjective
	{
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x00022139 File Offset: 0x00020339
		public override string UniqueId
		{
			get
			{
				return "quest_5_clear_guards_objective";
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x00022140 File Offset: 0x00020340
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=qc5Ymr0P}Take out the guards", null);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0002214D File Offset: 0x0002034D
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=12lWaxfF}Take out the guards as stealthily as possible.", null);
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0002215A File Offset: 0x0002035A
		public Quest5ClearGuardsObjective(Mission mission, List<Agent> stealthAgents) : base(mission)
		{
			this._stealthAgents = stealthAgents;
			this._requiredProgressAmount = this._stealthAgents.Count;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0002217C File Offset: 0x0002037C
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return new MissionObjectiveProgressInfo
			{
				CurrentProgressAmount = this._requiredProgressAmount - this._stealthAgents.Count,
				RequiredProgressAmount = this._requiredProgressAmount
			};
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x000221B8 File Offset: 0x000203B8
		protected override bool IsActivationRequirementsMet()
		{
			return this._stealthAgents != null;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000221C4 File Offset: 0x000203C4
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._stealthAgents == null)
			{
				return false;
			}
			if (!this._stealthAgents.IsEmpty<Agent>())
			{
				return !this._stealthAgents.AnyQ((Agent a) => a.IsActive());
			}
			return true;
		}

		// Token: 0x040002A5 RID: 677
		private readonly List<Agent> _stealthAgents;

		// Token: 0x040002A6 RID: 678
		private readonly int _requiredProgressAmount;

		// Token: 0x020001D5 RID: 469
		private class ClearGuardObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AB2 RID: 6834 RVA: 0x000B68EB File Offset: 0x000B4AEB
			public ClearGuardObjectiveTarget(Agent target)
			{
				this._target = target;
			}

			// Token: 0x06001AB3 RID: 6835 RVA: 0x000B68FA File Offset: 0x000B4AFA
			public override TextObject GetName()
			{
				return new TextObject("{=1sJcKkVP}Guard", null);
			}

			// Token: 0x06001AB4 RID: 6836 RVA: 0x000B6907 File Offset: 0x000B4B07
			public override Vec3 GetGlobalPosition()
			{
				return this._target.Position + Vec3.Up * 2f;
			}

			// Token: 0x06001AB5 RID: 6837 RVA: 0x000B6928 File Offset: 0x000B4B28
			public override bool IsActive()
			{
				return this._target != null && this._target.IsActive();
			}

			// Token: 0x04000DC1 RID: 3521
			private readonly Agent _target;
		}
	}
}
