using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000019 RID: 25
	public class BattleSpawnFrameBehavior : SpawnFrameBehaviorBase
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00006C90 File Offset: 0x00004E90
		public override void Initialize()
		{
			base.Initialize();
			this._spawnPointsOfAttackers = (from x in this.SpawnPoints
			where x.HasTag("attacker")
			select x).ToList<GameEntity>();
			this._spawnPointsOfDefenders = (from x in this.SpawnPoints
			where x.HasTag("defender")
			select x).ToList<GameEntity>();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006D10 File Offset: 0x00004F10
		public override MatrixFrame GetSpawnFrame(Team team, bool hasMount, bool isInitialSpawn)
		{
			List<GameEntity> list = ((team == Mission.Current.AttackerTeam) ? this._spawnPointsOfAttackers : this._spawnPointsOfDefenders).ToList<GameEntity>();
			float num = float.MinValue;
			int index = -1;
			for (int i = 0; i < list.Count; i++)
			{
				float num2 = MBRandom.RandomFloat * 0.2f;
				AgentProximityMap.ProximityMapSearchStruct proximityMapSearchStruct = AgentProximityMap.BeginSearch(Mission.Current, list[i].GlobalPosition.AsVec2, 2f, false);
				while (proximityMapSearchStruct.LastFoundAgent != null)
				{
					float num3 = proximityMapSearchStruct.LastFoundAgent.Position.DistanceSquared(list[i].GlobalPosition);
					if (num3 < 4f)
					{
						float num4 = MathF.Sqrt(num3);
						num2 -= (2f - num4) * 5f;
					}
					AgentProximityMap.FindNext(Mission.Current, ref proximityMapSearchStruct);
				}
				if (hasMount && list[i].HasTag("exclude_mounted"))
				{
					num2 -= 100f;
				}
				if (num2 > num)
				{
					num = num2;
					index = i;
				}
			}
			return list[index].GetGlobalFrame();
		}

		// Token: 0x0400005D RID: 93
		private List<GameEntity> _spawnPointsOfAttackers;

		// Token: 0x0400005E RID: 94
		private List<GameEntity> _spawnPointsOfDefenders;
	}
}
