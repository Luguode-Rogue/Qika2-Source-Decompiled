using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000340 RID: 832
	public class ScenePropDecal : ScriptComponentBehavior
	{
		// Token: 0x06002EC2 RID: 11970 RVA: 0x000B5224 File Offset: 0x000B3424
		protected internal override void OnInit()
		{
			base.OnInit();
			this.SetUpMaterial();
		}

		// Token: 0x06002EC3 RID: 11971 RVA: 0x000B5232 File Offset: 0x000B3432
		protected internal override void OnEditorInit()
		{
			base.OnEditorInit();
			this.SetUpMaterial();
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000B5240 File Offset: 0x000B3440
		protected internal override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			this.SetUpMaterial();
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000B5250 File Offset: 0x000B3450
		private void EnsureUniqueMaterial()
		{
			Material fromResource = Material.GetFromResource(this.MaterialName);
			this.UniqueMaterial = fromResource.CreateCopy();
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x000B5278 File Offset: 0x000B3478
		private void SetUpMaterial()
		{
			this.EnsureUniqueMaterial();
			Texture texture = Texture.CheckAndGetFromResource(this.DiffuseTexture);
			Texture texture2 = Texture.CheckAndGetFromResource(this.NormalTexture);
			Texture texture3 = Texture.CheckAndGetFromResource(this.SpecularTexture);
			Texture texture4 = Texture.CheckAndGetFromResource(this.MaskTexture);
			if (texture != null)
			{
				this.UniqueMaterial.SetTexture(Material.MBTextureType.DiffuseMap, texture);
			}
			if (texture2 != null)
			{
				this.UniqueMaterial.SetTexture(Material.MBTextureType.BumpMap, texture2);
			}
			if (texture3 != null)
			{
				this.UniqueMaterial.SetTexture(Material.MBTextureType.SpecularMap, texture3);
			}
			if (texture4 != null)
			{
				this.UniqueMaterial.SetTexture(Material.MBTextureType.DiffuseMap2, texture4);
				this.UniqueMaterial.AddMaterialShaderFlag("use_areamap", false);
			}
			this.UniqueMaterial.SetAlphaTestValue(this.AlphaTestValue);
			base.GameEntity.SetMaterialForAllMeshes(this.UniqueMaterial);
			Mesh firstMesh = base.GameEntity.GetFirstMesh();
			if (firstMesh != null)
			{
				if (this.UniqueMaterial != null)
				{
					firstMesh.SetVectorArgument(this.TilingSize, this.TilingSize, this.TilingOffset, this.TilingOffset);
				}
				firstMesh.SetVectorArgument2(this.TextureSweepX, this.TextureSweepY, 0f, this.UseBaseNormals ? 1f : 0f);
			}
		}

		// Token: 0x04001293 RID: 4755
		public string DiffuseTexture;

		// Token: 0x04001294 RID: 4756
		public string NormalTexture;

		// Token: 0x04001295 RID: 4757
		public string SpecularTexture;

		// Token: 0x04001296 RID: 4758
		public string MaskTexture;

		// Token: 0x04001297 RID: 4759
		public bool UseBaseNormals;

		// Token: 0x04001298 RID: 4760
		public float TilingSize = 1f;

		// Token: 0x04001299 RID: 4761
		public float TilingOffset;

		// Token: 0x0400129A RID: 4762
		public float AlphaTestValue;

		// Token: 0x0400129B RID: 4763
		public float TextureSweepX;

		// Token: 0x0400129C RID: 4764
		public float TextureSweepY;

		// Token: 0x0400129D RID: 4765
		public string MaterialName = "deferred_decal_material";

		// Token: 0x0400129E RID: 4766
		protected Material UniqueMaterial;
	}
}
