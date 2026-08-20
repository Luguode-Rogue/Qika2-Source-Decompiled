using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D9 RID: 473
	public struct MBParticleSystem
	{
		// Token: 0x06001C52 RID: 7250 RVA: 0x00061AE1 File Offset: 0x0005FCE1
		internal MBParticleSystem(int i)
		{
			this.index = i;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00061AEA File Offset: 0x0005FCEA
		public bool Equals(MBParticleSystem a)
		{
			return this.index == a.index;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x00061AFA File Offset: 0x0005FCFA
		public override int GetHashCode()
		{
			return this.index;
		}

		// Token: 0x04000989 RID: 2441
		private int index;
	}
}
