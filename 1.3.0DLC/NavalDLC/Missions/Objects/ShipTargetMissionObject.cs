using System;
using System.Collections.Generic;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000AB RID: 171
	public class ShipTargetMissionObject : MissionObject, ITargetable
	{
		// Token: 0x06000D20 RID: 3360 RVA: 0x0006581C File Offset: 0x00063A1C
		protected override void OnInit()
		{
			this._ship = base.GameEntity.Root.GetFirstScriptOfType<MissionShip>();
			this._navalAgentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00065858 File Offset: 0x00063A58
		public TargetFlags GetTargetFlags()
		{
			TargetFlags targetFlags = TargetFlags.IsMoving | TargetFlags.IsShip;
			if (this._ship.IsSinking)
			{
				targetFlags |= TargetFlags.NotAThreat;
			}
			return targetFlags;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0006587E File Offset: 0x00063A7E
		public float GetTargetValue(List<Vec3> weaponPositions)
		{
			return 500f * this.GetMultiplierOfShip();
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0006588C File Offset: 0x00063A8C
		public WeakGameEntity GetTargetEntity()
		{
			return base.GameEntity;
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00065894 File Offset: 0x00063A94
		public Vec3 GetTargetingOffset()
		{
			return Vec3.Zero;
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0006589B File Offset: 0x00063A9B
		public BattleSideEnum GetSide()
		{
			return this._ship.BattleSide;
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000658A8 File Offset: 0x00063AA8
		public WeakGameEntity Entity()
		{
			return base.GameEntity;
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x000658B0 File Offset: 0x00063AB0
		public ValueTuple<Vec3, Vec3> ComputeGlobalPhysicsBoundingBoxMinMax()
		{
			Vec3 globalPosition = base.GameEntity.GlobalPosition;
			return new ValueTuple<Vec3, Vec3>(globalPosition - this.BoundingBoxOffset, globalPosition + this.BoundingBoxOffset);
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x000658EC File Offset: 0x00063AEC
		public Vec3 GetTargetGlobalVelocity()
		{
			return this._ship.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(base.GameEntity.GlobalPosition);
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00065917 File Offset: 0x00063B17
		public bool IsDestructable()
		{
			return true;
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x0006591C File Offset: 0x00063B1C
		private float GetMultiplierOfShip()
		{
			float num = (float)this._navalAgentsLogic.GetActiveAgentCountOfShip(this._ship) / ((float)this._ship.CrewSizeOnMainDeck * 1f);
			num *= num;
			if (num < 0.0025000002f)
			{
				num = 0f;
			}
			float num2 = MathF.Max(1f, 2f - MathF.Log10(this._ship.HitPoints / this._ship.MaxHealth * 10f + 1f));
			return num * num2;
		}

		// Token: 0x040007F5 RID: 2037
		private readonly Vec3 BoundingBoxOffset = Vec3.One;

		// Token: 0x040007F6 RID: 2038
		private MissionShip _ship;

		// Token: 0x040007F7 RID: 2039
		private NavalAgentsLogic _navalAgentsLogic;
	}
}
