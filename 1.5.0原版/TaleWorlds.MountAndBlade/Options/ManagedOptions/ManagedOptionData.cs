using System;
using TaleWorlds.Engine.Options;

namespace TaleWorlds.MountAndBlade.Options.ManagedOptions
{
	// Token: 0x0200039F RID: 927
	public abstract class ManagedOptionData : IOptionData
	{
		// Token: 0x06003535 RID: 13621 RVA: 0x000DBA4C File Offset: 0x000D9C4C
		protected ManagedOptionData(ManagedOptions.ManagedOptionsType type)
		{
			this.Type = type;
			this._value = ManagedOptions.GetConfig(type);
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x000DBA67 File Offset: 0x000D9C67
		public virtual float GetDefaultValue()
		{
			return ManagedOptions.GetDefaultConfig(this.Type);
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x000DBA74 File Offset: 0x000D9C74
		public void Commit()
		{
			if (this._value != ManagedOptions.GetConfig(this.Type))
			{
				ManagedOptions.SetConfig(this.Type, this._value);
			}
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x000DBA9A File Offset: 0x000D9C9A
		public float GetValue(bool forceRefresh)
		{
			if (forceRefresh)
			{
				this._value = ManagedOptions.GetConfig(this.Type);
			}
			return this._value;
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x000DBAB6 File Offset: 0x000D9CB6
		public void SetValue(float value)
		{
			this._value = value;
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x000DBABF File Offset: 0x000D9CBF
		public object GetOptionType()
		{
			return this.Type;
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x000DBACC File Offset: 0x000D9CCC
		public bool IsNative()
		{
			return false;
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x000DBACF File Offset: 0x000D9CCF
		public bool IsAction()
		{
			return false;
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x000DBAD4 File Offset: 0x000D9CD4
		public ValueTuple<string, bool> GetIsDisabledAndReasonID()
		{
			ManagedOptions.ManagedOptionsType type = this.Type;
			if (type - ManagedOptions.ManagedOptionsType.ControlBlockDirection <= 1 && BannerlordConfig.GyroOverrideForAttackDefend)
			{
				return new ValueTuple<string, bool>("str_gyro_overrides_attack_block_direction", true);
			}
			return new ValueTuple<string, bool>(string.Empty, false);
		}

		// Token: 0x04001695 RID: 5781
		public readonly ManagedOptions.ManagedOptionsType Type;

		// Token: 0x04001696 RID: 5782
		private float _value;
	}
}
