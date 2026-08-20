using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200004A RID: 74
	public struct PropertyChangedWithBoolValueEventArgs
	{
		// Token: 0x06000263 RID: 611 RVA: 0x00007C03 File Offset: 0x00005E03
		public PropertyChangedWithBoolValueEventArgs(string propertyName, bool value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00007C13 File Offset: 0x00005E13
		public string PropertyName { get; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00007C1B File Offset: 0x00005E1B
		public bool Value { get; }
	}
}
