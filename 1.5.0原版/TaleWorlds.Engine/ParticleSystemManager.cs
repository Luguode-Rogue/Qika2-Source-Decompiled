using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000073 RID: 115
	public sealed class ParticleSystemManager
	{
		// Token: 0x06000A89 RID: 2697 RVA: 0x0000ABEE File Offset: 0x00008DEE
		public static int GetRuntimeIdByName(string particleSystemName)
		{
			return EngineApplicationInterface.IParticleSystem.GetRuntimeIdByName(particleSystemName);
		}
	}
}
