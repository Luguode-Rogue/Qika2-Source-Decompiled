using System;
using System.Reflection;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001CA RID: 458
	public class MissionInfo
	{
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x0006062D File Offset: 0x0005E82D
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x00060635 File Offset: 0x0005E835
		public string Name { get; set; }

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x0006063E File Offset: 0x0005E83E
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x00060646 File Offset: 0x0005E846
		public MethodInfo Creator { get; set; }

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x0006064F File Offset: 0x0005E84F
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x00060657 File Offset: 0x0005E857
		public Type Manager { get; set; }

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x00060660 File Offset: 0x0005E860
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x00060668 File Offset: 0x0005E868
		public bool UsableByEditor { get; set; }
	}
}
