using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails
{
	// Token: 0x02000041 RID: 65
	public class BannerThumbnailCache : ThumbnailCache<BannerThumbnailCreationData>
	{
		// Token: 0x0600023E RID: 574 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
		public BannerThumbnailCache(int capacity) : base(capacity)
		{
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000F201 File Offset: 0x0000D401
		protected override void OnInitialize()
		{
			base.OnInitialize();
			BannerTextureCreator.Initialize(this._thumbnailCreatorView);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000F214 File Offset: 0x0000D414
		protected override void OnFinalize()
		{
			base.OnFinalize();
			BannerTextureCreator.OnFinalize();
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000F224 File Offset: 0x0000D424
		protected override TextureCreationInfo OnCreateTexture(BannerThumbnailCreationData thumbnailCreationData)
		{
			Action<Texture> setAction = thumbnailCreationData.SetAction;
			Action cancelAction = thumbnailCreationData.CancelAction;
			string renderId = thumbnailCreationData.RenderId;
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
			Texture texture2 = BannerTextureCreator.CreateTexture(thumbnailCreationData);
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

		// Token: 0x06000242 RID: 578 RVA: 0x0000F328 File Offset: 0x0000D528
		protected override bool OnReleaseTexture(BannerThumbnailCreationData thumbnailCreationData)
		{
			string renderId = thumbnailCreationData.RenderId;
			return ((IThumbnailCache)this).RemoveReference(renderId);
		}
	}
}
