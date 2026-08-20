using System;

namespace TaleWorlds.Engine
{
	// Token: 0x0200009D RID: 157
	public struct WeakMaterial
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x000118B6 File Offset: 0x0000FAB6
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x000118BE File Offset: 0x0000FABE
		public UIntPtr Pointer { get; private set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x000118C7 File Offset: 0x0000FAC7
		public bool IsValid
		{
			get
			{
				return this.Pointer != UIntPtr.Zero;
			}
		}

		// Token: 0x06000EF6 RID: 3830 RVA: 0x000118D9 File Offset: 0x0000FAD9
		internal WeakMaterial(UIntPtr pointer)
		{
			this.Pointer = pointer;
		}

		// Token: 0x06000EF7 RID: 3831 RVA: 0x000118E2 File Offset: 0x0000FAE2
		public Shader GetShader()
		{
			return EngineApplicationInterface.IMaterial.GetShader(this.Pointer);
		}

		// Token: 0x06000EF8 RID: 3832 RVA: 0x000118F4 File Offset: 0x0000FAF4
		public ulong GetShaderFlags()
		{
			return EngineApplicationInterface.IMaterial.GetShaderFlags(this.Pointer);
		}

		// Token: 0x06000EF9 RID: 3833 RVA: 0x00011906 File Offset: 0x0000FB06
		public void SetShaderFlags(ulong flagEntry)
		{
			EngineApplicationInterface.IMaterial.SetShaderFlags(this.Pointer, flagEntry);
		}

		// Token: 0x06000EFA RID: 3834 RVA: 0x00011919 File Offset: 0x0000FB19
		public void SetMeshVectorArgument(float x, float y, float z, float w)
		{
			EngineApplicationInterface.IMaterial.SetMeshVectorArgument(this.Pointer, x, y, z, w);
		}

		// Token: 0x06000EFB RID: 3835 RVA: 0x00011930 File Offset: 0x0000FB30
		public void SetTexture(Material.MBTextureType textureType, Texture texture)
		{
			EngineApplicationInterface.IMaterial.SetTexture(this.Pointer, (int)textureType, texture.Pointer);
		}

		// Token: 0x06000EFC RID: 3836 RVA: 0x00011949 File Offset: 0x0000FB49
		public void SetTextureAtSlot(int textureSlot, Texture texture)
		{
			EngineApplicationInterface.IMaterial.SetTextureAtSlot(this.Pointer, textureSlot, texture.Pointer);
		}

		// Token: 0x06000EFD RID: 3837 RVA: 0x00011962 File Offset: 0x0000FB62
		public void SetAreaMapScale(float scale)
		{
			EngineApplicationInterface.IMaterial.SetAreaMapScale(this.Pointer, scale);
		}

		// Token: 0x06000EFE RID: 3838 RVA: 0x00011975 File Offset: 0x0000FB75
		public void SetEnableSkinning(bool enable)
		{
			EngineApplicationInterface.IMaterial.SetEnableSkinning(this.Pointer, enable);
		}

		// Token: 0x06000EFF RID: 3839 RVA: 0x00011988 File Offset: 0x0000FB88
		public bool UsingSkinning()
		{
			return EngineApplicationInterface.IMaterial.UsingSkinning(this.Pointer);
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x0001199A File Offset: 0x0000FB9A
		public Texture GetTexture(Material.MBTextureType textureType)
		{
			return EngineApplicationInterface.IMaterial.GetTexture(this.Pointer, (int)textureType);
		}

		// Token: 0x06000F01 RID: 3841 RVA: 0x000119AD File Offset: 0x0000FBAD
		public Texture GetTextureWithSlot(int textureSlot)
		{
			return EngineApplicationInterface.IMaterial.GetTexture(this.Pointer, textureSlot);
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x000119C0 File Offset: 0x0000FBC0
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x000119D2 File Offset: 0x0000FBD2
		public string Name
		{
			get
			{
				return EngineApplicationInterface.IMaterial.GetName(this.Pointer);
			}
			set
			{
				EngineApplicationInterface.IMaterial.SetName(this.Pointer, value);
			}
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x000119E5 File Offset: 0x0000FBE5
		public void AddMaterialShaderFlag(string flagName, bool showErrors)
		{
			EngineApplicationInterface.IMaterial.AddMaterialShaderFlag(this.Pointer, flagName, showErrors);
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x000119F9 File Offset: 0x0000FBF9
		public void RemoveMaterialShaderFlag(string flagName)
		{
			EngineApplicationInterface.IMaterial.RemoveMaterialShaderFlag(this.Pointer, flagName);
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00011A0C File Offset: 0x0000FC0C
		public static bool operator ==(WeakMaterial weakMaterial1, WeakMaterial weakMaterial2)
		{
			return weakMaterial1.Pointer == weakMaterial2.Pointer;
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00011A21 File Offset: 0x0000FC21
		public static bool operator !=(WeakMaterial weakMaterial1, WeakMaterial weakMaterial2)
		{
			return weakMaterial1.Pointer != weakMaterial2.Pointer;
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x00011A36 File Offset: 0x0000FC36
		public override bool Equals(object obj)
		{
			return ((Material)obj).Pointer == this.Pointer;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x00011A50 File Offset: 0x0000FC50
		public override int GetHashCode()
		{
			return this.Pointer.GetHashCode();
		}

		// Token: 0x04000206 RID: 518
		public static readonly WeakMaterial Invalid = new WeakMaterial(UIntPtr.Zero);
	}
}
