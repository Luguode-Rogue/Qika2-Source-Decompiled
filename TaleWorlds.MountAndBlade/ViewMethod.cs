using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002D8 RID: 728
	public class ViewMethod : Attribute
	{
		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06002A2D RID: 10797 RVA: 0x000A11EF File Offset: 0x0009F3EF
		// (set) Token: 0x06002A2E RID: 10798 RVA: 0x000A11F7 File Offset: 0x0009F3F7
		public string Name { get; private set; }

		// Token: 0x06002A2F RID: 10799 RVA: 0x000A1200 File Offset: 0x0009F400
		public ViewMethod(string name)
		{
			this.Name = name;
		}
	}
}
