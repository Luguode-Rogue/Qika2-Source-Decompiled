using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.Objects.Usables
{
	// Token: 0x020003AE RID: 942
	public class RemoveExtraWeaponOnStopUsageComponent : UsableMissionObjectComponent
	{
		// Token: 0x060035AA RID: 13738 RVA: 0x000DD258 File Offset: 0x000DB458
		protected internal override void OnUseStopped(Agent userAgent, bool isSuccessful = true)
		{
			if (!GameNetwork.IsClientOrReplay && !userAgent.Equipment[EquipmentIndex.ExtraWeaponSlot].IsEmpty && !Mission.Current.MissionIsEnding)
			{
				userAgent.Mission.AddTickActionMT(Mission.MissionTickAction.RemoveEquippedWeapon, userAgent, 4, 0);
			}
		}
	}
}
