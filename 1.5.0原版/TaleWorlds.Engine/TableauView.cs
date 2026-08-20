using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x02000090 RID: 144
	[EngineClass("rglTableau_view")]
	public sealed class TableauView : SceneView
	{
		// Token: 0x06000CF7 RID: 3319 RVA: 0x0000E995 File Offset: 0x0000CB95
		internal TableauView(UIntPtr meshPointer) : base(meshPointer)
		{
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0000E99E File Offset: 0x0000CB9E
		public static TableauView CreateTableauView(string viewName)
		{
			return EngineApplicationInterface.ITableauView.CreateTableauView(viewName);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0000E9AB File Offset: 0x0000CBAB
		public void SetSortingEnabled(bool value)
		{
			EngineApplicationInterface.ITableauView.SetSortingEnabled(base.Pointer, value);
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0000E9BE File Offset: 0x0000CBBE
		public void SetContinuousRendering(bool value)
		{
			EngineApplicationInterface.ITableauView.SetContinousRendering(base.Pointer, value);
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0000E9D1 File Offset: 0x0000CBD1
		public void SetDoNotRenderThisFrame(bool value)
		{
			EngineApplicationInterface.ITableauView.SetDoNotRenderThisFrame(base.Pointer, value);
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		public void SetDeleteAfterRendering(bool value)
		{
			EngineApplicationInterface.ITableauView.SetDeleteAfterRendering(base.Pointer, value);
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0000E9F7 File Offset: 0x0000CBF7
		public static Texture AddTableau(string name, RenderTargetComponent.TextureUpdateEventHandler eventHandler, object objectRef, int tableauSizeX, int tableauSizeY)
		{
			Texture texture = Texture.CreateTableauTexture(name, eventHandler, objectRef, tableauSizeX, tableauSizeY);
			texture.TableauView.SetRenderOnDemand(false);
			return texture;
		}
	}
}
