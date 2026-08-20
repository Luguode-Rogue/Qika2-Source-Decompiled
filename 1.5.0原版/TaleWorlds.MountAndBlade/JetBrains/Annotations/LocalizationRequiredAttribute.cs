using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000DE RID: 222
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
	public sealed class LocalizationRequiredAttribute : Attribute
	{
		// Token: 0x06000908 RID: 2312 RVA: 0x0000F6C2 File Offset: 0x0000D8C2
		public LocalizationRequiredAttribute(bool required)
		{
			this.Required = required;
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0000F6D1 File Offset: 0x0000D8D1
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0000F6D9 File Offset: 0x0000D8D9
		[UsedImplicitly]
		public bool Required { get; set; }

		// Token: 0x0600090B RID: 2315 RVA: 0x0000F6E4 File Offset: 0x0000D8E4
		public override bool Equals(object obj)
		{
			LocalizationRequiredAttribute localizationRequiredAttribute = obj as LocalizationRequiredAttribute;
			return localizationRequiredAttribute != null && localizationRequiredAttribute.Required == this.Required;
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x0000F70B File Offset: 0x0000D90B
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
