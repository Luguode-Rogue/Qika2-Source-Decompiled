using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace SandBox.BoardGames.Pawns
{
	// Token: 0x020000FF RID: 255
	public class PawnPuluc : PawnBase
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x0005EA49 File Offset: 0x0005CC49
		public float Height
		{
			get
			{
				if (PawnPuluc._height == 0f)
				{
					PawnPuluc._height = (base.Entity.GetBoundingBoxMax() - base.Entity.GetBoundingBoxMin()).z;
				}
				return PawnPuluc._height;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0005EA81 File Offset: 0x0005CC81
		public override Vec3 PosBeforeMoving
		{
			get
			{
				return this.PosBeforeMovingBase - new Vec3(0f, 0f, this.Height * (float)this.PawnsBelow.Count, -1f);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x0005EAB5 File Offset: 0x0005CCB5
		public override bool IsPlaced
		{
			get
			{
				return (this.InPlay || this.IsInSpawn) && this.IsTopPawn;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0005EACF File Offset: 0x0005CCCF
		// (set) Token: 0x06000CD7 RID: 3287 RVA: 0x0005EAD7 File Offset: 0x0005CCD7
		public int X
		{
			get
			{
				return this._x;
			}
			set
			{
				this._x = value;
				if (value >= 0 && value < 11)
				{
					this.IsInSpawn = false;
					return;
				}
				this.IsInSpawn = true;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000CD8 RID: 3288 RVA: 0x0005EAF8 File Offset: 0x0005CCF8
		public List<PawnPuluc> PawnsBelow { get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0005EB00 File Offset: 0x0005CD00
		public bool InPlay
		{
			get
			{
				return this.X >= 0 && this.X < 11;
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x0005EB17 File Offset: 0x0005CD17
		public PawnPuluc(GameEntity entity, bool playerOne) : base(entity, playerOne)
		{
			this.PawnsBelow = new List<PawnPuluc>();
			this.SpawnPos = base.CurrentPos;
			this.X = -1;
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0005EB4D File Offset: 0x0005CD4D
		public override void Reset()
		{
			base.Reset();
			this.X = -1;
			this.State = PawnPuluc.MovementState.MovingForward;
			this.IsTopPawn = true;
			this.IsInSpawn = true;
			this.CapturedBy = null;
			this.PawnsBelow.Clear();
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0005EB84 File Offset: 0x0005CD84
		public override void AddGoalPosition(Vec3 goal)
		{
			if (this.IsTopPawn)
			{
				goal.z += this.Height * (float)this.PawnsBelow.Count;
				int count = this.PawnsBelow.Count;
				for (int i = 0; i < count; i++)
				{
					this.PawnsBelow[i].AddGoalPosition(goal - new Vec3(0f, 0f, (float)(i + 1) * this.Height, -1f));
				}
			}
			base.GoalPositions.Add(goal);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0005EC14 File Offset: 0x0005CE14
		public override void MovePawnToGoalPositions(bool instantMove, float speed, bool dragged = false)
		{
			if (base.GoalPositions.Count == 0)
			{
				return;
			}
			base.MovePawnToGoalPositions(instantMove, speed, dragged);
			if (this.IsTopPawn)
			{
				foreach (PawnPuluc pawnPuluc in this.PawnsBelow)
				{
					pawnPuluc.MovePawnToGoalPositions(instantMove, speed, dragged);
				}
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0005EC88 File Offset: 0x0005CE88
		public override void SetPawnAtPosition(Vec3 position)
		{
			base.SetPawnAtPosition(position);
			if (this.IsTopPawn)
			{
				int num = 1;
				foreach (PawnPuluc pawnPuluc in this.PawnsBelow)
				{
					pawnPuluc.SetPawnAtPosition(new Vec3(position.x, position.y, position.z - this.Height * (float)num, -1f));
					num++;
				}
			}
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0005ED14 File Offset: 0x0005CF14
		public override void EnableCollisionBody()
		{
			base.EnableCollisionBody();
			foreach (PawnPuluc pawnPuluc in this.PawnsBelow)
			{
				pawnPuluc.Entity.BodyFlag &= ~BodyFlags.Disabled;
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0005ED78 File Offset: 0x0005CF78
		public override void DisableCollisionBody()
		{
			base.DisableCollisionBody();
			foreach (PawnPuluc pawnPuluc in this.PawnsBelow)
			{
				pawnPuluc.Entity.BodyFlag |= BodyFlags.Disabled;
			}
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x0005EDDC File Offset: 0x0005CFDC
		public void MovePawnBackToSpawn(bool instantMove, float speed, bool fake = false)
		{
			this.X = -1;
			this.State = PawnPuluc.MovementState.MovingForward;
			this.IsTopPawn = true;
			this.IsInSpawn = true;
			base.Captured = false;
			this.CapturedBy = null;
			this.PawnsBelow.Clear();
			if (!fake)
			{
				this.AddGoalPosition(this.SpawnPos);
				this.MovePawnToGoalPositions(instantMove, speed, false);
			}
		}

		// Token: 0x04000589 RID: 1417
		public PawnPuluc.MovementState State;

		// Token: 0x0400058A RID: 1418
		public PawnPuluc CapturedBy;

		// Token: 0x0400058B RID: 1419
		public Vec3 SpawnPos;

		// Token: 0x0400058C RID: 1420
		public bool IsInSpawn = true;

		// Token: 0x0400058D RID: 1421
		public bool IsTopPawn = true;

		// Token: 0x0400058E RID: 1422
		private static float _height;

		// Token: 0x0400058F RID: 1423
		private int _x;

		// Token: 0x02000236 RID: 566
		public enum MovementState
		{
			// Token: 0x040009DD RID: 2525
			MovingForward,
			// Token: 0x040009DE RID: 2526
			MovingBackward,
			// Token: 0x040009DF RID: 2527
			ChangingDirection
		}
	}
}
