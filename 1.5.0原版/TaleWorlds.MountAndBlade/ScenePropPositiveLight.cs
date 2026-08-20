using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000342 RID: 834
	public class ScenePropPositiveLight : ScriptComponentBehavior
	{
		// Token: 0x06002ECD RID: 11981 RVA: 0x000B5492 File Offset: 0x000B3692
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.SetMeshParams();
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x000B54A1 File Offset: 0x000B36A1
		protected internal override void OnInit()
		{
			base.OnInit();
			this.SetMeshParams();
		}

		// Token: 0x06002ECF RID: 11983 RVA: 0x000B54B0 File Offset: 0x000B36B0
		private void SetMeshParams()
		{
			MetaMesh metaMesh = base.GameEntity.GetMetaMesh(0);
			if (metaMesh != null)
			{
				uint factor1Linear = this.CalculateFactor(new Vec3(this.DirectLightRed, this.DirectLightGreen, this.DirectLightBlue, -1f), this.DirectLightIntensity);
				metaMesh.SetFactor1Linear(factor1Linear);
				uint factor2Linear = this.CalculateFactor(new Vec3(this.AmbientLightRed, this.AmbientLightGreen, this.AmbientLightBlue, -1f), this.AmbientLightIntensity);
				metaMesh.SetFactor2Linear(factor2Linear);
				metaMesh.SetVectorArgument(this.Flatness_X, this.Flatness_Y, this.Flatness_Z, 1f);
			}
		}

		// Token: 0x06002ED0 RID: 11984 RVA: 0x000B5554 File Offset: 0x000B3754
		private uint CalculateFactor(Vec3 color, float alpha)
		{
			float num = 10f;
			byte maxValue = byte.MaxValue;
			alpha = MathF.Min(MathF.Max(0f, alpha), num);
			return ((uint)(alpha / num * (float)maxValue) << 24) + ((uint)(color.x * (float)maxValue) << 16) + ((uint)(color.y * (float)maxValue) << 8) + (uint)(color.z * (float)maxValue);
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000B55B0 File Offset: 0x000B37B0
		protected internal override bool IsOnlyVisual()
		{
			return true;
		}

		// Token: 0x040012A4 RID: 4772
		public float Flatness_X;

		// Token: 0x040012A5 RID: 4773
		public float Flatness_Y;

		// Token: 0x040012A6 RID: 4774
		public float Flatness_Z;

		// Token: 0x040012A7 RID: 4775
		public float DirectLightRed = 1f;

		// Token: 0x040012A8 RID: 4776
		public float DirectLightGreen = 1f;

		// Token: 0x040012A9 RID: 4777
		public float DirectLightBlue = 1f;

		// Token: 0x040012AA RID: 4778
		public float DirectLightIntensity = 1f;

		// Token: 0x040012AB RID: 4779
		public float AmbientLightRed;

		// Token: 0x040012AC RID: 4780
		public float AmbientLightGreen;

		// Token: 0x040012AD RID: 4781
		public float AmbientLightBlue = 1f;

		// Token: 0x040012AE RID: 4782
		public float AmbientLightIntensity = 1f;
	}
}
