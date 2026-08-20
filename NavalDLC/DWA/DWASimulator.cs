using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;

namespace NavalDLC.DWA
{
	// Token: 0x02000153 RID: 339
	public class DWASimulator
	{
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001638 RID: 5688 RVA: 0x0009B5BC File Offset: 0x000997BC
		public bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x0009B5C4 File Offset: 0x000997C4
		internal ref readonly DWASimulatorParameters Parameters
		{
			get
			{
				return ref this._parameters;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600163A RID: 5690 RVA: 0x0009B5CC File Offset: 0x000997CC
		public int NumAgents
		{
			get
			{
				return this._agentsData.Count - this._removedAgentIndices.Count;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x0009B5E5 File Offset: 0x000997E5
		public int NumObstacles
		{
			get
			{
				return this._obstaclesData.Count;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x0009B5F2 File Offset: 0x000997F2
		internal MBReadOnlyList<DWAAgent> AgentsIncludingRemoved
		{
			get
			{
				return this._agentsData;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x0009B5FA File Offset: 0x000997FA
		internal MBReadOnlyList<DWAObstacleVertex> Obstacles
		{
			get
			{
				return this._obstaclesData;
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0009B604 File Offset: 0x00099804
		public DWASimulator()
		{
			this._agentsData = new MBList<DWAAgent>();
			this._obstaclesData = new MBList<DWAObstacleVertex>();
			this._obstacleIndices = new MBList<int>();
			this._removedAgentIndices = new MBList<int>();
			DWASimulatorParameters dwasimulatorParameters = DWASimulatorParameters.Create();
			this.SetParameters(dwasimulatorParameters);
			this._kdTree = new DWAKdTree(this);
			this.RunSampleThreadsAuxParallelPredicate = new TWParallel.ParallelForAuxPredicate(this.RunSampleThreadsAuxParallel);
			this._parity = 0;
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x0009B678 File Offset: 0x00099878
		public void SetParameters(in DWASimulatorParameters newParameters)
		{
			this._parameters.CopyFrom(newParameters);
			if (this._parameters.CheckRequiresUpdate(true))
			{
				this._agentsToProcessCount = 0;
				this._agentsToProcess = new DWAAgent[this._parameters.AgentsToProcessPerTick];
				this._currentAgentIndexToProcess = 0;
				this._processThreads = new DWAThread[this._parameters.TotalNumAccelerationSamples];
				for (int i = 0; i < this._processThreads.Length; i++)
				{
					this._processThreads[i] = new DWAThread(i);
				}
				foreach (DWAAgent dwaagent in this._agentsData)
				{
					if (dwaagent != null)
					{
						dwaagent.SetForecastStates(this._parameters.NumTimeSamples);
					}
				}
			}
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0009B750 File Offset: 0x00099950
		public unsafe DWAAgentState GetAgentAgentNeighbor(int agentId, int neighborIndex)
		{
			return *this._agentsData[agentId].AgentNeighbors[neighborIndex].Value.State;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x0009B788 File Offset: 0x00099988
		public IDWAObstacleVertex GetAgentObstacleNeighbor(int agentId, int neighborIndex)
		{
			return this._agentsData[agentId].ObstacleNeighbors[neighborIndex].Value;
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0009B7B4 File Offset: 0x000999B4
		public unsafe DWAAgentState GetAgentState(int agentId)
		{
			return *this._agentsData[agentId].State;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0009B7CC File Offset: 0x000999CC
		public int GetAgentNumAgentNeighbors(int agentId)
		{
			return this._agentsData[agentId].AgentNeighbors.Count;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x0009B7E4 File Offset: 0x000999E4
		public int GetAgentNumObstacleNeighbors(int agentId)
		{
			return this._agentsData[agentId].ObstacleNeighbors.Count;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x0009B7FC File Offset: 0x000999FC
		public IDWAObstacleVertex GetObstacle(int obstacleId)
		{
			return this._obstaclesData[obstacleId];
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x0009B80A File Offset: 0x00099A0A
		public IDWAObstacleVertex GetNextObstacleOfObstacle(int obstacleId)
		{
			return this._obstaclesData[obstacleId].Next;
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x0009B81D File Offset: 0x00099A1D
		public IDWAObstacleVertex GetPrevObstacleOfObstacle(int obstacleId)
		{
			return this._obstaclesData[obstacleId].Previous;
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x0009B830 File Offset: 0x00099A30
		public int AddAgent(IDWAAgentDelegate agentDelegate)
		{
			int num;
			DWAAgent dwaagent;
			if (this._removedAgentIndices.Count > 0)
			{
				num = this._removedAgentIndices.Last<int>();
				this._removedAgentIndices.RemoveAt(this._removedAgentIndices.Count - 1);
				dwaagent = new DWAAgent(this, num, agentDelegate);
				this._agentsData[num] = dwaagent;
			}
			else
			{
				num = this._agentsData.Count;
				dwaagent = new DWAAgent(this, num, agentDelegate);
				this._agentsData.Add(dwaagent);
			}
			dwaagent.SetForecastStates(this._parameters.NumTimeSamples);
			dwaagent.Delegate.Initialize(num);
			return num;
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x0009B8C8 File Offset: 0x00099AC8
		public bool RemoveAgent(IDWAAgentDelegate agentDelegate)
		{
			for (int i = 0; i < this._agentsData.Count; i++)
			{
				if (this._agentsData[i] != null && this.AgentsIncludingRemoved[i].Delegate == agentDelegate)
				{
					this.RemoveAgent(i);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x0009B917 File Offset: 0x00099B17
		public void RemoveAgent(int agentIndex)
		{
			this._agentsData[agentIndex] = null;
			this.InsertRemovedIndex(agentIndex);
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x0009B930 File Offset: 0x00099B30
		public int AddObstacle(MBList<Vec3> vertices)
		{
			if (vertices.Count < 2)
			{
				Debug.FailedAssert("Obstacle vertex count must be greater than one", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\DWACollision\\DWASimulator.cs", "AddObstacle", 329);
				return -1;
			}
			int count = this._obstaclesData.Count;
			for (int i = 0; i < vertices.Count; i++)
			{
				DWAObstacleVertex dwaobstacleVertex = new DWAObstacleVertex(this._obstaclesData.Count);
				dwaobstacleVertex.Point = vertices[i].AsVec2;
				dwaobstacleVertex.PointZ = vertices[i].z;
				if (i != 0)
				{
					dwaobstacleVertex.Previous = this._obstaclesData[this._obstaclesData.Count - 1];
					dwaobstacleVertex.Previous.Next = dwaobstacleVertex;
				}
				if (i == vertices.Count - 1)
				{
					dwaobstacleVertex.Next = this._obstaclesData[count];
					dwaobstacleVertex.Next.Previous = dwaobstacleVertex;
				}
				DWAObstacleVertex dwaobstacleVertex2 = dwaobstacleVertex;
				Vec2 vec = vertices[(i == vertices.Count - 1) ? 0 : (i + 1)].AsVec2 - vertices[i].AsVec2;
				dwaobstacleVertex2.Direction = vec.Normalized();
				if (vertices.Count == 2)
				{
					dwaobstacleVertex.IsConvex = true;
				}
				else
				{
					DWAObstacleVertex dwaobstacleVertex3 = dwaobstacleVertex;
					vec = vertices[(i == 0) ? (vertices.Count - 1) : (i - 1)].AsVec2;
					Vec2 asVec = vertices[i].AsVec2;
					Vec2 asVec2 = vertices[(i == vertices.Count - 1) ? 0 : (i + 1)].AsVec2;
					dwaobstacleVertex3.IsConvex = (MBMath.GetSignedDistanceOfPointToLineSegment(vec, asVec, asVec2) >= 0f);
				}
				this._obstaclesData.Add(dwaobstacleVertex);
			}
			this._obstacleIndices.Add(count);
			return count;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0009BAEC File Offset: 0x00099CEC
		public void Clear()
		{
			this._agentsData.Clear();
			this._obstaclesData.Clear();
			this._obstacleIndices.Clear();
			this._kdTree = new DWAKdTree(this);
			this._removedAgentIndices.Clear();
			this._currentAgentIndexToProcess = 0;
			this._agentsToProcessCount = 0;
			for (int i = 0; i < this._agentsToProcess.Length; i++)
			{
				this._agentsToProcess[i] = null;
			}
			for (int j = 0; j < this._processThreads.Length; j++)
			{
				this._processThreads[j].Clear();
			}
			this._isInitialized = false;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x0009BB84 File Offset: 0x00099D84
		public void Tick(float dt)
		{
			if (this._isInitialized)
			{
				this._kdTree.BuildAgentTree();
				this.ComputeAndUpdateAgentsToProcess(this._parity, ref this._currentAgentIndexToProcess, out this._agentsToProcessCount);
				if (this._agentsToProcessCount > 0)
				{
					this.ComputeAndForecastNeighbors(this._parity);
					foreach (DWAAgent dwaagent in this._agentsToProcess)
					{
						if (dwaagent != null)
						{
							dwaagent.InitializeThreads(this._parameters, this._processThreads);
							dwaagent.ComputeTargetOcclusion();
							TWParallel.For(0, this._processThreads.Length, this.RunSampleThreadsAuxParallelPredicate, 16);
							int num;
							DWAThread dwathread;
							ValueTuple<float, float> valueTuple = dwaagent.SelectAction(this._processThreads, out num, out dwathread);
							float item = valueTuple.Item1;
							float item2 = valueTuple.Item2;
							dwaagent.Delegate.UpdateSelectedAction(item, item2);
						}
					}
				}
				this.ClearProcessThreads();
				this._parity += 1;
			}
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0009BC62 File Offset: 0x00099E62
		public bool QueryVisibility(Vec2 point1, Vec2 point2, float radius)
		{
			return this._kdTree.QueryVisibility(point1, point2, radius);
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x0009BC74 File Offset: 0x00099E74
		private void RunSampleThreadsAuxParallel(int startInclusive, int endExclusive)
		{
			for (int i = startInclusive; i < endExclusive; i++)
			{
				this._processThreads[i].Run();
			}
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x0009BC9A File Offset: 0x00099E9A
		internal void AddObstacleVertex(DWAObstacleVertex newObstacle)
		{
			this._obstaclesData.Add(newObstacle);
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x0009BCA8 File Offset: 0x00099EA8
		internal void ComputeAgentNeighbors(DWAAgent agent, float rangeSq, ushort parity)
		{
			this._kdTree.ComputeAgentNeighbors(agent, rangeSq, parity);
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x0009BCB8 File Offset: 0x00099EB8
		internal void ComputeObstacleNeighbors(DWAAgent agent, float rangeSq)
		{
			this._kdTree.ComputeObstacleNeighbors(agent, rangeSq);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x0009BCC7 File Offset: 0x00099EC7
		internal void Initialize()
		{
			this._kdTree.BuildObstacleTree();
			this._isInitialized = true;
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x0009BCDC File Offset: 0x00099EDC
		private void ComputeAndUpdateAgentsToProcess(ushort parity, ref int currentAgentIndexToProcess, out int agentsToProcessCount)
		{
			agentsToProcessCount = 0;
			if (this._agentsData.Count > 0)
			{
				int num = currentAgentIndexToProcess;
				do
				{
					DWAAgent dwaagent = this._agentsData[currentAgentIndexToProcess];
					if (dwaagent != null && dwaagent.Delegate.CanPlanTrajectory())
					{
						dwaagent.TryUpdateState(parity);
						if (!dwaagent.Delegate.HasArrivedAtTarget())
						{
							this._agentsToProcess[agentsToProcessCount] = dwaagent;
							agentsToProcessCount++;
						}
						else
						{
							dwaagent.Delegate.UpdateSelectedAction(0f, 0f);
						}
					}
					currentAgentIndexToProcess = (currentAgentIndexToProcess + 1) % this._agentsData.Count;
				}
				while (agentsToProcessCount < this._agentsToProcess.Length && currentAgentIndexToProcess != num);
			}
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x0009BD80 File Offset: 0x00099F80
		private void ComputeAndForecastNeighbors(ushort parity)
		{
			for (int i = 0; i < this._agentsToProcessCount; i++)
			{
				this._agentsToProcess[i].ComputeNeighbors(parity);
				foreach (KeyValuePair<float, DWAAgent> keyValuePair in this._agentsToProcess[i].AgentNeighbors)
				{
					DWAAgent value = keyValuePair.Value;
					if (!value.IsForecast)
					{
						value.ForecastTrajectory(this._parameters.DeltaTime, this._parameters.NumTimeSamples);
					}
				}
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x0009BE20 File Offset: 0x0009A020
		private void ClearProcessThreads()
		{
			for (int i = 0; i < this._processThreads.Length; i++)
			{
				this._processThreads[i].Clear();
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x0009BE50 File Offset: 0x0009A050
		private void InsertRemovedIndex(int removedIndex)
		{
			int num = this._removedAgentIndices.BinarySearch(removedIndex, Comparer<int>.Create((int a, int b) => b.CompareTo(a)));
			if (num < 0)
			{
				num = ~num;
			}
			this._removedAgentIndices.Insert(num, removedIndex);
		}

		// Token: 0x04000B9A RID: 2970
		internal const int MaxObstacleVertexCount = 32;

		// Token: 0x04000B9B RID: 2971
		private MBList<DWAAgent> _agentsData;

		// Token: 0x04000B9C RID: 2972
		private MBList<DWAObstacleVertex> _obstaclesData;

		// Token: 0x04000B9D RID: 2973
		private DWAKdTree _kdTree;

		// Token: 0x04000B9E RID: 2974
		private MBList<int> _obstacleIndices;

		// Token: 0x04000B9F RID: 2975
		private MBList<int> _removedAgentIndices;

		// Token: 0x04000BA0 RID: 2976
		private bool _isInitialized;

		// Token: 0x04000BA1 RID: 2977
		private int _currentAgentIndexToProcess;

		// Token: 0x04000BA2 RID: 2978
		private DWAAgent[] _agentsToProcess;

		// Token: 0x04000BA3 RID: 2979
		private int _agentsToProcessCount;

		// Token: 0x04000BA4 RID: 2980
		private DWAThread[] _processThreads;

		// Token: 0x04000BA5 RID: 2981
		private DWASimulatorParameters _parameters;

		// Token: 0x04000BA6 RID: 2982
		private ushort _parity;

		// Token: 0x04000BA7 RID: 2983
		private readonly TWParallel.ParallelForAuxPredicate RunSampleThreadsAuxParallelPredicate;
	}
}
