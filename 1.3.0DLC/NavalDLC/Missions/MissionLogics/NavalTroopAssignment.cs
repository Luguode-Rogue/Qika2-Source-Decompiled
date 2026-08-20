using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000DB RID: 219
	internal struct NavalTroopAssignment
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x00081793 File Offset: 0x0007F993
		public bool HasAgent
		{
			get
			{
				return this.Agent != null;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x0008179E File Offset: 0x0007F99E
		public bool IsValid
		{
			get
			{
				return this.Origin != null;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x000817A9 File Offset: 0x0007F9A9
		public int Priority
		{
			get
			{
				return NavalTroopAssignment.GetPriority(this.Origin, this.Agent);
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000817BC File Offset: 0x0007F9BC
		private NavalTroopAssignment(IAgentOriginBase origin, Agent agent = null)
		{
			this.Origin = origin;
			this.Agent = agent;
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000817CC File Offset: 0x0007F9CC
		public bool Equals(in NavalTroopAssignment other)
		{
			return this.Origin == other.Origin && this.Agent == other.Agent;
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x000817EC File Offset: 0x0007F9EC
		public static NavalTroopAssignment Invalid()
		{
			return new NavalTroopAssignment(null, null);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x000817F5 File Offset: 0x0007F9F5
		public static NavalTroopAssignment Create(IAgentOriginBase origin, Agent agent = null)
		{
			return new NavalTroopAssignment(origin, agent);
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00081800 File Offset: 0x0007FA00
		public static int GetPriority(IAgentOriginBase origin, Agent agent = null)
		{
			bool flag = agent != null;
			if ((flag && agent.IsMainAgent) || origin.Troop.IsPlayerCharacter)
			{
				return 4;
			}
			bool isHero = origin.Troop.IsHero;
			if (flag)
			{
				if (!isHero)
				{
					return 2;
				}
				return 3;
			}
			else
			{
				if (!isHero)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x04000A36 RID: 2614
		public readonly IAgentOriginBase Origin;

		// Token: 0x04000A37 RID: 2615
		public readonly Agent Agent;
	}
}
