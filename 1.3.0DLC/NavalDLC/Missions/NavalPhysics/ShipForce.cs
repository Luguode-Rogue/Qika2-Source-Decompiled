using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000C5 RID: 197
	public struct ShipForce
	{
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x0007567C File Offset: 0x0007387C
		public bool IsApplicable
		{
			get
			{
				return this.Force.IsValid && this.Force.IsNonZero;
			}
		}

		// Token: 0x06000F0D RID: 3853 RVA: 0x00075698 File Offset: 0x00073898
		public ShipForce(in Vec3 localPosition, in Vec3 force, ShipForce.SourceType source, float gamifiedForceMultiplier)
		{
			this.LocalPosition = localPosition;
			this.Force = new Vec3(force, 0f);
			this.Source = source;
			this.GamifiedForceMultiplier = gamifiedForceMultiplier;
		}

		// Token: 0x06000F0E RID: 3854 RVA: 0x000756CB File Offset: 0x000738CB
		public ShipForce(ShipForce.SourceType source)
		{
			this.LocalPosition = Vec3.Zero;
			this.Force = Vec3.Zero;
			this.Source = source;
			this.GamifiedForceMultiplier = 1f;
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x000756F5 File Offset: 0x000738F5
		public void ComputeRealisticAndGamifiedForceComponents(out Vec3 realisticForce, out Vec3 gamifiedForce)
		{
			realisticForce = this.Force / this.GamifiedForceMultiplier;
			gamifiedForce = realisticForce * (this.GamifiedForceMultiplier - 1f);
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x0007572B File Offset: 0x0007392B
		public static ShipForce None()
		{
			return new ShipForce(ShipForce.SourceType.None);
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x00075733 File Offset: 0x00073933
		public static ShipForce None(ShipForce.SourceType source)
		{
			return new ShipForce(source);
		}

		// Token: 0x04000978 RID: 2424
		public readonly Vec3 LocalPosition;

		// Token: 0x04000979 RID: 2425
		public Vec3 Force;

		// Token: 0x0400097A RID: 2426
		public readonly ShipForce.SourceType Source;

		// Token: 0x0400097B RID: 2427
		public readonly float GamifiedForceMultiplier;

		// Token: 0x02000258 RID: 600
		public enum SourceType
		{
			// Token: 0x040010D3 RID: 4307
			None,
			// Token: 0x040010D4 RID: 4308
			Sail,
			// Token: 0x040010D5 RID: 4309
			Oar,
			// Token: 0x040010D6 RID: 4310
			Rudder
		}
	}
}
