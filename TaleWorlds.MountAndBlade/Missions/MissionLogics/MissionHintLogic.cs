using System;
using TaleWorlds.MountAndBlade.Missions.Hints;

namespace TaleWorlds.MountAndBlade.Missions.MissionLogics
{
	// Token: 0x020003EE RID: 1006
	public class MissionHintLogic : MissionLogic
	{
		// Token: 0x140000AF RID: 175
		// (add) Token: 0x06003789 RID: 14217 RVA: 0x000E60D0 File Offset: 0x000E42D0
		// (remove) Token: 0x0600378A RID: 14218 RVA: 0x000E6108 File Offset: 0x000E4308
		public event MissionHintLogic.MissionHintChangedDelegate OnActiveHintChanged;

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600378B RID: 14219 RVA: 0x000E613D File Offset: 0x000E433D
		// (set) Token: 0x0600378C RID: 14220 RVA: 0x000E6145 File Offset: 0x000E4345
		public MissionHint ActiveHint { get; private set; }

		// Token: 0x0600378D RID: 14221 RVA: 0x000E6150 File Offset: 0x000E4350
		public void SetActiveHint(MissionHint hint)
		{
			MissionHint activeHint = this.ActiveHint;
			this.ActiveHint = hint;
			MissionHintLogic.MissionHintChangedDelegate onActiveHintChanged = this.OnActiveHintChanged;
			if (onActiveHintChanged == null)
			{
				return;
			}
			onActiveHintChanged(activeHint, this.ActiveHint);
		}

		// Token: 0x0600378E RID: 14222 RVA: 0x000E6182 File Offset: 0x000E4382
		public void Clear()
		{
			this.SetActiveHint(null);
		}

		// Token: 0x020006A2 RID: 1698
		// (Invoke) Token: 0x0600423F RID: 16959
		public delegate void MissionHintChangedDelegate(MissionHint previousHint, MissionHint newHint);
	}
}
