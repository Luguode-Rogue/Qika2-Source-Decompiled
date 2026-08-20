using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000334 RID: 820
	public class FakePointLightSpec : ScriptComponentBehavior
	{
		// Token: 0x06002E69 RID: 11881 RVA: 0x000B3984 File Offset: 0x000B1B84
		private void CacheManagedLights()
		{
			this._managedLights.Clear();
			this._descendantBuffer.Clear();
			base.GameEntity.GetChildrenRecursive(ref this._descendantBuffer);
			for (int i = 0; i < this._descendantBuffer.Count; i++)
			{
				WeakGameEntity weakGameEntity = this._descendantBuffer[i];
				if (weakGameEntity.HasTag("fake_spec"))
				{
					Light light = weakGameEntity.GetLight();
					if (!(light == null) && light.IsValid)
					{
						light.SetShadowType(Light.ShadowType.NoShadow);
						this._managedLights.Add(light);
					}
				}
			}
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000B3A18 File Offset: 0x000B1C18
		private float GetTimeOfDayMultiplier(float hour)
		{
			hour -= (float)MathF.Floor(hour / 24f) * 24f;
			float num = this.noonIntensityMultiplier;
			float num2 = this.dawnDuskIntensityMultiplier;
			float num3 = this.nightIntensityMultiplier;
			if (hour <= 6f)
			{
				return FakePointLightSpec.LerpBetweenPlateaus(hour, 0f, 6f, num3, num2);
			}
			if (hour <= 12f)
			{
				return FakePointLightSpec.LerpBetweenPlateaus(hour, 6f, 12f, num2, num);
			}
			if (hour <= 18f)
			{
				return FakePointLightSpec.LerpBetweenPlateaus(hour, 12f, 18f, num, num2);
			}
			return FakePointLightSpec.LerpBetweenPlateaus(hour, 18f, 24f, num2, num3);
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x000B3AB4 File Offset: 0x000B1CB4
		private static float LerpBetweenPlateaus(float hour, float fromHour, float toHour, float fromValue, float toValue)
		{
			float num = fromHour + 2f;
			float num2 = toHour - 2f;
			if (hour <= num)
			{
				return fromValue;
			}
			if (hour >= num2)
			{
				return toValue;
			}
			float num3 = num2 - num;
			if (num3 <= 0f)
			{
				return (fromValue + toValue) * 0.5f;
			}
			float num4 = (hour - num) / num3;
			return fromValue + (toValue - fromValue) * num4;
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x000B3B04 File Offset: 0x000B1D04
		private void ApplyIntensity(float intensity)
		{
			for (int i = 0; i < this._managedLights.Count; i++)
			{
				this._managedLights[i].Intensity = intensity;
			}
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000B3B3C File Offset: 0x000B1D3C
		private void UpdateLights()
		{
			if (this._managedLights.Count == 0)
			{
				return;
			}
			float hour = 12f;
			Scene scene = base.GameEntity.Scene;
			if (scene != null)
			{
				hour = scene.TimeOfDay;
			}
			float intensity = this.baseIntensity * this.GetTimeOfDayMultiplier(hour);
			this.ApplyIntensity(intensity);
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000B3B92 File Offset: 0x000B1D92
		protected internal override void OnInit()
		{
			base.OnInit();
			this.CacheManagedLights();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x000B3BAC File Offset: 0x000B1DAC
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.CacheManagedLights();
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x000B3BBA File Offset: 0x000B1DBA
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x000B3BC4 File Offset: 0x000B1DC4
		protected internal override void OnTick(float dt)
		{
			this.UpdateLights();
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x000B3BCC File Offset: 0x000B1DCC
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.UpdateLights();
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x000B3BDC File Offset: 0x000B1DDC
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "baseIntensity")
			{
				this.baseIntensity = MathF.Max(0f, this.baseIntensity);
				return;
			}
			if (variableName == "noonIntensityMultiplier" || variableName == "dawnDuskIntensityMultiplier" || variableName == "nightIntensityMultiplier")
			{
				this.noonIntensityMultiplier = MathF.Max(0f, this.noonIntensityMultiplier);
				this.dawnDuskIntensityMultiplier = MathF.Max(0f, this.dawnDuskIntensityMultiplier);
				this.nightIntensityMultiplier = MathF.Max(0f, this.nightIntensityMultiplier);
			}
		}

		// Token: 0x0400125B RID: 4699
		public float baseIntensity = 200f;

		// Token: 0x0400125C RID: 4700
		public float noonIntensityMultiplier = 0.6f;

		// Token: 0x0400125D RID: 4701
		public float dawnDuskIntensityMultiplier = 1f;

		// Token: 0x0400125E RID: 4702
		public float nightIntensityMultiplier = 1.5f;

		// Token: 0x0400125F RID: 4703
		private const string ManagedTag = "fake_spec";

		// Token: 0x04001260 RID: 4704
		private const float PlateauHalfWidth = 2f;

		// Token: 0x04001261 RID: 4705
		private readonly List<Light> _managedLights = new List<Light>();

		// Token: 0x04001262 RID: 4706
		private List<WeakGameEntity> _descendantBuffer = new List<WeakGameEntity>();
	}
}
