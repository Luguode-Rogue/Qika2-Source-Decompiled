using System;

namespace TaleWorlds.MountAndBlade.Source.Missions
{
	// Token: 0x020003DA RID: 986
	public class MissionOptionsComponent : MissionLogic
	{
		// Token: 0x140000AD RID: 173
		// (add) Token: 0x060036EE RID: 14062 RVA: 0x000E3DD4 File Offset: 0x000E1FD4
		// (remove) Token: 0x060036EF RID: 14063 RVA: 0x000E3E0C File Offset: 0x000E200C
		public event OnMissionAddOptionsDelegate OnOptionsAdded;

		// Token: 0x060036F0 RID: 14064 RVA: 0x000E3E41 File Offset: 0x000E2041
		public void OnAddOptionsUIHandler()
		{
			if (this.OnOptionsAdded != null)
			{
				this.OnOptionsAdded();
			}
		}
	}
}
