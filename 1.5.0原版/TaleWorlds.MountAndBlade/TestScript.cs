using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200036B RID: 875
	public class TestScript : ScriptComponentBehavior
	{
		// Token: 0x0600326D RID: 12909 RVA: 0x000CE078 File Offset: 0x000CC278
		private void Move(float dt)
		{
			if (MathF.Abs(this.MoveDistance) < 1E-05f)
			{
				return;
			}
			Vec3 v = new Vec3(this.MoveAxisX, this.MoveAxisY, this.MoveAxisZ, -1f);
			v.Normalize();
			Vec3 vec = v * this.MoveSpeed * this.MoveDirection;
			float num = vec.Length * this.MoveDirection;
			if (this.CurrentDistance + num <= -this.MoveDistance)
			{
				this.MoveDirection = 1f;
				num *= -1f;
				vec *= -1f;
			}
			else if (this.CurrentDistance + num >= this.MoveDistance)
			{
				this.MoveDirection = -1f;
				num *= -1f;
				vec *= -1f;
			}
			this.CurrentDistance += num;
			MatrixFrame frame = base.GameEntity.GetFrame();
			frame.origin += vec;
			base.GameEntity.SetFrame(ref frame, true);
		}

		// Token: 0x0600326E RID: 12910 RVA: 0x000CE190 File Offset: 0x000CC390
		private void Rotate(float dt)
		{
			MatrixFrame frame = base.GameEntity.GetFrame();
			frame.rotation.RotateAboutUp(this.rotationSpeed * 0.001f * dt);
			base.GameEntity.SetFrame(ref frame, true);
			this.currentRotation += this.rotationSpeed * 0.001f * dt;
		}

		// Token: 0x0600326F RID: 12911 RVA: 0x000CE1F2 File Offset: 0x000CC3F2
		private bool isRotationPhaseInsidePhaseBoundries(float currentPhase, float startPhase, float endPhase)
		{
			if (endPhase <= startPhase)
			{
				return currentPhase > startPhase;
			}
			return currentPhase > startPhase && currentPhase < endPhase;
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x000CE208 File Offset: 0x000CC408
		public static int GetIntegerFromStringEnd(string str)
		{
			string text = "";
			for (int i = str.Length - 1; i > -1; i--)
			{
				char c = str[i];
				if (c < '0' || c > '9')
				{
					break;
				}
				text = c.ToString() + text;
			}
			return Convert.ToInt32(text);
		}

		// Token: 0x06003271 RID: 12913 RVA: 0x000CE254 File Offset: 0x000CC454
		private void DoWaterMillCalculation()
		{
			float num = (float)base.GameEntity.ChildCount;
			if (num > 0f)
			{
				IEnumerable<WeakGameEntity> children = base.GameEntity.GetChildren();
				float num2 = 6.28f / num;
				foreach (WeakGameEntity weakGameEntity in children)
				{
					int integerFromStringEnd = TestScript.GetIntegerFromStringEnd(weakGameEntity.Name);
					float currentPhase = this.currentRotation % 6.28f;
					float num3 = (num2 * (float)integerFromStringEnd + this.waterSplashPhaseOffset) % 6.28f;
					float endPhase = (num3 + num2 * this.waterSplashIntervalMultiplier) % 6.28f;
					if (this.isRotationPhaseInsidePhaseBoundries(currentPhase, num3, endPhase))
					{
						weakGameEntity.ResumeParticleSystem(true);
					}
					else
					{
						weakGameEntity.PauseParticleSystem(true);
					}
				}
			}
		}

		// Token: 0x06003272 RID: 12914 RVA: 0x000CE32C File Offset: 0x000CC52C
		protected internal override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003273 RID: 12915 RVA: 0x000CE340 File Offset: 0x000CC540
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x000CE34A File Offset: 0x000CC54A
		protected internal override void OnTick(float dt)
		{
			this.Rotate(dt);
			this.Move(dt);
			if (this.isWaterMill)
			{
				this.DoWaterMillCalculation();
			}
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x000CE368 File Offset: 0x000CC568
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.Rotate(dt);
			this.Move(dt);
			if (this.isWaterMill)
			{
				this.DoWaterMillCalculation();
			}
			if (this.sideRotatingEntity != null)
			{
				MatrixFrame frame = this.sideRotatingEntity.GetFrame();
				frame.rotation.RotateAboutSide(this.rotationSpeed * 0.01f * dt);
				this.sideRotatingEntity.SetFrame(ref frame, true);
			}
			if (this.forwardRotatingEntity != null)
			{
				MatrixFrame frame2 = this.forwardRotatingEntity.GetFrame();
				frame2.rotation.RotateAboutSide(this.rotationSpeed * 0.005f * dt);
				this.forwardRotatingEntity.SetFrame(ref frame2, true);
			}
		}

		// Token: 0x04001551 RID: 5457
		public string testString;

		// Token: 0x04001552 RID: 5458
		public float rotationSpeed;

		// Token: 0x04001553 RID: 5459
		public float waterSplashPhaseOffset;

		// Token: 0x04001554 RID: 5460
		public float waterSplashIntervalMultiplier = 1f;

		// Token: 0x04001555 RID: 5461
		public bool isWaterMill;

		// Token: 0x04001556 RID: 5462
		private float currentRotation;

		// Token: 0x04001557 RID: 5463
		public float MoveAxisX = 1f;

		// Token: 0x04001558 RID: 5464
		public float MoveAxisY;

		// Token: 0x04001559 RID: 5465
		public float MoveAxisZ;

		// Token: 0x0400155A RID: 5466
		public float MoveSpeed = 0.0001f;

		// Token: 0x0400155B RID: 5467
		public float MoveDistance = 10f;

		// Token: 0x0400155C RID: 5468
		protected float MoveDirection = 1f;

		// Token: 0x0400155D RID: 5469
		protected float CurrentDistance;

		// Token: 0x0400155E RID: 5470
		public GameEntity sideRotatingEntity;

		// Token: 0x0400155F RID: 5471
		public GameEntity forwardRotatingEntity;
	}
}
