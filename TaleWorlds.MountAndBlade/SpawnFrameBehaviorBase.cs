using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002D3 RID: 723
	public abstract class SpawnFrameBehaviorBase
	{
		// Token: 0x060029E9 RID: 10729 RVA: 0x0009E4C9 File Offset: 0x0009C6C9
		public virtual void Initialize()
		{
			this.SpawnPoints = Mission.Current.Scene.FindEntitiesWithTag("spawnpoint");
		}

		// Token: 0x060029EA RID: 10730
		public abstract MatrixFrame GetSpawnFrame(Team team, bool hasMount, bool isInitialSpawn);

		// Token: 0x060029EB RID: 10731 RVA: 0x0009E4E8 File Offset: 0x0009C6E8
		protected MatrixFrame GetSpawnFrameFromSpawnPoints(IList<GameEntity> spawnPointsList, Team team, bool hasMount)
		{
			float num = float.MinValue;
			int index = -1;
			for (int i = 0; i < spawnPointsList.Count; i++)
			{
				float num2 = MBRandom.RandomFloat * 0.2f;
				float num3 = 0f;
				if (hasMount && spawnPointsList[i].HasTag("exclude_mounted"))
				{
					num2 -= 1000f;
				}
				if (!hasMount && spawnPointsList[i].HasTag("exclude_footmen"))
				{
					num2 -= 1000f;
				}
				SpawnFrameBehaviorBase.WeightCache weightCache = SpawnFrameBehaviorBase.WeightCache.CreateDecreasingCache();
				SpawnFrameBehaviorBase.WeightCache weightCache2 = SpawnFrameBehaviorBase.WeightCache.CreateDecreasingCache();
				foreach (Agent agent in Mission.Current.Agents)
				{
					if (!agent.IsMount)
					{
						float length = (agent.Position - spawnPointsList[i].GlobalPosition).Length;
						float num5;
						if (team == null || agent.Team.IsEnemyOf(team))
						{
							float num4 = 3.75f - length * 0.125f;
							num5 = MathF.Tanh(num4 * num4) * -2f + 3.1f - length * 0.0125f - 1f / ((length + 0.0001f) * 0.05f);
						}
						else
						{
							float num6 = 1.8f - length * 0.1f;
							num5 = -MathF.Tanh(num6 * num6) + 1.7f - length * 0.01f - 1f / ((length + 0.0001f) * 0.1f);
						}
						float num8;
						if (num5 >= 0f)
						{
							float num7;
							if (weightCache.CheckAndInsertNewValueIfLower(num5, out num7))
							{
								num3 -= num7;
							}
						}
						else if (weightCache2.CheckAndInsertNewValueIfLower(num5, out num8))
						{
							num3 -= num8;
						}
					}
				}
				if (num3 > 0f)
				{
					num3 /= (float)Mission.Current.Agents.Count;
				}
				num2 += num3;
				if (num2 > num)
				{
					num = num2;
					index = i;
				}
			}
			MatrixFrame globalFrame = spawnPointsList[index].GetGlobalFrame();
			globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			return globalFrame;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x0009E70C File Offset: 0x0009C90C
		public void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
		}

		// Token: 0x04001018 RID: 4120
		private const string ExcludeMountedTag = "exclude_mounted";

		// Token: 0x04001019 RID: 4121
		private const string ExcludeFootmenTag = "exclude_footmen";

		// Token: 0x0400101A RID: 4122
		protected const string SpawnPointTag = "spawnpoint";

		// Token: 0x0400101B RID: 4123
		public IEnumerable<GameEntity> SpawnPoints;

		// Token: 0x020005BB RID: 1467
		private struct WeightCache
		{
			// Token: 0x17000A95 RID: 2709
			private float this[int index]
			{
				get
				{
					switch (index)
					{
					case 0:
						return this._value1;
					case 1:
						return this._value2;
					case 2:
						return this._value3;
					default:
						throw new ArgumentOutOfRangeException();
					}
				}
				set
				{
					switch (index)
					{
					case 0:
						this._value1 = value;
						return;
					case 1:
						this._value2 = value;
						return;
					case 2:
						this._value3 = value;
						return;
					default:
						return;
					}
				}
			}

			// Token: 0x06003EB1 RID: 16049 RVA: 0x000F7629 File Offset: 0x000F5829
			private WeightCache(float value1, float value2, float value3)
			{
				this._value1 = value1;
				this._value2 = value2;
				this._value3 = value3;
			}

			// Token: 0x06003EB2 RID: 16050 RVA: 0x000F7640 File Offset: 0x000F5840
			public static SpawnFrameBehaviorBase.WeightCache CreateDecreasingCache()
			{
				return new SpawnFrameBehaviorBase.WeightCache(float.NaN, float.NaN, float.NaN);
			}

			// Token: 0x06003EB3 RID: 16051 RVA: 0x000F7658 File Offset: 0x000F5858
			public bool CheckAndInsertNewValueIfLower(float value, out float valueDifference)
			{
				int index = 0;
				for (int i = 1; i < 3; i++)
				{
					if (this[i] > this[index])
					{
						index = i;
					}
				}
				if (float.IsNaN(this[index]) || value < this[index])
				{
					valueDifference = (float.IsNaN(this[index]) ? MathF.Abs(value) : (this[index] - value));
					this[index] = value;
					return true;
				}
				valueDifference = float.NaN;
				return false;
			}

			// Token: 0x04001F41 RID: 8001
			private const int Length = 3;

			// Token: 0x04001F42 RID: 8002
			private float _value1;

			// Token: 0x04001F43 RID: 8003
			private float _value2;

			// Token: 0x04001F44 RID: 8004
			private float _value3;
		}
	}
}
