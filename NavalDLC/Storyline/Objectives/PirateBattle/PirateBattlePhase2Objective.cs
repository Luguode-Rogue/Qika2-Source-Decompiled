using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.PirateBattle
{
	// Token: 0x02000063 RID: 99
	public class PirateBattlePhase2Objective : MissionObjective
	{
		// Token: 0x060005EC RID: 1516 RVA: 0x00023488 File Offset: 0x00021688
		public PirateBattlePhase2Objective(Mission mission, PirateBattleMissionController missionController) : base(mission)
		{
			this._name = new TextObject("{=0uxtZE36}Defeat the Reinforcements", null);
			this._description = new TextObject("{=rqhEyQ5L}Attack the second Sea Hounds ship with your allies.", null);
			this._missionController = missionController;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = 0;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x000234DD File Offset: 0x000216DD
		public override string UniqueId
		{
			get
			{
				return "PirateBattlePhase2Objective";
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x000234E4 File Offset: 0x000216E4
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x000234EC File Offset: 0x000216EC
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000234F4 File Offset: 0x000216F4
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000234F7 File Offset: 0x000216F7
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x000234FA File Offset: 0x000216FA
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002D6 RID: 726
		private readonly PirateBattleMissionController _missionController;

		// Token: 0x040002D7 RID: 727
		private readonly TextObject _name;

		// Token: 0x040002D8 RID: 728
		private readonly TextObject _description;

		// Token: 0x040002D9 RID: 729
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
