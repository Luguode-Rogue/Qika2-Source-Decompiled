using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace Messages.FromBattleServerManager.ToBattleServer
{
	// Token: 0x020000E6 RID: 230
	[MessageDescription("BattleServerManager", "BattleServer", true)]
	[Serializable]
	public class RequestMaxAllowedPriorityResponse : FunctionResult
	{
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00004E40 File Offset: 0x00003040
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x00004E48 File Offset: 0x00003048
		[JsonProperty]
		public sbyte Priority { get; private set; }

		// Token: 0x06000436 RID: 1078 RVA: 0x00004E51 File Offset: 0x00003051
		public RequestMaxAllowedPriorityResponse()
		{
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00004E59 File Offset: 0x00003059
		public RequestMaxAllowedPriorityResponse(sbyte priority)
		{
			this.Priority = priority;
		}
	}
}
