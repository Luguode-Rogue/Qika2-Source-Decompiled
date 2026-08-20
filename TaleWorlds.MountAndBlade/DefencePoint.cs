using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000331 RID: 817
	public class DefencePoint : ScriptComponentBehavior
	{
		// Token: 0x06002E58 RID: 11864 RVA: 0x000B3543 File Offset: 0x000B1743
		public void AddDefender(Agent defender)
		{
			this.defenders.Add(defender);
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x000B3551 File Offset: 0x000B1751
		public bool RemoveDefender(Agent defender)
		{
			return this.defenders.Remove(defender);
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x000B355F File Offset: 0x000B175F
		public IEnumerable<Agent> Defenders
		{
			get
			{
				return this.defenders;
			}
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x000B3568 File Offset: 0x000B1768
		public void PurgeInactiveDefenders()
		{
			foreach (Agent defender in (from d in this.defenders
			where !d.IsActive()
			select d).ToList<Agent>())
			{
				this.RemoveDefender(defender);
			}
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x000B35E8 File Offset: 0x000B17E8
		private MatrixFrame GetPosition(int index)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 f = globalFrame.rotation.f;
			f.Normalize();
			globalFrame.origin -= f * (float)index * ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRadius) * 2f * 1.5f;
			return globalFrame;
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x000B3658 File Offset: 0x000B1858
		public MatrixFrame GetVacantPosition(Agent a)
		{
			Mission mission = Mission.Current;
			Team team = mission.Teams.First((Team t) => t.Side == this.Side);
			for (int i = 0; i < 100; i++)
			{
				MatrixFrame position = this.GetPosition(i);
				Agent closestAllyAgent = mission.GetClosestAllyAgent(team, position.origin, ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRadius));
				if (closestAllyAgent == null || closestAllyAgent == a)
				{
					return position;
				}
			}
			Debug.FailedAssert("Couldn't find a vacant position", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Objects\\DefencePoint.cs", "GetVacantPosition", 73);
			return MatrixFrame.Identity;
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x000B36D8 File Offset: 0x000B18D8
		public int CountOccupiedDefenderPositions()
		{
			Mission mission = Mission.Current;
			Team team = mission.Teams.First((Team t) => t.Side == this.Side);
			for (int i = 0; i < 100; i++)
			{
				MatrixFrame position = this.GetPosition(i);
				if (mission.GetClosestAllyAgent(team, position.origin, ManagedParameters.Instance.GetManagedParameter(ManagedParametersEnum.BipedalRadius)) == null)
				{
					return i;
				}
			}
			return 100;
		}

		// Token: 0x04001255 RID: 4693
		private List<Agent> defenders = new List<Agent>();

		// Token: 0x04001256 RID: 4694
		public BattleSideEnum Side;
	}
}
