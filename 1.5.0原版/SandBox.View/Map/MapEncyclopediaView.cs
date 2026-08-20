using System;

namespace SandBox.View.Map
{
	// Token: 0x0200004E RID: 78
	public class MapEncyclopediaView : MapView
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00017C21 File Offset: 0x00015E21
		// (set) Token: 0x06000291 RID: 657 RVA: 0x00017C29 File Offset: 0x00015E29
		public bool IsEncyclopediaOpen { get; protected set; }

		// Token: 0x06000292 RID: 658 RVA: 0x00017C32 File Offset: 0x00015E32
		public virtual void CloseEncyclopedia()
		{
		}
	}
}
