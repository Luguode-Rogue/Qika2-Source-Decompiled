using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.PirateBattle
{
	// Token: 0x02000061 RID: 97
	public class PirateBattleCutLooseObjective : MissionObjective
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x00023380 File Offset: 0x00021580
		public PirateBattleCutLooseObjective(Mission mission, PirateBattleMissionController missionController) : base(mission)
		{
			this._name = new TextObject("{=KVmdmC4B}Cut Ships Loose", null);
			this._description = new TextObject("{=Sx9IRFbl}Sever the ties between your ships.", null);
			this._missionController = missionController;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = 0;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x000233D5 File Offset: 0x000215D5
		public override string UniqueId
		{
			get
			{
				return "PirateBattleCutLooseObjective";
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x000233DC File Offset: 0x000215DC
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x000233E4 File Offset: 0x000215E4
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x000233EC File Offset: 0x000215EC
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x000233EF File Offset: 0x000215EF
		protected override bool IsCompletionRequirementsMet()
		{
			return this._missionController.HaveAllyShipsBeenCutLoose();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x000233FC File Offset: 0x000215FC
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002CE RID: 718
		private readonly PirateBattleMissionController _missionController;

		// Token: 0x040002CF RID: 719
		private readonly TextObject _name;

		// Token: 0x040002D0 RID: 720
		private readonly TextObject _description;

		// Token: 0x040002D1 RID: 721
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
