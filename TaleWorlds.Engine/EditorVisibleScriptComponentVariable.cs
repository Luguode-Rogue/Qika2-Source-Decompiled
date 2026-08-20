using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000087 RID: 135
	public class EditorVisibleScriptComponentVariable : Attribute
	{
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0000D963 File Offset: 0x0000BB63
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x0000D96B File Offset: 0x0000BB6B
		public bool Visible { get; set; }

		// Token: 0x06000C34 RID: 3124 RVA: 0x0000D974 File Offset: 0x0000BB74
		public EditorVisibleScriptComponentVariable(bool visible)
		{
			this.Visible = visible;
		}
	}
}
