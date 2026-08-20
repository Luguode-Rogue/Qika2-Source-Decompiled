using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000BD RID: 189
	public class CodeGenerationContext
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00017C56 File Offset: 0x00015E56
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00017C5E File Offset: 0x00015E5E
		public List<NamespaceCode> Namespaces { get; private set; }

		// Token: 0x06000712 RID: 1810 RVA: 0x00017C67 File Offset: 0x00015E67
		public CodeGenerationContext()
		{
			this.Namespaces = new List<NamespaceCode>();
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00017C7C File Offset: 0x00015E7C
		public NamespaceCode FindOrCreateNamespace(string name)
		{
			foreach (NamespaceCode namespaceCode in this.Namespaces)
			{
				if (namespaceCode.Name == name)
				{
					return namespaceCode;
				}
			}
			NamespaceCode namespaceCode2 = new NamespaceCode();
			namespaceCode2.Name = name;
			this.Namespaces.Add(namespaceCode2);
			return namespaceCode2;
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00017CF8 File Offset: 0x00015EF8
		public void GenerateInto(CodeGenerationFile codeGenerationFile)
		{
			foreach (NamespaceCode namespaceCode in this.Namespaces)
			{
				namespaceCode.GenerateInto(codeGenerationFile);
				codeGenerationFile.AddLine("");
			}
		}
	}
}
