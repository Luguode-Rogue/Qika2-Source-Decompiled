using System;

namespace NavalDLC.DWA
{
	// Token: 0x02000154 RID: 340
	public struct DWASimulatorParameters
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x0009BEA2 File Offset: 0x0009A0A2
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x0009BEAA File Offset: 0x0009A0AA
		public int NumTimeSamples { get; private set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x0600165A RID: 5722 RVA: 0x0009BEB3 File Offset: 0x0009A0B3
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x0009BEBB File Offset: 0x0009A0BB
		public int SamplesPerSecond { get; private set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x0009BEC4 File Offset: 0x0009A0C4
		// (set) Token: 0x0600165D RID: 5725 RVA: 0x0009BECC File Offset: 0x0009A0CC
		public int AgentsToProcessPerTick { get; private set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600165E RID: 5726 RVA: 0x0009BED5 File Offset: 0x0009A0D5
		// (set) Token: 0x0600165F RID: 5727 RVA: 0x0009BEDD File Offset: 0x0009A0DD
		public int LinearAccelerationResolution { get; private set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001660 RID: 5728 RVA: 0x0009BEE6 File Offset: 0x0009A0E6
		// (set) Token: 0x06001661 RID: 5729 RVA: 0x0009BEEE File Offset: 0x0009A0EE
		public int AngularAccelerationResolution { get; private set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x0009BEF7 File Offset: 0x0009A0F7
		// (set) Token: 0x06001663 RID: 5731 RVA: 0x0009BEFF File Offset: 0x0009A0FF
		public int MaxAgentNeighbors { get; private set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001664 RID: 5732 RVA: 0x0009BF08 File Offset: 0x0009A108
		// (set) Token: 0x06001665 RID: 5733 RVA: 0x0009BF10 File Offset: 0x0009A110
		public int MaxObstacleNeighbors { get; private set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001666 RID: 5734 RVA: 0x0009BF19 File Offset: 0x0009A119
		// (set) Token: 0x06001667 RID: 5735 RVA: 0x0009BF21 File Offset: 0x0009A121
		public bool IgnoreZeroAction { get; private set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001668 RID: 5736 RVA: 0x0009BF2A File Offset: 0x0009A12A
		public int NumLinearAccelerationSamples
		{
			get
			{
				return this._numLinearAccelerationSamples;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001669 RID: 5737 RVA: 0x0009BF32 File Offset: 0x0009A132
		public int NumAngularAccelerationSamples
		{
			get
			{
				return this._numAngularAccelerationSamples;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x0600166A RID: 5738 RVA: 0x0009BF3A File Offset: 0x0009A13A
		public int TotalNumAccelerationSamples
		{
			get
			{
				return this._totalNumAccelerationSamples;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x0600166B RID: 5739 RVA: 0x0009BF42 File Offset: 0x0009A142
		public float TimeHorizon
		{
			get
			{
				return (float)this.NumTimeSamples * this.DeltaTime;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600166C RID: 5740 RVA: 0x0009BF52 File Offset: 0x0009A152
		public float DeltaTime
		{
			get
			{
				return 1f / (float)this.SamplesPerSecond;
			}
		}

		// Token: 0x0600166D RID: 5741 RVA: 0x0009BF64 File Offset: 0x0009A164
		private DWASimulatorParameters(int numTimeSamples, int samplesPerSecond, int agentsToProcessPerTick, int linearAccelerationResolution, int angularAccelerationResolution, bool ignoreZeroAction, int maxAgentNeighbors, int maxObstacleNeighbors, int numLinearAccelerationSamples, int numAngularAccelerationSamples, int totalNumAccelerationSamples, bool requiresUpdate)
		{
			this.NumTimeSamples = numTimeSamples;
			this.SamplesPerSecond = samplesPerSecond;
			this.AgentsToProcessPerTick = agentsToProcessPerTick;
			this.LinearAccelerationResolution = linearAccelerationResolution;
			this.AngularAccelerationResolution = angularAccelerationResolution;
			this.IgnoreZeroAction = ignoreZeroAction;
			this.MaxAgentNeighbors = maxAgentNeighbors;
			this.MaxObstacleNeighbors = maxObstacleNeighbors;
			this._numLinearAccelerationSamples = numLinearAccelerationSamples;
			this._numAngularAccelerationSamples = numAngularAccelerationSamples;
			this._totalNumAccelerationSamples = totalNumAccelerationSamples;
			this._requiresUpdate = requiresUpdate;
		}

		// Token: 0x0600166E RID: 5742 RVA: 0x0009BFCE File Offset: 0x0009A1CE
		public bool CheckRequiresUpdate(bool reset)
		{
			bool requiresUpdate = this._requiresUpdate;
			if (reset)
			{
				this._requiresUpdate = false;
			}
			return requiresUpdate;
		}

		// Token: 0x0600166F RID: 5743 RVA: 0x0009BFE0 File Offset: 0x0009A1E0
		public void SetNumTimeSamples(int numTimeSamples)
		{
			if (this.NumTimeSamples != numTimeSamples)
			{
				this.NumTimeSamples = numTimeSamples;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001670 RID: 5744 RVA: 0x0009BFFF File Offset: 0x0009A1FF
		public void SetSamplesPerSecond(int samplesPerSecond)
		{
			if (this.SamplesPerSecond != samplesPerSecond)
			{
				this.SamplesPerSecond = samplesPerSecond;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x0009C018 File Offset: 0x0009A218
		public void SetAgentsToProcessPerTick(int agentsToProcessPerTick)
		{
			if (this.AgentsToProcessPerTick != agentsToProcessPerTick)
			{
				this.AgentsToProcessPerTick = agentsToProcessPerTick;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001672 RID: 5746 RVA: 0x0009C031 File Offset: 0x0009A231
		public void SetLinearAccelerationResolution(int linearAccelerationResolution)
		{
			if (this.LinearAccelerationResolution != linearAccelerationResolution)
			{
				this.LinearAccelerationResolution = linearAccelerationResolution;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x0009C050 File Offset: 0x0009A250
		public void SetAngularAccelerationResolution(int angularAccelerationResolution)
		{
			if (this.AngularAccelerationResolution != angularAccelerationResolution)
			{
				this.AngularAccelerationResolution = angularAccelerationResolution;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x0009C06F File Offset: 0x0009A26F
		public void SetIgnoreZeroAction(bool ignoreZeroAction)
		{
			if (this.IgnoreZeroAction != ignoreZeroAction)
			{
				this.IgnoreZeroAction = ignoreZeroAction;
				this.RecomputeDerivedParameters();
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001675 RID: 5749 RVA: 0x0009C08E File Offset: 0x0009A28E
		public void SetMaxAgentNeighbors(int maxAgentNeighbors)
		{
			if (this.MaxAgentNeighbors != maxAgentNeighbors)
			{
				this.MaxAgentNeighbors = maxAgentNeighbors;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001676 RID: 5750 RVA: 0x0009C0A7 File Offset: 0x0009A2A7
		public void SetMaxObstacleNeighbors(int maxObstacleNeighbors)
		{
			if (this.MaxObstacleNeighbors != maxObstacleNeighbors)
			{
				this.MaxObstacleNeighbors = maxObstacleNeighbors;
				this._requiresUpdate = true;
			}
		}

		// Token: 0x06001677 RID: 5751 RVA: 0x0009C0C0 File Offset: 0x0009A2C0
		public void CopyFrom(in DWASimulatorParameters otherParameters)
		{
			DWASimulatorParameters dwasimulatorParameters = otherParameters;
			this.SetNumTimeSamples(dwasimulatorParameters.NumTimeSamples);
			dwasimulatorParameters = otherParameters;
			this.SetSamplesPerSecond(dwasimulatorParameters.SamplesPerSecond);
			dwasimulatorParameters = otherParameters;
			this.SetAgentsToProcessPerTick(dwasimulatorParameters.AgentsToProcessPerTick);
			dwasimulatorParameters = otherParameters;
			this.SetLinearAccelerationResolution(dwasimulatorParameters.LinearAccelerationResolution);
			dwasimulatorParameters = otherParameters;
			this.SetAngularAccelerationResolution(dwasimulatorParameters.AngularAccelerationResolution);
			dwasimulatorParameters = otherParameters;
			this.SetIgnoreZeroAction(dwasimulatorParameters.IgnoreZeroAction);
			dwasimulatorParameters = otherParameters;
			this.SetMaxAgentNeighbors(dwasimulatorParameters.MaxAgentNeighbors);
			dwasimulatorParameters = otherParameters;
			this.SetMaxObstacleNeighbors(dwasimulatorParameters.MaxObstacleNeighbors);
		}

		// Token: 0x06001678 RID: 5752 RVA: 0x0009C16D File Offset: 0x0009A36D
		private void RecomputeDerivedParameters()
		{
			DWASimulatorParameters.ComputeDerivedParameters(this.LinearAccelerationResolution, this.AngularAccelerationResolution, this.IgnoreZeroAction, out this._numLinearAccelerationSamples, out this._numAngularAccelerationSamples, out this._totalNumAccelerationSamples);
		}

		// Token: 0x06001679 RID: 5753 RVA: 0x0009C198 File Offset: 0x0009A398
		public static DWASimulatorParameters Create()
		{
			int numLinearAccelerationSamples;
			int numAngularAccelerationSamples;
			int totalNumAccelerationSamples;
			DWASimulatorParameters.ComputeDerivedParameters(3, 3, true, out numLinearAccelerationSamples, out numAngularAccelerationSamples, out totalNumAccelerationSamples);
			return new DWASimulatorParameters(12, 4, 1, 3, 3, true, 3, 3, numLinearAccelerationSamples, numAngularAccelerationSamples, totalNumAccelerationSamples, false);
		}

		// Token: 0x0600167A RID: 5754 RVA: 0x0009C1C5 File Offset: 0x0009A3C5
		public static void ComputeDerivedParameters(int linearAccelerationResolution, int angularAccelerationResolution, bool ignoreZeroAction, out int numLinearAccelerationSamples, out int numAngularAccelerationSamples, out int numTotalAccelerationSamples)
		{
			numLinearAccelerationSamples = 2 * linearAccelerationResolution + 1;
			numAngularAccelerationSamples = 2 * angularAccelerationResolution + 1;
			numTotalAccelerationSamples = numLinearAccelerationSamples * numAngularAccelerationSamples;
			if (ignoreZeroAction)
			{
				numTotalAccelerationSamples--;
			}
		}

		// Token: 0x04000BA8 RID: 2984
		public const int DefaultMaxNumTimeSamples = 12;

		// Token: 0x04000BA9 RID: 2985
		public const int DefaultSamplesPerSecond = 4;

		// Token: 0x04000BAA RID: 2986
		public const int DefaultAgentsToProcessPerTick = 1;

		// Token: 0x04000BAB RID: 2987
		public const int DefaultLinearAccelerationResolution = 3;

		// Token: 0x04000BAC RID: 2988
		public const int DefaultAngularAccelerationResolution = 3;

		// Token: 0x04000BAD RID: 2989
		public const bool DefaultIgnoreZeroAction = true;

		// Token: 0x04000BAE RID: 2990
		public const int DefaultMaxAgentNeighbors = 3;

		// Token: 0x04000BAF RID: 2991
		public const int DefaultMaxObstacleNeighbors = 3;

		// Token: 0x04000BB8 RID: 3000
		private int _numLinearAccelerationSamples;

		// Token: 0x04000BB9 RID: 3001
		private int _numAngularAccelerationSamples;

		// Token: 0x04000BBA RID: 3002
		private int _totalNumAccelerationSamples;

		// Token: 0x04000BBB RID: 3003
		private bool _requiresUpdate;
	}
}
