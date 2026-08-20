using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000296 RID: 662
	public struct MissionSpawnSettings
	{
		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x00086A65 File Offset: 0x00084C65
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x00086A6D File Offset: 0x00084C6D
		public float GlobalReinforcementInterval
		{
			get
			{
				return this._globalReinforcementInterval;
			}
			set
			{
				this._globalReinforcementInterval = MathF.Max(value, 1f);
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x00086A80 File Offset: 0x00084C80
		// (set) Token: 0x060024EB RID: 9451 RVA: 0x00086A88 File Offset: 0x00084C88
		public float DefenderAdvantageFactor
		{
			get
			{
				return this._defenderAdvantageFactor;
			}
			set
			{
				this._defenderAdvantageFactor = MathF.Clamp(value, 0.1f, 10f);
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x060024EC RID: 9452 RVA: 0x00086AA0 File Offset: 0x00084CA0
		// (set) Token: 0x060024ED RID: 9453 RVA: 0x00086AA8 File Offset: 0x00084CA8
		public float MaximumBattleSideRatio
		{
			get
			{
				return this._maximumBattleSizeRatio;
			}
			set
			{
				this._maximumBattleSizeRatio = MathF.Clamp(value, 0.5f, 0.99f);
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x00086AC0 File Offset: 0x00084CC0
		// (set) Token: 0x060024EF RID: 9455 RVA: 0x00086AC8 File Offset: 0x00084CC8
		public MissionSpawnSettings.InitialSpawnMethod InitialTroopsSpawnMethod { get; private set; }

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x00086AD1 File Offset: 0x00084CD1
		// (set) Token: 0x060024F1 RID: 9457 RVA: 0x00086AD9 File Offset: 0x00084CD9
		public MissionSpawnSettings.ReinforcementTimingMethod ReinforcementTroopsTimingMethod { get; private set; }

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x00086AE2 File Offset: 0x00084CE2
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x00086AEA File Offset: 0x00084CEA
		public MissionSpawnSettings.ReinforcementSpawnMethod ReinforcementTroopsSpawnMethod { get; private set; }

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x00086AF3 File Offset: 0x00084CF3
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x00086AFB File Offset: 0x00084CFB
		public float ReinforcementBatchPercentage
		{
			get
			{
				return this._reinforcementBatchPercentage;
			}
			set
			{
				this._reinforcementBatchPercentage = MathF.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x00086B13 File Offset: 0x00084D13
		// (set) Token: 0x060024F7 RID: 9463 RVA: 0x00086B1B File Offset: 0x00084D1B
		public float DesiredReinforcementPercentage
		{
			get
			{
				return this._desiredReinforcementPercentage;
			}
			set
			{
				this._desiredReinforcementPercentage = MathF.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x00086B33 File Offset: 0x00084D33
		// (set) Token: 0x060024F9 RID: 9465 RVA: 0x00086B3B File Offset: 0x00084D3B
		public float ReinforcementWavePercentage
		{
			get
			{
				return this._reinforcementWavePercentage;
			}
			set
			{
				this._reinforcementWavePercentage = MathF.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x00086B53 File Offset: 0x00084D53
		// (set) Token: 0x060024FB RID: 9467 RVA: 0x00086B5B File Offset: 0x00084D5B
		public int MaximumReinforcementWaveCount
		{
			get
			{
				return this._maximumReinforcementWaveCount;
			}
			set
			{
				this._maximumReinforcementWaveCount = MathF.Max(value, 0);
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x00086B6A File Offset: 0x00084D6A
		// (set) Token: 0x060024FD RID: 9469 RVA: 0x00086B72 File Offset: 0x00084D72
		public float DefenderReinforcementBatchPercentage
		{
			get
			{
				return this._defenderReinforcementBatchPercentage;
			}
			set
			{
				this._defenderReinforcementBatchPercentage = MathF.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x00086B8A File Offset: 0x00084D8A
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x00086B92 File Offset: 0x00084D92
		public float AttackerReinforcementBatchPercentage
		{
			get
			{
				return this._attackerReinforcementBatchPercentage;
			}
			set
			{
				this._attackerReinforcementBatchPercentage = MathF.Clamp(value, 0f, 1f);
			}
		}

		// Token: 0x06002500 RID: 9472 RVA: 0x00086BAC File Offset: 0x00084DAC
		public MissionSpawnSettings(MissionSpawnSettings.InitialSpawnMethod initialTroopsSpawnMethod, MissionSpawnSettings.ReinforcementTimingMethod reinforcementTimingMethod, MissionSpawnSettings.ReinforcementSpawnMethod reinforcementTroopsSpawnMethod, float globalReinforcementInterval = 0f, float reinforcementBatchPercentage = 0f, float desiredReinforcementPercentage = 0f, float reinforcementWavePercentage = 0f, int maximumReinforcementWaveCount = 0, float defenderReinforcementBatchPercentage = 0f, float attackerReinforcementBatchPercentage = 0f, float defenderAdvantageFactor = 1f, float maximumBattleSizeRatio = 0.75f)
		{
			this = default(MissionSpawnSettings);
			this.InitialTroopsSpawnMethod = initialTroopsSpawnMethod;
			this.ReinforcementTroopsTimingMethod = reinforcementTimingMethod;
			this.ReinforcementTroopsSpawnMethod = reinforcementTroopsSpawnMethod;
			this.GlobalReinforcementInterval = globalReinforcementInterval;
			this.ReinforcementBatchPercentage = reinforcementBatchPercentage;
			this.DesiredReinforcementPercentage = desiredReinforcementPercentage;
			this.ReinforcementWavePercentage = reinforcementWavePercentage;
			this.MaximumReinforcementWaveCount = maximumReinforcementWaveCount;
			this.DefenderReinforcementBatchPercentage = defenderReinforcementBatchPercentage;
			this.AttackerReinforcementBatchPercentage = attackerReinforcementBatchPercentage;
			this.DefenderAdvantageFactor = defenderAdvantageFactor;
			this.MaximumBattleSideRatio = maximumBattleSizeRatio;
		}

		// Token: 0x06002501 RID: 9473 RVA: 0x00086C20 File Offset: 0x00084E20
		public static MissionSpawnSettings CreateDefaultSpawnSettings()
		{
			return new MissionSpawnSettings(MissionSpawnSettings.InitialSpawnMethod.BattleSizeAllocating, MissionSpawnSettings.ReinforcementTimingMethod.GlobalTimer, MissionSpawnSettings.ReinforcementSpawnMethod.Balanced, 10f, 0.05f, 0.166f, 0f, 0, 0f, 0f, 1f, 0.75f);
		}

		// Token: 0x04000E37 RID: 3639
		public const float MinimumReinforcementInterval = 1f;

		// Token: 0x04000E38 RID: 3640
		public const float MinimumDefenderAdvantageFactor = 0.1f;

		// Token: 0x04000E39 RID: 3641
		public const float MaximumDefenderAdvantageFactor = 10f;

		// Token: 0x04000E3A RID: 3642
		public const float MinimumBattleSizeRatioLimit = 0.5f;

		// Token: 0x04000E3B RID: 3643
		public const float MaximumBattleSizeRatioLimit = 0.99f;

		// Token: 0x04000E3C RID: 3644
		public const float DefaultMaximumBattleSizeRatio = 0.75f;

		// Token: 0x04000E3D RID: 3645
		public const float DefaultDefenderAdvantageFactor = 1f;

		// Token: 0x04000E41 RID: 3649
		private float _globalReinforcementInterval;

		// Token: 0x04000E42 RID: 3650
		private float _defenderAdvantageFactor;

		// Token: 0x04000E43 RID: 3651
		private float _maximumBattleSizeRatio;

		// Token: 0x04000E44 RID: 3652
		private float _reinforcementBatchPercentage;

		// Token: 0x04000E45 RID: 3653
		private float _desiredReinforcementPercentage;

		// Token: 0x04000E46 RID: 3654
		private float _reinforcementWavePercentage;

		// Token: 0x04000E47 RID: 3655
		private int _maximumReinforcementWaveCount;

		// Token: 0x04000E48 RID: 3656
		private float _defenderReinforcementBatchPercentage;

		// Token: 0x04000E49 RID: 3657
		private float _attackerReinforcementBatchPercentage;

		// Token: 0x0200056D RID: 1389
		public enum ReinforcementSpawnMethod
		{
			// Token: 0x04001E57 RID: 7767
			Balanced,
			// Token: 0x04001E58 RID: 7768
			Wave,
			// Token: 0x04001E59 RID: 7769
			Fixed
		}

		// Token: 0x0200056E RID: 1390
		public enum ReinforcementTimingMethod
		{
			// Token: 0x04001E5B RID: 7771
			GlobalTimer,
			// Token: 0x04001E5C RID: 7772
			CustomTimer
		}

		// Token: 0x0200056F RID: 1391
		public enum InitialSpawnMethod
		{
			// Token: 0x04001E5E RID: 7774
			BattleSizeAllocating,
			// Token: 0x04001E5F RID: 7775
			FreeAllocation
		}
	}
}
