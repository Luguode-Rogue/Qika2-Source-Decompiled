using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000098 RID: 152
	public class ShipActuators
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x0004B15D File Offset: 0x0004935D
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x0004B165 File Offset: 0x00049365
		public int VisualRudderPullDirection { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x0004B16E File Offset: 0x0004936E
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x0004B176 File Offset: 0x00049376
		public float VisualRudderLocalRotation { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x0004B17F File Offset: 0x0004937F
		public MBReadOnlyList<MissionSail> Sails
		{
			get
			{
				return this._sails;
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0004B188 File Offset: 0x00049388
		public ShipActuators(MissionShip ownerShip)
		{
			this._ownerMissionShip = ownerShip;
			this._cachedOwnerScene = ownerShip.GameEntity.Scene;
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this.OnShipObjectUpdated();
			this._rowersPhase = 3.1415927f;
			this._evenCycle = true;
			this._nearbyShips = new MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>>();
			this._timeLeftToUpdateNearbyShips = 0f;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0004B242 File Offset: 0x00049442
		public void OnShipObjectUpdated()
		{
			this.LoadRudder();
			this.LoadOars();
			this.LoadSails();
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x0004B258 File Offset: 0x00049458
		public ShipForceRecord OnParallelFixedTick(float fixedDt, in ShipActuatorRecord actuatorInput)
		{
			MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
			Vec3 linearVelocityMT;
			Vec3 angularVelocityMT;
			using (new TWSharedMutexReadLock(Scene.PhysicsAndRayCastLock))
			{
				linearVelocityMT = this._ownerMissionShip.GameEntity.GetLinearVelocityMT();
				angularVelocityMT = this._ownerMissionShip.GameEntity.GetAngularVelocityMT();
			}
			float shipForwardSpeed = Vec3.DotProduct(linearVelocityMT, bodyWorldTransform.rotation.f);
			this.FixedUpdateRowers(fixedDt, actuatorInput, bodyWorldTransform, shipForwardSpeed);
			if (this._sails.Count > 0)
			{
				this.FixedUpdateSails(fixedDt, actuatorInput, linearVelocityMT, angularVelocityMT);
			}
			this.FixedUpdateRudder(fixedDt, actuatorInput, bodyWorldTransform, shipForwardSpeed);
			MBReadOnlyList<ShipForce> leftOarForces = this._leftOarForces;
			MBReadOnlyList<ShipForce> rightOarForces = this._rightOarForces;
			MBReadOnlyList<ShipForce> sailForces = this._sailForces;
			return new ShipForceRecord(leftOarForces, rightOarForces, ref sailForces, ref this._rudderShipForce);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0004B32C File Offset: 0x0004952C
		public void OnTickParallel(float dt)
		{
			this.OnParallelTickRowers(dt);
			this.OnParallelTickRudder(dt);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x0004B33C File Offset: 0x0004953C
		private void CalculateOarSoundPositionsAndParams()
		{
			if (this._ownerMissionShip.ShouldUpdateSoundPos)
			{
				if (this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators > 0.01f)
				{
					MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
					for (int i = 0; i < 2; i++)
					{
						if (this._rowingSoundEventData[i].NumberOfActiveOars > 0)
						{
							MBList<ShipForce> mblist = (i == 0) ? this._leftOarForces : this._rightOarForces;
							float numberToCheck = (i == 0) ? this._leftOarsPhaseController.VisualPhase : this._rightOarsPhaseController.VisualPhase;
							ShipForce shipForce = mblist[this._rowingSoundEventData[i].ClosestOarIndex];
							Vec3 vec = bodyWorldTransform.TransformToParent(shipForce.LocalPosition);
							shipForce = mblist[this._rowingSoundEventData[i].FurthestOarIndex];
							Vec3 vec2 = bodyWorldTransform.TransformToParent(shipForce.LocalPosition);
							this._rowingSoundEventData[i].RowingSoundEventPositions = this.CalculateRowingSoundPosition(vec, vec2);
							if (MBMath.IsBetweenInclusive(numberToCheck, -1.3962634f, 1.3962634f))
							{
								if (!this._rowingSoundEventData[i].IsOarsInWater)
								{
									this._rowingSoundEventData[i].SoundEventRowingPowerParam = this.CalculateOarRowingPowerSoundParameter((OarSidePhaseController.OarSide)i, this._rowingSoundEventData[i].RowingSoundEventPositions);
									if (this._rowingSoundEventData[i].SoundEventRowingPowerParam > 0f)
									{
										this._rowingSoundEventData[i].ShouldTriggerOarSound = true;
										this._rowingSoundEventData[i].IsOarsInWater = true;
									}
								}
							}
							else
							{
								this._rowingSoundEventData[i].IsOarsInWater = false;
							}
						}
					}
					return;
				}
				this._rowingSoundEventData[0].IsOarsInWater = false;
				this._rowingSoundEventData[0].ShouldTriggerOarSound = false;
				this._rowingSoundEventData[1].IsOarsInWater = false;
				this._rowingSoundEventData[1].ShouldTriggerOarSound = false;
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0004B530 File Offset: 0x00049730
		internal void Update(float dt)
		{
			for (int i = 0; i < this._sails.Count; i++)
			{
				this._sails[i].Update(dt);
			}
			this.UpdateSoundEventPositions();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x0004B56C File Offset: 0x0004976C
		private void FixedUpdateSails(float fixedDt, in ShipActuatorRecord actuatorInput, in Vec3 shipLinearVelocityGlobal, in Vec3 shipAngularVelocityGlobal)
		{
			for (int i = 0; i < this._sails.Count; i++)
			{
				MissionSail missionSail = this._sails[i];
				missionSail.FixedUpdate(fixedDt, actuatorInput, shipLinearVelocityGlobal, shipAngularVelocityGlobal);
				this._sailForces[i] = missionSail.Force;
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x0004B5BC File Offset: 0x000497BC
		private void UpdateSoundEventPositions()
		{
			if (this._ownerMissionShip.ShouldUpdateSoundPos)
			{
				if (this._rudderSoundEvent == null)
				{
					this._rudderSoundEvent = SoundEvent.CreateEvent(ShipActuators._rudderSoundEventId, this._cachedOwnerScene);
					this._shipPresenceSoundEvent = SoundEvent.CreateEvent(ShipActuators._shipPresenceSoundEventId, this._cachedOwnerScene);
					this._rudderSoundEvent.Play();
					this._shipPresenceSoundEvent.Play();
				}
				for (int i = 0; i < 2; i++)
				{
					if (this._rowingSoundEventData[i].ShouldTriggerOarSound)
					{
						SoundEvent oarsSoundEvents = this._rowingSoundEventData[i].OarsSoundEvents;
						if (oarsSoundEvents != null)
						{
							oarsSoundEvents.Stop();
						}
						this._rowingSoundEventData[i].OarsSoundEvents = SoundEvent.CreateEvent(ShipActuators._rowingSoundEventIds[i], this._cachedOwnerScene);
						this._rowingSoundEventData[i].OarsSoundEvents.SetParameter("RowingPower", this._rowingSoundEventData[i].SoundEventRowingPowerParam);
						this._rowingSoundEventData[i].OarsSoundEvents.SetParameter("OarsmanLevel", (float)this._rowingSoundEventData[i].NumberOfActiveOars);
						this._rowingSoundEventData[i].OarsSoundEvents.SetPosition(this._rowingSoundEventData[i].RowingSoundEventPositions);
						this._rowingSoundEventData[i].OarsSoundEvents.Play();
						this._rowingSoundEventData[i].ShouldTriggerOarSound = false;
					}
					else
					{
						SoundEvent oarsSoundEvents2 = this._rowingSoundEventData[i].OarsSoundEvents;
						if (oarsSoundEvents2 != null)
						{
							oarsSoundEvents2.SetPosition(this._rowingSoundEventData[i].RowingSoundEventPositions);
						}
					}
				}
				MatrixFrame globalFrame = this._ownerMissionShip.GlobalFrame;
				Vec3 centerOfMass = this._ownerMissionShip.GameEntity.CenterOfMass;
				Vec3 position = globalFrame.TransformToParent(centerOfMass);
				position.z += 3f;
				this._shipPresenceSoundEvent.SetPosition(position);
				this._shipPresenceSoundEvent.SetParameter("ForceContinuous", this._shipPresenceSoundParam);
				this._rudderSoundEvent.SetPosition(globalFrame.TransformToParent(this._rudderShipForce.LocalPosition));
				this._rudderSoundEvent.SetParameter("RudderStress", this._rudderStressSoundParam);
				return;
			}
			SoundEvent oarsSoundEvents3 = this._rowingSoundEventData[0].OarsSoundEvents;
			if (oarsSoundEvents3 != null)
			{
				oarsSoundEvents3.Stop();
			}
			SoundEvent oarsSoundEvents4 = this._rowingSoundEventData[1].OarsSoundEvents;
			if (oarsSoundEvents4 != null)
			{
				oarsSoundEvents4.Stop();
			}
			SoundEvent rudderSoundEvent = this._rudderSoundEvent;
			if (rudderSoundEvent != null)
			{
				rudderSoundEvent.Stop();
			}
			SoundEvent shipPresenceSoundEvent = this._shipPresenceSoundEvent;
			if (shipPresenceSoundEvent != null)
			{
				shipPresenceSoundEvent.Stop();
			}
			this._rowingSoundEventData[0].OarsSoundEvents = null;
			this._rowingSoundEventData[1].OarsSoundEvents = null;
			this._rudderSoundEvent = null;
			this._shipPresenceSoundEvent = null;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0004B884 File Offset: 0x00049A84
		private Vec3 CalculateRowingSoundPosition(in Vec3 closestOarGlobalPos, in Vec3 furthestOarGlobalPos)
		{
			Vec3 origin = SoundManager.GetListenerFrame().origin;
			Vec3 vec = furthestOarGlobalPos - closestOarGlobalPos;
			float value = Vec3.DotProduct(origin - closestOarGlobalPos, vec) / vec.LengthSquared;
			return closestOarGlobalPos + MathF.Clamp(value, 0f, 1f) * vec;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0004B8E8 File Offset: 0x00049AE8
		private float CalculateOarRowingPowerSoundParameter(OarSidePhaseController.OarSide oarSide, in Vec3 soundPos)
		{
			MBList<ShipForce> mblist = null;
			MBList<ValueTuple<GameEntity, MissionOar>> mblist2 = null;
			if (oarSide != OarSidePhaseController.OarSide.Left)
			{
				if (oarSide == OarSidePhaseController.OarSide.Right)
				{
					mblist = this._rightOarForces;
					mblist2 = this._rightSideOars;
				}
			}
			else
			{
				mblist = this._leftOarForces;
				mblist2 = this._leftSideOars;
			}
			MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
			float num = 0f;
			float num2 = 0f;
			float num3 = -1f;
			for (int i = 0; i < mblist.Count; i++)
			{
				float num4 = mblist2[i].Item2.IsExtracted ? 5000f : 0f;
				Vec3 vec = soundPos;
				float num5 = vec.Distance(bodyWorldTransform.TransformToParent(mblist[i].LocalPosition));
				if (num5 < 0.010000001f && num4 > 0f)
				{
					num3 = num4;
					break;
				}
				if (num5 > 0.010000001f)
				{
					float num6 = 1f / num5;
					num += num6 * num4;
					num2 += num6;
				}
			}
			if (num3 == -1f && num2 != 0f)
			{
				num3 = num / num2;
			}
			return MathF.Min(num3 * 0.1f, 500f);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0004BA14 File Offset: 0x00049C14
		private void LoadOars()
		{
			MBList<ShipOarDeck> mblist = this._ownerMissionShip.GameEntity.CollectScriptComponentsIncludingChildrenRecursive<ShipOarDeck>();
			this._leftOarsPhaseController = new OarSidePhaseController(this._ownerMissionShip, OarSidePhaseController.OarSide.Left);
			this._leftSideOars.Clear();
			this._leftOarForces.Clear();
			this._rightOarsPhaseController = new OarSidePhaseController(this._ownerMissionShip, OarSidePhaseController.OarSide.Right);
			this._rightSideOars.Clear();
			this._rightOarForces.Clear();
			this._maxOarLength = 0f;
			for (int i = 0; i < mblist.Count; i++)
			{
				ShipOarDeck shipOarDeck = mblist[i];
				OarDeckParameters parameters = shipOarDeck.GetParameters();
				this._maxOarLength = MathF.Max(this._maxOarLength, parameters.OarLength);
				List<WeakGameEntity> list = shipOarDeck.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_left");
				List<WeakGameEntity> list2 = shipOarDeck.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_right");
				foreach (WeakGameEntity weakGameEntity in list)
				{
					GameEntity gameEntity = GameEntity.CreateFromWeakEntity(weakGameEntity);
					MissionOar missionOar = MissionOar.CreateShipOar(this._ownerMissionShip, gameEntity, parameters, this._leftOarsPhaseController);
					this.GetOarScriptFromEntity(weakGameEntity).InitializeOar(missionOar);
					this._leftSideOars.Add(new ValueTuple<GameEntity, MissionOar>(gameEntity, missionOar));
					this._leftOarForces.Add(ShipForce.None(ShipForce.SourceType.Oar));
				}
				foreach (WeakGameEntity weakGameEntity2 in list2)
				{
					GameEntity gameEntity2 = GameEntity.CreateFromWeakEntity(weakGameEntity2);
					MissionOar missionOar2 = MissionOar.CreateShipOar(this._ownerMissionShip, gameEntity2, parameters, this._rightOarsPhaseController);
					this.GetOarScriptFromEntity(weakGameEntity2).InitializeOar(missionOar2);
					this._rightSideOars.Add(new ValueTuple<GameEntity, MissionOar>(gameEntity2, missionOar2));
					this._rightOarForces.Add(ShipForce.None(ShipForce.SourceType.Oar));
				}
			}
			OarDeckParameters oarDeckParameters;
			OarDeckParameters averageOarDeckParameters;
			ShipActuators.GenerateAverageSideDeckParameters(out oarDeckParameters, out averageOarDeckParameters, this._leftSideOars, this._rightSideOars);
			this._leftOarsPhaseController.SetAverageOarDeckParameters(oarDeckParameters);
			this._rightOarsPhaseController.SetAverageOarDeckParameters(averageOarDeckParameters);
			this._rowingSoundEventData[0].ClosestOarIndex = 0;
			this._rowingSoundEventData[1].ClosestOarIndex = 0;
			this._rowingSoundEventData[0].FurthestOarIndex = 0;
			this._rowingSoundEventData[1].FurthestOarIndex = 0;
			this._leftSideAverageOarLocalPos = Vec3.Zero;
			this._rightSideAverageOarLocalPos = Vec3.Zero;
			for (int j = 0; j < this._leftSideOars.Count; j++)
			{
				Vec3 bladeContact = this._leftSideOars[j].Item2.BladeContact;
				if (bladeContact.DistanceSquared(this._rudderStockLocalPosition) > this._leftSideOars[this._rowingSoundEventData[0].FurthestOarIndex].Item2.BladeContact.DistanceSquared(this._rudderStockLocalPosition))
				{
					this._rowingSoundEventData[0].FurthestOarIndex = j;
				}
				this._leftSideAverageOarLocalPos += bladeContact;
			}
			this._leftSideAverageOarLocalPos /= (float)this._leftSideOars.Count;
			for (int k = 0; k < this._leftSideOars.Count; k++)
			{
				Vec3 bladeContact2 = this._leftSideOars[k].Item2.BladeContact;
				Vec3 bladeContact3 = this._leftSideOars[this._rowingSoundEventData[0].FurthestOarIndex].Item2.BladeContact;
				if (bladeContact2.DistanceSquared(bladeContact3) > this._leftSideOars[this._rowingSoundEventData[0].ClosestOarIndex].Item2.BladeContact.DistanceSquared(bladeContact3))
				{
					this._rowingSoundEventData[0].ClosestOarIndex = k;
				}
			}
			for (int l = 0; l < this._rightSideOars.Count; l++)
			{
				Vec3 bladeContact4 = this._rightSideOars[l].Item2.BladeContact;
				if (bladeContact4.DistanceSquared(this._rudderStockLocalPosition) > this._rightSideOars[this._rowingSoundEventData[1].FurthestOarIndex].Item2.BladeContact.DistanceSquared(this._rudderStockLocalPosition))
				{
					this._rowingSoundEventData[1].FurthestOarIndex = l;
				}
				this._rightSideAverageOarLocalPos += bladeContact4;
			}
			this._rightSideAverageOarLocalPos /= (float)this._rightSideOars.Count;
			for (int m = 0; m < this._rightSideOars.Count; m++)
			{
				Vec3 bladeContact5 = this._rightSideOars[m].Item2.BladeContact;
				Vec3 bladeContact6 = this._rightSideOars[this._rowingSoundEventData[1].FurthestOarIndex].Item2.BladeContact;
				if (bladeContact5.DistanceSquared(bladeContact6) > this._rightSideOars[this._rowingSoundEventData[1].ClosestOarIndex].Item2.BladeContact.DistanceSquared(bladeContact6))
				{
					this._rowingSoundEventData[1].ClosestOarIndex = m;
				}
			}
			float num = 1f;
			float oarsmenSpeedMultiplier = 1f;
			if (this._ownerMissionShip.ShipOrigin != null)
			{
				num = 1f + this._ownerMissionShip.ShipOrigin.MaxOarForceFactor;
				oarsmenSpeedMultiplier = 1f + this._ownerMissionShip.ShipOrigin.MaxOarPowerFactor;
			}
			this._oarsmenForceMultiplier = this._ownerMissionShip.MissionShipObject.OarsmenForceMultiplier * num;
			this._oarsmenSpeedMultiplier = oarsmenSpeedMultiplier;
			this._oarFrictionMultiplier = this._ownerMissionShip.MissionShipObject.OarFrictionMultiplier;
			Vec3 vec = MissionOar.ComputeBladeContactVelocityAux(oarDeckParameters, 0f, 6.2831855f, 1f);
			this._oarsTipSpeedReferenceMultiplier = MathF.Abs(this._ownerMissionShip.MissionShipObject.OarsTipSpeed / vec.y);
			this._oarAppliedForceMultiplierForStoryMission = 1f;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0004C048 File Offset: 0x0004A248
		public void OnShipRemoved(MissionShip ship)
		{
			this._nearbyShips.Clear();
			this._timeLeftToUpdateNearbyShips = 0f;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0004C060 File Offset: 0x0004A260
		private static OarDeckParameters GenerateAverageSideDeckParametersAux([TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> sideOars)
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			foreach (ValueTuple<GameEntity, MissionOar> valueTuple in sideOars)
			{
				OarDeckParameters deckParameters = valueTuple.Item2.DeckParameters;
				num += deckParameters.VerticalBaseAngle;
				num2 += deckParameters.LateralBaseAngle;
				num3 += deckParameters.VerticalRotationAngle;
				num4 += deckParameters.LateralRotationAngle;
				num5 += deckParameters.OarLength;
				num6 += deckParameters.RetractionRate;
				num7 += deckParameters.RetractionOffset;
			}
			float num8 = 1f / (float)sideOars.Count;
			num *= num8;
			num2 *= num8;
			num3 *= num8;
			num4 *= num8;
			num5 *= num8;
			num6 *= num8;
			num7 *= num8;
			return new OarDeckParameters(num, num2, num3, num4, num5, num6, num7);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0004C174 File Offset: 0x0004A374
		private static void GenerateAverageSideDeckParameters(out OarDeckParameters leftSideAverageDeckParameters, out OarDeckParameters rightSideAverageDeckParameters, [TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> leftSideOars, [TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> rightSideOars)
		{
			leftSideAverageDeckParameters = ShipActuators.GenerateAverageSideDeckParametersAux(leftSideOars);
			rightSideAverageDeckParameters = ShipActuators.GenerateAverageSideDeckParametersAux(rightSideOars);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0004C188 File Offset: 0x0004A388
		private void LoadSails()
		{
			this._sails.Clear();
			this._sailForces.Clear();
			WeakGameEntity gameEntity = this._ownerMissionShip.GameEntity;
			for (int i = 0; i < this._ownerMissionShip.MissionShipObject.Sails.Count; i++)
			{
				ShipSail sailObject = this._ownerMissionShip.MissionShipObject.Sails[i];
				string text = "sail_center_" + i;
				List<WeakGameEntity> list = gameEntity.CollectChildrenEntitiesWithTag(text);
				if (list.Count > 0)
				{
					SailVisual firstScriptOfType = list[0].GetFirstScriptOfType<SailVisual>();
					firstScriptOfType.SoundsEnabled = true;
					list[0].CreateAndAddScriptComponent("MissionSail", true);
					MissionSail firstScriptOfType2 = list[0].GetFirstScriptOfType<MissionSail>();
					firstScriptOfType2.InitWithVariables(sailObject, this._ownerMissionShip, firstScriptOfType);
					this._sails.Add(firstScriptOfType2);
					this._sailForces.Add(ShipForce.None());
				}
				else
				{
					Debug.FailedAssert("Unable to find a sail entity on ship prefab (" + gameEntity.GetPrefabName() + ") with tag: " + text, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\ShipActuators\\ShipActuators.cs", "LoadSails", 643);
				}
			}
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0004C2B8 File Offset: 0x0004A4B8
		private void LoadRudder()
		{
			WeakGameEntity gameEntity = this._ownerMissionShip.GameEntity;
			if (this._ownerMissionShip.MissionShipObject.HasValidRudderStockPosition)
			{
				this._rudderStockLocalPosition = this._ownerMissionShip.MissionShipObject.RudderStockPosition;
				return;
			}
			List<WeakGameEntity> list = gameEntity.CollectChildrenEntitiesWithTag("rudder_stock");
			if (list.Count > 0)
			{
				this._rudderStockLocalPosition = list[0].GetFrame().origin;
				return;
			}
			Debug.FailedAssert("Stock position is not defined for ship: " + gameEntity.Name, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Missions\\ShipActuators\\ShipActuators.cs", "LoadRudder", 665);
			this._rudderStockLocalPosition = Vec3.Zero;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0004C35C File Offset: 0x0004A55C
		private void OnParallelTickRowers(float dt)
		{
			this._leftOarsPhaseController.OnParallelTick(dt);
			this._rightOarsPhaseController.OnParallelTick(dt);
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				this._leftSideOars[i].Item2.OnParallelTick(dt);
			}
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				this._rightSideOars[j].Item2.OnParallelTick(dt);
			}
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0004C3DC File Offset: 0x0004A5DC
		public static void BlendPhaseTo(ref ShipActuators.OarPhaseData phaseData, float targetPhase, float alphaInRadOverSeconds, float maxAlphaInRadOverSeconds, float fixedDt, bool toFullStop, bool isPartialStop)
		{
			targetPhase = MBMath.WrapAngleSafe(targetPhase);
			float num = MathF.Abs(MBMath.GetSmallestDifferenceBetweenTwoAngles(phaseData.CurPhase, targetPhase));
			if (phaseData.LockedToTargetPhase && num > alphaInRadOverSeconds * fixedDt * 2f)
			{
				phaseData.LockedToTargetPhase = false;
			}
			bool flag = false;
			if (!phaseData.LockedToTargetPhase)
			{
				if (toFullStop)
				{
					alphaInRadOverSeconds = maxAlphaInRadOverSeconds * 1.4f;
				}
				else if (isPartialStop)
				{
					alphaInRadOverSeconds = maxAlphaInRadOverSeconds * 1.4f;
				}
				else
				{
					alphaInRadOverSeconds = maxAlphaInRadOverSeconds * 1.3f;
					flag = true;
				}
			}
			if (!phaseData.LockedToTargetPhase)
			{
				float smallestDifferenceBetweenTwoAngles = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase + alphaInRadOverSeconds * fixedDt), targetPhase);
				float smallestDifferenceBetweenTwoAngles2 = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase - alphaInRadOverSeconds * fixedDt), targetPhase);
				float smallestDifferenceBetweenTwoAngles3 = MBMath.GetSmallestDifferenceBetweenTwoAngles(phaseData.CurPhase, targetPhase);
				float num2 = flag ? 0.005f : 0.3f;
				float num3 = MathF.Abs(smallestDifferenceBetweenTwoAngles3) / alphaInRadOverSeconds;
				float b = (toFullStop || isPartialStop) ? 0.03f : 0.1f;
				float num4;
				if ((MathF.Abs(smallestDifferenceBetweenTwoAngles3) > 1.5707964f) ? (MathF.Sign(phaseData.LastNonZeroRevolutionRate) >= 0) : (MathF.Abs(smallestDifferenceBetweenTwoAngles) < MathF.Abs(smallestDifferenceBetweenTwoAngles2)))
				{
					if (num3 > num2)
					{
						num4 = alphaInRadOverSeconds;
					}
					else
					{
						num4 = alphaInRadOverSeconds * MathF.Max(num3 / num2, b);
					}
				}
				else if (num3 > num2)
				{
					num4 = -alphaInRadOverSeconds;
				}
				else
				{
					num4 = -alphaInRadOverSeconds * MathF.Max(num3 / num2, b);
				}
				if (MathF.Abs(smallestDifferenceBetweenTwoAngles3 / num4) <= 0f)
				{
					phaseData.LockedToTargetPhase = true;
				}
				float smallestDifferenceBetweenTwoAngles4 = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase + num4 * fixedDt), targetPhase);
				float smallestDifferenceBetweenTwoAngles5 = MBMath.GetSmallestDifferenceBetweenTwoAngles(MBMath.WrapAngleSafe(phaseData.CurPhase - num4 * fixedDt), targetPhase);
				if (smallestDifferenceBetweenTwoAngles4 * smallestDifferenceBetweenTwoAngles5 <= 0f && MathF.Abs(smallestDifferenceBetweenTwoAngles3) <= MathF.Abs(num4 * fixedDt))
				{
					phaseData.LockedToTargetPhase = true;
				}
				phaseData.CurPhase += num4 * fixedDt;
				phaseData.CurPhase = MBMath.WrapAngleSafe(phaseData.CurPhase);
			}
			if (phaseData.LockedToTargetPhase)
			{
				phaseData.CurPhase = targetPhase;
			}
			phaseData.CurPhase = MBMath.WrapAngleSafe(phaseData.CurPhase);
			float valueTo = 1f;
			float num5 = 0.9599311f;
			if (!phaseData.LockedToTargetPhase && toFullStop && phaseData.CurPhase < num5 && phaseData.CurPhase > -num5)
			{
				valueTo = 0f;
			}
			phaseData.CycleArcSizeMult = MathF.Lerp(phaseData.CycleArcSizeMult, valueTo, fixedDt * 1.2f, 1E-05f);
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0004C638 File Offset: 0x0004A838
		private static float GetRowSpeedAccordingToPhase(float phase, bool forwards, bool partialTurn, bool onPointTurn)
		{
			ShipActuators.OarAnimKeyFrame[] array;
			if (onPointTurn)
			{
				array = ShipActuators.OarRowSpeedAnimationManager.OnPointTurnPhaseSpeedAnim;
				forwards = true;
			}
			else
			{
				array = (partialTurn ? ShipActuators.OarRowSpeedAnimationManager.PartialPhaseSpeedAnim : ShipActuators.OarRowSpeedAnimationManager.ForwardPhaseSpeedAnim);
			}
			float num = ((forwards ? phase : MBMath.WrapAngleSafe(6.2831855f - phase)) + 3.1415927f) / 6.2831855f;
			if (num >= 1f)
			{
				num -= 1f;
			}
			float result = 1f;
			if (forwards)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame = array[i];
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame2 = array[i + 1];
					if (oarAnimKeyFrame.KeyProgress <= num && num < oarAnimKeyFrame2.KeyProgress)
					{
						float num2 = oarAnimKeyFrame2.KeyProgress - oarAnimKeyFrame.KeyProgress;
						float amount = (num - oarAnimKeyFrame.KeyProgress) / num2;
						result = MathF.Lerp(oarAnimKeyFrame.Speed, oarAnimKeyFrame2.Speed, amount, 1E-05f);
						break;
					}
				}
			}
			else
			{
				for (int j = array.Length - 1; j >= 1; j--)
				{
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame3 = array[j];
					ShipActuators.OarAnimKeyFrame oarAnimKeyFrame4 = array[j - 1];
					if (oarAnimKeyFrame4.KeyProgress <= num && num < oarAnimKeyFrame3.KeyProgress)
					{
						float num3 = oarAnimKeyFrame3.KeyProgress - oarAnimKeyFrame4.KeyProgress;
						float amount2 = (num - oarAnimKeyFrame4.KeyProgress) / num3;
						result = MathF.Lerp(oarAnimKeyFrame4.Speed, oarAnimKeyFrame3.Speed, amount2, 1E-05f);
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x0004C790 File Offset: 0x0004A990
		private void FixedUpdateRowers(float fixedDt, in ShipActuatorRecord actuatorInput, in MatrixFrame shipEntityGlobalFrame, float shipForwardSpeed)
		{
			if (this._ownerMissionShip.Physics.NavalSinkingState == NavalPhysics.SinkingState.Floating && !this._ownerMissionShip.BeingAbandoned)
			{
				this._timeLeftToUpdateNearbyShips -= fixedDt;
				if (this._timeLeftToUpdateNearbyShips < 0f)
				{
					this._timeLeftToUpdateNearbyShips = MBRandom.RandomFloatRanged(0.15f, 0.2f);
					BoundingBox physicsBoundingBoxWithChildren = this._ownerMissionShip.Physics.PhysicsBoundingBoxWithChildren;
					Vec2 v = Vec2.Abs(physicsBoundingBoxWithChildren.max.AsVec2);
					physicsBoundingBoxWithChildren = this._ownerMissionShip.Physics.PhysicsBoundingBoxWithChildren;
					float distanceLimit = Vec2.Max(v, Vec2.Abs(physicsBoundingBoxWithChildren.min.AsVec2)).Length + this._maxOarLength;
					this._nearbyShips.Clear();
					NavalShipsLogic navalShipsLogic = this._navalShipsLogic;
					if (navalShipsLogic != null)
					{
						navalShipsLogic.FillClosestShips(shipEntityGlobalFrame, distanceLimit, this._nearbyShips, this._ownerMissionShip);
					}
				}
				int num = this._leftSideOars.Count + this._rightSideOars.Count;
				float num2 = (float)this.ComputeUsedOarCount() / (float)num;
				num2 = num2 * 0.9f + 0.1f;
				float num3 = 1f;
				this.FixedUpdateSideOars(fixedDt, shipEntityGlobalFrame, this._nearbyShips, this._leftSideOars, ref num3);
				this.FixedUpdateSideOars(fixedDt, shipEntityGlobalFrame, this._nearbyShips, this._rightSideOars, ref num3);
				float num4;
				float num5;
				this.UpdateRowerParameters(actuatorInput.RowerThrust, actuatorInput.RowerRotation, shipForwardSpeed, out num4, out num5);
				float num6 = (num4 >= 0f) ? this._rowersPhase : MBMath.WrapAngleSafe(6.2831855f - this._rowersPhase);
				float num7 = (num5 >= 0f) ? this._rowersPhase : MBMath.WrapAngleSafe(6.2831855f - this._rowersPhase);
				if (num4 == 0f && num5 == 0f)
				{
					num6 = 3.1415927f;
					num7 = 3.1415927f;
				}
				else if (num4 == 0f)
				{
					num6 = 3.1415927f;
				}
				else if (num5 == 0f)
				{
					num7 = 3.1415927f;
				}
				if (num4 != 0f)
				{
					this._leftPhaseData.LastNonZeroRevolutionRate = num4;
				}
				if (num5 != 0f)
				{
					this._rightPhaseData.LastNonZeroRevolutionRate = num5;
				}
				float num8 = MathF.Abs(num5);
				float num9 = MathF.Abs(num4);
				if (num8 == 1f && num9 == 1f)
				{
					this._evenCycle = true;
				}
				bool partialTurn = false;
				if (!this._evenCycle)
				{
					if (num8 < 1f && num8 > 0f)
					{
						num7 = 3.1415927f;
						partialTurn = true;
					}
					else if (num9 < 1f && num9 > 0f)
					{
						num6 = 3.1415927f;
						partialTurn = true;
					}
				}
				else if (num8 < 1f && num8 > 0f)
				{
					partialTurn = true;
				}
				else if (num9 < 1f && num9 > 0f)
				{
					partialTurn = true;
				}
				float num10 = MathF.Clamp(this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1.2f);
				bool onPointTurn = num4 * num5 < 0f;
				float a = ShipActuators.GetRowSpeedAccordingToPhase(num6, num4 >= 0f, partialTurn, onPointTurn);
				float b = ShipActuators.GetRowSpeedAccordingToPhase(num7, num5 >= 0f, partialTurn, onPointTurn);
				if (num8 < 1f && num8 > 0f)
				{
					b = float.MaxValue;
				}
				else if (num9 < 1f && num9 > 0f)
				{
					a = float.MaxValue;
				}
				float num11 = MathF.Min(a, b);
				float num12 = 6.2831855f * this._oarsTipSpeedReferenceMultiplier * this._oarsmenSpeedMultiplier;
				num12 *= num11;
				float num13;
				if (num4 == 0f && num5 == 0f)
				{
					num13 = 0f;
				}
				else
				{
					num13 = MathF.Lerp(this._lastFramePhaseRate, num12, 5f * fixedDt, 1E-05f);
				}
				ValueTuple<float, float> valueTuple = this.ComputeAverageOarTipPointForwardVelocities();
				float item = valueTuple.Item1;
				float item2 = valueTuple.Item2;
				float maxTipSpeed = this._ownerMissionShip.MissionShipObject.OarsTipSpeed / MathF.Max(num10, 0.5f);
				ValueTuple<float, float> valueTuple2 = this._leftOarsPhaseController.ComputeForceAndSlowDownFactor(num4, item, num6, num13, this._oarsmenForceMultiplier * num3, this._oarFrictionMultiplier * num10, maxTipSpeed);
				float item3 = valueTuple2.Item1;
				float item4 = valueTuple2.Item2;
				ValueTuple<float, float> valueTuple3 = this._rightOarsPhaseController.ComputeForceAndSlowDownFactor(num5, item2, num7, num13, this._oarsmenForceMultiplier * num3, this._oarFrictionMultiplier * num10, maxTipSpeed);
				float item5 = valueTuple3.Item1;
				float item6 = valueTuple3.Item2;
				float num14 = MathF.Min(item4, item6);
				num13 *= num14;
				this._lastFramePhaseRate = num13;
				this._rowersPhase += num13 * fixedDt;
				if (this._rowersPhase >= 3.1415927f)
				{
					this._evenCycle = !this._evenCycle;
				}
				this._rowersPhase = MBMath.WrapAngleSafe(this._rowersPhase);
				float num15 = num13;
				float num16 = num13;
				if (num4 == 0f)
				{
					num15 = 0f;
				}
				else if (num5 == 0f)
				{
					num16 = 0f;
				}
				bool isPartialStop = false;
				bool isPartialStop2 = false;
				if (!this._evenCycle)
				{
					if (num8 < 1f && num8 > 0f)
					{
						num16 = 0f;
						num7 = 3.1415927f;
						isPartialStop2 = true;
					}
					else if (num9 < 1f && num9 > 0f)
					{
						num15 = 0f;
						num6 = 3.1415927f;
						isPartialStop = true;
					}
				}
				else
				{
					if (num5 < 1f && num5 > 0f && this._rowersPhase > 1.5707964f)
					{
						num7 = 3.1415927f;
						isPartialStop2 = true;
					}
					else if (num5 > -1f && num5 < 0f && this._rowersPhase > 1.5707964f)
					{
						num7 = 3.1415927f;
						isPartialStop2 = true;
					}
					if (num4 < 1f && num4 > 0f && this._rowersPhase > 1.5707964f)
					{
						num6 = 3.1415927f;
						isPartialStop = true;
					}
					else if (num4 > -1f && num4 < 0f && this._rowersPhase > 1.5707964f)
					{
						num6 = 3.1415927f;
						isPartialStop = true;
					}
				}
				bool toFullStop = false;
				if (num4 == 0f && num5 == 0f)
				{
					toFullStop = true;
					this._rowersPhase = 3.1415927f;
				}
				ShipActuators.BlendPhaseTo(ref this._leftPhaseData, num6, num15, num12, fixedDt, toFullStop, isPartialStop);
				ShipActuators.BlendPhaseTo(ref this._rightPhaseData, num7, num16, num12, fixedDt, toFullStop, isPartialStop2);
				this._leftOarsPhaseController.SetPhaseData(this._leftPhaseData.CurPhase, num15, this._leftPhaseData.CycleArcSizeMult, num4);
				this._rightOarsPhaseController.SetPhaseData(this._rightPhaseData.CurPhase, num16, this._rightPhaseData.CycleArcSizeMult, num5);
				Vec3 f = shipEntityGlobalFrame.rotation.f;
				f.z = 0f;
				f.Normalize();
				this._rowingSoundEventData[0].NumberOfActiveOars = 0;
				this._rowingSoundEventData[1].NumberOfActiveOars = 0;
				for (int i = 0; i < this._leftSideOars.Count; i++)
				{
					Vec3 bladeContact = this._leftSideOars[i].Item2.BladeContact;
					Vec3 vec = num2 * item3 * this._oarAppliedForceMultiplierForStoryMission * num10 * f;
					this._leftOarForces[i] = new ShipForce(ref bladeContact, ref vec, ShipForce.SourceType.Oar, 1f);
					ShipActuators.RowingSoundEventData[] rowingSoundEventData = this._rowingSoundEventData;
					int num17 = 0;
					rowingSoundEventData[num17].NumberOfActiveOars = rowingSoundEventData[num17].NumberOfActiveOars + (this._leftSideOars[i].Item2.IsExtracted ? 1 : 0);
				}
				for (int j = 0; j < this._rightSideOars.Count; j++)
				{
					Vec3 bladeContact2 = this._rightSideOars[j].Item2.BladeContact;
					Vec3 vec2 = num2 * item5 * this._oarAppliedForceMultiplierForStoryMission * num10 * f;
					this._rightOarForces[j] = new ShipForce(ref bladeContact2, ref vec2, ShipForce.SourceType.Oar, 1f);
					ShipActuators.RowingSoundEventData[] rowingSoundEventData2 = this._rowingSoundEventData;
					int num18 = 1;
					rowingSoundEventData2[num18].NumberOfActiveOars = rowingSoundEventData2[num18].NumberOfActiveOars + (this._rightSideOars[j].Item2.IsExtracted ? 1 : 0);
				}
				this.CalculateOarSoundPositionsAndParams();
				return;
			}
			this.StopRovers();
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x0004CF80 File Offset: 0x0004B180
		private void StopRovers()
		{
			this._leftOarsPhaseController.Stop();
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				this._leftOarForces[i] = ShipForce.None();
			}
			this._rightOarsPhaseController.Stop();
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				this._rightOarForces[j] = ShipForce.None();
			}
			for (int k = 0; k < 2; k++)
			{
				SoundEvent oarsSoundEvents = this._rowingSoundEventData[k].OarsSoundEvents;
				if (oarsSoundEvents != null)
				{
					oarsSoundEvents.Stop();
				}
				this._rowingSoundEventData[k].OarsSoundEvents = null;
			}
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x0004D02C File Offset: 0x0004B22C
		private void FixedUpdateRudder(float fixedDt, in ShipActuatorRecord actuatorInput, in MatrixFrame shipEntityGlobalFrame, float shipForwardSpeed)
		{
			Vec3 u = shipEntityGlobalFrame.rotation.u;
			MatrixFrame matrixFrame = shipEntityGlobalFrame;
			Vec3 globalPoint = matrixFrame.TransformToParent(this._rudderStockLocalPosition);
			Vec3 linearVelocityAtGlobalPointForEntityWithDynamicBody = this._ownerMissionShip.GameEntity.GetLinearVelocityAtGlobalPointForEntityWithDynamicBody(globalPoint);
			Mat3 rotation = shipEntityGlobalFrame.rotation;
			Vec3 vec = rotation.TransformToLocal(linearVelocityAtGlobalPointForEntityWithDynamicBody);
			float lengthSquared = vec.LengthSquared;
			if (lengthSquared < 16f)
			{
				if (lengthSquared <= 1f)
				{
					vec = Vec3.Zero;
				}
				else
				{
					float length = vec.Length;
					float alpha = 1f - (length - 1f) / 3f;
					vec = Vec3.Lerp(vec, new Vec3(0f, (float)MathF.Sign(vec.y) * length, 0f, -1f), alpha);
				}
			}
			Vec3 vec2 = vec;
			vec2.z = 0f;
			vec2 = ((vec2.LengthSquared > 0.0001f) ? vec2 : new Vec3(0f, -1f, 0f, -1f));
			vec2.Normalize();
			Vec3 vec3 = vec2;
			if (vec3.y >= 0f)
			{
				vec3 = -vec3;
			}
			float rudderRotationMax = this._ownerMissionShip.MissionShipObject.RudderRotationMax;
			float num = -vec3.AsVec2.AngleBetween(new Vec2(0f, -1f));
			float num2 = 0.8f;
			num = MathF.Clamp(num, -rudderRotationMax * num2, rudderRotationMax * num2);
			float num3 = fixedDt * this._ownerMissionShip.MissionShipObject.RudderRotationRate * 2f;
			this._lastTargetRudderStabilityLocalRotation = num;
			if (this._lastTargetRudderStabilityLocalRotation > num)
			{
				this._lastTargetRudderStabilityLocalRotation -= num3;
				if (this._lastTargetRudderStabilityLocalRotation < num)
				{
					this._lastTargetRudderStabilityLocalRotation = num;
				}
			}
			else if (this._lastTargetRudderStabilityLocalRotation < num)
			{
				this._lastTargetRudderStabilityLocalRotation += num3;
				if (this._lastTargetRudderStabilityLocalRotation > num)
				{
					this._lastTargetRudderStabilityLocalRotation = num;
				}
			}
			num = this._lastTargetRudderStabilityLocalRotation;
			float num4 = actuatorInput.RudderRotation;
			num4 = (float)MathF.Sign(num4) * MathF.Pow(num4, 2f);
			int num5 = -MathF.Sign(num4);
			float num6 = num4 * (float)MathF.Sign((shipForwardSpeed > -1f) ? 1f : shipForwardSpeed) * this._ownerMissionShip.MissionShipObject.RudderRotationMax;
			this.VisualRudderPullDirection = MathF.Sign(num6);
			float num7 = fixedDt * this._ownerMissionShip.MissionShipObject.RudderRotationRate * ((this._lastAddedFromInputRudderLocalRotation * num6 <= 0f) ? 1f : 1f);
			if (this._lastAddedFromInputRudderLocalRotation > num6)
			{
				this._lastAddedFromInputRudderLocalRotation -= num7;
				if (this._lastAddedFromInputRudderLocalRotation < num6)
				{
					this._lastAddedFromInputRudderLocalRotation = num6;
				}
			}
			else if (this._lastAddedFromInputRudderLocalRotation < num6)
			{
				this._lastAddedFromInputRudderLocalRotation += num7;
				if (this._lastAddedFromInputRudderLocalRotation > num6)
				{
					this._lastAddedFromInputRudderLocalRotation = num6;
				}
			}
			this._lastAddedFromInputRudderLocalRotation = MathF.Clamp(num + this._lastAddedFromInputRudderLocalRotation, -rudderRotationMax, rudderRotationMax) - num;
			float f = MathF.Clamp(this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1f);
			float rudderSurfaceArea = this._ownerMissionShip.MissionShipObject.RudderBladeLength * this._ownerMissionShip.MissionShipObject.RudderBladeHeight;
			float rudderDeflectionCoef = this._ownerMissionShip.MissionShipObject.RudderDeflectionCoef;
			float rudderForceMax = this._ownerMissionShip.MissionShipObject.RudderForceMax;
			Vec3 v = Vec3.Zero;
			float num8 = this._lastAddedFromInputRudderLocalRotation;
			int num9 = (this._lastAddedFromInputRudderLocalRotation == 0f) ? 1 : (MathF.Ceiling(MathF.Abs(this._lastAddedFromInputRudderLocalRotation) / 0.0017453292f) + 1);
			num9 = MBMath.ClampInt(num9, 1, 250);
			for (int i = 0; i <= num9; i++)
			{
				float num10 = (float)i / (float)num9 * this._lastAddedFromInputRudderLocalRotation;
				float num11 = num + num10;
				num11 = MathF.Clamp(num11, -rudderRotationMax, rudderRotationMax);
				ValueTuple<Vec3, Vec3> valueTuple = ShipActuators.ComputeRudderDeflectionForce(num11, vec3, vec, vec2, rudderSurfaceArea);
				Vec3 item = valueTuple.Item1;
				Vec3 item2 = valueTuple.Item2;
				if (MathF.Sign(item2.x) == num5)
				{
					Vec3 vec4 = item + item2;
					vec4 *= MathF.Abs(u.z);
					vec4 *= rudderDeflectionCoef;
					vec4 *= f;
					rotation = shipEntityGlobalFrame.rotation;
					v = rotation.TransformToParent(vec4);
					num8 = num11 - num;
					if (MathF.Abs(vec4.x) >= rudderForceMax)
					{
						v *= rudderForceMax / MathF.Abs(vec4.x);
						break;
					}
				}
			}
			this._lastAddedFromInputRudderLocalRotation = num8;
			float num12 = fixedDt * this._ownerMissionShip.MissionShipObject.RudderRotationRate * 0.5f;
			if (this._lastAddedFromInputRudderLocalRotation > num8)
			{
				this._lastAddedFromInputRudderLocalRotation -= num12;
				if (this._lastAddedFromInputRudderLocalRotation < num8)
				{
					this._lastAddedFromInputRudderLocalRotation = num8;
				}
			}
			else if (this._lastAddedFromInputRudderLocalRotation < num8)
			{
				this._lastAddedFromInputRudderLocalRotation += num12;
				if (this._lastAddedFromInputRudderLocalRotation > num8)
				{
					this._lastAddedFromInputRudderLocalRotation = num8;
				}
			}
			num8 = this._lastAddedFromInputRudderLocalRotation;
			this._lastRudderLocalRotation = this._rudderLocalRotation;
			float valueTo = MathF.Clamp(num + num8, -rudderRotationMax, rudderRotationMax);
			this._rudderLocalRotation = MathF.Lerp(this._rudderLocalRotation, valueTo, fixedDt * 5f, 1E-05f);
			v *= 1f + this._ownerMissionShip.ShipOrigin.RudderSurfaceAreaFactor;
			Vec3 v2 = new Vec3(0f, -1f, 0f, -1f);
			v2.RotateAboutZ(this._rudderLocalRotation);
			Vec3 vec5 = this._rudderStockLocalPosition + v2 * (this._ownerMissionShip.MissionShipObject.RudderBladeLength * 0.5f);
			this._rudderShipForce = new ShipForce(ref vec5, ref v, ShipForce.SourceType.Rudder, rudderDeflectionCoef);
			this._shipPresenceSoundParam = MathF.Min(MathF.Abs(this._rudderShipForce.Force.Length / 10000f), 1f);
			this._rudderStressSoundParam = this._rudderShipForce.Force.LengthSquared / (rudderForceMax * rudderForceMax);
		}

		// Token: 0x06000AE3 RID: 2787 RVA: 0x0004D640 File Offset: 0x0004B840
		private void OnParallelTickRudder(float dt)
		{
			float amount;
			float num;
			this._cachedOwnerScene.GetInterpolationFactorForBodyWorldTransformSmoothing(out amount, out num);
			this.VisualRudderLocalRotation = MathF.Lerp(this._lastRudderLocalRotation, this._rudderLocalRotation, amount, 1E-05f);
			Vec3 vec = this._ownerMissionShip.GameEntity.GetGlobalFrame().TransformToParent(this._rudderStockLocalPosition);
			float num2 = MathF.Clamp(this._ownerMissionShip.Physics.LastSubmergedHeightFactorForActuators, 0f, 1f);
			float wakeVisibility = 0.15f * dt * num2;
			float num3 = this._shipPresenceSoundParam * 0.25f + 0.1f;
			this._cachedOwnerScene.AddWaterWakeWithCapsule(vec, num3 * 1.5f, vec, num3, wakeVisibility, 0f);
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0004D6FC File Offset: 0x0004B8FC
		private int ComputeExtractedOarCount()
		{
			int num = 0;
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				if (this._leftSideOars[i].Item2.IsExtracted)
				{
					num++;
				}
			}
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				if (this._rightSideOars[j].Item2.IsExtracted)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0004D770 File Offset: 0x0004B970
		private int ComputeUsedOarCount()
		{
			int num = 0;
			for (int i = 0; i < this._leftSideOars.Count; i++)
			{
				if (this._leftSideOars[i].Item2.IsUsed)
				{
					num++;
				}
			}
			for (int j = 0; j < this._rightSideOars.Count; j++)
			{
				if (this._rightSideOars[j].Item2.IsUsed)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0004D7E4 File Offset: 0x0004B9E4
		private ValueTuple<float, float> ComputeAverageOarTipPointForwardVelocities()
		{
			MatrixFrame bodyWorldTransform = this._ownerMissionShip.GameEntity.GetBodyWorldTransform();
			Vec3 centerOfMass = this._ownerMissionShip.GameEntity.CenterOfMass;
			Vec3 v = bodyWorldTransform.TransformToParent(centerOfMass);
			Vec3 linearVelocity = this._ownerMissionShip.Physics.LinearVelocity;
			Vec3 angularVelocity = this._ownerMissionShip.Physics.AngularVelocity;
			Vec3 vb = bodyWorldTransform.TransformToParent(this._leftSideAverageOarLocalPos) - v;
			Vec3 v2 = Vec3.CrossProduct(angularVelocity, vb);
			float item = Vec3.DotProduct(linearVelocity + v2, bodyWorldTransform.rotation.f);
			Vec3 vb2 = bodyWorldTransform.TransformToParent(this._rightSideAverageOarLocalPos) - v;
			Vec3 v3 = Vec3.CrossProduct(angularVelocity, vb2);
			float item2 = Vec3.DotProduct(linearVelocity + v3, bodyWorldTransform.rotation.f);
			return new ValueTuple<float, float>(item, item2);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0004D8C0 File Offset: 0x0004BAC0
		private void FixedUpdateSideOars(float fixedDt, in MatrixFrame shipGlobalFrame, [TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})] MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> nearbyShips, [TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})] MBList<ValueTuple<GameEntity, MissionOar>> shipOars, ref float maxForceMultiplierFromUser)
		{
			for (int i = 0; i < shipOars.Count; i++)
			{
				MissionOar item = shipOars[i].Item2;
				item.FixedUpdate(fixedDt, shipGlobalFrame, nearbyShips);
				maxForceMultiplierFromUser = MathF.Max(maxForceMultiplierFromUser, item.ForceMultiplierFromUserAgent);
			}
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0004D908 File Offset: 0x0004BB08
		private void UpdateRowerParameters(float rowersThrustRate, float rowersRotationRate, float shipForwardSpeed, out float leftRowersNeededRevolutionRate, out float rightRowersNeededRevolutionRate)
		{
			if (rowersThrustRate != 0f || rowersRotationRate == 0f)
			{
				leftRowersNeededRevolutionRate = rowersThrustRate;
				rightRowersNeededRevolutionRate = rowersThrustRate;
				if (rowersRotationRate != 0f)
				{
					float num = 0.5f;
					if (shipForwardSpeed * rowersThrustRate < 0f && MathF.Abs(shipForwardSpeed) > 6f)
					{
						num = 0f;
					}
					if (rowersThrustRate * rowersRotationRate > 0f)
					{
						leftRowersNeededRevolutionRate = num;
						return;
					}
					rightRowersNeededRevolutionRate = num;
				}
				return;
			}
			if (MathF.Abs(shipForwardSpeed) <= 6f)
			{
				leftRowersNeededRevolutionRate = -rowersRotationRate;
				rightRowersNeededRevolutionRate = rowersRotationRate;
				return;
			}
			if (rowersRotationRate > 0f)
			{
				rightRowersNeededRevolutionRate = rowersRotationRate;
				leftRowersNeededRevolutionRate = 0f;
				return;
			}
			leftRowersNeededRevolutionRate = -rowersRotationRate;
			rightRowersNeededRevolutionRate = 0f;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x0004D9A8 File Offset: 0x0004BBA8
		private IShipOarScriptComponent GetOarScriptFromEntity(WeakGameEntity oarEntity)
		{
			IShipOarScriptComponent shipOarScriptComponent = null;
			WeakGameEntity weakGameEntity = oarEntity;
			while (weakGameEntity.IsValid && shipOarScriptComponent == null)
			{
				shipOarScriptComponent = weakGameEntity.GetFirstScriptOfType<ShipOarMachine>();
				if (shipOarScriptComponent == null)
				{
					shipOarScriptComponent = weakGameEntity.GetFirstScriptOfType<ShipUnmannedOar>();
				}
				weakGameEntity = weakGameEntity.Parent;
			}
			return shipOarScriptComponent;
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0004D9E4 File Offset: 0x0004BBE4
		internal static float ComputeActuatorParameter(float value, float target, float dt, float incrementRate)
		{
			float num = target - value;
			float num2 = Math.Min(Math.Abs(num), dt * incrementRate);
			return value + (float)MathF.Sign(num) * num2;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0004DA10 File Offset: 0x0004BC10
		private static ValueTuple<Vec3, Vec3> ComputeRudderDeflectionForce(float totalTargetRot, in Vec3 unClampedRudderStabilityDirectionLocal, in Vec3 rudderStockLocalVelocity, in Vec3 rudderStockLocalVelocityDirection, float rudderSurfaceArea)
		{
			Vec3 vec = new Vec3(0f, -1f, 0f, -1f);
			vec.RotateAboutZ(totalTargetRot);
			Vec2 asVec = vec.AsVec2;
			Vec3 vec2 = unClampedRudderStabilityDirectionLocal;
			float num = asVec.AngleBetween(vec2.AsVec2);
			if (num < -1.5707964f)
			{
				num += 3.1415927f;
			}
			else if (num > 1.5707964f)
			{
				num -= 3.1415927f;
			}
			float num2 = 0.5f * NavalPhysics.GetWaterDensity();
			vec2 = rudderStockLocalVelocity;
			float num3 = num2 * vec2.LengthSquared;
			float num4 = MathF.Abs(num);
			float num5 = (float)MathF.Sign((num == 0f) ? 1f : num);
			float valueFrom = 0.72f * (6.2831855f * num);
			float valueTo = 1.1f * MathF.Sin(2f * num4) * num5;
			float num6 = MathF.Sin(num4);
			float amount = MBMath.SmoothStep(0.20943952f, 0.61086524f, num4);
			float num7 = MBMath.Lerp(valueFrom, valueTo, amount, 1E-05f);
			float num8 = (0.06f + 0.1f * num7 * num7 + 1.1f * num6) * num6;
			float f = num7 * num3 * rudderSurfaceArea;
			float f2 = num8 * num3 * rudderSurfaceArea;
			Vec3 vec3 = -rudderStockLocalVelocityDirection;
			Vec3 v = vec3;
			v.RotateAboutZ(1.5707964f);
			Vec3 item = f2 * vec3;
			Vec3 item2 = f * v;
			return new ValueTuple<Vec3, Vec3>(item, item2);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0004DB6C File Offset: 0x0004BD6C
		public void SetOarAppliedForceMultiplierForStoryMission(float newOarAppliedForceMultiplierForStoryMission)
		{
			this._oarAppliedForceMultiplierForStoryMission = newOarAppliedForceMultiplierForStoryMission;
		}

		// Token: 0x04000637 RID: 1591
		private static readonly int[] _rowingSoundEventIds = new int[]
		{
			SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/rowing/rowing_left_side"),
			SoundManager.GetEventGlobalIndex("event:/mission/movement/vessel/rowing/rowing_right_side")
		};

		// Token: 0x04000638 RID: 1592
		public const string SailTagPrefix = "sail_center_";

		// Token: 0x04000639 RID: 1593
		public const string RudderStockPositionTag = "rudder_stock";

		// Token: 0x0400063A RID: 1594
		private const float MinSpeedToUseBothOarsToTurn = 6f;

		// Token: 0x0400063B RID: 1595
		private static readonly int _rudderSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/ship_steering");

		// Token: 0x0400063C RID: 1596
		private static readonly int _shipPresenceSoundEventId = SoundEvent.GetEventIdFromString("event:/mission/movement/vessel/basic_ship_presence");

		// Token: 0x0400063F RID: 1599
		private float _rudderLocalRotation;

		// Token: 0x04000640 RID: 1600
		private float _lastRudderLocalRotation;

		// Token: 0x04000641 RID: 1601
		private float _lastAddedFromInputRudderLocalRotation;

		// Token: 0x04000642 RID: 1602
		private float _lastTargetRudderStabilityLocalRotation;

		// Token: 0x04000643 RID: 1603
		private Vec3 _rudderStockLocalPosition;

		// Token: 0x04000644 RID: 1604
		private readonly MissionShip _ownerMissionShip;

		// Token: 0x04000645 RID: 1605
		private readonly Scene _cachedOwnerScene;

		// Token: 0x04000646 RID: 1606
		private float _rowersPhase;

		// Token: 0x04000647 RID: 1607
		private float _lastFramePhaseRate;

		// Token: 0x04000648 RID: 1608
		private bool _evenCycle;

		// Token: 0x04000649 RID: 1609
		private ShipActuators.OarPhaseData _leftPhaseData;

		// Token: 0x0400064A RID: 1610
		private ShipActuators.OarPhaseData _rightPhaseData;

		// Token: 0x0400064B RID: 1611
		private readonly MBList<MissionSail> _sails = new MBList<MissionSail>();

		// Token: 0x0400064C RID: 1612
		[TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})]
		private readonly MBList<ValueTuple<GameEntity, MissionOar>> _leftSideOars = new MBList<ValueTuple<GameEntity, MissionOar>>();

		// Token: 0x0400064D RID: 1613
		[TupleElementNames(new string[]
		{
			"entity",
			"oar"
		})]
		private readonly MBList<ValueTuple<GameEntity, MissionOar>> _rightSideOars = new MBList<ValueTuple<GameEntity, MissionOar>>();

		// Token: 0x0400064E RID: 1614
		private MBList<ShipForce> _leftOarForces = new MBList<ShipForce>();

		// Token: 0x0400064F RID: 1615
		private MBList<ShipForce> _rightOarForces = new MBList<ShipForce>();

		// Token: 0x04000650 RID: 1616
		private MBList<ShipForce> _sailForces = new MBList<ShipForce>();

		// Token: 0x04000651 RID: 1617
		private ShipForce _rudderShipForce;

		// Token: 0x04000652 RID: 1618
		private OarSidePhaseController _leftOarsPhaseController;

		// Token: 0x04000653 RID: 1619
		private OarSidePhaseController _rightOarsPhaseController;

		// Token: 0x04000654 RID: 1620
		private float _oarsmenForceMultiplier;

		// Token: 0x04000655 RID: 1621
		private float _oarsmenSpeedMultiplier;

		// Token: 0x04000656 RID: 1622
		private float _oarsTipSpeedReferenceMultiplier;

		// Token: 0x04000657 RID: 1623
		private float _oarFrictionMultiplier;

		// Token: 0x04000658 RID: 1624
		private float _oarAppliedForceMultiplierForStoryMission;

		// Token: 0x04000659 RID: 1625
		private float _maxOarLength;

		// Token: 0x0400065A RID: 1626
		[TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})]
		private readonly MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> _nearbyShips;

		// Token: 0x0400065B RID: 1627
		private float _timeLeftToUpdateNearbyShips;

		// Token: 0x0400065C RID: 1628
		private readonly NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400065D RID: 1629
		private Vec3 _leftSideAverageOarLocalPos;

		// Token: 0x0400065E RID: 1630
		private Vec3 _rightSideAverageOarLocalPos;

		// Token: 0x0400065F RID: 1631
		private SoundEvent _rudderSoundEvent;

		// Token: 0x04000660 RID: 1632
		private SoundEvent _shipPresenceSoundEvent;

		// Token: 0x04000661 RID: 1633
		private ShipActuators.RowingSoundEventData[] _rowingSoundEventData = new ShipActuators.RowingSoundEventData[2];

		// Token: 0x04000662 RID: 1634
		private float _rudderStressSoundParam;

		// Token: 0x04000663 RID: 1635
		private float _shipPresenceSoundParam;

		// Token: 0x0200021F RID: 543
		private struct RowingSoundEventData
		{
			// Token: 0x04000F42 RID: 3906
			internal float SoundEventRowingPowerParam;

			// Token: 0x04000F43 RID: 3907
			internal int NumberOfActiveOars;

			// Token: 0x04000F44 RID: 3908
			internal bool ShouldTriggerOarSound;

			// Token: 0x04000F45 RID: 3909
			internal bool IsOarsInWater;

			// Token: 0x04000F46 RID: 3910
			internal Vec3 RowingSoundEventPositions;

			// Token: 0x04000F47 RID: 3911
			internal int FurthestOarIndex;

			// Token: 0x04000F48 RID: 3912
			internal int ClosestOarIndex;

			// Token: 0x04000F49 RID: 3913
			internal SoundEvent OarsSoundEvents;
		}

		// Token: 0x02000220 RID: 544
		public struct OarPhaseData
		{
			// Token: 0x04000F4A RID: 3914
			public float CurPhase;

			// Token: 0x04000F4B RID: 3915
			public float LastNonZeroRevolutionRate;

			// Token: 0x04000F4C RID: 3916
			public bool LockedToTargetPhase;

			// Token: 0x04000F4D RID: 3917
			public float CycleArcSizeMult;
		}

		// Token: 0x02000221 RID: 545
		public struct OarAnimKeyFrame
		{
			// Token: 0x06001BB6 RID: 7094 RVA: 0x000BA011 File Offset: 0x000B8211
			public OarAnimKeyFrame(float keyProgress, float speed)
			{
				this.KeyProgress = keyProgress;
				this.Speed = speed;
			}

			// Token: 0x04000F4E RID: 3918
			public float KeyProgress;

			// Token: 0x04000F4F RID: 3919
			public float Speed;
		}

		// Token: 0x02000222 RID: 546
		private static class OarRowSpeedAnimationManager
		{
			// Token: 0x04000F50 RID: 3920
			public static ShipActuators.OarAnimKeyFrame[] ForwardPhaseSpeedAnim = new ShipActuators.OarAnimKeyFrame[]
			{
				new ShipActuators.OarAnimKeyFrame(0f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.15f, 1.6f),
				new ShipActuators.OarAnimKeyFrame(0.25f, 1.2f),
				new ShipActuators.OarAnimKeyFrame(0.3f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.65f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.7f, 1.4f),
				new ShipActuators.OarAnimKeyFrame(0.75f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.9f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(1f, 1.5f)
			};

			// Token: 0x04000F51 RID: 3921
			public static ShipActuators.OarAnimKeyFrame[] PartialPhaseSpeedAnim = new ShipActuators.OarAnimKeyFrame[]
			{
				new ShipActuators.OarAnimKeyFrame(0f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.15f, 1.6f),
				new ShipActuators.OarAnimKeyFrame(0.25f, 1.2f),
				new ShipActuators.OarAnimKeyFrame(0.3f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.65f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.7f, 1.4f),
				new ShipActuators.OarAnimKeyFrame(0.75f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.9f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(1f, 1.5f)
			};

			// Token: 0x04000F52 RID: 3922
			public static ShipActuators.OarAnimKeyFrame[] OnPointTurnPhaseSpeedAnim = new ShipActuators.OarAnimKeyFrame[]
			{
				new ShipActuators.OarAnimKeyFrame(0f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.15f, 1.6f),
				new ShipActuators.OarAnimKeyFrame(0.25f, 1.2f),
				new ShipActuators.OarAnimKeyFrame(0.3f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.65f, 1f),
				new ShipActuators.OarAnimKeyFrame(0.7f, 1.4f),
				new ShipActuators.OarAnimKeyFrame(0.75f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(0.9f, 1.5f),
				new ShipActuators.OarAnimKeyFrame(1f, 1.5f)
			};
		}
	}
}
