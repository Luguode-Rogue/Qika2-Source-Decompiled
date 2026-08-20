using System;

namespace TaleWorlds.Engine.Options
{
	// Token: 0x020000A9 RID: 169
	public class NativeNumericOptionData : NativeOptionData, INumericOptionData, IOptionData
	{
		// Token: 0x06000F5E RID: 3934 RVA: 0x00012247 File Offset: 0x00010447
		public NativeNumericOptionData(NativeOptions.NativeOptionsType type) : base(type)
		{
			this._minValue = NativeNumericOptionData.GetLimitValue(this.Type, true);
			this._maxValue = NativeNumericOptionData.GetLimitValue(this.Type, false);
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00012274 File Offset: 0x00010474
		public float GetMinValue()
		{
			return this._minValue;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0001227C File Offset: 0x0001047C
		public float GetMaxValue()
		{
			return this._maxValue;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00012284 File Offset: 0x00010484
		private static float GetLimitValue(NativeOptions.NativeOptionsType type, bool isMin)
		{
			if (type <= NativeOptions.NativeOptionsType.Brightness)
			{
				switch (type)
				{
				case NativeOptions.NativeOptionsType.MouseSensitivity:
					if (!isMin)
					{
						return 1f;
					}
					return 0.3f;
				case NativeOptions.NativeOptionsType.InvertMouseYAxis:
				case NativeOptions.NativeOptionsType.EnableVibration:
				case NativeOptions.NativeOptionsType.EnableGyroAssistedAim:
					break;
				case NativeOptions.NativeOptionsType.MouseYMovementScale:
					if (!isMin)
					{
						return 4f;
					}
					return 0.25f;
				case NativeOptions.NativeOptionsType.TrailAmount:
					if (!isMin)
					{
						return 1f;
					}
					return 0f;
				case NativeOptions.NativeOptionsType.GyroAimSensitivity:
					if (!isMin)
					{
						return 1f;
					}
					return 0f;
				default:
					switch (type)
					{
					case NativeOptions.NativeOptionsType.ResolutionScale:
						if (!isMin)
						{
							return 100f;
						}
						return 50f;
					case NativeOptions.NativeOptionsType.FrameLimiter:
						if (!isMin)
						{
							return 360f;
						}
						return 30f;
					case NativeOptions.NativeOptionsType.Brightness:
						if (!isMin)
						{
							return 100f;
						}
						return 0f;
					}
					break;
				}
			}
			else if (type != NativeOptions.NativeOptionsType.SharpenAmount)
			{
				switch (type)
				{
				case NativeOptions.NativeOptionsType.BrightnessMin:
					if (!isMin)
					{
						return 0.3f;
					}
					return 0f;
				case NativeOptions.NativeOptionsType.BrightnessMax:
					if (!isMin)
					{
						return 1f;
					}
					return 0.7f;
				case NativeOptions.NativeOptionsType.ExposureCompensation:
					if (!isMin)
					{
						return 2f;
					}
					return -2f;
				case NativeOptions.NativeOptionsType.DynamicResolutionTarget:
					if (!isMin)
					{
						return 240f;
					}
					return 30f;
				}
			}
			else
			{
				if (!isMin)
				{
					return 100f;
				}
				return 0f;
			}
			if (!isMin)
			{
				return 1f;
			}
			return 0f;
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x000123CC File Offset: 0x000105CC
		public bool GetIsDiscrete()
		{
			NativeOptions.NativeOptionsType type = this.Type;
			if (type <= NativeOptions.NativeOptionsType.Brightness)
			{
				if (type - NativeOptions.NativeOptionsType.ResolutionScale > 1 && type != NativeOptions.NativeOptionsType.Brightness)
				{
					return false;
				}
			}
			else if (type != NativeOptions.NativeOptionsType.SharpenAmount)
			{
				switch (type)
				{
				case NativeOptions.NativeOptionsType.BrightnessMin:
				case NativeOptions.NativeOptionsType.BrightnessMax:
				case NativeOptions.NativeOptionsType.ExposureCompensation:
				case NativeOptions.NativeOptionsType.DynamicResolutionTarget:
					break;
				case NativeOptions.NativeOptionsType.BrightnessCalibrated:
				case NativeOptions.NativeOptionsType.DynamicResolution:
					return false;
				default:
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00012420 File Offset: 0x00010620
		public int GetDiscreteIncrementInterval()
		{
			NativeOptions.NativeOptionsType type = this.Type;
			if (type == NativeOptions.NativeOptionsType.SharpenAmount)
			{
				return 5;
			}
			return 1;
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0001243C File Offset: 0x0001063C
		public bool GetShouldUpdateContinuously()
		{
			return true;
		}

		// Token: 0x0400021D RID: 541
		private readonly float _minValue;

		// Token: 0x0400021E RID: 542
		private readonly float _maxValue;
	}
}
