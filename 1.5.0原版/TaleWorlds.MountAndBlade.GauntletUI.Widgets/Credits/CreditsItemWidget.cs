using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Credits
{
	// Token: 0x0200015F RID: 351
	public class CreditsItemWidget : Widget
	{
		// Token: 0x06001297 RID: 4759 RVA: 0x00033437 File Offset: 0x00031637
		public CreditsItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00033440 File Offset: 0x00031640
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.RefreshItemWidget();
				this._initialized = true;
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00033460 File Offset: 0x00031660
		private void RefreshItemWidget()
		{
			if (!string.IsNullOrEmpty(this.ItemType))
			{
				if (this.CategoryWidget != null)
				{
					this.CategoryWidget.IsVisible = (this.ItemType == "Category");
				}
				if (this.SectionWidget != null)
				{
					this.SectionWidget.IsVisible = (this.ItemType == "Section");
				}
				if (this.EntryWidget != null)
				{
					this.EntryWidget.IsVisible = (this.ItemType == "Entry");
				}
				if (this.EmptyLineWidget != null)
				{
					this.EmptyLineWidget.IsVisible = (this.ItemType == "EmptyLine");
				}
				if (this.ImageWidget != null)
				{
					this.ImageWidget.IsVisible = (this.ItemType == "Image");
					if (this.ImageWidget.Sprite != null)
					{
						this.ImageWidget.SuggestedWidth = (float)this.ImageWidget.Sprite.Width;
						this.ImageWidget.SuggestedHeight = (float)this.ImageWidget.Sprite.Height;
					}
				}
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x00033571 File Offset: 0x00031771
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x00033579 File Offset: 0x00031779
		[Editor(false)]
		public string ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (this._itemType != value)
				{
					this._itemType = value;
					base.OnPropertyChanged<string>(value, "ItemType");
				}
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x0003359C File Offset: 0x0003179C
		// (set) Token: 0x0600129D RID: 4765 RVA: 0x000335A4 File Offset: 0x000317A4
		[Editor(false)]
		public Widget CategoryWidget
		{
			get
			{
				return this._categoryWidget;
			}
			set
			{
				if (this._categoryWidget != value)
				{
					this._categoryWidget = value;
					base.OnPropertyChanged<Widget>(value, "CategoryWidget");
				}
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x000335C2 File Offset: 0x000317C2
		// (set) Token: 0x0600129F RID: 4767 RVA: 0x000335CA File Offset: 0x000317CA
		[Editor(false)]
		public Widget ImageWidget
		{
			get
			{
				return this._imageWidget;
			}
			set
			{
				if (this._imageWidget != value)
				{
					this._imageWidget = value;
					base.OnPropertyChanged<Widget>(value, "ImageWidget");
				}
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x000335E8 File Offset: 0x000317E8
		// (set) Token: 0x060012A1 RID: 4769 RVA: 0x000335F0 File Offset: 0x000317F0
		[Editor(false)]
		public Widget SectionWidget
		{
			get
			{
				return this._sectionWidget;
			}
			set
			{
				if (this._sectionWidget != value)
				{
					this._sectionWidget = value;
					base.OnPropertyChanged<Widget>(value, "SectionWidget");
				}
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x0003360E File Offset: 0x0003180E
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x00033616 File Offset: 0x00031816
		[Editor(false)]
		public Widget EntryWidget
		{
			get
			{
				return this._entryWidget;
			}
			set
			{
				if (this._entryWidget != value)
				{
					this._entryWidget = value;
					base.OnPropertyChanged<Widget>(value, "EntryWidget");
				}
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x00033634 File Offset: 0x00031834
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x0003363C File Offset: 0x0003183C
		[Editor(false)]
		public Widget EmptyLineWidget
		{
			get
			{
				return this._emptyLineWidget;
			}
			set
			{
				if (this._emptyLineWidget != value)
				{
					this._emptyLineWidget = value;
					base.OnPropertyChanged<Widget>(value, "EmptyLineWidget");
				}
			}
		}

		// Token: 0x0400086F RID: 2159
		private bool _initialized;

		// Token: 0x04000870 RID: 2160
		private string _itemType;

		// Token: 0x04000871 RID: 2161
		private Widget _categoryWidget;

		// Token: 0x04000872 RID: 2162
		private Widget _sectionWidget;

		// Token: 0x04000873 RID: 2163
		private Widget _entryWidget;

		// Token: 0x04000874 RID: 2164
		private Widget _emptyLineWidget;

		// Token: 0x04000875 RID: 2165
		private Widget _imageWidget;
	}
}
