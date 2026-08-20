using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000AE RID: 174
	public class SwingingObject : MissionObject
	{
		// Token: 0x06000D54 RID: 3412 RVA: 0x000693B0 File Offset: 0x000675B0
		internal SwingingObject()
		{
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00069431 File Offset: 0x00067631
		public void DummyFunc()
		{
			Debug.Print(this._resetSimulation.ToString(), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00069450 File Offset: 0x00067650
		private void InitAux()
		{
			this._swingingEntity = base.GameEntity.GetFirstChildEntityWithTag("swinging_entity");
			MatrixFrame globalFrame = base.GameEntity.Root.GetGlobalFrame();
			MatrixFrame globalFrame2 = base.GameEntity.GetGlobalFrame();
			this._frameWrtDynamicRoot = globalFrame.TransformToLocalNonOrthogonal(globalFrame2);
			this._ownerSceneCached = base.GameEntity.Scene;
			Vec3 origin = base.GameEntity.GetFirstChildEntityWithName("collision_sphere").GetLocalFrame().origin;
			origin.x = 0f;
			origin.y = -origin.y;
			origin.Normalize();
			this._minLimitXRotation = -Vec3.DotProduct(origin, Vec3.Forward);
			if (this._minLimitXRotation < -1.0471976f)
			{
				this._minLimitXRotation = -1.0471976f;
			}
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0006952A File Offset: 0x0006772A
		protected override void OnInit()
		{
			this.InitAux();
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00069532 File Offset: 0x00067732
		protected override void OnParallelFixedTick(float fixedDt)
		{
			if (fixedDt > 0f)
			{
				this.HandleSwingMotion(fixedDt);
			}
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00069544 File Offset: 0x00067744
		protected override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "Reset Simulation")
			{
				this._prevSwing = Vec2.Zero;
				this._currSwing = Vec2.Zero;
				this._swingVelocity = Vec2.Zero;
				return;
			}
			if (variableName == "Test Collision")
			{
				this.InitAux();
				this._prevSwing.x = this._minLimitXRotation;
				this._currSwing.x = this._minLimitXRotation;
			}
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x000695B5 File Offset: 0x000677B5
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel | ScriptComponentBehavior.TickRequirement.FixedParallelTick;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x000695BC File Offset: 0x000677BC
		protected override void OnTickParallel(float dt)
		{
			if (this._ownerSceneCached.GetEnginePhysicsEnabled())
			{
				float amount;
				float num;
				this._ownerSceneCached.GetInterpolationFactorForBodyWorldTransformSmoothing(out amount, out num);
				MatrixFrame identity = MatrixFrame.Identity;
				identity.rotation.RotateAboutForward(MathF.Lerp(this._prevSwing.y, this._currSwing.y, amount, 1E-05f));
				identity.rotation.RotateAboutSide(MathF.Lerp(this._prevSwing.x, this._currSwing.x, amount, 1E-05f));
				this._swingingEntity.SetFrame(ref identity, false);
			}
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00069654 File Offset: 0x00067854
		private void HandleSwingMotion(float fixedDt)
		{
			Vec3 vec = Vec3.Zero;
			MatrixFrame matrixFrame;
			MatrixFrame matrixFrame2;
			if (base.GameEntity.Root.HasPhysicsBody())
			{
				matrixFrame = base.GameEntity.Root.GetBodyWorldTransform();
				matrixFrame2 = matrixFrame.TransformToParent(this._frameWrtDynamicRoot);
				vec = base.GameEntity.Root.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(matrixFrame2.origin);
			}
			else
			{
				matrixFrame = base.GameEntity.Root.GetFrame();
				matrixFrame2 = matrixFrame.TransformToParent(this._frameWrtDynamicRoot);
			}
			Vec3 v = (vec - this._parentPrevVelocity) / fixedDt;
			this._parentPrevVelocity = vec;
			Vec3 vec2 = MBGlobals.GravitationalAcceleration - v + this._accumulatedAcceleration;
			this._accumulatedAcceleration = Vec3.Zero;
			matrixFrame = this._swingingEntity.GetFrame();
			MatrixFrame matrixFrame3 = matrixFrame2.TransformToParent(matrixFrame);
			Vec3 origin = matrixFrame3.origin;
			Vec3 vec3 = origin + matrixFrame3.rotation.u * this._centerOfMassHeight;
			Vec3 v2 = matrixFrame3.TransformToLocalNonOrthogonal(origin);
			Vec3 v3 = matrixFrame3.TransformToLocalNonOrthogonal(vec3);
			Vec3 v4 = matrixFrame3.rotation.TransformToLocal(vec2);
			Vec3 va = v3 - v2;
			Vec3 vb = v4 * this._mass;
			Vec3 v5 = Vec3.CrossProduct(va, vb);
			float num = MathF.Max(this._momentOfInertia * this._mass, 0.001f);
			Vec3 side = Vec3.Side;
			float num2 = Vec3.DotProduct(v5, side) / num;
			this._swingVelocity.x = this._swingVelocity.x + num2 * fixedDt;
			Vec3 forward = Vec3.Forward;
			float num3 = Vec3.DotProduct(v5, forward) / num;
			this._swingVelocity.y = this._swingVelocity.y + num3 * fixedDt;
			if (MathF.Abs(this._swingVelocity.x) > 5f)
			{
				this._swingVelocity.x = 5f * (float)MathF.Sign(this._swingVelocity.x);
			}
			if (MathF.Abs(this._swingVelocity.y) > 5f)
			{
				this._swingVelocity.y = 5f * (float)MathF.Sign(this._swingVelocity.y);
			}
			this._prevSwing = this._currSwing;
			this._currSwing += this._swingVelocity * fixedDt;
			if (this._currSwing.x > 1.0471976f && this._swingVelocity.x > 0f)
			{
				this._swingVelocity.x = this._swingVelocity.x * -0.1f;
			}
			if (this._currSwing.x < this._minLimitXRotation)
			{
				this._currSwing.x = this._minLimitXRotation;
				if (this._swingVelocity.x < 0f)
				{
					this._swingVelocity.x = this._swingVelocity.x * -0.1f;
				}
			}
			if (this._currSwing.y > 1.0471976f)
			{
				this._currSwing.y = 1.0471976f;
				if (this._swingVelocity.y > 0f)
				{
					this._swingVelocity.y = this._swingVelocity.y * -0.1f;
				}
			}
			if (this._currSwing.y < -1.0471976f)
			{
				this._currSwing.y = -1.0471976f;
				if (this._swingVelocity.y < 0f)
				{
					this._swingVelocity.y = this._swingVelocity.y * -0.1f;
				}
			}
			Vec2 swingVelocity = this._swingVelocity;
			float num4 = swingVelocity.Normalize();
			float num5 = (this._damping * 0.2f * num4 + this._damping * 0.03f) / this._mass;
			if (num5 > num4)
			{
				this._swingVelocity = Vec2.Zero;
				return;
			}
			this._swingVelocity -= swingVelocity * num5;
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00069A20 File Offset: 0x00067C20
		protected override bool OnHit(Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex, ScriptComponentBehavior attackerScriptComponentBehavior, out bool reportDamage, out float finalDamage, out float fireDamage, out float modifiedFireDamage)
		{
			MissionWeapon missionWeapon = weapon;
			float num;
			if (missionWeapon.Item == null)
			{
				num = 1f;
			}
			else
			{
				missionWeapon = weapon;
				num = missionWeapon.GetWeight();
			}
			float num2 = num;
			num2 = MathF.Clamp(num2, 0.5f, 2f);
			Vec3 v = impactDirection * num2 * 300f;
			this._accumulatedAcceleration += v / this._mass;
			reportDamage = false;
			finalDamage = 0f;
			fireDamage = -1f;
			modifiedFireDamage = -1f;
			return true;
		}

		// Token: 0x04000835 RID: 2101
		[EditableScriptComponentVariable(true, "Damping")]
		public float _damping = 5f;

		// Token: 0x04000836 RID: 2102
		[EditableScriptComponentVariable(true, "Center of Mass Height")]
		public float _centerOfMassHeight = -0.8f;

		// Token: 0x04000837 RID: 2103
		[EditableScriptComponentVariable(true, "Mass")]
		public float _mass = 1f;

		// Token: 0x04000838 RID: 2104
		[EditableScriptComponentVariable(true, "Moment Of Inertia")]
		public float _momentOfInertia = 0.5f;

		// Token: 0x04000839 RID: 2105
		[EditableScriptComponentVariable(true, "Reset Simulation")]
		public SimpleButton _resetSimulation = new SimpleButton();

		// Token: 0x0400083A RID: 2106
		[EditableScriptComponentVariable(true, "Test Collision")]
		public SimpleButton _testCollision = new SimpleButton();

		// Token: 0x0400083B RID: 2107
		private Vec2 _currSwing;

		// Token: 0x0400083C RID: 2108
		private Vec2 _prevSwing;

		// Token: 0x0400083D RID: 2109
		private Vec2 _swingVelocity;

		// Token: 0x0400083E RID: 2110
		private float _minLimitXRotation;

		// Token: 0x0400083F RID: 2111
		private Vec3 _accumulatedAcceleration = Vec3.Zero;

		// Token: 0x04000840 RID: 2112
		private WeakGameEntity _swingingEntity = WeakGameEntity.Invalid;

		// Token: 0x04000841 RID: 2113
		private Vec3 _parentPrevVelocity = Vec3.Zero;

		// Token: 0x04000842 RID: 2114
		private MatrixFrame _frameWrtDynamicRoot = MatrixFrame.Identity;

		// Token: 0x04000843 RID: 2115
		private Scene _ownerSceneCached;
	}
}
