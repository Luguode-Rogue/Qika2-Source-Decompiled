using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x02000059 RID: 89
	internal class AgentObjectiveTarget : MissionObjectiveTarget
	{
		// Token: 0x060005A4 RID: 1444 RVA: 0x00022B64 File Offset: 0x00020D64
		internal AgentObjectiveTarget(Agent agent)
		{
			this._agent = agent;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00022B73 File Offset: 0x00020D73
		public override Vec3 GetGlobalPosition()
		{
			return this._agent.Position;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x00022B80 File Offset: 0x00020D80
		public override TextObject GetName()
		{
			return this._agent.NameTextObject;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x00022B8D File Offset: 0x00020D8D
		public override bool IsActive()
		{
			return this._agent != null && this._agent.IsActive();
		}

		// Token: 0x040002BB RID: 699
		private readonly Agent _agent;
	}
}
