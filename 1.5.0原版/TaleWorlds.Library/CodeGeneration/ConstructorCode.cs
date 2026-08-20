using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000C0 RID: 192
	public class ConstructorCode
	{
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x00017F2C File Offset: 0x0001612C
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x00017F34 File Offset: 0x00016134
		public string Name { get; set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00017F3D File Offset: 0x0001613D
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x00017F45 File Offset: 0x00016145
		public string MethodSignature { get; set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x00017F4E File Offset: 0x0001614E
		// (set) Token: 0x06000720 RID: 1824 RVA: 0x00017F56 File Offset: 0x00016156
		public string BaseCall { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00017F5F File Offset: 0x0001615F
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00017F67 File Offset: 0x00016167
		public bool IsStatic { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x00017F70 File Offset: 0x00016170
		// (set) Token: 0x06000724 RID: 1828 RVA: 0x00017F78 File Offset: 0x00016178
		public MethodCodeAccessModifier AccessModifier { get; set; }

		// Token: 0x06000725 RID: 1829 RVA: 0x00017F81 File Offset: 0x00016181
		public ConstructorCode()
		{
			this.Name = "UnassignedConstructorName";
			this.MethodSignature = "()";
			this.BaseCall = "";
			this._lines = new List<string>();
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x00017FB8 File Offset: 0x000161B8
		public void GenerateInto(CodeGenerationFile codeGenerationFile)
		{
			string text = "";
			if (this.AccessModifier == MethodCodeAccessModifier.Public)
			{
				text += "public ";
			}
			else if (this.AccessModifier == MethodCodeAccessModifier.Protected)
			{
				text += "protected ";
			}
			else if (this.AccessModifier == MethodCodeAccessModifier.Private)
			{
				text += "private ";
			}
			else if (this.AccessModifier == MethodCodeAccessModifier.Internal)
			{
				text += "internal ";
			}
			if (this.IsStatic)
			{
				text += "static ";
			}
			text = text + this.Name + this.MethodSignature;
			if (!string.IsNullOrEmpty(this.BaseCall))
			{
				text = text + " : base" + this.BaseCall;
			}
			codeGenerationFile.AddLine(text);
			codeGenerationFile.AddLine("{");
			foreach (string line in this._lines)
			{
				codeGenerationFile.AddLine(line);
			}
			codeGenerationFile.AddLine("}");
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x000180D0 File Offset: 0x000162D0
		public void AddLine(string line)
		{
			this._lines.Add(line);
		}

		// Token: 0x04000239 RID: 569
		private List<string> _lines;
	}
}
