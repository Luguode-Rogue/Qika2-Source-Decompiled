using System;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.Library;

namespace NavalDLC.Missions.ShipInput
{
	// Token: 0x0200008A RID: 138
	public class ShipInputProcessor
	{
		// Token: 0x060009CD RID: 2509 RVA: 0x00045930 File Offset: 0x00043B30
		public ShipInputProcessor(MissionShip ownerShip)
		{
			this._ownerShip = ownerShip;
			this._rowerThrust = 0f;
			this._rowerRotation = 0f;
			this._rudderRotation = 0f;
			this._squareSailSetting = 0f;
			this._lateenSailSetting = 0f;
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00045984 File Offset: 0x00043B84
		public ShipActuatorRecord OnParallelFixedTick(float fixedDt, in ShipInputRecord inputRecord)
		{
			ShipInputRecord shipInputRecord = inputRecord;
			if (shipInputRecord.RowerLongitudinal == RowerLongitudinalInput.Forward)
			{
				this._rowerThrust = 1f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.RowerLongitudinal == RowerLongitudinalInput.Backward)
				{
					this._rowerThrust = -1f;
				}
				else
				{
					this._rowerThrust = 0f;
				}
			}
			float rowerThrustDoubleTap = 0f;
			shipInputRecord = inputRecord;
			if (shipInputRecord.RowerLongitudinalDoubleTap == RowerLongitudinalInput.Forward)
			{
				rowerThrustDoubleTap = 1f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.RowerLongitudinalDoubleTap == RowerLongitudinalInput.Backward)
				{
					rowerThrustDoubleTap = -1f;
				}
			}
			shipInputRecord = inputRecord;
			if (shipInputRecord.RowerLateral == RowerLateralInput.Left)
			{
				this._rowerRotation = 1f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.RowerLateral == RowerLateralInput.Right)
				{
					this._rowerRotation = -1f;
				}
				else
				{
					shipInputRecord = inputRecord;
					if (shipInputRecord.RowerLateral == RowerLateralInput.Stop)
					{
						this._rowerRotation = 0f;
					}
					else
					{
						this._rowerRotation = 0f;
					}
				}
			}
			shipInputRecord = inputRecord;
			this._rudderRotation = shipInputRecord.RudderLateral;
			shipInputRecord = inputRecord;
			if (shipInputRecord.Sail == SailInput.Raised)
			{
				this._squareSailSetting = 0f;
				this._lateenSailSetting = 0f;
			}
			else
			{
				shipInputRecord = inputRecord;
				if (shipInputRecord.Sail == SailInput.SquareSailsRaised)
				{
					this._squareSailSetting = 0f;
					this._lateenSailSetting = 1f;
				}
				else
				{
					shipInputRecord = inputRecord;
					if (shipInputRecord.Sail == SailInput.Full)
					{
						this._squareSailSetting = 1f;
						this._lateenSailSetting = 1f;
					}
				}
			}
			this._squareSailSetting = MathF.Clamp(this._squareSailSetting, 0f, 1f);
			this._lateenSailSetting = MathF.Clamp(this._lateenSailSetting, 0f, 1f);
			return new ShipActuatorRecord(this._rowerThrust, rowerThrustDoubleTap, this._rowerRotation, this._rudderRotation, this._squareSailSetting, this._lateenSailSetting);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00045B59 File Offset: 0x00043D59
		public void Deallocate()
		{
			this._ownerShip = null;
		}

		// Token: 0x040005A0 RID: 1440
		private MissionShip _ownerShip;

		// Token: 0x040005A1 RID: 1441
		private float _rowerThrust;

		// Token: 0x040005A2 RID: 1442
		private float _rowerRotation;

		// Token: 0x040005A3 RID: 1443
		private float _rudderRotation;

		// Token: 0x040005A4 RID: 1444
		private float _squareSailSetting;

		// Token: 0x040005A5 RID: 1445
		private float _lateenSailSetting;
	}
}
