using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200004D RID: 77
	public struct PropertyChangedWithUIntValueEventArgs
	{
		// Token: 0x0600026C RID: 620 RVA: 0x00007C63 File Offset: 0x00005E63
		public PropertyChangedWithUIntValueEventArgs(string propertyName, uint value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00007C73 File Offset: 0x00005E73
		public string PropertyName { get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00007C7B File Offset: 0x00005E7B
		public uint Value { get; }
	}
}
