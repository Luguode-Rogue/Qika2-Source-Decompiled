using System;
using System.Collections.Generic;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000C1 RID: 193
	public class MethodCode
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x000180DE File Offset: 0x000162DE
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x000180E6 File Offset: 0x000162E6
		public string Comment { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x000180EF File Offset: 0x000162EF
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x000180F7 File Offset: 0x000162F7
		public string Name { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00018100 File Offset: 0x00016300
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00018108 File Offset: 0x00016308
		public string MethodSignature { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00018111 File Offset: 0x00016311
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x00018119 File Offset: 0x00016319
		public string ReturnParameter { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00018122 File Offset: 0x00016322
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x0001812A File Offset: 0x0001632A
		public bool IsStatic { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x00018133 File Offset: 0x00016333
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x0001813B File Offset: 0x0001633B
		public MethodCodeAccessModifier AccessModifier { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00018144 File Offset: 0x00016344
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0001814C File Offset: 0x0001634C
		public MethodCodePolymorphismInfo PolymorphismInfo { get; set; }

		// Token: 0x06000736 RID: 1846 RVA: 0x00018155 File Offset: 0x00016355
		public MethodCode()
		{
			this.Name = "UnnamedMethod";
			this.MethodSignature = "()";
			this.PolymorphismInfo = MethodCodePolymorphismInfo.None;
			this.ReturnParameter = "void";
			this._lines = new List<string>();
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x00018190 File Offset: 0x00016390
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
			if (this.PolymorphismInfo == MethodCodePolymorphismInfo.Virtual)
			{
				text += "virtual ";
			}
			else if (this.PolymorphismInfo == MethodCodePolymorphismInfo.Override)
			{
				text += "override ";
			}
			text = string.Concat(new string[]
			{
				text,
				this.ReturnParameter,
				" ",
				this.Name,
				this.MethodSignature
			});
			if (!string.IsNullOrEmpty(this.Comment))
			{
				codeGenerationFile.AddLine(this.Comment);
			}
			codeGenerationFile.AddLine(text);
			codeGenerationFile.AddLine("{");
			foreach (string line in this._lines)
			{
				codeGenerationFile.AddLine(line);
			}
			codeGenerationFile.AddLine("}");
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x000182EC File Offset: 0x000164EC
		public void AddLine(string line)
		{
			this._lines.Add(line);
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x000182FC File Offset: 0x000164FC
		public void AddLines(IEnumerable<string> lines)
		{
			foreach (string item in lines)
			{
				this._lines.Add(item);
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0001834C File Offset: 0x0001654C
		public void AddCodeBlock(CodeBlock codeBlock)
		{
			this.AddLines(codeBlock.Lines);
		}

		// Token: 0x04000241 RID: 577
		private List<string> _lines;
	}
}
