using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200036A RID: 874
	public class TacticalRegion : MissionObject
	{
		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x000CDF04 File Offset: 0x000CC104
		// (set) Token: 0x06003265 RID: 12901 RVA: 0x000CDF0C File Offset: 0x000CC10C
		public WorldPosition Position
		{
			get
			{
				return this._position;
			}
			set
			{
				this._position = value;
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x000CDF15 File Offset: 0x000CC115
		// (set) Token: 0x06003267 RID: 12903 RVA: 0x000CDF1D File Offset: 0x000CC11D
		public List<TacticalPosition> LinkedTacticalPositions
		{
			get
			{
				return this._linkedTacticalPositions;
			}
			set
			{
				this._linkedTacticalPositions = value;
			}
		}

		// Token: 0x06003268 RID: 12904 RVA: 0x000CDF28 File Offset: 0x000CC128
		protected internal override void OnInit()
		{
			base.OnInit();
			this._position = new WorldPosition(base.GameEntity.GetScenePointer(), base.GameEntity.GlobalPosition);
		}

		// Token: 0x06003269 RID: 12905 RVA: 0x000CDF64 File Offset: 0x000CC164
		public override void AfterMissionStart()
		{
			base.AfterMissionStart();
			this._linkedTacticalPositions = new List<TacticalPosition>();
			this._linkedTacticalPositions = (from c in base.GameEntity.GetChildren()
			where c.HasScriptOfType<TacticalPosition>()
			select c.GetFirstScriptOfType<TacticalPosition>()).ToList<TacticalPosition>();
		}

		// Token: 0x0600326A RID: 12906 RVA: 0x000CDFE4 File Offset: 0x000CC1E4
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this._position = new WorldPosition(base.GameEntity.GetScenePointer(), UIntPtr.Zero, base.GameEntity.GlobalPosition, false);
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x000CE024 File Offset: 0x000CC224
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this._position.SetVec3(UIntPtr.Zero, base.GameEntity.GlobalPosition, false);
			if (this.IsEditorDebugRingVisible)
			{
				MBEditor.HelpersEnabled();
			}
		}

		// Token: 0x0400154C RID: 5452
		public bool IsEditorDebugRingVisible;

		// Token: 0x0400154D RID: 5453
		private WorldPosition _position;

		// Token: 0x0400154E RID: 5454
		public float radius = 1f;

		// Token: 0x0400154F RID: 5455
		private List<TacticalPosition> _linkedTacticalPositions;

		// Token: 0x04001550 RID: 5456
		public TacticalRegion.TacticalRegionTypeEnum tacticalRegionType;

		// Token: 0x0200064B RID: 1611
		public enum TacticalRegionTypeEnum
		{
			// Token: 0x04002165 RID: 8549
			Forest,
			// Token: 0x04002166 RID: 8550
			DifficultTerrain,
			// Token: 0x04002167 RID: 8551
			Opening
		}
	}
}
