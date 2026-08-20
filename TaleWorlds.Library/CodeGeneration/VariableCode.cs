using System;

namespace TaleWorlds.Library.CodeGeneration
{
	// Token: 0x020000C6 RID: 198
	public class VariableCode
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000184A2 File Offset: 0x000166A2
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x000184AA File Offset: 0x000166AA
		public string Name { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x000184B3 File Offset: 0x000166B3
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x000184BB File Offset: 0x000166BB
		public string Type { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x000184C4 File Offset: 0x000166C4
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x000184CC File Offset: 0x000166CC
		public bool IsStatic { get; set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x000184D5 File Offset: 0x000166D5
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x000184DD File Offset: 0x000166DD
		public VariableCodeAccessModifier AccessModifier { get; set; }

		// Token: 0x0600074E RID: 1870 RVA: 0x000184E6 File Offset: 0x000166E6
		public VariableCode()
		{
			this.Type = "System.Object";
			this.Name = "Unnamed variable";
			this.IsStatic = false;
			this.AccessModifier = VariableCodeAccessModifier.Private;
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00018514 File Offset: 0x00016714
		public string GenerateLine()
		{
			string text = "";
			if (this.AccessModifier == VariableCodeAccessModifier.Public)
			{
				text += "public ";
			}
			else if (this.AccessModifier == VariableCodeAccessModifier.Protected)
			{
				text += "protected ";
			}
			else if (this.AccessModifier == VariableCodeAccessModifier.Private)
			{
				text += "private ";
			}
			else if (this.AccessModifier == VariableCodeAccessModifier.Internal)
			{
				text += "internal ";
			}
			if (this.IsStatic)
			{
				text += "static ";
			}
			return string.Concat(new string[]
			{
				text,
				this.Type,
				" ",
				this.Name,
				";"
			});
		}
	}
}
