using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A6 RID: 934
	public class GenericMissionEventScript : ScriptComponentBehavior
	{
		// Token: 0x06003569 RID: 13673 RVA: 0x000DC380 File Offset: 0x000DA580
		public GenericMissionEventScript()
		{
			this.EventId = string.Empty;
			this.Parameter = string.Empty;
			this.IsDisabled = false;
		}

		// Token: 0x0600356A RID: 13674 RVA: 0x000DC3A5 File Offset: 0x000DA5A5
		public GenericMissionEventScript(string eventId, string parameter)
		{
			this.EventId = eventId;
			this.Parameter = parameter;
			this.IsDisabled = false;
		}

		// Token: 0x040016AA RID: 5802
		public string EventId;

		// Token: 0x040016AB RID: 5803
		public string Parameter;

		// Token: 0x040016AC RID: 5804
		[EditableScriptComponentVariable(false, "")]
		public bool IsDisabled;
	}
}
