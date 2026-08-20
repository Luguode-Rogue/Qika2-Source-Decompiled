using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002CA RID: 714
	public interface IAgentVisualCreator
	{
		// Token: 0x06002984 RID: 10628
		IAgentVisual Create(AgentVisualsData data, string name, bool needBatchedVersionForWeaponMeshes, bool forceUseFaceCache);
	}
}
