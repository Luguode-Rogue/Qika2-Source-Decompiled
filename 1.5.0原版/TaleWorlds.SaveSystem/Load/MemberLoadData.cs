using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x0200003D RID: 61
	internal abstract class MemberLoadData : VariableLoadData
	{
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000C3F0 File Offset: 0x0000A5F0
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000C3F8 File Offset: 0x0000A5F8
		public ObjectLoadData ObjectLoadData { get; private set; }

		// Token: 0x06000267 RID: 615 RVA: 0x0000C401 File Offset: 0x0000A601
		protected MemberLoadData(ObjectLoadData objectLoadData, IReader reader) : base(objectLoadData.Context, reader)
		{
			this.ObjectLoadData = objectLoadData;
		}
	}
}
