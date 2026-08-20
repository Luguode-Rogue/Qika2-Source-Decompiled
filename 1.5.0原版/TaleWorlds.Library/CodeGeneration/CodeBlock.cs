using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000C2 RID: 194
	public class CodeBlock
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001835A File Offset: 0x0001655A
		public List<string> Lines
		{
			get
			{
				return this._lines;
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00018362 File Offset: 0x00016562
		public CodeBlock()
		{
			this._lines = new List<string>();
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00018375 File Offset: 0x00016575
		public void AddLine(string line)
		{
			this._lines.Add(line);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x00018384 File Offset: 0x00016584
		public void AddLines(IEnumerable<string> lines)
		{
			foreach (string item in lines)
			{
				this._lines.Add(item);
			}
		}

		// Token: 0x04000242 RID: 578
		private List<string> _lines;
	}
}
