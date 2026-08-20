using System;
using TaleWorlds.Core;
using TaleWorlds.Library.EventSystem;

namespace SandBox.ViewModelCollection.MapSiege
{
	// Token: 0x02000054 RID: 84
	public class PlayerStartEngineConstructionEvent : EventBase
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00014301 File Offset: 0x00012501
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x00014309 File Offset: 0x00012509
		public SiegeEngineType Engine { get; private set; }

		// Token: 0x06000550 RID: 1360 RVA: 0x00014312 File Offset: 0x00012512
		public PlayerStartEngineConstructionEvent(SiegeEngineType engine)
		{
			this.Engine = engine;
		}
	}
}
