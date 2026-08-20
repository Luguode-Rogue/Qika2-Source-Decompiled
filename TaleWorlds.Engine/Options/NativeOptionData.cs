using System;

namespace TaleWorlds.Engine.Options
{
	// Token: 0x020000AA RID: 170
	public abstract class NativeOptionData : IOptionData
	{
		// Token: 0x06000F65 RID: 3941 RVA: 0x0001243F File Offset: 0x0001063F
		protected NativeOptionData(NativeOptions.NativeOptionsType type)
		{
			this.Type = type;
			this._value = NativeOptions.GetConfig(type);
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x0001245A File Offset: 0x0001065A
		public virtual float GetDefaultValue()
		{
			return NativeOptions.GetDefaultConfig(this.Type);
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00012467 File Offset: 0x00010667
		public void Commit()
		{
			NativeOptions.SetConfig(this.Type, this._value);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x0001247A File Offset: 0x0001067A
		public float GetValue(bool forceRefresh)
		{
			if (forceRefresh)
			{
				this._value = NativeOptions.GetConfig(this.Type);
			}
			return this._value;
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00012496 File Offset: 0x00010696
		public void SetValue(float value)
		{
			this._value = value;
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x0001249F File Offset: 0x0001069F
		public object GetOptionType()
		{
			return this.Type;
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x000124AC File Offset: 0x000106AC
		public bool IsNative()
		{
			return true;
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x000124AF File Offset: 0x000106AF
		public bool IsAction()
		{
			return false;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x000124B4 File Offset: 0x000106B4
		public ValueTuple<string, bool> GetIsDisabledAndReasonID()
		{
			NativeOptions.NativeOptionsType type = this.Type;
			if (type <= NativeOptions.NativeOptionsType.ResolutionScale)
			{
				if (type != NativeOptions.NativeOptionsType.GyroAimSensitivity)
				{
					if (type == NativeOptions.NativeOptionsType.ResolutionScale)
					{
						if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.DLSS) != 0f)
						{
							return new ValueTuple<string, bool>("str_dlss_enabled", true);
						}
						if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.DynamicResolution) != 0f)
						{
							return new ValueTuple<string, bool>("str_dynamic_resolution_enabled", true);
						}
					}
				}
				else if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.EnableGyroAssistedAim) != 1f)
				{
					return new ValueTuple<string, bool>("str_gyro_disabled", true);
				}
			}
			else if (type != NativeOptions.NativeOptionsType.DLSS)
			{
				if (type != NativeOptions.NativeOptionsType.DynamicResolution)
				{
					if (type == NativeOptions.NativeOptionsType.DynamicResolutionTarget)
					{
						if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.DynamicResolution) == 0f)
						{
							return new ValueTuple<string, bool>("str_dynamic_resolution_disabled", true);
						}
						if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.DLSS) != 0f)
						{
							return new ValueTuple<string, bool>("str_dlss_enabled", true);
						}
					}
				}
				else if (NativeOptions.GetConfig(NativeOptions.NativeOptionsType.DLSS) != 0f)
				{
					return new ValueTuple<string, bool>("str_dlss_enabled", true);
				}
			}
			else if (!NativeOptions.GetIsDLSSAvailable())
			{
				return new ValueTuple<string, bool>("str_dlss_not_available", true);
			}
			return new ValueTuple<string, bool>(string.Empty, false);
		}

		// Token: 0x0400021F RID: 543
		public readonly NativeOptions.NativeOptionsType Type;

		// Token: 0x04000220 RID: 544
		private float _value;
	}
}
