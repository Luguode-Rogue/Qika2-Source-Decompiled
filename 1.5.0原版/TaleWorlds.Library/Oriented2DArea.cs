using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000075 RID: 117
	public struct Oriented2DArea
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x0000EAD8 File Offset: 0x0000CCD8
		public Vec2 GlobalCenter { get; private set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x0000EAE1 File Offset: 0x0000CCE1
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x0000EAE9 File Offset: 0x0000CCE9
		public Vec2 GlobalForward { get; private set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0000EAF2 File Offset: 0x0000CCF2
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x0000EAFA File Offset: 0x0000CCFA
		public Vec2 LocalDimensions { get; private set; }

		// Token: 0x0600042E RID: 1070 RVA: 0x0000EB03 File Offset: 0x0000CD03
		public Oriented2DArea(in Vec2 globalCenter, in Vec2 globalForward, in Vec2 localDimensions)
		{
			this.GlobalCenter = globalCenter;
			this.GlobalForward = globalForward;
			this.LocalDimensions = localDimensions;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000EB29 File Offset: 0x0000CD29
		public void SetGlobalCenter(in Vec2 globalCenter)
		{
			this.GlobalCenter = globalCenter;
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000EB37 File Offset: 0x0000CD37
		public void SetLocalDimensions(in Vec2 localDimensions)
		{
			this.LocalDimensions = localDimensions;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000EB48 File Offset: 0x0000CD48
		public bool Overlaps(in Oriented2DArea otherArea, float clearanceMargin)
		{
			Oriented2DArea.Corners corners = this.GetCorners();
			Oriented2DArea oriented2DArea = otherArea;
			Oriented2DArea.Corners corners2 = oriented2DArea.GetCorners();
			if (!this.IsProjectionOverlap(corners, corners2, this.GlobalForward, clearanceMargin))
			{
				return false;
			}
			Vec2 axis = this.GlobalForward.RightVec();
			if (!this.IsProjectionOverlap(corners, corners2, axis, clearanceMargin))
			{
				return false;
			}
			oriented2DArea = otherArea;
			if (!this.IsProjectionOverlap(corners, corners2, oriented2DArea.GlobalForward, clearanceMargin))
			{
				return false;
			}
			oriented2DArea = otherArea;
			Vec2 axis2 = oriented2DArea.GlobalForward.RightVec();
			return this.IsProjectionOverlap(corners, corners2, axis2, clearanceMargin);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000EBEC File Offset: 0x0000CDEC
		public bool Intersects(in LineSegment2D line, float clearanceMargin)
		{
			Oriented2DArea.Corners corners = this.GetCorners();
			Vec2 axis = this.GlobalForward.RightVec();
			return this.DoesProjectionIntersect(corners, line, this.GlobalForward, clearanceMargin) && this.DoesProjectionIntersect(corners, line, axis, clearanceMargin) && this.DoesProjectionIntersect(corners, line, line.Normal, clearanceMargin);
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000EC40 File Offset: 0x0000CE40
		public Oriented2DArea.Corners GetCorners()
		{
			Vec2 v = this.GlobalForward.RightVec() * (this.LocalDimensions.x * 0.5f);
			Vec2 v2 = this.GlobalForward * (this.LocalDimensions.y * 0.5f);
			Vec2 vec = this.GlobalCenter + v + v2;
			Vec2 vec2 = this.GlobalCenter - v + v2;
			Vec2 vec3 = this.GlobalCenter - v - v2;
			Vec2 vec4 = this.GlobalCenter + v - v2;
			return new Oriented2DArea.Corners(ref vec2, ref vec, ref vec3, ref vec4);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0000ECEC File Offset: 0x0000CEEC
		private bool IsProjectionOverlap(in Oriented2DArea.Corners cornersA, in Oriented2DArea.Corners cornersB, Vec2 axis, float clearanceMargin)
		{
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			for (int i = 0; i < 4; i++)
			{
				Oriented2DArea.Corners corners = cornersA;
				float val = Vec2.DotProduct(corners[i], axis);
				num = Math.Min(num, val);
				num2 = Math.Max(num2, val);
			}
			for (int j = 0; j < 4; j++)
			{
				Oriented2DArea.Corners corners = cornersB;
				float val2 = Vec2.DotProduct(corners[j], axis);
				num3 = Math.Min(num3, val2);
				num4 = Math.Max(num4, val2);
			}
			return num2 + clearanceMargin >= num3 && num4 + clearanceMargin >= num;
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0000ED9C File Offset: 0x0000CF9C
		private bool DoesProjectionIntersect(in Oriented2DArea.Corners cornersOfArea, in LineSegment2D line, Vec2 axis, float clearanceMargin)
		{
			float num = float.MaxValue;
			float num2 = float.MinValue;
			float num3 = float.MaxValue;
			float num4 = float.MinValue;
			for (int i = 0; i < 4; i++)
			{
				Oriented2DArea.Corners corners = cornersOfArea;
				float b = Vec2.DotProduct(corners[i], axis);
				num = MathF.Min(num, b);
				num2 = MathF.Max(num2, b);
			}
			for (int j = 0; j < 2; j++)
			{
				LineSegment2D lineSegment2D = line;
				float b2 = Vec2.DotProduct(lineSegment2D[j], axis);
				num3 = MathF.Min(num3, b2);
				num4 = MathF.Max(num4, b2);
			}
			return num2 + clearanceMargin >= num3 && num4 + clearanceMargin >= num;
		}

		// Token: 0x020000DE RID: 222
		public struct Corners
		{
			// Token: 0x170000FD RID: 253
			// (get) Token: 0x0600078A RID: 1930 RVA: 0x00018FA1 File Offset: 0x000171A1
			// (set) Token: 0x0600078B RID: 1931 RVA: 0x00018FA9 File Offset: 0x000171A9
			public Vec2 TopLeft { get; private set; }

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600078C RID: 1932 RVA: 0x00018FB2 File Offset: 0x000171B2
			// (set) Token: 0x0600078D RID: 1933 RVA: 0x00018FBA File Offset: 0x000171BA
			public Vec2 TopRight { get; private set; }

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600078E RID: 1934 RVA: 0x00018FC3 File Offset: 0x000171C3
			// (set) Token: 0x0600078F RID: 1935 RVA: 0x00018FCB File Offset: 0x000171CB
			public Vec2 BottomLeft { get; private set; }

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000790 RID: 1936 RVA: 0x00018FD4 File Offset: 0x000171D4
			// (set) Token: 0x06000791 RID: 1937 RVA: 0x00018FDC File Offset: 0x000171DC
			public Vec2 BottomRight { get; private set; }

			// Token: 0x06000792 RID: 1938 RVA: 0x00018FE5 File Offset: 0x000171E5
			public Corners(in Vec2 topLeft, in Vec2 topRight, in Vec2 bottomLeft, in Vec2 bottomRight)
			{
				this.TopLeft = topLeft;
				this.TopRight = topRight;
				this.BottomLeft = bottomLeft;
				this.BottomRight = bottomRight;
			}

			// Token: 0x17000101 RID: 257
			public Vec2 this[int index]
			{
				get
				{
					switch (index)
					{
					case 0:
						return this.TopLeft;
					case 1:
						return this.TopRight;
					case 2:
						return this.BottomLeft;
					case 3:
						return this.BottomRight;
					default:
						Debug.FailedAssert("Invalid index", "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.Library\\Oriented2DArea.cs", "Item", 39);
						return Vec2.Invalid;
					}
				}
			}

			// Token: 0x040002DB RID: 731
			public const int Count = 4;
		}
	}
}
