using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000385 RID: 901
	public class WaveFloater : ScriptComponentBehavior
	{
		// Token: 0x0600341F RID: 13343 RVA: 0x000D67ED File Offset: 0x000D49ED
		private float ConvertToRadians(float angle)
		{
			return 0.017453292f * angle;
		}

		// Token: 0x06003420 RID: 13344 RVA: 0x000D67F8 File Offset: 0x000D49F8
		private void SetMatrix()
		{
			this.resetMF = base.GameEntity.GetGlobalFrame();
		}

		// Token: 0x06003421 RID: 13345 RVA: 0x000D681C File Offset: 0x000D4A1C
		private void ResetMatrix()
		{
			base.GameEntity.SetGlobalFrame(this.resetMF, true);
		}

		// Token: 0x06003422 RID: 13346 RVA: 0x000D6840 File Offset: 0x000D4A40
		private void CalculateAxis()
		{
			this.axis = new Vec3(Convert.ToSingle(this.oscillateAtX), Convert.ToSingle(this.oscillateAtY), Convert.ToSingle(this.oscillateAtZ), -1f);
			base.GameEntity.GetGlobalFrame().TransformToParent(this.axis);
			this.axis.Normalize();
		}

		// Token: 0x06003423 RID: 13347 RVA: 0x000D68A7 File Offset: 0x000D4AA7
		private float CalculateSpeed(float fq, float maxVal, bool angular)
		{
			if (!angular)
			{
				return maxVal * 2f * fq * 1f;
			}
			return maxVal * 3.1415927f / 90f * fq * 1f;
		}

		// Token: 0x06003424 RID: 13348 RVA: 0x000D68D4 File Offset: 0x000D4AD4
		private void CalculateOscilations()
		{
			this.ResetMatrix();
			this.oscillationStart = base.GameEntity.GetGlobalFrame();
			this.oscillationEnd = base.GameEntity.GetGlobalFrame();
			this.oscillationStart.rotation.RotateAboutAnArbitraryVector(this.axis, -this.ConvertToRadians(this.maxOscillationAngle));
			this.oscillationEnd.rotation.RotateAboutAnArbitraryVector(this.axis, this.ConvertToRadians(this.maxOscillationAngle));
		}

		// Token: 0x06003425 RID: 13349 RVA: 0x000D6954 File Offset: 0x000D4B54
		private void Oscillate()
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			globalFrame.rotation = Mat3.Lerp(this.oscillationStart.rotation, this.oscillationEnd.rotation, MathF.Clamp(this.oscillationPercentage, 0f, 1f));
			base.GameEntity.SetGlobalFrame(globalFrame, true);
			this.oscillationPercentage = (1f + MathF.Cos(this.oscillationSpeed * 1f * this.et)) / 2f;
		}

		// Token: 0x06003426 RID: 13350 RVA: 0x000D69E4 File Offset: 0x000D4BE4
		private void CalculateBounces()
		{
			this.ResetMatrix();
			this.bounceXStart = base.GameEntity.GetGlobalFrame();
			this.bounceXEnd = base.GameEntity.GetGlobalFrame();
			this.bounceYStart = base.GameEntity.GetGlobalFrame();
			this.bounceYEnd = base.GameEntity.GetGlobalFrame();
			this.bounceZStart = base.GameEntity.GetGlobalFrame();
			this.bounceZEnd = base.GameEntity.GetGlobalFrame();
			this.bounceXStart.origin.x = this.bounceXStart.origin.x + this.maxBounceXDistance;
			this.bounceXEnd.origin.x = this.bounceXEnd.origin.x - this.maxBounceXDistance;
			this.bounceYStart.origin.y = this.bounceYStart.origin.y + this.maxBounceYDistance;
			this.bounceYEnd.origin.y = this.bounceYEnd.origin.y - this.maxBounceYDistance;
			this.bounceZStart.origin.z = this.bounceZStart.origin.z + this.maxBounceZDistance;
			this.bounceZEnd.origin.z = this.bounceZEnd.origin.z - this.maxBounceZDistance;
		}

		// Token: 0x06003427 RID: 13351 RVA: 0x000D6B0C File Offset: 0x000D4D0C
		private void Bounce()
		{
			if (this.bounceX)
			{
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				globalFrame.origin.x = Vec3.Lerp(this.bounceXStart.origin, this.bounceXEnd.origin, MathF.Clamp(this.bounceXPercentage, 0f, 1f)).x;
				base.GameEntity.SetGlobalFrame(globalFrame, true);
				this.bounceXPercentage = (1f + MathF.Sin(this.bounceXSpeed * 1f * this.et)) / 2f;
			}
			if (this.bounceY)
			{
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				globalFrame.origin.y = Vec3.Lerp(this.bounceYStart.origin, this.bounceYEnd.origin, MathF.Clamp(this.bounceYPercentage, 0f, 1f)).y;
				base.GameEntity.SetGlobalFrame(globalFrame, true);
				this.bounceYPercentage = (1f + MathF.Cos(this.bounceYSpeed * 1f * this.et)) / 2f;
			}
			if (this.bounceZ)
			{
				MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
				globalFrame.origin.z = Vec3.Lerp(this.bounceZStart.origin, this.bounceZEnd.origin, MathF.Clamp(this.bounceZPercentage, 0f, 1f)).z;
				base.GameEntity.SetGlobalFrame(globalFrame, true);
				this.bounceZPercentage = (1f + MathF.Cos(this.bounceZSpeed * 1f * this.et)) / 2f;
			}
		}

		// Token: 0x06003428 RID: 13352 RVA: 0x000D6CDC File Offset: 0x000D4EDC
		protected internal override void OnInit()
		{
			base.OnInit();
			this.SetMatrix();
			this.oscillate = (this.oscillateAtX || this.oscillateAtY || this.oscillateAtZ);
			this.bounce = (this.bounceX || this.bounceY || this.bounceZ);
			this.oscillationSpeed = this.CalculateSpeed(this.oscillationFrequency, this.maxOscillationAngle, true);
			this.bounceXSpeed = this.CalculateSpeed(this.bounceXFrequency, this.maxBounceXDistance, false);
			this.bounceYSpeed = this.CalculateSpeed(this.bounceYFrequency, this.maxBounceYDistance, false);
			this.bounceZSpeed = this.CalculateSpeed(this.bounceZFrequency, this.maxBounceZDistance, false);
			this.CalculateBounces();
			this.CalculateAxis();
			this.CalculateOscilations();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x000D6DB8 File Offset: 0x000D4FB8
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.SetMatrix();
			this.oscillate = (this.oscillateAtX || this.oscillateAtY || this.oscillateAtZ);
			this.bounce = (this.bounceX || this.bounceY || this.bounceZ);
			this.oscillationSpeed = this.CalculateSpeed(this.oscillationFrequency, this.maxOscillationAngle, true);
			this.bounceXSpeed = this.CalculateSpeed(this.bounceXFrequency, this.maxBounceXDistance, false);
			this.bounceYSpeed = this.CalculateSpeed(this.bounceYFrequency, this.maxBounceYDistance, false);
			this.bounceZSpeed = this.CalculateSpeed(this.bounceZFrequency, this.maxBounceZDistance, false);
			this.CalculateBounces();
			this.CalculateAxis();
			this.CalculateOscilations();
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x000D6E85 File Offset: 0x000D5085
		protected internal override void OnSceneSave(string saveFolder)
		{
			base.OnSceneSave(saveFolder);
			this.ResetMatrix();
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x000D6E94 File Offset: 0x000D5094
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.et += dt;
			if (this.oscillate)
			{
				this.Oscillate();
			}
			if (this.bounce)
			{
				this.Bounce();
			}
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x000D6EC7 File Offset: 0x000D50C7
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x000D6ED1 File Offset: 0x000D50D1
		protected internal override void OnTick(float dt)
		{
			this.et += dt;
			if (this.oscillate)
			{
				this.Oscillate();
			}
			if (this.bounce)
			{
				this.Bounce();
			}
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x000D6F00 File Offset: 0x000D5100
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "largeObject")
			{
				this.ResetMatrix();
				this.oscillateAtX = true;
				this.oscillateAtY = true;
				this.oscillationFrequency = 1.5f;
				this.maxOscillationAngle = 7.4f;
				this.bounceX = true;
				this.bounceXFrequency = 2f;
				this.maxBounceXDistance = 0.1f;
				this.bounceY = true;
				this.bounceYFrequency = 0.2f;
				this.maxBounceYDistance = 0.5f;
				this.bounceZ = true;
				this.bounceZFrequency = 0.6f;
				this.maxBounceZDistance = 0.22f;
				this.CalculateAxis();
				this.oscillationSpeed = this.CalculateSpeed(this.oscillationFrequency, this.maxOscillationAngle, true);
				this.bounceXSpeed = this.CalculateSpeed(this.bounceXFrequency, this.maxBounceXDistance, false);
				this.bounceYSpeed = this.CalculateSpeed(this.bounceYFrequency, this.maxBounceYDistance, false);
				this.bounceZSpeed = this.CalculateSpeed(this.bounceZFrequency, this.maxBounceZDistance, false);
				this.CalculateOscilations();
				this.CalculateOscilations();
				this.oscillate = true;
				this.bounce = true;
				return;
			}
			if (variableName == "smallObject")
			{
				this.ResetMatrix();
				this.oscillateAtX = true;
				this.oscillateAtY = true;
				this.oscillateAtZ = true;
				this.oscillationFrequency = 1f;
				this.maxOscillationAngle = 11f;
				this.bounceX = true;
				this.bounceXFrequency = 1.5f;
				this.maxBounceXDistance = 0.3f;
				this.bounceY = true;
				this.bounceYFrequency = 1.5f;
				this.maxBounceYDistance = 0.2f;
				this.bounceZ = true;
				this.bounceZFrequency = 1f;
				this.maxBounceZDistance = 0.1f;
				this.CalculateAxis();
				this.oscillationSpeed = this.CalculateSpeed(this.oscillationFrequency, this.maxOscillationAngle, true);
				this.bounceXSpeed = this.CalculateSpeed(this.bounceXFrequency, this.maxBounceXDistance, false);
				this.bounceYSpeed = this.CalculateSpeed(this.bounceYFrequency, this.maxBounceYDistance, false);
				this.bounceZSpeed = this.CalculateSpeed(this.bounceZFrequency, this.maxBounceZDistance, false);
				this.CalculateOscilations();
				this.CalculateOscilations();
				this.oscillate = true;
				this.bounce = true;
				return;
			}
			if (variableName == "oscillateAtX" || variableName == "oscillateAtY" || variableName == "oscillateAtZ")
			{
				if (this.oscillateAtX || this.oscillateAtY || this.oscillateAtZ)
				{
					if (!this.oscillate)
					{
						if (!this.bounce)
						{
							this.SetMatrix();
						}
						this.oscillate = true;
					}
				}
				else
				{
					this.oscillate = false;
					if (!this.bounce)
					{
						this.ResetMatrix();
					}
				}
				this.CalculateAxis();
				this.CalculateOscilations();
				return;
			}
			if (variableName == "oscillationFrequency")
			{
				this.oscillationSpeed = this.CalculateSpeed(this.oscillationFrequency, this.maxOscillationAngle, true);
				return;
			}
			if (variableName == "maxOscillationAngle")
			{
				this.maxOscillationAngle = MathF.Clamp(this.maxOscillationAngle, 0f, 90f);
				this.oscillationSpeed = this.CalculateSpeed(this.oscillationFrequency, this.maxOscillationAngle, true);
				this.CalculateOscilations();
				return;
			}
			if (variableName == "bounceX" || variableName == "bounceY" || variableName == "bounceZ")
			{
				if (this.bounceX || this.bounceY || this.bounceZ)
				{
					if (!this.bounce)
					{
						if (!this.oscillate)
						{
							this.SetMatrix();
						}
						this.bounce = true;
					}
				}
				else
				{
					this.bounce = false;
					if (!this.oscillate)
					{
						this.ResetMatrix();
					}
				}
				this.CalculateBounces();
				return;
			}
			if (variableName == "bounceXFrequency")
			{
				this.bounceXSpeed = this.CalculateSpeed(this.bounceXFrequency, this.maxBounceXDistance, false);
				return;
			}
			if (variableName == "bounceYFrequency")
			{
				this.bounceYSpeed = this.CalculateSpeed(this.bounceYFrequency, this.maxBounceYDistance, false);
				return;
			}
			if (variableName == "bounceZFrequency")
			{
				this.bounceZSpeed = this.CalculateSpeed(this.bounceZFrequency, this.maxBounceZDistance, false);
				return;
			}
			if (variableName == "maxBounceXDistance")
			{
				this.bounceXSpeed = this.CalculateSpeed(this.bounceXFrequency, this.maxBounceXDistance, false);
				this.CalculateBounces();
				return;
			}
			if (variableName == "maxBounceYDistance")
			{
				this.bounceYSpeed = this.CalculateSpeed(this.bounceYFrequency, this.maxBounceYDistance, false);
				this.CalculateBounces();
				return;
			}
			if (variableName == "maxBounceZDistance")
			{
				this.bounceZSpeed = this.CalculateSpeed(this.bounceZFrequency, this.maxBounceZDistance, false);
				this.CalculateBounces();
			}
		}

		// Token: 0x040015EB RID: 5611
		public SimpleButton largeObject;

		// Token: 0x040015EC RID: 5612
		public SimpleButton smallObject;

		// Token: 0x040015ED RID: 5613
		public bool oscillateAtX;

		// Token: 0x040015EE RID: 5614
		public bool oscillateAtY;

		// Token: 0x040015EF RID: 5615
		public bool oscillateAtZ;

		// Token: 0x040015F0 RID: 5616
		public float oscillationFrequency = 1f;

		// Token: 0x040015F1 RID: 5617
		public float maxOscillationAngle = 10f;

		// Token: 0x040015F2 RID: 5618
		public bool bounceX;

		// Token: 0x040015F3 RID: 5619
		public float bounceXFrequency = 14f;

		// Token: 0x040015F4 RID: 5620
		public float maxBounceXDistance = 0.3f;

		// Token: 0x040015F5 RID: 5621
		public bool bounceY;

		// Token: 0x040015F6 RID: 5622
		public float bounceYFrequency = 14f;

		// Token: 0x040015F7 RID: 5623
		public float maxBounceYDistance = 0.3f;

		// Token: 0x040015F8 RID: 5624
		public bool bounceZ;

		// Token: 0x040015F9 RID: 5625
		public float bounceZFrequency = 14f;

		// Token: 0x040015FA RID: 5626
		public float maxBounceZDistance = 0.3f;

		// Token: 0x040015FB RID: 5627
		private Vec3 axis;

		// Token: 0x040015FC RID: 5628
		private float oscillationSpeed = 1f;

		// Token: 0x040015FD RID: 5629
		private float oscillationPercentage = 0.5f;

		// Token: 0x040015FE RID: 5630
		private MatrixFrame resetMF;

		// Token: 0x040015FF RID: 5631
		private MatrixFrame oscillationStart;

		// Token: 0x04001600 RID: 5632
		private MatrixFrame oscillationEnd;

		// Token: 0x04001601 RID: 5633
		private bool oscillate;

		// Token: 0x04001602 RID: 5634
		private float bounceXSpeed = 1f;

		// Token: 0x04001603 RID: 5635
		private float bounceXPercentage = 0.5f;

		// Token: 0x04001604 RID: 5636
		private MatrixFrame bounceXStart;

		// Token: 0x04001605 RID: 5637
		private MatrixFrame bounceXEnd;

		// Token: 0x04001606 RID: 5638
		private float bounceYSpeed = 1f;

		// Token: 0x04001607 RID: 5639
		private float bounceYPercentage = 0.5f;

		// Token: 0x04001608 RID: 5640
		private MatrixFrame bounceYStart;

		// Token: 0x04001609 RID: 5641
		private MatrixFrame bounceYEnd;

		// Token: 0x0400160A RID: 5642
		private float bounceZSpeed = 1f;

		// Token: 0x0400160B RID: 5643
		private float bounceZPercentage = 0.5f;

		// Token: 0x0400160C RID: 5644
		private MatrixFrame bounceZStart;

		// Token: 0x0400160D RID: 5645
		private MatrixFrame bounceZEnd;

		// Token: 0x0400160E RID: 5646
		private bool bounce;

		// Token: 0x0400160F RID: 5647
		private float et;

		// Token: 0x04001610 RID: 5648
		private const float SPEED_MODIFIER = 1f;
	}
}
