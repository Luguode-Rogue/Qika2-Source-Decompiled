using System;

namespace TaleWorlds.Library
{
	// Token: 0x0200004C RID: 76
	public struct PropertyChangedWithFloatValueEventArgs
	{
		// Token: 0x06000269 RID: 617 RVA: 0x00007C43 File Offset: 0x00005E43
		public PropertyChangedWithFloatValueEventArgs(string propertyName, float value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00007C53 File Offset: 0x00005E53
		public string PropertyName { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00007C5B File Offset: 0x00005E5B
		public float Value { get; }
	}
}
