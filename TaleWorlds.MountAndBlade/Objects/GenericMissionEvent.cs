using System;
using TaleWorlds.Library.EventSystem;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A5 RID: 933
	public class GenericMissionEvent : EventBase
	{
		// Token: 0x06003568 RID: 13672 RVA: 0x000DC36A File Offset: 0x000DA56A
		public GenericMissionEvent(string eventId, string parameter)
		{
			this.EventId = eventId;
			this.Parameter = parameter;
		}

		// Token: 0x040016A8 RID: 5800
		public readonly string EventId;

		// Token: 0x040016A9 RID: 5801
		public readonly string Parameter;
	}
}
