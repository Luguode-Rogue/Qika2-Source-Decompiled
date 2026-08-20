using System;
using System.Collections.Generic;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x02000099 RID: 153
	[ScriptComponentParams("ship_visual_only", "")]
	public class CosmeticRopeManager : ScriptComponentBehavior
	{
		// Token: 0x06000AEE RID: 2798 RVA: 0x0004DBC8 File Offset: 0x0004BDC8
		protected override void OnEditorInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0004DBD0 File Offset: 0x0004BDD0
		protected override void OnInit()
		{
			this.FetchEntities();
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0004DBD8 File Offset: 0x0004BDD8
		protected override void OnEditorTick(float dt)
		{
			this.FetchEntities();
			this.HandleLOD();
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0004DBE6 File Offset: 0x0004BDE6
		protected override void OnTickParallel(float dt)
		{
			this.HandleLOD();
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0004DBEE File Offset: 0x0004BDEE
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x0004DBF4 File Offset: 0x0004BDF4
		private void FetchEntities()
		{
			if (!base.GameEntity.IsInEditorScene())
			{
				base.GameEntity.SetEntityFlags(base.GameEntity.EntityFlags | EntityFlags.DoNotTick);
			}
			this._cosmeticsRopeSegments.Clear();
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				WeakGameEntity firstChildEntityWithTag = weakGameEntity.GetFirstChildEntityWithTag("simple_rope_start");
				if (firstChildEntityWithTag.IsValid)
				{
					RopeSegment firstScriptOfType = firstChildEntityWithTag.GetFirstScriptOfType<RopeSegment>();
					if (firstScriptOfType != null)
					{
						this._cosmeticsRopeSegments.Add(firstScriptOfType);
					}
				}
			}
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x0004DCB0 File Offset: 0x0004BEB0
		private void HandleLOD()
		{
			Vec3 lastFinalRenderCameraPositionOfScene = base.GameEntity.GetLastFinalRenderCameraPositionOfScene();
			Vec3 origin = base.GameEntity.GetGlobalFrame().origin;
			float num = lastFinalRenderCameraPositionOfScene.DistanceSquared(origin);
			bool flag = num > 10000f;
			bool flag2 = num > 2025f;
			if (this._ropesWereInvisibleLastFrame != flag || this._lodCheckFirstFrame)
			{
				base.GameEntity.SetVisibilityExcludeParents(!flag);
			}
			if (this._ropesWereLinearLastFrame != flag2 || this._lodCheckFirstFrame)
			{
				foreach (RopeSegment ropeSegment in this._cosmeticsRopeSegments)
				{
					ropeSegment.SetLinearMode(flag2);
				}
			}
			this._ropesWereInvisibleLastFrame = flag;
			this._ropesWereLinearLastFrame = flag2;
			this._lodCheckFirstFrame = false;
		}

		// Token: 0x04000664 RID: 1636
		private const string RopeScriptEntityTag = "simple_rope_start";

		// Token: 0x04000665 RID: 1637
		private const float InvisibleDistanceSquared = 10000f;

		// Token: 0x04000666 RID: 1638
		private const float LinearDistanceSquared = 2025f;

		// Token: 0x04000667 RID: 1639
		private List<RopeSegment> _cosmeticsRopeSegments = new List<RopeSegment>();

		// Token: 0x04000668 RID: 1640
		private bool _ropesWereInvisibleLastFrame;

		// Token: 0x04000669 RID: 1641
		private bool _ropesWereLinearLastFrame;

		// Token: 0x0400066A RID: 1642
		private bool _lodCheckFirstFrame = true;
	}
}
