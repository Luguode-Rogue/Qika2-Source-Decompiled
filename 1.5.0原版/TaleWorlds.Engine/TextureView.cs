using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x02000092 RID: 146
	[EngineClass("rglTexture_view")]
	public sealed class TextureView : View
	{
		// Token: 0x06000D21 RID: 3361 RVA: 0x0000ECEB File Offset: 0x0000CEEB
		internal TextureView(UIntPtr meshPointer) : base(meshPointer)
		{
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0000ECF4 File Offset: 0x0000CEF4
		public static TextureView CreateTextureView()
		{
			return EngineApplicationInterface.ITextureView.CreateTextureView();
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x0000ED00 File Offset: 0x0000CF00
		public void SetTexture(Texture texture)
		{
			EngineApplicationInterface.ITextureView.SetTexture(base.Pointer, texture.Pointer);
		}
	}
}
