using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000048 RID: 72
	public class Quest5CheckInteriorObjective : MissionObjective
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x00022092 File Offset: 0x00020292
		public override string UniqueId
		{
			get
			{
				return "quest_5_check_interior_objective";
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00022099 File Offset: 0x00020299
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=eVJ4HNv1}Enter the hold", null);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000220A6 File Offset: 0x000202A6
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=aKzRozvo}Enter the hold of the ship.", null);
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000220B3 File Offset: 0x000202B3
		public Quest5CheckInteriorObjective(Mission mission, GameEntity targetDoor, GameEntity interiorSpawnPointEntity) : base(mission)
		{
			this._interiorSpawnPointEntity = interiorSpawnPointEntity;
			this._targetDoor = new Quest5CheckInteriorObjective.CheckInteriorObjectiveTarget(targetDoor);
			base.AddTarget(this._targetDoor);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000220DB File Offset: 0x000202DB
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetDoor != null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000220E8 File Offset: 0x000202E8
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._targetDoor != null)
			{
				Agent main = Agent.Main;
				if (main != null && main.IsActive())
				{
					return Agent.Main.Position.Distance(this._interiorSpawnPointEntity.GlobalPosition) <= 3f;
				}
			}
			return false;
		}

		// Token: 0x040002A3 RID: 675
		private readonly GameEntity _interiorSpawnPointEntity;

		// Token: 0x040002A4 RID: 676
		private Quest5CheckInteriorObjective.CheckInteriorObjectiveTarget _targetDoor;

		// Token: 0x020001D4 RID: 468
		private class CheckInteriorObjectiveTarget : MissionObjectiveTarget<GameEntity>
		{
			// Token: 0x06001AAE RID: 6830 RVA: 0x000B68B6 File Offset: 0x000B4AB6
			public CheckInteriorObjectiveTarget(GameEntity target) : base(target)
			{
			}

			// Token: 0x06001AAF RID: 6831 RVA: 0x000B68BF File Offset: 0x000B4ABF
			public override TextObject GetName()
			{
				return new TextObject("{=shipHold}Hold", null);
			}

			// Token: 0x06001AB0 RID: 6832 RVA: 0x000B68CC File Offset: 0x000B4ACC
			public override Vec3 GetGlobalPosition()
			{
				return base.Target.GetGlobalFrame().origin + Vec3.Up;
			}

			// Token: 0x06001AB1 RID: 6833 RVA: 0x000B68E8 File Offset: 0x000B4AE8
			public override bool IsActive()
			{
				return true;
			}
		}
	}
}
