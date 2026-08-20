using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000292 RID: 658
	public class MissionHardBorderPlacer : MissionLogic
	{
		// Token: 0x060024D6 RID: 9430 RVA: 0x000869AC File Offset: 0x00084BAC
		public override void EarlyStart()
		{
			base.EarlyStart();
			Scene scene = base.Mission.Scene;
			GameEntity entity = GameEntity.CreateEmpty(scene, true, true, true);
			scene.FillEntityWithHardBorderPhysicsBarrier(entity);
		}
	}
}
