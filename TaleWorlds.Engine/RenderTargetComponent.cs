using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200007D RID: 125
	public sealed class RenderTargetComponent : DotNetObject
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x0000B122 File Offset: 0x00009322
		public Texture RenderTarget
		{
			get
			{
				return (Texture)this._renderTargetWeakReference.GetNativeObject();
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x0000B134 File Offset: 0x00009334
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x0000B13C File Offset: 0x0000933C
		public object UserData { get; internal set; }

		// Token: 0x06000ABD RID: 2749 RVA: 0x0000B145 File Offset: 0x00009345
		internal RenderTargetComponent(Texture renderTarget)
		{
			this._renderTargetWeakReference = new WeakNativeObjectReference(renderTarget);
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0000B159 File Offset: 0x00009359
		internal void OnTargetReleased()
		{
			this.PaintNeeded = null;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0000B162 File Offset: 0x00009362
		[EngineCallback(null, false)]
		internal static RenderTargetComponent CreateRenderTargetComponent(Texture renderTarget)
		{
			return new RenderTargetComponent(renderTarget);
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000AC0 RID: 2752 RVA: 0x0000B16C File Offset: 0x0000936C
		// (remove) Token: 0x06000AC1 RID: 2753 RVA: 0x0000B1A4 File Offset: 0x000093A4
		internal event RenderTargetComponent.TextureUpdateEventHandler PaintNeeded;

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0000B1D9 File Offset: 0x000093D9
		[EngineCallback(null, false)]
		internal void OnPaintNeeded()
		{
			RenderTargetComponent.TextureUpdateEventHandler paintNeeded = this.PaintNeeded;
			if (paintNeeded == null)
			{
				return;
			}
			paintNeeded(this.RenderTarget, EventArgs.Empty);
		}

		// Token: 0x04000196 RID: 406
		private readonly WeakNativeObjectReference _renderTargetWeakReference;

		// Token: 0x020000CE RID: 206
		// (Invoke) Token: 0x06001018 RID: 4120
		public delegate void TextureUpdateEventHandler(Texture sender, EventArgs e);
	}
}
