using System;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000152 RID: 338
	public class DWAObstacleVertex : IDWAObstacleVertex
	{
		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x0009B4C2 File Offset: 0x000996C2
		int IDWAObstacleVertex.Id
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06001627 RID: 5671 RVA: 0x0009B4CA File Offset: 0x000996CA
		Vec2 IDWAObstacleVertex.Point
		{
			get
			{
				return this.Point;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x0009B4D2 File Offset: 0x000996D2
		float IDWAObstacleVertex.PointZ
		{
			get
			{
				return this.PointZ;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06001629 RID: 5673 RVA: 0x0009B4DA File Offset: 0x000996DA
		public int Id { get; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x0009B4E2 File Offset: 0x000996E2
		// (set) Token: 0x0600162B RID: 5675 RVA: 0x0009B4EA File Offset: 0x000996EA
		public Vec2 Point { get; internal set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x0600162C RID: 5676 RVA: 0x0009B4F4 File Offset: 0x000996F4
		public Vec3 Point3D
		{
			get
			{
				return this.Point.ToVec3(this.PointZ);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x0009B515 File Offset: 0x00099715
		// (set) Token: 0x0600162E RID: 5678 RVA: 0x0009B51D File Offset: 0x0009971D
		public float PointZ { get; internal set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x0009B526 File Offset: 0x00099726
		// (set) Token: 0x06001630 RID: 5680 RVA: 0x0009B52E File Offset: 0x0009972E
		public Vec2 Direction
		{
			get
			{
				return this._direction;
			}
			internal set
			{
				this._direction = value;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06001631 RID: 5681 RVA: 0x0009B537 File Offset: 0x00099737
		// (set) Token: 0x06001632 RID: 5682 RVA: 0x0009B53F File Offset: 0x0009973F
		public DWAObstacleVertex Previous { get; internal set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x0009B548 File Offset: 0x00099748
		// (set) Token: 0x06001634 RID: 5684 RVA: 0x0009B550 File Offset: 0x00099750
		public DWAObstacleVertex Next { get; internal set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x0009B559 File Offset: 0x00099759
		// (set) Token: 0x06001636 RID: 5686 RVA: 0x0009B561 File Offset: 0x00099761
		public bool IsConvex { get; internal set; }

		// Token: 0x06001637 RID: 5687 RVA: 0x0009B56C File Offset: 0x0009976C
		internal DWAObstacleVertex(int id)
		{
			this.Id = id;
			this.Point = Vec2.Invalid;
			this.PointZ = 0f;
			this.Direction = Vec2.Forward;
			this.Previous = null;
			this.Next = null;
			this.IsConvex = false;
		}

		// Token: 0x04000B93 RID: 2963
		private Vec2 _direction;
	}
}
