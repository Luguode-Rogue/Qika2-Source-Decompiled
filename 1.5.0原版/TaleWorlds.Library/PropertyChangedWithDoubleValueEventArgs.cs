using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200004F RID: 79
	public struct PropertyChangedWithDoubleValueEventArgs
	{
		// Token: 0x06000272 RID: 626 RVA: 0x00007CA3 File Offset: 0x00005EA3
		public PropertyChangedWithDoubleValueEventArgs(string propertyName, double value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00007CB3 File Offset: 0x00005EB3
		public string PropertyName { get; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00007CBB File Offset: 0x00005EBB
		public double Value { get; }
	}
}
