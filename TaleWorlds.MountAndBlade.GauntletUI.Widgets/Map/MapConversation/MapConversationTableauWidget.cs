using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapConversation
{
	// Token: 0x02000127 RID: 295
	public class MapConversationTableauWidget : TextureWidget
	{
		// Token: 0x06000F8C RID: 3980 RVA: 0x0002B14D File Offset: 0x0002934D
		public MapConversationTableauWidget(UIContext context) : base(context)
		{
			base.TextureProviderName = "MapConversationTextureProvider";
			this._isRenderRequestedPreviousFrame = false;
			base.UpdateTextureWidget();
			base.EventManager.AddAfterFinalizedCallback(new Action(this.OnEventManagerIsFinalized));
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0002B185 File Offset: 0x00029385
		private void OnEventManagerIsFinalized()
		{
			if (!base.SetForClearNextFrame)
			{
				TextureProvider textureProvider = base.TextureProvider;
				if (textureProvider != null)
				{
					textureProvider.SetProperty("IsReleased", true);
				}
				TextureProvider textureProvider2 = base.TextureProvider;
				if (textureProvider2 == null)
				{
					return;
				}
				textureProvider2.Clear(false);
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0002B1BC File Offset: 0x000293BC
		public override void OnClearTextureProvider()
		{
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x0002B1BE File Offset: 0x000293BE
		// (set) Token: 0x06000F90 RID: 3984 RVA: 0x0002B1C8 File Offset: 0x000293C8
		[Editor(false)]
		public object Data
		{
			get
			{
				return this._data;
			}
			set
			{
				if (value != this._data)
				{
					this._data = value;
					base.OnPropertyChanged<object>(value, "Data");
					base.SetTextureProviderProperty("IsEnabled", this._data != null);
					base.SetTextureProviderProperty("Data", value);
					if (this._data != null)
					{
						this._isRenderRequestedPreviousFrame = true;
					}
				}
			}
		}

		// Token: 0x04000711 RID: 1809
		private object _data;
	}
}
