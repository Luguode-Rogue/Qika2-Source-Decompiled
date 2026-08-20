using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000339 RID: 825
	public class MapAtmosphereProbe : ScriptComponentBehavior
	{
		// Token: 0x06002E90 RID: 11920 RVA: 0x000B4650 File Offset: 0x000B2850
		public float GetInfluenceAmount(Vec3 worldPosition)
		{
			return MBMath.SmoothStep(this.minRadius, this.maxRadius, worldPosition.Distance(base.GameEntity.GetGlobalFrame().origin));
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x000B4688 File Offset: 0x000B2888
		public MapAtmosphereProbe()
		{
			this.hideAllProbes = MapAtmosphereProbe.hideAllProbesStatic;
			if (MBEditor.IsEditModeOn)
			{
				this.innerSphereMesh = MetaMesh.GetCopy("physics_sphere_detailed", true, false);
				this.outerSphereMesh = MetaMesh.GetCopy("physics_sphere_detailed", true, false);
				this.innerSphereMesh.SetMaterial(Material.GetFromResource("light_radius_visualizer"));
				this.outerSphereMesh.SetMaterial(Material.GetFromResource("light_radius_visualizer"));
			}
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x000B4720 File Offset: 0x000B2920
		protected internal override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			if (this.visualizeRadius && !MapAtmosphereProbe.hideAllProbesStatic)
			{
				uint num = 16711680U;
				uint num2 = 720640U;
				if (MBEditor.IsEntitySelected(base.GameEntity))
				{
					num |= 2147483648U;
					num2 |= 2147483648U;
				}
				else
				{
					num |= 1073741824U;
					num2 |= 1073741824U;
				}
				this.innerSphereMesh.SetFactor1(num);
				this.outerSphereMesh.SetFactor1(num2);
				MatrixFrame frame;
				frame.origin = base.GameEntity.GetGlobalFrame().origin;
				frame.rotation = Mat3.Identity;
				frame.rotation.ApplyScaleLocal(this.minRadius);
				MatrixFrame frame2;
				frame2.origin = base.GameEntity.GetGlobalFrame().origin;
				frame2.rotation = Mat3.Identity;
				frame2.rotation.ApplyScaleLocal(this.maxRadius);
				this.innerSphereMesh.SetVectorArgument(this.minRadius, this.maxRadius, 0f, 0f);
				this.outerSphereMesh.SetVectorArgument(this.minRadius, this.maxRadius, 0f, 0f);
				MBEditor.RenderEditorMesh(this.innerSphereMesh, frame);
				MBEditor.RenderEditorMesh(this.outerSphereMesh, frame2);
			}
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x000B4868 File Offset: 0x000B2A68
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			if (variableName == "minRadius")
			{
				this.minRadius = MBMath.ClampFloat(this.minRadius, 0.1f, this.maxRadius);
			}
			if (variableName == "maxRadius")
			{
				this.maxRadius = MBMath.ClampFloat(this.maxRadius, this.minRadius, float.MaxValue);
			}
			if (variableName == "hideAllProbes")
			{
				MapAtmosphereProbe.hideAllProbesStatic = this.hideAllProbes;
			}
		}

		// Token: 0x04001277 RID: 4727
		public bool visualizeRadius = true;

		// Token: 0x04001278 RID: 4728
		public bool hideAllProbes = true;

		// Token: 0x04001279 RID: 4729
		public static bool hideAllProbesStatic = true;

		// Token: 0x0400127A RID: 4730
		public float minRadius = 1f;

		// Token: 0x0400127B RID: 4731
		public float maxRadius = 2f;

		// Token: 0x0400127C RID: 4732
		public float rainDensity;

		// Token: 0x0400127D RID: 4733
		public float temperature;

		// Token: 0x0400127E RID: 4734
		public string atmosphereType;

		// Token: 0x0400127F RID: 4735
		public string colorGrade;

		// Token: 0x04001280 RID: 4736
		private MetaMesh innerSphereMesh;

		// Token: 0x04001281 RID: 4737
		private MetaMesh outerSphereMesh;
	}
}
