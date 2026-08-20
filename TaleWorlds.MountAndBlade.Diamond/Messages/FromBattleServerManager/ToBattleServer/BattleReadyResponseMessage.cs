using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromBattleServerManager.ToBattleServer
{
	// Token: 0x020000E0 RID: 224
	[MessageDescription("BattleServerManager", "BattleServer", true)]
	[Serializable]
	public class BattleReadyResponseMessage : FunctionResult
	{
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00004D27 File Offset: 0x00002F27
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00004D2F File Offset: 0x00002F2F
		[JsonProperty]
		public bool ShouldReportActivities { get; private set; }

		// Token: 0x0600041B RID: 1051 RVA: 0x00004D38 File Offset: 0x00002F38
		public BattleReadyResponseMessage()
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00004D40 File Offset: 0x00002F40
		public BattleReadyResponseMessage(bool shouldReportActivities)
		{
			this.ShouldReportActivities = shouldReportActivities;
		}
	}
}
