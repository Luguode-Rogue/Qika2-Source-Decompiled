using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x0200014D RID: 333
	public struct DWAAgentState
	{
		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x0009A520 File Offset: 0x00098720
		public Vec2 ShapeCenter
		{
			get
			{
				return this.Position + this.Direction * this.ShapeOffset.Y - this.Direction.LeftVec() * this.ShapeOffset.X * this.ShapeHalfSize.X;
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x0009A57E File Offset: 0x0009877E
		public float MaxExtent
		{
			get
			{
				return MathF.Max(this.ShapeHalfSize.x, this.ShapeHalfSize.y);
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06001613 RID: 5651 RVA: 0x0009A59B File Offset: 0x0009879B
		public float MinExtent
		{
			get
			{
				return MathF.Min(this.ShapeHalfSize.x, this.ShapeHalfSize.y);
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06001614 RID: 5652 RVA: 0x0009A5B8 File Offset: 0x000987B8
		public Vec3 Position3D
		{
			get
			{
				return this.Position.ToVec3(this.PositionZ);
			}
		}

		// Token: 0x04000B78 RID: 2936
		public Vec2 Position;

		// Token: 0x04000B79 RID: 2937
		public float PositionZ;

		// Token: 0x04000B7A RID: 2938
		public Vec2 Direction;

		// Token: 0x04000B7B RID: 2939
		public Vec2 LinearVelocity;

		// Token: 0x04000B7C RID: 2940
		public float AngularVelocity;

		// Token: 0x04000B7D RID: 2941
		public float LinearAcceleration;

		// Token: 0x04000B7E RID: 2942
		public float AngularAcceleration;

		// Token: 0x04000B7F RID: 2943
		public Vec2 ShapeOffset;

		// Token: 0x04000B80 RID: 2944
		public Vec2 ShapeHalfSize;
	}
}
