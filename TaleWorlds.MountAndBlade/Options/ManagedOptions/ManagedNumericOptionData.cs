using System;
using TaleWorlds.Engine.Options;

namespace TaleWorlds.MountAndBlade.Options.ManagedOptions
{
	// Token: 0x0200039E RID: 926
	public class ManagedNumericOptionData : ManagedOptionData, INumericOptionData, IOptionData
	{
		// Token: 0x0600352E RID: 13614 RVA: 0x000DB92C File Offset: 0x000D9B2C
		public ManagedNumericOptionData(ManagedOptions.ManagedOptionsType type) : base(type)
		{
			this._minValue = ManagedNumericOptionData.GetLimitValue(this.Type, true);
			this._maxValue = ManagedNumericOptionData.GetLimitValue(this.Type, false);
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x000DB959 File Offset: 0x000D9B59
		public float GetMinValue()
		{
			return this._minValue;
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000DB961 File Offset: 0x000D9B61
		public float GetMaxValue()
		{
			return this._maxValue;
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000DB96C File Offset: 0x000D9B6C
		private static float GetLimitValue(ManagedOptions.ManagedOptionsType type, bool isMin)
		{
			if (type <= ManagedOptions.ManagedOptionsType.AutoSaveInterval)
			{
				if (type == ManagedOptions.ManagedOptionsType.BattleSize)
				{
					return (float)(isMin ? BannerlordConfig.MinBattleSize : BannerlordConfig.MaxBattleSize);
				}
				if (type == ManagedOptions.ManagedOptionsType.AutoSaveInterval)
				{
					if (!isMin)
					{
						return 60f;
					}
					return 4f;
				}
			}
			else if (type != ManagedOptions.ManagedOptionsType.FirstPersonFov)
			{
				if (type != ManagedOptions.ManagedOptionsType.CombatCameraDistance)
				{
					if (type == ManagedOptions.ManagedOptionsType.UIScale)
					{
						if (!isMin)
						{
							return 1f;
						}
						return 0.75f;
					}
				}
				else
				{
					if (!isMin)
					{
						return 2.4f;
					}
					return 0.7f;
				}
			}
			else
			{
				if (!isMin)
				{
					return 100f;
				}
				return 45f;
			}
			if (!isMin)
			{
				return 1f;
			}
			return 0f;
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000DB9F8 File Offset: 0x000D9BF8
		public bool GetIsDiscrete()
		{
			ManagedOptions.ManagedOptionsType type = this.Type;
			if (type <= ManagedOptions.ManagedOptionsType.AutoSaveInterval)
			{
				if (type != ManagedOptions.ManagedOptionsType.BattleSize && type != ManagedOptions.ManagedOptionsType.AutoSaveInterval)
				{
					return false;
				}
			}
			else if (type != ManagedOptions.ManagedOptionsType.FirstPersonFov)
			{
				if (type != ManagedOptions.ManagedOptionsType.UIScale)
				{
					return false;
				}
				return false;
			}
			return true;
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x000DBA2B File Offset: 0x000D9C2B
		public int GetDiscreteIncrementInterval()
		{
			return 1;
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x000DBA30 File Offset: 0x000D9C30
		public bool GetShouldUpdateContinuously()
		{
			ManagedOptions.ManagedOptionsType type = this.Type;
			return type != ManagedOptions.ManagedOptionsType.UIScale;
		}

		// Token: 0x04001693 RID: 5779
		private readonly float _minValue;

		// Token: 0x04001694 RID: 5780
		private readonly float _maxValue;
	}
}
