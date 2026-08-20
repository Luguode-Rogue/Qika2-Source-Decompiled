using System;

namespace TaleWorlds.Library
{
	// Token: 0x020000A8 RID: 168
	public class VirtualFileAttribute : Attribute
	{
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x000165F8 File Offset: 0x000147F8
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00016600 File Offset: 0x00014800
		public string Name { get; private set; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00016609 File Offset: 0x00014809
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00016611 File Offset: 0x00014811
		public string Content { get; private set; }

		// Token: 0x0600066A RID: 1642 RVA: 0x0001661A File Offset: 0x0001481A
		public VirtualFileAttribute(string name, string content)
		{
			this.Name = name;
			this.Content = content;
		}
	}
}
