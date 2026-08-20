using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000DF RID: 223
	[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class StringFormatMethodAttribute : Attribute
	{
		// Token: 0x0600090D RID: 2317 RVA: 0x0000F713 File Offset: 0x0000D913
		public StringFormatMethodAttribute(string formatParameterName)
		{
			this.FormatParameterName = formatParameterName;
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0000F722 File Offset: 0x0000D922
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0000F72A File Offset: 0x0000D92A
		[UsedImplicitly]
		public string FormatParameterName { get; private set; }
	}
}
