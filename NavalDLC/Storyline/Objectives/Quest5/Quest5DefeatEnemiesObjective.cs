using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004B RID: 75
	public class Quest5DefeatEnemiesObjective : MissionObjective
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00022499 File Offset: 0x00020699
		public override string UniqueId
		{
			get
			{
				return "quest_5_defeat_enemies_objective";
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x000224A0 File Offset: 0x000206A0
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=camyYPvf}Defeat the Sea Hound fleet", null);
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x000224AD File Offset: 0x000206AD
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=fgshYPOw}Lead your fleet into battle and defeat your foes.", null);
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000224BA File Offset: 0x000206BA
		public Quest5DefeatEnemiesObjective(Mission mission, int phase3TotalEnemyCount) : base(mission)
		{
			this._phase3TotalEnemyCount = phase3TotalEnemyCount;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000224CA File Offset: 0x000206CA
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000224CD File Offset: 0x000206CD
		protected override bool IsCompletionRequirementsMet()
		{
			return (float)Mission.Current.PlayerEnemyTeam.ActiveAgents.Count <= (float)this._phase3TotalEnemyCount * 0.01f;
		}

		// Token: 0x040002AA RID: 682
		private readonly int _phase3TotalEnemyCount;
	}
}
