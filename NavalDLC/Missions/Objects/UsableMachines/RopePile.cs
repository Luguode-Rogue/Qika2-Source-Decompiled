using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects.UsableMachines
{
	// Token: 0x020000B2 RID: 178
	public class RopePile : ScriptComponentBehavior
	{
		// Token: 0x06000D70 RID: 3440 RVA: 0x00069D67 File Offset: 0x00067F67
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.Tick;
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x00069D74 File Offset: 0x00067F74
		protected override void OnInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
			base.GameEntity.GetFirstMesh().SetupAdditionalBoneBuffer(1);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x00069DA4 File Offset: 0x00067FA4
		protected override void OnTick(float dt)
		{
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			Mat3 mat = new Mat3(ref this.point0, ref this.point1, ref this.point2);
			MatrixFrame matrixFrame = new MatrixFrame(ref mat, ref this.point3);
			firstMesh.SetAdditionalBoneFrame(0, matrixFrame);
			Vec3 vectorArgument = firstMesh.GetVectorArgument();
			vectorArgument.z = this.factor;
			firstMesh.SetVectorArgument(vectorArgument.x, vectorArgument.y, vectorArgument.z, vectorArgument.w);
		}

		// Token: 0x04000848 RID: 2120
		public Vec3 point0 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x04000849 RID: 2121
		public Vec3 point1 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x0400084A RID: 2122
		public Vec3 point2 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x0400084B RID: 2123
		public Vec3 point3 = new Vec3(0f, 0f, 0f, 0f);

		// Token: 0x0400084C RID: 2124
		public float factor;
	}
}
