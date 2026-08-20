using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200004E RID: 78
	public struct PropertyChangedWithColorValueEventArgs
	{
		// Token: 0x0600026F RID: 623 RVA: 0x00007C83 File Offset: 0x00005E83
		public PropertyChangedWithColorValueEventArgs(string propertyName, Color value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00007C93 File Offset: 0x00005E93
		public string PropertyName { get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00007C9B File Offset: 0x00005E9B
		public Color Value { get; }
	}
}
