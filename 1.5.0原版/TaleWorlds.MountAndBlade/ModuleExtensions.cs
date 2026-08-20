using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002DD RID: 733
	public static class ModuleExtensions
	{
		// Token: 0x06002AEF RID: 10991 RVA: 0x000A58D8 File Offset: 0x000A3AD8
		public static IEnumerable<UsableMachine> GetUsedMachines(this Formation formation)
		{
			return from d in formation.Detachments
			select d as UsableMachine into u
			where u != null
			select u;
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x000A5933 File Offset: 0x000A3B33
		public static void StartUsingMachine(this Formation formation, UsableMachine usable, bool isPlayerOrder = false)
		{
			if (isPlayerOrder || (formation.IsAIControlled && !Mission.Current.IsMissionEnding))
			{
				formation.JoinDetachment(usable);
			}
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x000A5953 File Offset: 0x000A3B53
		public static void StopUsingMachine(this Formation formation, UsableMachine usable, bool isPlayerOrder = false)
		{
			if (isPlayerOrder || formation.IsAIControlled)
			{
				formation.LeaveDetachment(usable);
			}
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x000A5967 File Offset: 0x000A3B67
		public static WorldPosition ToWorldPosition(this Vec3 rawPosition)
		{
			return new WorldPosition(Mission.Current.Scene, rawPosition);
		}
	}
}
