using System;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipInput;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipControl
{
	// Token: 0x0200008C RID: 140
	public class AIShipController : ShipController
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x00045C2B File Offset: 0x00043E2B
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x00045C33 File Offset: 0x00043E33
		public MissionShip TargetShip { get; private set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00045C3C File Offset: 0x00043E3C
		internal MBReadOnlyList<MissionShip> ShipCollisionIgnoreList
		{
			get
			{
				return this._shipCollisionIgnoreList;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00045C44 File Offset: 0x00043E44
		public bool CanAvoidCollisions
		{
			get
			{
				return this._ownerShip.HasDWAAgent && this.CollisionChecksActive && (this.AvoidShipCollisions || this.AvoidObstacleCollisions);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00045C6D File Offset: 0x00043E6D
		internal bool CollisionChecksActive
		{
			get
			{
				return this._collisionChecksActive;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00045C75 File Offset: 0x00043E75
		internal bool AvoidShipCollisions
		{
			get
			{
				return this._avoidShipCollisions;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00045C7D File Offset: 0x00043E7D
		internal bool AvoidObstacleCollisions
		{
			get
			{
				return this._avoidObstacleCollisions;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00045C85 File Offset: 0x00043E85
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x00045C8D File Offset: 0x00043E8D
		internal float DesiredLinearAcceleration { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x00045C96 File Offset: 0x00043E96
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x00045C9E File Offset: 0x00043E9E
		internal float DesiredAngularAcceleration { get; private set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00045CA7 File Offset: 0x00043EA7
		public bool HasTargetState
		{
			get
			{
				return this._targetMode > AIShipController.TargetMode.None;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00045CB2 File Offset: 0x00043EB2
		public bool HasTarget
		{
			get
			{
				return this._targetMode > AIShipController.TargetMode.None;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x00045CBD File Offset: 0x00043EBD
		public bool HasNavigationPath
		{
			get
			{
				if (this._navigationPath == null && this._navalShipsLogic.SeaPathfindingEnabled)
				{
					this._navigationPath = new NavigationPath();
					this._lastNavPathPointIndex = -1;
				}
				return this._navigationPath != null;
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00045CF0 File Offset: 0x00043EF0
		public AIShipController(MissionShip ownerShip) : base(ownerShip)
		{
			this._controllerType = ShipControllerType.AI;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this.ClearTarget();
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x00045D48 File Offset: 0x00043F48
		public override ShipInputRecord Update(float dt)
		{
			ShipInputRecord shipInputRecord = ShipInputRecord.None();
			if (this.UpdateTargetState())
			{
				float num;
				float desiredLinearAcceleration;
				bool flag = this.HasArrivedAtTarget(out num, out desiredLinearAcceleration);
				if (this._stopOnArrival && flag)
				{
					this.ClearTarget();
					shipInputRecord = ShipInputRecord.Stop();
				}
				else if (!flag)
				{
					ShipInputRecord shipInputRecord2 = shipInputRecord;
					MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
					Vec2 vec = globalFrame.rotation.f.AsVec2;
					Vec2 vec2 = vec.Normalized();
					globalFrame = this._ownerShip.GameEntity.GetGlobalFrame();
					Vec3 linearVelocity = this._ownerShip.Physics.LinearVelocity;
					Vec3 shipLocalVelocity = globalFrame.rotation.TransformToLocal(linearVelocity);
					vec = this._ownerShip.Scene.GetGlobalWindVelocity();
					float desiredAngularAcceleration = this.DesiredAngularAcceleration;
					desiredLinearAcceleration = this.DesiredLinearAcceleration;
					AIShipController.DecideControl(shipInputRecord2, vec2, vec, desiredAngularAcceleration, desiredLinearAcceleration, this._ownerShip.MissionShipObject.MaxLinearAccel, this._ownerShip.MissionShipObject.MaxAngularAccel, out shipInputRecord, shipLocalVelocity, this._ownerShip.ShipOrder.EnforceSailUsage);
				}
			}
			this._inputRecord = shipInputRecord;
			return this._inputRecord;
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00045E64 File Offset: 0x00044064
		public void SetTargetPosition(in Vec2 targetPosition, bool stopOnArrival = false)
		{
			this._targetMode = AIShipController.TargetMode.Position;
			this.SetTargetShipAux(null, false);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			Vec2 vec = this._ownerShip.GlobalFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			NavalState targetState = new NavalState(ref targetPosition, ref vec, 0f);
			if (this.HasNavigationPath)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState, targetState, false);
			}
			this._targetState = targetState;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00045EEC File Offset: 0x000440EC
		public void SetTargetState(in Vec2 targetPosition, in Vec2 targetDirection, bool stopOnArrival = false)
		{
			this._targetMode = AIShipController.TargetMode.State;
			this.SetTargetShipAux(null, false);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			NavalState targetState = new NavalState(ref targetPosition, ref targetDirection, 0f);
			if (this.HasNavigationPath)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState, targetState, false);
			}
			this._targetState = targetState;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00045F50 File Offset: 0x00044150
		public void SetTargetState(in NavalState targetState, bool stopOnArrival = false)
		{
			this._targetMode = AIShipController.TargetMode.State;
			this.SetTargetShipAux(null, false);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			if (this.HasNavigationPath)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState, targetState, false);
			}
			this._targetState = targetState;
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x00045FA8 File Offset: 0x000441A8
		public void SetTargetShip(in MissionShip targetShip, bool stopOnArrival = false, bool ignoreTargetShipCollision = false)
		{
			this._targetMode = AIShipController.TargetMode.Ship;
			this.SetTargetShipAux(targetShip, ignoreTargetShipCollision);
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = stopOnArrival;
			NavalState navalState = this.TargetShip.GetNavalState();
			if (this.HasNavigationPath)
			{
				NavalState navalState2 = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState2, navalState, false);
			}
			this._targetState = navalState;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0004600C File Offset: 0x0004420C
		public void SetTargetShipWithOffset(in MissionShip targetShip, in NavalVec localOffset, bool stopOnArrival = false, bool ignoreTargetShipCollision = false)
		{
			this._targetMode = AIShipController.TargetMode.ShipOffset;
			this.SetTargetShipAux(targetShip, ignoreTargetShipCollision);
			this._targetOffset = localOffset;
			this._stopOnArrival = stopOnArrival;
			NavalState navalState = this.TargetShip.GetNavalState(localOffset);
			if (this.HasNavigationPath)
			{
				NavalState navalState2 = this._ownerShip.GetNavalState();
				this.ReComputeNavigationPath(navalState2, navalState, false);
			}
			this._targetState = navalState;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00046070 File Offset: 0x00044270
		internal void AddShipToCollisionIgnoreListOnAccountOfRamming(MissionShip ship)
		{
			this.AddShipToCollisionIgnoreList(ship);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00046079 File Offset: 0x00044279
		internal void AddShipToCollisionIgnoreList(MissionShip ship)
		{
			if (!this._shipCollisionIgnoreList.Contains(ship))
			{
				this._shipCollisionIgnoreList.Add(ship);
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00046095 File Offset: 0x00044295
		internal void SetAvoidShipCollisions(bool value = true)
		{
			this._avoidShipCollisions = value;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0004609E File Offset: 0x0004429E
		internal void RemoveShipFromCollisionIgnoreListOnAccountOfRamming(MissionShip ship)
		{
			this.RemoveShipFromCollisionIgnoreList(ship);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000460A7 File Offset: 0x000442A7
		internal void RemoveShipFromCollisionIgnoreList(MissionShip ship)
		{
			this._shipCollisionIgnoreList.Remove(ship);
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x000460B6 File Offset: 0x000442B6
		internal void SetAvoidObstacleCollisions(bool value = true)
		{
			this._avoidObstacleCollisions = value;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000460BF File Offset: 0x000442BF
		internal void SetCollisionChecksActive(bool value = true)
		{
			this._collisionChecksActive = value;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x000460C8 File Offset: 0x000442C8
		internal void ClearShipCollisionIgnoreList()
		{
			this._shipCollisionIgnoreList.Clear();
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000460D5 File Offset: 0x000442D5
		internal bool CheckShipInCollisionIgnoreList(MissionShip ship)
		{
			return this._shipCollisionIgnoreList.Contains(ship);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x000460E4 File Offset: 0x000442E4
		public bool GetRawTargetState(out Vec2 targetPosition, out Vec2 targetDirection, out float targetSpeed)
		{
			if (this._targetMode != AIShipController.TargetMode.None)
			{
				targetPosition = this._targetState.Position;
				targetDirection = this._targetState.Direction;
				targetSpeed = this._targetState.Speed;
				return true;
			}
			targetPosition = Vec2.Invalid;
			targetDirection = Vec2.Invalid;
			targetSpeed = 0f;
			return false;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00046148 File Offset: 0x00044348
		public bool GetNextTarget(out Vec2 targetPosition, out Vec2 targetDirection, out float targetSpeed)
		{
			if (this._targetMode == AIShipController.TargetMode.None)
			{
				targetPosition = Vec2.Invalid;
				targetDirection = Vec2.Invalid;
				targetSpeed = 0f;
				return false;
			}
			if (this.HasNavigationPath && this._navigationPath.Size > 0)
			{
				NavalState nextTargetStateOverPath = this.GetNextTargetStateOverPath();
				targetPosition = nextTargetStateOverPath.Position;
				targetDirection = nextTargetStateOverPath.Direction;
				targetSpeed = this._targetState.Speed;
				return true;
			}
			return this.GetRawTargetState(out targetPosition, out targetDirection, out targetSpeed);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x000461CC File Offset: 0x000443CC
		public bool HasArrivedAtTarget(out float postionErrorSquared, out float rotationError)
		{
			float num = this._ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.y / 20f;
			float num2 = 0.2617994f;
			NavalState navalState = this._ownerShip.GetNavalState();
			NavalVec navalVec = this._targetState - navalState;
			postionErrorSquared = navalVec.DeltaPosition.LengthSquared;
			rotationError = MathF.Abs(navalVec.DeltaOrientation);
			return postionErrorSquared < num * num && rotationError < num2;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00046244 File Offset: 0x00044444
		internal void UpdateTrajectory(float desiredLinearAcceleration, float desiredAngularAcceleration)
		{
			this.DesiredLinearAcceleration = desiredLinearAcceleration;
			this.DesiredAngularAcceleration = desiredAngularAcceleration;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00046254 File Offset: 0x00044454
		public void ClearTarget()
		{
			if (this._ignoreTargetShipCollision)
			{
				this.RemoveShipFromCollisionIgnoreList(this.TargetShip);
				this._ignoreTargetShipCollision = false;
			}
			this.TargetShip = null;
			this._targetMode = AIShipController.TargetMode.None;
			this._targetState = NavalState.Zero;
			if (this.HasNavigationPath)
			{
				this.ClearNavigationPathAux();
			}
			this._targetOffset = NavalVec.Zero;
			this._stopOnArrival = false;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000462B8 File Offset: 0x000444B8
		public bool UpdateTargetState()
		{
			if (this._targetMode != AIShipController.TargetMode.None)
			{
				NavalState navalState = this._ownerShip.GetNavalState();
				if (this._targetMode == AIShipController.TargetMode.Position)
				{
					Vec2 vec = this._ownerShip.GlobalFrame.rotation.f.AsVec2;
					vec = vec.Normalized();
					this._targetState.SetTargetDirection(vec);
					if (this.HasNavigationPath)
					{
						if (this._navigationPath.Size > 0)
						{
							this.UpdateNavigationPath(navalState);
						}
						else
						{
							this.ReComputeNavigationPath(navalState, this._targetState, false);
						}
					}
					return true;
				}
				if (this._targetMode == AIShipController.TargetMode.State)
				{
					if (this.HasNavigationPath)
					{
						if (this._navigationPath.Size > 0)
						{
							this.UpdateNavigationPath(navalState);
						}
						else
						{
							this.ReComputeNavigationPath(navalState, this._targetState, false);
						}
					}
					return true;
				}
				if (this._targetMode == AIShipController.TargetMode.Ship || this._targetMode == AIShipController.TargetMode.ShipOffset)
				{
					NavalState navalState2;
					if (this._targetMode == AIShipController.TargetMode.Ship)
					{
						navalState2 = this.TargetShip.GetNavalState();
					}
					else
					{
						navalState2 = this.TargetShip.GetNavalState(this._targetOffset);
					}
					if (this.HasNavigationPath)
					{
						this.ReComputeNavigationPath(navalState, navalState2, false);
					}
					this._targetState = navalState2;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000463DC File Offset: 0x000445DC
		public float GetTargetStateZ()
		{
			float result = 0f;
			if (this._targetMode != AIShipController.TargetMode.None)
			{
				if (this._targetMode == AIShipController.TargetMode.Ship)
				{
					result = this.TargetShip.GlobalFrame.origin.z;
				}
				else if (this._targetMode == AIShipController.TargetMode.ShipOffset)
				{
					Vec3 origin = this.TargetShip.GlobalFrame.origin;
					float waterLevelAtPosition = this._ownerShip.Scene.GetWaterLevelAtPosition(origin.AsVec2, true, false);
					float num = MathF.Max(0f, origin.z - waterLevelAtPosition);
					result = this._ownerShip.Scene.GetWaterLevelAtPosition(this._targetState.Position, true, false) + num;
				}
				else
				{
					result = this._ownerShip.Scene.GetWaterLevelAtPosition(this._targetState.Position, true, false);
				}
			}
			return result;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000464A8 File Offset: 0x000446A8
		private ShipInputRecord StabilizeInput(ShipInputRecord inputRecord)
		{
			int num = 5;
			RowerLateralInput rowerLateral = this._inputRecord.RowerLateral;
			RowerLongitudinalInput rowerLongitudinal = this._inputRecord.RowerLongitudinal;
			RowerLongitudinalInput rowerLongitudinalDoubleTap = this._inputRecord.RowerLongitudinalDoubleTap;
			float rudderLateral = this._inputRecord.RudderLateral;
			SailInput sail = this._inputRecord.Sail;
			if (inputRecord.RowerLateral != rowerLateral)
			{
				this._rowerLateralDebounceCounter += 1U;
				if ((ulong)this._rowerLateralDebounceCounter >= (ulong)((long)num))
				{
					rowerLateral = inputRecord.RowerLateral;
					this._rowerLateralDebounceCounter = 0U;
				}
			}
			else
			{
				this._rowerLateralDebounceCounter = 0U;
			}
			if (inputRecord.RowerLongitudinal != rowerLongitudinal)
			{
				this._rowerLongitudinalDebounceCounter += 1U;
				if ((ulong)this._rowerLongitudinalDebounceCounter >= (ulong)((long)num))
				{
					rowerLongitudinal = inputRecord.RowerLongitudinal;
					this._rowerLongitudinalDebounceCounter = 0U;
				}
			}
			else
			{
				this._rowerLongitudinalDebounceCounter = 0U;
			}
			if (inputRecord.RudderLateral != rudderLateral)
			{
				this._rudderLateralDebounceCounter += 1U;
				if ((ulong)this._rudderLateralDebounceCounter >= (ulong)((long)num))
				{
					rudderLateral = inputRecord.RudderLateral;
					this._rudderLateralDebounceCounter = 0U;
				}
			}
			else
			{
				this._rudderLateralDebounceCounter = 0U;
			}
			if (inputRecord.Sail != sail)
			{
				this._sailDebounceCounter += 1U;
				if ((ulong)this._sailDebounceCounter >= (ulong)((long)num))
				{
					sail = inputRecord.Sail;
					this._sailDebounceCounter = 0U;
				}
			}
			else
			{
				this._sailDebounceCounter = 0U;
			}
			return new ShipInputRecord(rowerLateral, rowerLongitudinal, rowerLongitudinalDoubleTap, rudderLateral, sail);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000465F1 File Offset: 0x000447F1
		private void SetTargetShipAux(MissionShip targetShip, bool ignoreCollision = false)
		{
			if (this._ignoreTargetShipCollision != ignoreCollision || this.TargetShip != targetShip)
			{
				if (this._ignoreTargetShipCollision)
				{
					this.RemoveShipFromCollisionIgnoreList(this.TargetShip);
				}
				if (ignoreCollision)
				{
					this.AddShipToCollisionIgnoreList(targetShip);
				}
				this._ignoreTargetShipCollision = ignoreCollision;
				this.TargetShip = targetShip;
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00046634 File Offset: 0x00044834
		private static void DecideControl(in ShipInputRecord oldInputRecord, in Vec2 shipForward2D, in Vec2 globalWindVelocity, float desiredAngularAcceleration, in float desiredLinearAcceleration, float maxLinearAcceleration, float maxAngularAcceleration, out ShipInputRecord inputRecord, Vec3 shipLocalVelocity, int enforceSailUsage)
		{
			inputRecord = ShipInputRecord.None();
			float num = MathF.Abs(desiredAngularAcceleration);
			float num2 = MathF.Abs(desiredLinearAcceleration);
			bool flag = num > 0.3f || (num > 0f && num2 <= 0.001f);
			if (num > 0.01f && flag)
			{
				if (desiredAngularAcceleration > 0f)
				{
					inputRecord.SetRowerLateral(RowerLateralInput.Left);
				}
				else if (desiredAngularAcceleration < 0f)
				{
					inputRecord.SetRowerLateral(RowerLateralInput.Right);
				}
			}
			if (flag)
			{
				if (shipLocalVelocity.y > 1f)
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Backward);
				}
				else if (shipLocalVelocity.y < -1f)
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Forward);
				}
			}
			else if (num2 >= 0.01f)
			{
				if (desiredLinearAcceleration >= 0f)
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Forward);
				}
				else
				{
					inputRecord.SetRowerLongitudinal(RowerLongitudinalInput.Backward);
				}
			}
			float rudderLateral = 0f;
			if (flag)
			{
				rudderLateral = inputRecord.RowerLateral.ToRudderInput();
			}
			else if (desiredAngularAcceleration > 0f)
			{
				rudderLateral = -1f;
			}
			else if (desiredAngularAcceleration < 0f)
			{
				rudderLateral = 1f;
			}
			inputRecord.SetRudderLateral(rudderLateral);
			Vec2 vec = globalWindVelocity;
			float num3 = Vec2.DotProduct(vec.Normalized(), shipForward2D) * desiredLinearAcceleration;
			float num4 = 0.2f * maxLinearAcceleration;
			float num5 = 0.6f * maxLinearAcceleration;
			if (enforceSailUsage > 0)
			{
				inputRecord.SetSail(SailInput.Full);
				return;
			}
			if (enforceSailUsage < 0)
			{
				inputRecord.SetSail(SailInput.Raised);
				return;
			}
			if (flag)
			{
				inputRecord.SetSail(SailInput.Raised);
				return;
			}
			if (num3 > num5)
			{
				inputRecord.SetSail(SailInput.Full);
				return;
			}
			if (num3 < num4)
			{
				inputRecord.SetSail(SailInput.Raised);
				return;
			}
			ShipInputRecord shipInputRecord = oldInputRecord;
			inputRecord.SetSail(shipInputRecord.Sail);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000467D4 File Offset: 0x000449D4
		private void ReComputeNavigationPath(in NavalState currentState, in NavalState newTargetState, bool forceRecompute = false)
		{
			NavalState navalState;
			if (!forceRecompute && !this.ShouldRecomputePath(currentState, newTargetState))
			{
				Vec2 vec;
				if (this._navigationPath.Size > 0)
				{
					NavigationPath navigationPath = this._navigationPath;
					int index = this._navigationPath.Size - 1;
					navalState = newTargetState;
					vec = navalState.Position;
					navigationPath.OverridePathPointAtIndex(index, vec);
				}
				navalState = newTargetState;
				vec = navalState.Position - this._lastNavPathTargetPosition;
				float length = vec.Length;
				if (length >= 0.0001f)
				{
					this._navPathTargetDriftAccumulator += length;
				}
				navalState = newTargetState;
				this._lastNavPathTargetPosition = navalState.Position;
				this.UpdateNavigationPath(currentState);
				return;
			}
			navalState = currentState;
			Vec3 vec2 = new Vec3(navalState.Position, 0f, -1f);
			navalState = newTargetState;
			Vec3 vec3 = new Vec3(navalState.Position, 0f, -1f);
			Mission.Current.Scene.SetAbilityOfFacesWithId(1, true);
			UIntPtr nearestNavigationMeshForPosition = Mission.Current.Scene.GetNearestNavigationMeshForPosition(vec2, 1000000f, true);
			UIntPtr nearestNavigationMeshForPosition2 = Mission.Current.Scene.GetNearestNavigationMeshForPosition(vec3, 1000000f, true);
			if (!(nearestNavigationMeshForPosition != UIntPtr.Zero) || !(nearestNavigationMeshForPosition2 != UIntPtr.Zero))
			{
				this.ClearNavigationPathAux();
				return;
			}
			float agentRadius = MathF.Lerp(this._ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.x, this._ownerShip.Physics.PhysicsBoundingBoxSizeWithoutChildren.y, 0.75f, 1E-05f);
			bool flag = nearestNavigationMeshForPosition == this._lastNavPathStartFace && nearestNavigationMeshForPosition2 == this._lastNavPathTargetFace;
			bool flag2 = false;
			bool flag3 = this._navigationPath.Size > 0;
			if (!flag || !flag3)
			{
				this._navigationPath.Size = 0;
				flag3 = Mission.Current.Scene.GetPathBetweenAIFaces(nearestNavigationMeshForPosition, nearestNavigationMeshForPosition2, vec2.AsVec2, vec3.AsVec2, agentRadius, this._navigationPath, null);
				flag2 = true;
			}
			else if (flag3)
			{
				NavigationPath navigationPath2 = this._navigationPath;
				int index2 = this._navigationPath.Size - 1;
				navalState = newTargetState;
				Vec2 vec = navalState.Position;
				navigationPath2.OverridePathPointAtIndex(index2, vec);
			}
			Mission.Current.Scene.SetAbilityOfFacesWithId(1, false);
			if (flag3)
			{
				if (flag2)
				{
					this._lastNavPathPointIndex = 0;
					this._lastNavPathHardRecomputeTime = Mission.Current.CurrentTime;
				}
				this._lastNavPathStartFace = nearestNavigationMeshForPosition;
				this._lastNavPathTargetFace = nearestNavigationMeshForPosition2;
				navalState = newTargetState;
				this._lastNavPathTargetPosition = navalState.Position;
				this._navPathTargetDriftAccumulator = 0f;
				this.UpdateNavigationPath(currentState);
				return;
			}
			this.ClearNavigationPathAux();
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00046A78 File Offset: 0x00044C78
		private bool ShouldRecomputePath(in NavalState currentState, in NavalState newTargetState)
		{
			if (this._navigationPath.Size == 0)
			{
				return true;
			}
			float num = Mission.Current.CurrentTime - this._lastNavPathHardRecomputeTime;
			Vec2 lastNavPathTargetPosition = this._lastNavPathTargetPosition;
			NavalState navalState = newTargetState;
			Vec2 vec = lastNavPathTargetPosition - navalState.Position;
			if (vec.LengthSquared >= 16f)
			{
				return true;
			}
			if (num >= 0.5f)
			{
				if (this._navPathTargetDriftAccumulator >= 4f)
				{
					return true;
				}
				navalState = currentState;
				vec = navalState.Position;
				navalState = newTargetState;
				Vec2 position = navalState.Position;
				if (this.NavPathStartOrGoalFaceChanged(vec, position))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00046B14 File Offset: 0x00044D14
		private bool NavPathStartOrGoalFaceChanged(in Vec2 currentPos, in Vec2 newTargetPos)
		{
			bool result = false;
			Mission.Current.Scene.SetAbilityOfFacesWithId(1, true);
			Vec3 vec = new Vec3(currentPos, 0f, -1f);
			Vec3 vec2 = new Vec3(newTargetPos, 0f, -1f);
			UIntPtr nearestNavigationMeshForPosition = Mission.Current.Scene.GetNearestNavigationMeshForPosition(vec, 1000000f, true);
			UIntPtr nearestNavigationMeshForPosition2 = Mission.Current.Scene.GetNearestNavigationMeshForPosition(vec2, 1000000f, true);
			if (nearestNavigationMeshForPosition == UIntPtr.Zero || nearestNavigationMeshForPosition2 == UIntPtr.Zero)
			{
				result = true;
			}
			else if (nearestNavigationMeshForPosition != this._lastNavPathStartFace || nearestNavigationMeshForPosition2 != this._lastNavPathTargetFace)
			{
				result = true;
			}
			Mission.Current.Scene.SetAbilityOfFacesWithId(1, false);
			return result;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00046BE8 File Offset: 0x00044DE8
		private void UpdateNavigationPath(in NavalState currentState)
		{
			Vec2[] pathPoints = this._navigationPath.PathPoints;
			int num = this._navigationPath.Size - 1;
			NavalState navalState = currentState;
			Vec2 position = navalState.Position;
			while (this._lastNavPathPointIndex < num)
			{
				int lastNavPathPointIndex = this._lastNavPathPointIndex;
				int num2 = lastNavPathPointIndex + 1;
				Vec2 v = pathPoints[lastNavPathPointIndex];
				Vec2 v2 = pathPoints[num2];
				Vec2 vec = position - v;
				if (vec.LengthSquared <= 900f)
				{
					this._lastNavPathPointIndex++;
				}
				else
				{
					Vec2 v3 = v2 - v;
					if (vec.DotProduct(v3) <= 0f)
					{
						break;
					}
					this._lastNavPathPointIndex++;
				}
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00046C9C File Offset: 0x00044E9C
		private NavalState GetNextTargetStateOverPath()
		{
			if (this._lastNavPathPointIndex < this._navigationPath.Size - 1)
			{
				Vec2 vec = this._navigationPath[this._lastNavPathPointIndex];
				return new NavalState(ref vec, (this._navigationPath[this._lastNavPathPointIndex + 1] - this._navigationPath[this._lastNavPathPointIndex]).RotationInRadians, 0f);
			}
			return this._targetState;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00046D14 File Offset: 0x00044F14
		private void ClearNavigationPathAux()
		{
			this._navigationPath.Size = 0;
			this._lastNavPathPointIndex = -1;
			this._lastNavPathStartFace = UIntPtr.Zero;
			this._lastNavPathTargetFace = UIntPtr.Zero;
			this._lastNavPathTargetPosition = Vec2.Zero;
			this._navPathTargetDriftAccumulator = 0f;
		}

		// Token: 0x040005AB RID: 1451
		public const float ProportionalControllerSamplingPeriod = 0.033333335f;

		// Token: 0x040005AC RID: 1452
		private const float LateralInputAccelerationThreshold = 0.01f;

		// Token: 0x040005AD RID: 1453
		private const float LongitudinalInputAccelerationThreshold = 0.01f;

		// Token: 0x040005AE RID: 1454
		private const float RaisedSailInputThresholdMultiplier = 0.2f;

		// Token: 0x040005AF RID: 1455
		private const float FullSailInputThresholdMultiplier = 0.6f;

		// Token: 0x040005B0 RID: 1456
		private AIShipController.TargetMode _targetMode;

		// Token: 0x040005B1 RID: 1457
		private NavalState _targetState;

		// Token: 0x040005B2 RID: 1458
		private NavalVec _targetOffset;

		// Token: 0x040005B3 RID: 1459
		private bool _stopOnArrival;

		// Token: 0x040005B4 RID: 1460
		private bool _ignoreTargetShipCollision;

		// Token: 0x040005B6 RID: 1462
		private uint _rowerLateralDebounceCounter;

		// Token: 0x040005B7 RID: 1463
		private uint _rowerLongitudinalDebounceCounter;

		// Token: 0x040005B8 RID: 1464
		private uint _rudderLateralDebounceCounter;

		// Token: 0x040005B9 RID: 1465
		private uint _sailDebounceCounter;

		// Token: 0x040005BA RID: 1466
		private ShipInputRecord _inputRecord;

		// Token: 0x040005BB RID: 1467
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040005BC RID: 1468
		private NavigationPath _navigationPath;

		// Token: 0x040005BD RID: 1469
		private int _lastNavPathPointIndex = -1;

		// Token: 0x040005BE RID: 1470
		private UIntPtr _lastNavPathStartFace;

		// Token: 0x040005BF RID: 1471
		private UIntPtr _lastNavPathTargetFace;

		// Token: 0x040005C0 RID: 1472
		private Vec2 _lastNavPathTargetPosition;

		// Token: 0x040005C1 RID: 1473
		private float _navPathTargetDriftAccumulator;

		// Token: 0x040005C2 RID: 1474
		private float _lastNavPathHardRecomputeTime;

		// Token: 0x040005C5 RID: 1477
		private bool _collisionChecksActive = true;

		// Token: 0x040005C6 RID: 1478
		private bool _avoidShipCollisions = true;

		// Token: 0x040005C7 RID: 1479
		private bool _avoidObstacleCollisions = true;

		// Token: 0x040005C8 RID: 1480
		private MBList<MissionShip> _shipCollisionIgnoreList = new MBList<MissionShip>();

		// Token: 0x02000219 RID: 537
		public enum TargetMode
		{
			// Token: 0x04000F24 RID: 3876
			None,
			// Token: 0x04000F25 RID: 3877
			Position,
			// Token: 0x04000F26 RID: 3878
			State,
			// Token: 0x04000F27 RID: 3879
			Ship,
			// Token: 0x04000F28 RID: 3880
			ShipOffset
		}
	}
}
