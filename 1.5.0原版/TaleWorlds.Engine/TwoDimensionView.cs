using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x02000096 RID: 150
	[EngineClass("rglTwo_dimension_view")]
	public sealed class TwoDimensionView : View
	{
		// Token: 0x06000D34 RID: 3380 RVA: 0x0000EF88 File Offset: 0x0000D188
		internal TwoDimensionView(UIntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0000EF91 File Offset: 0x0000D191
		public static TwoDimensionView CreateTwoDimension(string viewName)
		{
			return EngineApplicationInterface.ITwoDimensionView.CreateTwoDimensionView(viewName);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0000EF9E File Offset: 0x0000D19E
		public void BeginFrame()
		{
			EngineApplicationInterface.ITwoDimensionView.BeginFrame(base.Pointer);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0000EFB0 File Offset: 0x0000D1B0
		public void EndFrame()
		{
			EngineApplicationInterface.ITwoDimensionView.EndFrame(base.Pointer);
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0000EFC2 File Offset: 0x0000D1C2
		public void Clear()
		{
			EngineApplicationInterface.ITwoDimensionView.Clear(base.Pointer);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		public void CreateMeshFromDescription(WeakMaterial material, TwoDimensionMeshDrawData meshDrawData)
		{
			EngineApplicationInterface.ITwoDimensionView.AddNewMesh(base.Pointer, material.Pointer, ref meshDrawData);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0000EFEF File Offset: 0x0000D1EF
		public bool CreateTextMeshFromCache(Material material, TwoDimensionTextMeshDrawData meshDrawData)
		{
			return EngineApplicationInterface.ITwoDimensionView.AddCachedTextMesh(base.Pointer, material.Pointer, ref meshDrawData);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0000F00C File Offset: 0x0000D20C
		public void CreateTextMeshFromDescription(float[] vertices, float[] uvs, uint[] indices, int indexCount, Material material, TwoDimensionTextMeshDrawData meshDrawData)
		{
			EngineApplicationInterface.ITwoDimensionView.AddNewTextMesh(base.Pointer, vertices, uvs, indices, vertices.Length / 2, indexCount, material.Pointer, ref meshDrawData);
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0000F03C File Offset: 0x0000D23C
		public WeakMaterial GetOrCreateMaterial(Texture mainTexture, Texture overlayTexture)
		{
			return new WeakMaterial(EngineApplicationInterface.ITwoDimensionView.GetOrCreateMaterial(base.Pointer, (mainTexture != null) ? mainTexture.Pointer : UIntPtr.Zero, (overlayTexture != null) ? overlayTexture.Pointer : UIntPtr.Zero));
		}
	}
}
