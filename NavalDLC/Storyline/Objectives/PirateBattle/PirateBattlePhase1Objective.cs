using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.PirateBattle
{
	// Token: 0x02000062 RID: 98
	public class PirateBattlePhase1Objective : MissionObjective
	{
		// Token: 0x060005E5 RID: 1509 RVA: 0x00023404 File Offset: 0x00021604
		public PirateBattlePhase1Objective(Mission mission, PirateBattleMissionController missionController) : base(mission)
		{
			this._name = new TextObject("{=wKBtraSp}Defeat the Sea Hounds", null);
			this._description = new TextObject("{=uPJWFjM8}Board the enemy ship and defeat their troops.", null);
			this._missionController = missionController;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = 0;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00023459 File Offset: 0x00021659
		public override string UniqueId
		{
			get
			{
				return "PirateBattlePhase1Objective";
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00023460 File Offset: 0x00021660
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00023468 File Offset: 0x00021668
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00023470 File Offset: 0x00021670
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00023473 File Offset: 0x00021673
		protected override bool IsCompletionRequirementsMet()
		{
			return this._missionController.IsFirstShipCleared;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00023480 File Offset: 0x00021680
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002D2 RID: 722
		private readonly PirateBattleMissionController _missionController;

		// Token: 0x040002D3 RID: 723
		private readonly TextObject _name;

		// Token: 0x040002D4 RID: 724
		private readonly TextObject _description;

		// Token: 0x040002D5 RID: 725
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}
