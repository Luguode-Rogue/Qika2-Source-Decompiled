using System;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000058 RID: 88
	public class MangonelObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x060005A0 RID: 1440 RVA: 0x00022AC3 File Offset: 0x00020CC3
		public MangonelObjectiveTarget(ShipMangonel shipMangonel)
		{
			this._shipMangonel = shipMangonel;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x00022AD4 File Offset: 0x00020CD4
		public override bool IsActive()
		{
			ShipMangonel shipMangonel = this._shipMangonel;
			if (shipMangonel == null)
			{
				return false;
			}
			DestructableComponent destructionComponent = shipMangonel.DestructionComponent;
			bool? flag = (destructionComponent != null) ? new bool?(destructionComponent.IsDestroyed) : null;
			bool flag2 = false;
			return flag.GetValueOrDefault() == flag2 & flag != null;
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00022B20 File Offset: 0x00020D20
		public override TextObject GetName()
		{
			return new TextObject("{=NbpcDXtJ}Mangonel", null);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00022B30 File Offset: 0x00020D30
		public override Vec3 GetGlobalPosition()
		{
			return this._shipMangonel.GameEntity.GlobalPosition + Vec3.Up * 7f;
		}

		// Token: 0x040002BA RID: 698
		private readonly ShipMangonel _shipMangonel;
	}
}
