using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020000FF RID: 255
	public class AgentController
	{
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00017219 File Offset: 0x00015419
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00017221 File Offset: 0x00015421
		public Agent Owner { get; set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x0001722A File Offset: 0x0001542A
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x00017232 File Offset: 0x00015432
		public Mission Mission { get; set; }

		// Token: 0x06000C47 RID: 3143 RVA: 0x0001723B File Offset: 0x0001543B
		public virtual void OnInitialize()
		{
		}
	}
}
