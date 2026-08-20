using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x0200006E RID: 110
	public class MissionBoundaryWallView : MissionView
	{
		// Token: 0x0600043E RID: 1086 RVA: 0x0001F564 File Offset: 0x0001D764
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			foreach (ICollection<Vec2> boundaryPoints in base.Mission.Boundaries.Values)
			{
				this.CreateBoundaryEntity(boundaryPoints);
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x0001F5C4 File Offset: 0x0001D7C4
		private void CreateBoundaryEntity(ICollection<Vec2> boundaryPoints)
		{
			Mesh mesh = BoundaryWallView.CreateBoundaryMesh(base.Mission.Scene, boundaryPoints, 536918784U);
			if (mesh != null)
			{
				GameEntity gameEntity = GameEntity.CreateEmpty(base.Mission.Scene, true, true, true);
				gameEntity.AddMesh(mesh, true);
				MatrixFrame identity = MatrixFrame.Identity;
				gameEntity.SetGlobalFrame(identity, true);
				gameEntity.Name = "boundary_wall";
				gameEntity.SetMobility(GameEntity.Mobility.Stationary);
				gameEntity.EntityFlags |= EntityFlags.DoNotRenderToEnvmap;
			}
		}
	}
}
