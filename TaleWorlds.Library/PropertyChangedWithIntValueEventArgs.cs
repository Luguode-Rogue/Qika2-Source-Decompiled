using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200004B RID: 75
	public struct PropertyChangedWithIntValueEventArgs
	{
		// Token: 0x06000266 RID: 614 RVA: 0x00007C23 File Offset: 0x00005E23
		public PropertyChangedWithIntValueEventArgs(string propertyName, int value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00007C33 File Offset: 0x00005E33
		public string PropertyName { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00007C3B File Offset: 0x00005E3B
		public int Value { get; }
	}
}
