using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000BF RID: 191
	public class CommentSection
	{
		// Token: 0x06000718 RID: 1816 RVA: 0x00017EA8 File Offset: 0x000160A8
		public CommentSection()
		{
			this._lines = new List<string>();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00017EBB File Offset: 0x000160BB
		public void AddCommentLine(string line)
		{
			this._lines.Add(line);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00017ECC File Offset: 0x000160CC
		public void GenerateInto(CodeGenerationFile codeGenerationFile)
		{
			foreach (string str in this._lines)
			{
				codeGenerationFile.AddLine("//" + str);
			}
		}

		// Token: 0x04000233 RID: 563
		private List<string> _lines;
	}
}
