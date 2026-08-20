using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x0200005A RID: 90
	internal class BurnShipObjective : MissionObjective
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00022BA4 File Offset: 0x00020DA4
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_3_burn_ship_objective";
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00022BAB File Offset: 0x00020DAB
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=Ry0xZCO2}Ram Enemy Ship", null);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x00022BB8 File Offset: 0x00020DB8
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=BHR7DWsG}Destroy the enemy ship by ramming it with your fireship.", null);
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00022BC5 File Offset: 0x00020DC5
		internal BurnShipObjective(Mission mission, MissionShip targetShip) : base(mission)
		{
			this._controller = base.Mission.GetMissionBehavior<BlockedEstuaryMissionController>();
			this._targetShip = targetShip;
			base.AddTarget(new ShipObjectiveTarget(this._targetShip, new TextObject("{=EBLRhSsY}Target Ship", null), false));
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00022C03 File Offset: 0x00020E03
		protected override bool IsActivationRequirementsMet()
		{
			return this._targetShip != null;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00022C0E File Offset: 0x00020E0E
		protected override bool IsCompletionRequirementsMet()
		{
			return this._controller.ShipsCollided;
		}

		// Token: 0x040002BC RID: 700
		private BlockedEstuaryMissionController _controller;

		// Token: 0x040002BD RID: 701
		private MissionShip _targetShip;
	}
}
