using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000052 RID: 82
	public class Quest5ReturnToDeckObjective : MissionObjective
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00022753 File Offset: 0x00020953
		public override string UniqueId
		{
			get
			{
				return "quest_5_return_to_deck_objective";
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0002275A File Offset: 0x0002095A
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=Cvwf3F6h}Return to Gunnar", null);
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x00022767 File Offset: 0x00020967
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=ZRLg1dYM}Leave the hold to talk to Gunnar.", null);
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00022774 File Offset: 0x00020974
		public Quest5ReturnToDeckObjective(Mission mission, GameEntity targetDoorEntity, GameEntity deckSpawnPointEntity) : base(mission)
		{
			this._deckSpawnPointEntity = deckSpawnPointEntity;
			this._targetDoor = new Quest5ReturnToDeckObjective.ReturnToDeckObjectiveTarget(targetDoorEntity);
			base.AddTarget(this._targetDoor);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0002279C File Offset: 0x0002099C
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetDoor != null;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x000227A8 File Offset: 0x000209A8
		protected override bool IsCompletionRequirementsMet()
		{
			if (this._targetDoor != null)
			{
				Agent main = Agent.Main;
				if (main != null && main.IsActive())
				{
					return Agent.Main.Position.Distance(this._deckSpawnPointEntity.GlobalPosition) <= 3f;
				}
			}
			return false;
		}

		// Token: 0x040002B1 RID: 689
		private GameEntity _deckSpawnPointEntity;

		// Token: 0x040002B2 RID: 690
		private Quest5ReturnToDeckObjective.ReturnToDeckObjectiveTarget _targetDoor;

		// Token: 0x020001DC RID: 476
		private class ReturnToDeckObjectiveTarget : MissionObjectiveTarget<GameEntity>
		{
			// Token: 0x06001ACD RID: 6861 RVA: 0x000B6AEF File Offset: 0x000B4CEF
			public ReturnToDeckObjectiveTarget(GameEntity target) : base(target)
			{
			}

			// Token: 0x06001ACE RID: 6862 RVA: 0x000B6AF8 File Offset: 0x000B4CF8
			public override TextObject GetName()
			{
				return new TextObject("{=5MH4xtlD}Gunnar", null);
			}

			// Token: 0x06001ACF RID: 6863 RVA: 0x000B6B05 File Offset: 0x000B4D05
			public override Vec3 GetGlobalPosition()
			{
				return base.Target.GetGlobalFrame().origin + Vec3.Up;
			}

			// Token: 0x06001AD0 RID: 6864 RVA: 0x000B6B21 File Offset: 0x000B4D21
			public override bool IsActive()
			{
				return true;
			}
		}
	}
}
