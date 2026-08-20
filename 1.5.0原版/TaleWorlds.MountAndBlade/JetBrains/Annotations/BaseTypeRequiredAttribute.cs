using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000E8 RID: 232
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
	[BaseTypeRequired(typeof(Attribute))]
	public sealed class BaseTypeRequiredAttribute : Attribute
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x0000F783 File Offset: 0x0000D983
		public BaseTypeRequiredAttribute(Type baseType)
		{
			this.BaseTypes = new Type[]
			{
				baseType
			};
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x0000F79B File Offset: 0x0000D99B
		// (set) Token: 0x0600091B RID: 2331 RVA: 0x0000F7A3 File Offset: 0x0000D9A3
		public Type[] BaseTypes { get; private set; }
	}
}
