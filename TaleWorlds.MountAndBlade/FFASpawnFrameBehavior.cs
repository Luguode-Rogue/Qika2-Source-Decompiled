using System;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002D0 RID: 720
	public class FFASpawnFrameBehavior : SpawnFrameBehaviorBase
	{
		// Token: 0x060029DC RID: 10716 RVA: 0x0009DDB5 File Offset: 0x0009BFB5
		public override MatrixFrame GetSpawnFrame(Team team, bool hasMount, bool isInitialSpawn)
		{
			return base.GetSpawnFrameFromSpawnPoints(this.SpawnPoints.ToList<GameEntity>(), null, hasMount);
		}
	}
}
