using System;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200032F RID: 815
	public class CaptureTheFlagCapturePoint
	{
		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x000B326D File Offset: 0x000B146D
		// (set) Token: 0x06002E3C RID: 11836 RVA: 0x000B3275 File Offset: 0x000B1475
		public float Progress { get; set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000B327E File Offset: 0x000B147E
		// (set) Token: 0x06002E3E RID: 11838 RVA: 0x000B3286 File Offset: 0x000B1486
		public CaptureTheFlagFlagDirection Direction { get; set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06002E3F RID: 11839 RVA: 0x000B328F File Offset: 0x000B148F
		// (set) Token: 0x06002E40 RID: 11840 RVA: 0x000B3297 File Offset: 0x000B1497
		public float Speed { get; set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x000B32A0 File Offset: 0x000B14A0
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x000B32A8 File Offset: 0x000B14A8
		public MatrixFrame InitialFlagFrame { get; private set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x000B32B1 File Offset: 0x000B14B1
		// (set) Token: 0x06002E44 RID: 11844 RVA: 0x000B32B9 File Offset: 0x000B14B9
		public GameEntity FlagEntity { get; private set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06002E45 RID: 11845 RVA: 0x000B32C2 File Offset: 0x000B14C2
		// (set) Token: 0x06002E46 RID: 11846 RVA: 0x000B32CA File Offset: 0x000B14CA
		public SynchedMissionObject FlagHolder { get; private set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06002E47 RID: 11847 RVA: 0x000B32D3 File Offset: 0x000B14D3
		// (set) Token: 0x06002E48 RID: 11848 RVA: 0x000B32DB File Offset: 0x000B14DB
		public GameEntity FlagBottomBoundary { get; private set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06002E49 RID: 11849 RVA: 0x000B32E4 File Offset: 0x000B14E4
		// (set) Token: 0x06002E4A RID: 11850 RVA: 0x000B32EC File Offset: 0x000B14EC
		public GameEntity FlagTopBoundary { get; private set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x000B32F5 File Offset: 0x000B14F5
		public BattleSideEnum BattleSide { get; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06002E4C RID: 11852 RVA: 0x000B32FD File Offset: 0x000B14FD
		public int Index { get; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06002E4D RID: 11853 RVA: 0x000B3305 File Offset: 0x000B1505
		// (set) Token: 0x06002E4E RID: 11854 RVA: 0x000B330D File Offset: 0x000B150D
		public bool UpdateFlag { get; set; }

		// Token: 0x06002E4F RID: 11855 RVA: 0x000B3318 File Offset: 0x000B1518
		public CaptureTheFlagCapturePoint(GameEntity flagPole, BattleSideEnum battleSide, int index)
		{
			this.Reset();
			this.BattleSide = battleSide;
			this.Index = index;
			this.FlagHolder = flagPole.CollectChildrenEntitiesWithTag("score_stand").SingleOrDefault<GameEntity>().GetFirstScriptOfType<SynchedMissionObject>();
			this.FlagEntity = GameEntity.CreateFromWeakEntity(this.FlagHolder.GameEntity.GetChildren().Single((WeakGameEntity q) => q.HasTag("flag")));
			this.FlagHolder.GameEntity.SetEntityFlags(this.FlagHolder.GameEntity.EntityFlags | EntityFlags.NoOcclusionCulling);
			this.FlagEntity.EntityFlags |= EntityFlags.NoOcclusionCulling;
			this.FlagBottomBoundary = flagPole.GetChildren().Single((GameEntity q) => q.HasTag("flag_raising_bottom"));
			this.FlagTopBoundary = flagPole.GetChildren().Single((GameEntity q) => q.HasTag("flag_raising_top"));
			MatrixFrame globalFrame = this.FlagHolder.GameEntity.GetGlobalFrame();
			globalFrame.origin.z = this.FlagBottomBoundary.GetGlobalFrame().origin.z;
			this.InitialFlagFrame = globalFrame;
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x000B347B File Offset: 0x000B167B
		public void Reset()
		{
			this.Progress = 0f;
			this.Direction = CaptureTheFlagFlagDirection.None;
			this.Speed = 0f;
			this.UpdateFlag = false;
		}
	}
}
