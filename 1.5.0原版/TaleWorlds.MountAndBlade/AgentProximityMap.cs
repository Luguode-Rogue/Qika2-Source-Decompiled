using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Missions;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000104 RID: 260
	public class AgentProximityMap
	{
		// Token: 0x06000D40 RID: 3392 RVA: 0x00017CF0 File Offset: 0x00015EF0
		public static bool CanSearchRadius(float searchRadius)
		{
			float num = Mission.Current.ProximityMapMaxSearchRadius();
			return searchRadius <= num;
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00017D10 File Offset: 0x00015F10
		public static AgentProximityMap.ProximityMapSearchStruct BeginSearch(Mission mission, Vec2 searchPos, float searchRadius, bool extendRangeByBiggestAgentCollisionPadding = false)
		{
			if (extendRangeByBiggestAgentCollisionPadding)
			{
				searchRadius += mission.GetBiggestAgentCollisionPadding() + 1f;
			}
			AgentProximityMap.ProximityMapSearchStruct proximityMapSearchStruct = default(AgentProximityMap.ProximityMapSearchStruct);
			float num = mission.ProximityMapMaxSearchRadius();
			proximityMapSearchStruct.LoopAllAgents = (searchRadius > num);
			if (proximityMapSearchStruct.LoopAllAgents)
			{
				proximityMapSearchStruct.SearchStructInternal.SearchPos = searchPos;
				proximityMapSearchStruct.SearchStructInternal.SearchDistSq = searchRadius * searchRadius;
				proximityMapSearchStruct.LastAgentLoopIndex = 0;
				proximityMapSearchStruct.LastFoundAgent = null;
				AgentReadOnlyList agents = mission.Agents;
				while (agents.Count > proximityMapSearchStruct.LastAgentLoopIndex)
				{
					Agent agent = agents[proximityMapSearchStruct.LastAgentLoopIndex];
					if (agent.Position.AsVec2.DistanceSquared(searchPos) <= proximityMapSearchStruct.SearchStructInternal.SearchDistSq)
					{
						proximityMapSearchStruct.LastFoundAgent = agent;
						break;
					}
					proximityMapSearchStruct.LastAgentLoopIndex++;
				}
			}
			else
			{
				proximityMapSearchStruct.SearchStructInternal = mission.ProximityMapBeginSearch(searchPos, searchRadius);
				proximityMapSearchStruct.RefreshLastFoundAgent(mission);
			}
			return proximityMapSearchStruct;
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x00017DFC File Offset: 0x00015FFC
		public static void FindNext(Mission mission, ref AgentProximityMap.ProximityMapSearchStruct searchStruct)
		{
			if (searchStruct.LoopAllAgents)
			{
				searchStruct.LastAgentLoopIndex++;
				searchStruct.LastFoundAgent = null;
				AgentReadOnlyList agents = mission.Agents;
				while (agents.Count > searchStruct.LastAgentLoopIndex)
				{
					Agent agent = agents[searchStruct.LastAgentLoopIndex];
					if (agent.Position.AsVec2.DistanceSquared(searchStruct.SearchStructInternal.SearchPos) <= searchStruct.SearchStructInternal.SearchDistSq)
					{
						searchStruct.LastFoundAgent = agent;
						return;
					}
					searchStruct.LastAgentLoopIndex++;
				}
				return;
			}
			mission.ProximityMapFindNext(ref searchStruct.SearchStructInternal);
			searchStruct.RefreshLastFoundAgent(mission);
		}

		// Token: 0x0200042B RID: 1067
		public struct ProximityMapSearchStruct
		{
			// Token: 0x17000A2F RID: 2607
			// (get) Token: 0x06003888 RID: 14472 RVA: 0x000E862B File Offset: 0x000E682B
			// (set) Token: 0x06003889 RID: 14473 RVA: 0x000E8633 File Offset: 0x000E6833
			public Agent LastFoundAgent { get; internal set; }

			// Token: 0x0600388A RID: 14474 RVA: 0x000E863C File Offset: 0x000E683C
			internal void RefreshLastFoundAgent(Mission mission)
			{
				this.LastFoundAgent = this.SearchStructInternal.GetCurrentAgent(mission);
			}

			// Token: 0x04001946 RID: 6470
			internal AgentProximityMap.ProximityMapSearchStructInternal SearchStructInternal;

			// Token: 0x04001947 RID: 6471
			internal bool LoopAllAgents;

			// Token: 0x04001948 RID: 6472
			internal int LastAgentLoopIndex;
		}

		// Token: 0x0200042C RID: 1068
		[EngineStruct("Managed_proximity_map_search_struct", false, null)]
		[Serializable]
		internal struct ProximityMapSearchStructInternal
		{
			// Token: 0x0600388B RID: 14475 RVA: 0x000E8650 File Offset: 0x000E6850
			internal Agent GetCurrentAgent(Mission mission)
			{
				return mission.FindAgentWithIndex(this.CurrentElementIndex);
			}

			// Token: 0x0400194A RID: 6474
			internal int CurrentElementIndex;

			// Token: 0x0400194B RID: 6475
			internal Vec2i Loc;

			// Token: 0x0400194C RID: 6476
			internal Vec2i GridMin;

			// Token: 0x0400194D RID: 6477
			internal Vec2i GridMax;

			// Token: 0x0400194E RID: 6478
			internal Vec2 SearchPos;

			// Token: 0x0400194F RID: 6479
			internal float SearchDistSq;
		}
	}
}
