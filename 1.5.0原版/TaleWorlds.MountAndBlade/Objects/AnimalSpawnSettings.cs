using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.Objects
{
	// Token: 0x020003A1 RID: 929
	public class AnimalSpawnSettings : ScriptComponentBehavior
	{
		// Token: 0x06003543 RID: 13635 RVA: 0x000DBC25 File Offset: 0x000D9E25
		public static void CheckAndSetAnimalAgentFlags(GameEntity spawnEntity, Agent animalAgent)
		{
			if (spawnEntity.HasScriptOfType<AnimalSpawnSettings>() && spawnEntity.GetFirstScriptOfType<AnimalSpawnSettings>().DisableWandering)
			{
				animalAgent.SetAgentFlags(animalAgent.GetAgentFlags() & ~AgentFlag.CanWander);
			}
		}

		// Token: 0x04001699 RID: 5785
		public bool DisableWandering = true;
	}
}
