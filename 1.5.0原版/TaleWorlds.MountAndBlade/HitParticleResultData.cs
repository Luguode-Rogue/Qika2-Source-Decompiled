using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000197 RID: 407
	[EngineStruct("Hit_particle_result_data", false, null)]
	public struct HitParticleResultData
	{
		// Token: 0x06001585 RID: 5509 RVA: 0x000506E7 File Offset: 0x0004E8E7
		public void Reset()
		{
			this.StartHitParticleIndex = -1;
			this.ContinueHitParticleIndex = -1;
			this.EndHitParticleIndex = -1;
		}

		// Token: 0x0400065B RID: 1627
		public int StartHitParticleIndex;

		// Token: 0x0400065C RID: 1628
		public int ContinueHitParticleIndex;

		// Token: 0x0400065D RID: 1629
		public int EndHitParticleIndex;
	}
}
