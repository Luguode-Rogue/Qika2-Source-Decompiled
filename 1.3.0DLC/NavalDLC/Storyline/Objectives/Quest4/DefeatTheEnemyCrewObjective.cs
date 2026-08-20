using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000056 RID: 86
	public class DefeatTheEnemyCrewObjective : MissionObjective
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x00022970 File Offset: 0x00020B70
		public DefeatTheEnemyCrewObjective(Mission mission) : base(mission)
		{
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00022979 File Offset: 0x00020B79
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_4_defeat_the_enemy_crew_objective";
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00022980 File Offset: 0x00020B80
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=7OeuYDQS}Defeat the Enemy Crew", null);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0002298D File Offset: 0x00020B8D
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=aImP2qRA}Defeat Crusas’ men in the battle aboard the floating fortress", null);
			}
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0002299A File Offset: 0x00020B9A
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0002299D File Offset: 0x00020B9D
		protected override bool IsCompletionRequirementsMet()
		{
			return base.Mission.PlayerEnemyTeam.ActiveAgents.Count == 0;
		}
	}
}
