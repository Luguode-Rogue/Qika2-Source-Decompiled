using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000057 RID: 87
	public class DestroyMangonelsObjective : MissionObjective
	{
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000229B7 File Offset: 0x00020BB7
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_4_destroy_targets_objective";
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x000229BE File Offset: 0x00020BBE
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=ZpuppygP}Destroy the Mangonels", null);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x000229CB File Offset: 0x00020BCB
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=OrI07kdd}Steer the Wasp and destroy the mangonels with your ballista without getting hit yourself", null);
			}
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000229D8 File Offset: 0x00020BD8
		public DestroyMangonelsObjective(Mission mission, MBList<ShipMangonel> targets) : base(mission)
		{
			this._initialTargets = targets.Count;
			this._remainingTargets = targets.Count;
			foreach (ShipMangonel shipMangonel in targets)
			{
				base.AddTarget(new MangonelObjectiveTarget(shipMangonel));
				shipMangonel.DestructionComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnMangonelDestroyed);
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00022A64 File Offset: 0x00020C64
		private void OnMangonelDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			this._remainingTargets--;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x00022A74 File Offset: 0x00020C74
		protected override bool IsActivationRequirementsMet()
		{
			return this._remainingTargets > 0;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00022A7F File Offset: 0x00020C7F
		protected override bool IsCompletionRequirementsMet()
		{
			return this._remainingTargets == 0;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00022A8C File Offset: 0x00020C8C
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return new MissionObjectiveProgressInfo
			{
				CurrentProgressAmount = this._initialTargets - this._remainingTargets,
				RequiredProgressAmount = this._initialTargets
			};
		}

		// Token: 0x040002B8 RID: 696
		private readonly int _initialTargets;

		// Token: 0x040002B9 RID: 697
		private int _remainingTargets;
	}
}
