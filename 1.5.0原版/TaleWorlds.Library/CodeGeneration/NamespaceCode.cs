using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000C5 RID: 197
	public class NamespaceCode
	{
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x000183D4 File Offset: 0x000165D4
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x000183DC File Offset: 0x000165DC
		public string Name { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x000183E5 File Offset: 0x000165E5
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x000183ED File Offset: 0x000165ED
		public List<ClassCode> Classes { get; private set; }

		// Token: 0x06000743 RID: 1859 RVA: 0x000183F6 File Offset: 0x000165F6
		public NamespaceCode()
		{
			this.Classes = new List<ClassCode>();
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0001840C File Offset: 0x0001660C
		public void GenerateInto(CodeGenerationFile codeGenerationFile)
		{
			codeGenerationFile.AddLine("namespace " + this.Name);
			codeGenerationFile.AddLine("{");
			foreach (ClassCode classCode in this.Classes)
			{
				classCode.GenerateInto(codeGenerationFile);
				codeGenerationFile.AddLine("");
			}
			codeGenerationFile.AddLine("}");
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00018494 File Offset: 0x00016694
		public void AddClass(ClassCode clasCode)
		{
			this.Classes.Add(clasCode);
		}
	}
}
