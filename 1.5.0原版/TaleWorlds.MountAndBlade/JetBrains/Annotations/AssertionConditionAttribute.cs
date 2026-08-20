using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000E2 RID: 226
	[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = false, Inherited = true)]
	public sealed class AssertionConditionAttribute : Attribute
	{
		// Token: 0x06000912 RID: 2322 RVA: 0x0000F743 File Offset: 0x0000D943
		public AssertionConditionAttribute(AssertionConditionType conditionType)
		{
			this.ConditionType = conditionType;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0000F752 File Offset: 0x0000D952
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0000F75A File Offset: 0x0000D95A
		public AssertionConditionType ConditionType { get; private set; }
	}
}
