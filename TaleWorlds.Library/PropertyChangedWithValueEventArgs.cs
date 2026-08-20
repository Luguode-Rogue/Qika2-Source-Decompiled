using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000049 RID: 73
	public struct PropertyChangedWithValueEventArgs
	{
		// Token: 0x06000260 RID: 608 RVA: 0x00007BE3 File Offset: 0x00005DE3
		public PropertyChangedWithValueEventArgs(string propertyName, object value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00007BF3 File Offset: 0x00005DF3
		public string PropertyName { get; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00007BFB File Offset: 0x00005DFB
		public object Value { get; }
	}
}
