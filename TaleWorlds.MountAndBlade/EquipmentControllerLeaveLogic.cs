using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000286 RID: 646
	public class EquipmentControllerLeaveLogic : MissionLogic
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002442 RID: 9282 RVA: 0x00082C9B File Offset: 0x00080E9B
		// (set) Token: 0x06002443 RID: 9283 RVA: 0x00082CA3 File Offset: 0x00080EA3
		public bool IsEquipmentSelectionActive { get; private set; }

		// Token: 0x06002444 RID: 9284 RVA: 0x00082CAC File Offset: 0x00080EAC
		public void SetIsEquipmentSelectionActive(bool isActive)
		{
			this.IsEquipmentSelectionActive = isActive;
			Debug.Print("IsEquipmentSelectionActive: " + isActive.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x00082CD7 File Offset: 0x00080ED7
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = !this.IsEquipmentSelectionActive;
			return null;
		}
	}
}
