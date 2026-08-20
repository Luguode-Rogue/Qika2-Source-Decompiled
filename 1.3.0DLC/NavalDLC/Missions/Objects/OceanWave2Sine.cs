using System;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x0200009F RID: 159
	public class OceanWave2Sine : ScriptComponentBehavior
	{
		// Token: 0x06000C0E RID: 3086 RVA: 0x00056A48 File Offset: 0x00054C48
		private void CacheRestFrames()
		{
			this.cachedChildCount = base.GameEntity.ChildCount;
			this.childRestFrames = new MatrixFrame[this.cachedChildCount];
			this.childAlignEligible = new bool[this.cachedChildCount];
			for (int i = 0; i < this.cachedChildCount; i++)
			{
				this.childRestFrames[i] = base.GameEntity.GetChild(i).GetLocalFrame();
				this.childAlignEligible[i] = base.GameEntity.GetChild(i).HasTag("ow2s_align");
			}
			this.atRest = true;
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00056AEC File Offset: 0x00054CEC
		private void ResetChildrenToRest()
		{
			if (this.childRestFrames == null)
			{
				return;
			}
			if (this.atRest)
			{
				return;
			}
			int num = MathF.Min(this.cachedChildCount, base.GameEntity.ChildCount);
			for (int i = 0; i < num; i++)
			{
				MatrixFrame matrixFrame = this.childRestFrames[i];
				base.GameEntity.GetChild(i).SetLocalFrame(ref matrixFrame, false);
			}
			this.atRest = true;
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x00056B60 File Offset: 0x00054D60
		private bool IsBeyondLod()
		{
			if (this.lodDistance <= 0f)
			{
				return false;
			}
			Vec3 lastFinalRenderCameraPositionOfScene = base.GameEntity.GetLastFinalRenderCameraPositionOfScene();
			Vec3 origin = base.GameEntity.GetGlobalFrame().origin;
			return origin.DistanceSquared(lastFinalRenderCameraPositionOfScene) > this.lodDistanceSq;
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x00056BB0 File Offset: 0x00054DB0
		private void Animate(float dt)
		{
			this.et += dt;
			if (base.GameEntity.ChildCount != this.cachedChildCount || this.childRestFrames == null)
			{
				this.CacheRestFrames();
			}
			float x = 0.017453292f * this.phaseOffsetDegrees;
			float d1x = 1f;
			float d1y = 0f;
			float d2x = MathF.Cos(x);
			float d2y = MathF.Sin(x);
			float num = MathF.Max(0.01f, this.wave1Wavelength);
			float num2 = MathF.Max(0.01f, this.wave2Wavelength);
			float k = 6.2831855f / num;
			float k2 = 6.2831855f / num2;
			float t = this.et * this.wave1Frequency;
			float t2 = this.et * this.wave2Frequency;
			float num3 = MathF.Max(0.001f, this.tiltSampleEpsilon);
			float num4 = 1f / num3;
			for (int i = 0; i < this.cachedChildCount; i++)
			{
				MatrixFrame matrixFrame = this.childRestFrames[i];
				float x2 = matrixFrame.origin.x;
				float y = matrixFrame.origin.y;
				float num5 = this.SampleHeight(x2, y, d1x, d1y, k, t, d2x, d2y, k2, t2);
				matrixFrame.origin.z = matrixFrame.origin.z + num5;
				if (this.alignToWaveNormal && this.childAlignEligible[i])
				{
					float num6 = this.SampleHeight(x2 + num3, y, d1x, d1y, k, t, d2x, d2y, k2, t2);
					float num7 = this.SampleHeight(x2, y + num3, d1x, d1y, k, t, d2x, d2y, k2, t2);
					float x3 = (num6 - num5) * num4;
					float x4 = (num7 - num5) * num4;
					float a = MathF.Atan(x3);
					float a2 = -MathF.Atan(x4);
					matrixFrame.rotation.RotateAboutSide(a2);
					matrixFrame.rotation.RotateAboutForward(a);
				}
				base.GameEntity.GetChild(i).SetLocalFrame(ref matrixFrame, false);
			}
			this.atRest = false;
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x00056DA0 File Offset: 0x00054FA0
		private float SampleHeight(float x, float y, float d1x, float d1y, float k1, float t1, float d2x, float d2y, float k2, float t2)
		{
			float num = x * d1x + y * d1y;
			float num2 = x * d2x + y * d2y;
			float num3 = MathF.Sin(k1 * num - t1) * this.wave1Amplitude;
			float num4 = MathF.Sin(k2 * num2 - t2) * this.wave2Amplitude;
			return num3 + num4;
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00056DE9 File Offset: 0x00054FE9
		private void RefreshLodDistanceSq()
		{
			this.lodDistanceSq = this.lodDistance * this.lodDistance;
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00056DFE File Offset: 0x00054FFE
		protected override void OnInit()
		{
			base.OnInit();
			this.CacheRestFrames();
			this.RefreshLodDistanceSq();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00056E1E File Offset: 0x0005501E
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
			this.CacheRestFrames();
			this.RefreshLodDistanceSq();
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00056E32 File Offset: 0x00055032
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00056E3C File Offset: 0x0005503C
		protected override void OnTick(float dt)
		{
			if (this.IsBeyondLod())
			{
				this.ResetChildrenToRest();
				return;
			}
			this.Animate(dt);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00056E54 File Offset: 0x00055054
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (!this.enabledInEditor || this.IsBeyondLod())
			{
				this.ResetChildrenToRest();
				return;
			}
			this.Animate(dt);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00056E7B File Offset: 0x0005507B
		protected override void OnSceneSave(string saveFolder)
		{
			base.OnSceneSave(saveFolder);
			this.ResetChildrenToRest();
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x00056E8C File Offset: 0x0005508C
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "wave1Frequency" || variableName == "wave2Frequency")
			{
				this.wave1Frequency = MathF.Max(0f, this.wave1Frequency);
				this.wave2Frequency = MathF.Max(0f, this.wave2Frequency);
				return;
			}
			if (variableName == "wave1Amplitude" || variableName == "wave2Amplitude")
			{
				this.wave1Amplitude = MathF.Max(0f, this.wave1Amplitude);
				this.wave2Amplitude = MathF.Max(0f, this.wave2Amplitude);
				return;
			}
			if (variableName == "wave1Wavelength" || variableName == "wave2Wavelength")
			{
				this.wave1Wavelength = MathF.Max(0.01f, this.wave1Wavelength);
				this.wave2Wavelength = MathF.Max(0.01f, this.wave2Wavelength);
				return;
			}
			if (variableName == "lodDistance")
			{
				this.lodDistance = MathF.Max(0f, this.lodDistance);
				this.RefreshLodDistanceSq();
				return;
			}
			if (variableName == "tiltSampleEpsilon")
			{
				this.tiltSampleEpsilon = MathF.Max(0.001f, this.tiltSampleEpsilon);
				return;
			}
			if (variableName == "enabledInEditor")
			{
				if (!this.enabledInEditor)
				{
					this.ResetChildrenToRest();
					return;
				}
			}
			else if (variableName == "alignToWaveNormal")
			{
				this.CacheRestFrames();
			}
		}

		// Token: 0x040006EC RID: 1772
		[EditableScriptComponentVariable(true, "Enabled In Editor")]
		public bool enabledInEditor = true;

		// Token: 0x040006ED RID: 1773
		[EditableScriptComponentVariable(true, "Wave 1 Frequency (rad/s)")]
		public float wave1Frequency = 1f;

		// Token: 0x040006EE RID: 1774
		[EditableScriptComponentVariable(true, "Wave 1 Amplitude")]
		public float wave1Amplitude = 0.3f;

		// Token: 0x040006EF RID: 1775
		[EditableScriptComponentVariable(true, "Wave 1 Wavelength")]
		public float wave1Wavelength = 8f;

		// Token: 0x040006F0 RID: 1776
		[EditableScriptComponentVariable(true, "Wave 2 Frequency (rad/s)")]
		public float wave2Frequency = 1.7f;

		// Token: 0x040006F1 RID: 1777
		[EditableScriptComponentVariable(true, "Wave 2 Amplitude")]
		public float wave2Amplitude = 0.15f;

		// Token: 0x040006F2 RID: 1778
		[EditableScriptComponentVariable(true, "Wave 2 Wavelength")]
		public float wave2Wavelength = 5f;

		// Token: 0x040006F3 RID: 1779
		[EditableScriptComponentVariable(true, "Angle Between Waves (degrees)")]
		public float phaseOffsetDegrees = 45f;

		// Token: 0x040006F4 RID: 1780
		[EditableScriptComponentVariable(true, "LOD Distance")]
		public float lodDistance = 80f;

		// Token: 0x040006F5 RID: 1781
		[EditableScriptComponentVariable(true, "Align Tagged To Wave Normal")]
		public bool alignToWaveNormal;

		// Token: 0x040006F6 RID: 1782
		[EditableScriptComponentVariable(true, "Tilt Sample Epsilon")]
		public float tiltSampleEpsilon = 0.25f;

		// Token: 0x040006F7 RID: 1783
		[EditableScriptComponentVariable(true, "Hint: tag children 'ow2s_align' to enable tilt")]
		public SimpleButton _helperTag = new SimpleButton();

		// Token: 0x040006F8 RID: 1784
		private const string AlignTag = "ow2s_align";

		// Token: 0x040006F9 RID: 1785
		private float et;

		// Token: 0x040006FA RID: 1786
		private MatrixFrame[] childRestFrames;

		// Token: 0x040006FB RID: 1787
		private bool[] childAlignEligible;

		// Token: 0x040006FC RID: 1788
		private int cachedChildCount;

		// Token: 0x040006FD RID: 1789
		private float lodDistanceSq;

		// Token: 0x040006FE RID: 1790
		private bool atRest;

		// Token: 0x040006FF RID: 1791
		private const float MinWavelength = 0.01f;
	}
}
