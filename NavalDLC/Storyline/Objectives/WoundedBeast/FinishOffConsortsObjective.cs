using System;
using System.Collections.Generic;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.WoundedBeast
{
	// Token: 0x02000045 RID: 69
	internal class FinishOffConsortsObjective : MissionObjective
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x00021E2E File Offset: 0x0002002E
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_2_sink_ship_objective";
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x00021E35 File Offset: 0x00020035
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=seOnzgCs}Defeat Fahda's consorts", null);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x00021E42 File Offset: 0x00020042
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=3lZywscl}Fahda's flagship is going down. Defeat the rest of her fleet.", null);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00021E50 File Offset: 0x00020050
		public FinishOffConsortsObjective(Mission mission, List<MissionShip> targetShips) : base(mission)
		{
			this._targets = targetShips;
			foreach (MissionShip targetShip in this._targets)
			{
				base.AddTarget(new FinishOffConsortsObjective.ShipObjectiveTarget(targetShip, new TextObject("{=UaWgrVnN}Fahda's Consort", null)));
			}
			this._cachedProgress.RequiredProgressAmount = targetShips.Count;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00021ED4 File Offset: 0x000200D4
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00021EDC File Offset: 0x000200DC
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			int num = 0;
			using (List<MissionShip>.Enumerator enumerator = this._targets.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Formation.CountOfUnits == 0)
					{
						num++;
					}
				}
			}
			this._cachedProgress.CurrentProgressAmount = num;
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00021F4C File Offset: 0x0002014C
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00021F4F File Offset: 0x0002014F
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x0400029C RID: 668
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x0400029D RID: 669
		private List<MissionShip> _targets;

		// Token: 0x020001D1 RID: 465
		private class ShipObjectiveTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AA2 RID: 6818 RVA: 0x000B67BA File Offset: 0x000B49BA
			public ShipObjectiveTarget(MissionShip targetShip, TextObject name)
			{
				this.TargetShip = targetShip;
				this._name = name;
			}

			// Token: 0x06001AA3 RID: 6819 RVA: 0x000B67D0 File Offset: 0x000B49D0
			public override Vec3 GetGlobalPosition()
			{
				return this.TargetShip.GameEntity.GlobalPosition;
			}

			// Token: 0x06001AA4 RID: 6820 RVA: 0x000B67F0 File Offset: 0x000B49F0
			public override TextObject GetName()
			{
				return this._name;
			}

			// Token: 0x06001AA5 RID: 6821 RVA: 0x000B67F8 File Offset: 0x000B49F8
			public override bool IsActive()
			{
				return this.TargetShip != null && !this.TargetShip.IsDisabled && !this.TargetShip.IsSinking && this.TargetShip.Formation.CountOfUnits > 0;
			}

			// Token: 0x04000DBC RID: 3516
			public readonly MissionShip TargetShip;

			// Token: 0x04000DBD RID: 3517
			private readonly TextObject _name;
		}
	}
}
