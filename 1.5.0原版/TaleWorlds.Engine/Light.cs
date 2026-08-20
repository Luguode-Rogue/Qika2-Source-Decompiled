using System;
using TaleWorlds.DotNet;
using TaleWorlds.Library;

namespace TaleWorlds.Engine
{
	// Token: 0x02000055 RID: 85
	[EngineClass("rglLight")]
	public sealed class Light : GameEntityComponent
	{
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00006E37 File Offset: 0x00005037
		public bool IsValid
		{
			get
			{
				return base.Pointer != UIntPtr.Zero;
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00006E49 File Offset: 0x00005049
		internal Light(UIntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00006E52 File Offset: 0x00005052
		public static Light CreatePointLight(float lightRadius)
		{
			return EngineApplicationInterface.ILight.CreatePointLight(lightRadius);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00006E60 File Offset: 0x00005060
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x00006E80 File Offset: 0x00005080
		public MatrixFrame Frame
		{
			get
			{
				MatrixFrame result;
				EngineApplicationInterface.ILight.GetFrame(base.Pointer, out result);
				return result;
			}
			set
			{
				EngineApplicationInterface.ILight.SetFrame(base.Pointer, ref value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00006E94 File Offset: 0x00005094
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00006EA6 File Offset: 0x000050A6
		public Vec3 LightColor
		{
			get
			{
				return EngineApplicationInterface.ILight.GetLightColor(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.ILight.SetLightColor(base.Pointer, value);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00006EB9 File Offset: 0x000050B9
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00006ECB File Offset: 0x000050CB
		public float Intensity
		{
			get
			{
				return EngineApplicationInterface.ILight.GetIntensity(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.ILight.SetIntensity(base.Pointer, value);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00006EDE File Offset: 0x000050DE
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x00006EF0 File Offset: 0x000050F0
		public float Radius
		{
			get
			{
				return EngineApplicationInterface.ILight.GetRadius(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.ILight.SetRadius(base.Pointer, value);
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00006F03 File Offset: 0x00005103
		public void SetShadowType(Light.ShadowType type)
		{
			EngineApplicationInterface.ILight.SetShadows(base.Pointer, (int)type);
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00006F16 File Offset: 0x00005116
		// (set) Token: 0x060008B8 RID: 2232 RVA: 0x00006F28 File Offset: 0x00005128
		public bool ShadowEnabled
		{
			get
			{
				return EngineApplicationInterface.ILight.IsShadowEnabled(base.Pointer);
			}
			set
			{
				EngineApplicationInterface.ILight.EnableShadow(base.Pointer, value);
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00006F3B File Offset: 0x0000513B
		public void SetLightFlicker(float magnitude, float interval)
		{
			EngineApplicationInterface.ILight.SetLightFlicker(base.Pointer, magnitude, interval);
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00006F4F File Offset: 0x0000514F
		public void SetVolumetricProperties(bool volumetricLightEnabled, float volumeParameters)
		{
			EngineApplicationInterface.ILight.SetVolumetricProperties(base.Pointer, volumetricLightEnabled, volumeParameters);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00006F63 File Offset: 0x00005163
		public void Dispose()
		{
			if (this.IsValid)
			{
				this.Release();
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00006F79 File Offset: 0x00005179
		public void SetVisibility(bool value)
		{
			EngineApplicationInterface.ILight.SetVisibility(base.Pointer, value);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00006F8C File Offset: 0x0000518C
		private void Release()
		{
			EngineApplicationInterface.ILight.Release(base.Pointer);
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00006FA0 File Offset: 0x000051A0
		~Light()
		{
			this.Dispose();
		}

		// Token: 0x020000C2 RID: 194
		public enum ShadowType
		{
			// Token: 0x040003E8 RID: 1000
			NoShadow,
			// Token: 0x040003E9 RID: 1001
			StaticShadow,
			// Token: 0x040003EA RID: 1002
			DynamicShadow,
			// Token: 0x040003EB RID: 1003
			Count
		}
	}
}
