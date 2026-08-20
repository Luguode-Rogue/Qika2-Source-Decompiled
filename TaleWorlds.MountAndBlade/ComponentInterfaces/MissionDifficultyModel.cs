using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003FD RID: 1021
	public abstract class MissionDifficultyModel : MBGameModel<MissionDifficultyModel>
	{
		// Token: 0x06003806 RID: 14342
		public abstract float GetDamageMultiplierOfCombatDifficulty(Agent victimAgent, Agent attackerAgent = null);
	}
}
