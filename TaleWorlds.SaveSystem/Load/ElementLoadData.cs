using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x02000037 RID: 55
	internal class ElementLoadData : VariableLoadData
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000B68F File Offset: 0x0000988F
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000B697 File Offset: 0x00009897
		public ContainerLoadData ContainerLoadData { get; private set; }

		// Token: 0x0600023A RID: 570 RVA: 0x0000B6A0 File Offset: 0x000098A0
		internal ElementLoadData(ContainerLoadData containerLoadData, IReader reader) : base(containerLoadData.Context, reader)
		{
			this.ContainerLoadData = containerLoadData;
		}
	}
}
