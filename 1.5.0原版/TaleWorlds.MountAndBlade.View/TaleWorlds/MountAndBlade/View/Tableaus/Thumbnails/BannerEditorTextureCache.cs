using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails
{
	// Token: 0x0200003D RID: 61
	public class BannerEditorTextureCache : ThumbnailCache<BannerEditorTextureCreationData>
	{
		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000EF32 File Offset: 0x0000D132
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000EF39 File Offset: 0x0000D139
		public static BannerEditorTextureCache Current { get; private set; }

		// Token: 0x06000230 RID: 560 RVA: 0x0000EF41 File Offset: 0x0000D141
		public BannerEditorTextureCache(int capacity) : base(capacity)
		{
			BannerEditorTextureCache.Current = this;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000EF50 File Offset: 0x0000D150
		protected override void OnFinalize()
		{
			base.OnFinalize();
			BannerEditorTextureCache.Current = null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000EF60 File Offset: 0x0000D160
		protected override TextureCreationInfo OnCreateTexture(BannerEditorTextureCreationData textureCreationData)
		{
			Action<Texture> setAction = textureCreationData.SetAction;
			Action cancelAction = textureCreationData.CancelAction;
			string renderId = textureCreationData.RenderId;
			Texture texture;
			if (((IThumbnailCache)this).GetValue(renderId, out texture))
			{
				if (this._renderCallbacks.ContainsKey(renderId))
				{
					this._renderCallbacks[renderId].SetActions.Add(setAction);
					this._renderCallbacks[renderId].CancelActions.Add(cancelAction);
				}
				else if (setAction != null)
				{
					setAction(texture);
				}
				((IThumbnailCache)this).AddReference(renderId);
				return TextureCreationInfo.WithExistingTexture(texture);
			}
			Texture texture2 = BannerTextureCreator.CreateTexture(textureCreationData);
			((IThumbnailCache)this).Add(renderId, texture2);
			((IThumbnailCache)this).AddReference(renderId);
			if (!this._renderCallbacks.ContainsKey(renderId))
			{
				this._renderCallbacks.Add(renderId, RenderCallbackCollection.CreateEmpty());
			}
			this._renderCallbacks[renderId].SetActions.Add(setAction);
			this._renderCallbacks[renderId].CancelActions.Add(cancelAction);
			return TextureCreationInfo.WithNewTexture(texture2);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000F064 File Offset: 0x0000D264
		protected override bool OnReleaseTexture(BannerEditorTextureCreationData thumbnailCreationData)
		{
			string renderId = thumbnailCreationData.RenderId;
			return ((IThumbnailCache)this).RemoveReference(renderId);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000F07F File Offset: 0x0000D27F
		public void FlushCache()
		{
			((IThumbnailCache)this).Clear(true);
		}
	}
}
