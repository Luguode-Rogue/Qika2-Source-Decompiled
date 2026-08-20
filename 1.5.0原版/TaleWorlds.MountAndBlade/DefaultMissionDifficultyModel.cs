using System;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000201 RID: 513
	public class DefaultMissionDifficultyModel : MissionDifficultyModel
	{
		// Token: 0x06001E03 RID: 7683 RVA: 0x00066E04 File Offset: 0x00065004
		public override float GetDamageMultiplierOfCombatDifficulty(Agent victimAgent, Agent attackerAgent = null)
		{
			float result = 1f;
			victimAgent = (victimAgent.IsMount ? victimAgent.RiderAgent : victimAgent);
			if (victimAgent != null)
			{
				if (victimAgent.IsMainAgent)
				{
					result = Mission.Current.DamageToPlayerMultiplier;
				}
				else
				{
					Mission mission = Mission.Current;
					Agent agent = (mission != null) ? mission.MainAgent : null;
					if (agent != null && victimAgent.IsFriendOf(agent))
					{
						if (attackerAgent != null && attackerAgent == agent)
						{
							result = Mission.Current.DamageFromPlayerToFriendsMultiplier;
						}
						else
						{
							result = Mission.Current.DamageToFriendsMultiplier;
						}
					}
				}
			}
			return result;
		}
	}
}
