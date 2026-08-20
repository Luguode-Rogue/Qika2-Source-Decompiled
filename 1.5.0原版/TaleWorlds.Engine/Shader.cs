using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000089 RID: 137
	public sealed class Shader : Resource
	{
		// Token: 0x06000C6C RID: 3180 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
		internal Shader(UIntPtr ptr) : base(ptr)
		{
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0000DECD File Offset: 0x0000C0CD
		public static Shader GetFromResource(string shaderName)
		{
			return EngineApplicationInterface.IShader.GetFromResource(shaderName);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0000DEDA File Offset: 0x0000C0DA
		public string Name
		{
			get
			{
				return EngineApplicationInterface.IShader.GetName(base.Pointer);
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0000DEEC File Offset: 0x0000C0EC
		public ulong GetMaterialShaderFlagMask(string flagName, bool showErrors = true)
		{
			return EngineApplicationInterface.IShader.GetMaterialShaderFlagMask(base.Pointer, flagName, showErrors);
		}
	}
}
