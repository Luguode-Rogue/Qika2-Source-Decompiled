using System;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x0200009E RID: 158
	public struct WorldFrame
	{
		// Token: 0x06000F0B RID: 3851 RVA: 0x00011A7C File Offset: 0x0000FC7C
		public WorldFrame(Mat3 rotation, WorldPosition origin)
		{
			this.Rotation = rotation;
			this.Origin = origin;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x00011A8C File Offset: 0x0000FC8C
		public bool IsValid
		{
			get
			{
				return this.Origin.IsValid;
			}
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00011A9C File Offset: 0x0000FC9C
		public MatrixFrame ToGroundMatrixFrame()
		{
			Vec3 groundVec = this.Origin.GetGroundVec3();
			return new MatrixFrame(ref this.Rotation, ref groundVec);
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		public MatrixFrame ToGroundMatrixFrameMT()
		{
			Vec3 groundVec3MT = this.Origin.GetGroundVec3MT();
			return new MatrixFrame(ref this.Rotation, ref groundVec3MT);
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00011AEC File Offset: 0x0000FCEC
		public MatrixFrame ToNavMeshMatrixFrame()
		{
			Vec3 navMeshVec = this.Origin.GetNavMeshVec3();
			return new MatrixFrame(ref this.Rotation, ref navMeshVec);
		}

		// Token: 0x04000208 RID: 520
		public Mat3 Rotation;

		// Token: 0x04000209 RID: 521
		public WorldPosition Origin;

		// Token: 0x0400020A RID: 522
		public static readonly WorldFrame Invalid = new WorldFrame(Mat3.Identity, WorldPosition.Invalid);
	}
}
