using System;

namespace TaleWorlds.Library
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public struct Vec3i
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x0001575D File Offset: 0x0001395D
		public Vec3i(int x = 0, int y = 0, int z = 0)
		{
			this.X = x;
			this.Y = y;
			this.Z = z;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00015774 File Offset: 0x00013974
		public static bool operator ==(Vec3i v1, Vec3i v2)
		{
			return v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x000157A2 File Offset: 0x000139A2
		public static bool operator !=(Vec3i v1, Vec3i v2)
		{
			return v1.X != v2.X || v1.Y != v2.Y || v1.Z != v2.Z;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000157D3 File Offset: 0x000139D3
		public Vec3 ToVec3()
		{
			return new Vec3((float)this.X, (float)this.Y, (float)this.Z, -1f);
		}

		// Token: 0x170000AE RID: 174
		public int this[int index]
		{
			get
			{
				if (index == 0)
				{
					return this.X;
				}
				if (index != 1)
				{
					return this.Z;
				}
				return this.Y;
			}
			set
			{
				if (index == 0)
				{
					this.X = value;
					return;
				}
				if (index == 1)
				{
					this.Y = value;
					return;
				}
				this.Z = value;
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00015831 File Offset: 0x00013A31
		public static Vec3i operator *(Vec3i v, int mult)
		{
			return new Vec3i(v.X * mult, v.Y * mult, v.Z * mult);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00015850 File Offset: 0x00013A50
		public static Vec3i operator +(Vec3i v1, Vec3i v2)
		{
			return new Vec3i(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001587E File Offset: 0x00013A7E
		public static Vec3i operator -(Vec3i v1, Vec3i v2)
		{
			return new Vec3i(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000158AC File Offset: 0x00013AAC
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && (((Vec3i)obj).X == this.X && ((Vec3i)obj).Y == this.Y) && ((Vec3i)obj).Z == this.Z;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x00015916 File Offset: 0x00013B16
		public override int GetHashCode()
		{
			return (this.X * 397 ^ this.Y) * 397 ^ this.Z;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x00015938 File Offset: 0x00013B38
		public override string ToString()
		{
			return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
			{
				"X",
				this.X,
				"Y",
				this.Y,
				"Z",
				this.Z
			});
		}

		// Token: 0x040001D2 RID: 466
		public int X;

		// Token: 0x040001D3 RID: 467
		public int Y;

		// Token: 0x040001D4 RID: 468
		public int Z;

		// Token: 0x040001D5 RID: 469
		public static readonly Vec3i Zero = new Vec3i(0, 0, 0);
	}
}
