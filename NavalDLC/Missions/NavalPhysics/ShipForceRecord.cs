using System;
using TaleWorlds.Library;

namespace NavalDLC.Missions.NavalPhysics
{
	// Token: 0x020000C6 RID: 198
	public struct ShipForceRecord
	{
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x0007573B File Offset: 0x0007393B
		public bool HasLeftOarForces
		{
			get
			{
				return this.LeftOarForces != null && this.LeftOarForces.Count > 0;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00075755 File Offset: 0x00073955
		public bool HasRightOarForces
		{
			get
			{
				return this.RightOarForces != null && this.RightOarForces.Count > 0;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x0007576F File Offset: 0x0007396F
		public bool HasSailForces
		{
			get
			{
				return this.SailForces != null && this.SailForces.Count > 0;
			}
		}

		// Token: 0x06000F15 RID: 3861 RVA: 0x00075789 File Offset: 0x00073989
		public ShipForceRecord(MBReadOnlyList<ShipForce> leftOarForces, MBReadOnlyList<ShipForce> rightOarForces, in MBReadOnlyList<ShipForce> sailForces, in ShipForce rudderForce)
		{
			this.LeftOarForces = leftOarForces;
			this.RightOarForces = rightOarForces;
			this.SailForces = sailForces;
			this.RudderForce = rudderForce;
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x000757B0 File Offset: 0x000739B0
		public static ShipForceRecord None()
		{
			MBReadOnlyList<ShipForce> leftOarForces = null;
			MBReadOnlyList<ShipForce> rightOarForces = null;
			MBReadOnlyList<ShipForce> mbreadOnlyList = null;
			ShipForce shipForce = ShipForce.None(ShipForce.SourceType.Rudder);
			return new ShipForceRecord(leftOarForces, rightOarForces, ref mbreadOnlyList, ref shipForce);
		}

		// Token: 0x0400097C RID: 2428
		public readonly MBReadOnlyList<ShipForce> LeftOarForces;

		// Token: 0x0400097D RID: 2429
		public readonly MBReadOnlyList<ShipForce> RightOarForces;

		// Token: 0x0400097E RID: 2430
		public readonly MBReadOnlyList<ShipForce> SailForces;

		// Token: 0x0400097F RID: 2431
		public readonly ShipForce RudderForce;
	}
}
