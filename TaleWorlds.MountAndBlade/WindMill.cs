using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000386 RID: 902
	public class WindMill : ScriptComponentBehavior
	{
		// Token: 0x06003430 RID: 13360 RVA: 0x000D746F File Offset: 0x000D566F
		protected internal override void OnInit()
		{
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x000D7480 File Offset: 0x000D5680
		private void Rotate(float dt)
		{
			float num = this.rotationSpeed * 0.001f * dt;
			MatrixFrame frame = base.GameEntity.GetFrame();
			frame.rotation.RotateAboutForward(num);
			base.GameEntity.SetLocalFrame(ref frame, false);
			base.GameEntity.UpdateTriadFrameForEditorForAllChildren();
			this.currentRotation += num;
		}

		// Token: 0x06003432 RID: 13362 RVA: 0x000D74E5 File Offset: 0x000D56E5
		private static bool IsRotationPhaseInsidePhaseBoundaries(float currentPhase, float startPhase, float endPhase)
		{
			if (endPhase <= startPhase)
			{
				return currentPhase > startPhase;
			}
			return currentPhase > startPhase && currentPhase < endPhase;
		}

		// Token: 0x06003433 RID: 13363 RVA: 0x000D74FC File Offset: 0x000D56FC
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

		// Token: 0x06003434 RID: 13364 RVA: 0x000D7548 File Offset: 0x000D5748
		private void DoWaterMillCalculation()
		{
			float num = (float)base.GameEntity.ChildCount;
			if (num > 0f)
			{
				IEnumerable<WeakGameEntity> children = base.GameEntity.GetChildren();
				float num2 = 6.28f / num;
				foreach (WeakGameEntity weakGameEntity in children)
				{
					int integerFromStringEnd = WindMill.GetIntegerFromStringEnd(weakGameEntity.Name);
					float currentPhase = this.currentRotation % 6.28f;
					float num3 = (num2 * (float)integerFromStringEnd + this.waterSplashPhaseOffset) % 6.28f;
					float endPhase = (num3 + num2 * this.waterSplashIntervalMultiplier) % 6.28f;
					if (WindMill.IsRotationPhaseInsidePhaseBoundaries(currentPhase, num3, endPhase))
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

		// Token: 0x06003435 RID: 13365 RVA: 0x000D7618 File Offset: 0x000D5818
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return base.GetTickRequirement() | ScriptComponentBehavior.TickRequirement.TickParallel;
		}

		// Token: 0x06003436 RID: 13366 RVA: 0x000D7622 File Offset: 0x000D5822
		protected internal override void OnTickParallel(float dt)
		{
			this.Rotate(dt);
			if (this.isWaterMill)
			{
				this.DoWaterMillCalculation();
			}
		}

		// Token: 0x06003437 RID: 13367 RVA: 0x000D7639 File Offset: 0x000D5839
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.Rotate(dt);
			if (this.isWaterMill)
			{
				this.DoWaterMillCalculation();
			}
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x000D7658 File Offset: 0x000D5858
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "testMesh")
			{
				if (this.testMesh != null)
				{
					base.GameEntity.AddMultiMesh(this.testMesh, true);
					return;
				}
			}
			else if (variableName == "testTexture")
			{
				if (this.testTexture != null)
				{
					Material material = base.GameEntity.GetFirstMesh().GetMaterial().CreateCopy();
					material.SetTexture(Material.MBTextureType.DiffuseMap, this.testTexture);
					base.GameEntity.SetMaterialForAllMeshes(material);
					return;
				}
			}
			else
			{
				if (variableName == "testEntity")
				{
					this.testEntity != null;
					return;
				}
				if (variableName == "testButton")
				{
					this.rotationSpeed *= 2f;
				}
			}
		}

		// Token: 0x04001611 RID: 5649
		public float rotationSpeed = 100f;

		// Token: 0x04001612 RID: 5650
		public float waterSplashPhaseOffset;

		// Token: 0x04001613 RID: 5651
		public float waterSplashIntervalMultiplier = 1f;

		// Token: 0x04001614 RID: 5652
		public MetaMesh testMesh;

		// Token: 0x04001615 RID: 5653
		public Texture testTexture;

		// Token: 0x04001616 RID: 5654
		public GameEntity testEntity;

		// Token: 0x04001617 RID: 5655
		public bool isWaterMill;

		// Token: 0x04001618 RID: 5656
		private float currentRotation;
	}
}
