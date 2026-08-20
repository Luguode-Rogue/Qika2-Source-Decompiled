using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000050 RID: 80
	public struct PropertyChangedWithVec2ValueEventArgs
	{
		// Token: 0x06000275 RID: 629 RVA: 0x00007CC3 File Offset: 0x00005EC3
		public PropertyChangedWithVec2ValueEventArgs(string propertyName, Vec2 value)
		{
			this.PropertyName = propertyName;
			this.Value = value;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00007CD3 File Offset: 0x00005ED3
		public string PropertyName { get; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00007CDB File Offset: 0x00005EDB
		public Vec2 Value { get; }
	}
}
