using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.OrderOfBattle
{
	// Token: 0x020000F0 RID: 240
	public class OrderOfBattleHeroDragWidget : Widget
	{
		// Token: 0x06000C5B RID: 3163 RVA: 0x00021D32 File Offset: 0x0001FF32
		public OrderOfBattleHeroDragWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00021D3C File Offset: 0x0001FF3C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!base.IsVisible)
			{
				return;
			}
			if (this._isDirty && this.StackDragWidget != null)
			{
				base.RemoveAllChildren();
				for (int i = 0; i < this.StackCount; i++)
				{
					BrushWidget brushWidget = new BrushWidget(base.Context)
					{
						Brush = this.StackDragWidget.ReadOnlyBrush,
						DoNotAcceptEvents = false,
						SuggestedHeight = this.StackDragWidget.SuggestedHeight,
						SuggestedWidth = this.StackDragWidget.SuggestedWidth,
						ScaledPositionXOffset = (float)(i * 5),
						ScaledPositionYOffset = (float)(i * 5)
					};
					if (i == this.StackCount - 1)
					{
						BrushWidget widget = new BrushWidget(brushWidget.Context)
						{
							Brush = base.Context.GetBrush(this.InnerBrushName),
							WidthSizePolicy = SizePolicy.StretchToParent,
							HeightSizePolicy = SizePolicy.StretchToParent,
							MarginBottom = 5f,
							MarginTop = 5f,
							MarginLeft = 5f,
							MarginRight = 5f,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Center
						};
						ImageIdentifierWidget widget2 = new ImageIdentifierWidget(brushWidget.Context)
						{
							WidthSizePolicy = SizePolicy.Fixed,
							HeightSizePolicy = SizePolicy.Fixed,
							SuggestedWidth = this.StackThumbnailWidget.SuggestedWidth,
							SuggestedHeight = this.StackThumbnailWidget.SuggestedHeight,
							MarginTop = this.StackThumbnailWidget.MarginTop,
							MarginLeft = this.StackThumbnailWidget.MarginLeft,
							AdditionalArgs = this.StackThumbnailWidget.AdditionalArgs,
							ImageId = this.StackThumbnailWidget.ImageId,
							TextureProviderName = this.StackThumbnailWidget.TextureProviderName
						};
						brushWidget.AddChild(widget);
						brushWidget.AddChild(widget2);
					}
					base.AddChild(brushWidget);
				}
				this._isDirty = false;
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00021F0C File Offset: 0x0002010C
		private void OnStackCountChanged()
		{
			this._isDirty = true;
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00021F15 File Offset: 0x00020115
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00021F1D File Offset: 0x0002011D
		[Editor(false)]
		public int StackCount
		{
			get
			{
				return this._stackCount;
			}
			set
			{
				if (value != this._stackCount)
				{
					this._stackCount = value;
					base.OnPropertyChanged(value, "StackCount");
					this.OnStackCountChanged();
				}
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00021F41 File Offset: 0x00020141
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x00021F49 File Offset: 0x00020149
		[Editor(false)]
		public BrushWidget StackDragWidget
		{
			get
			{
				return this._stackDragWidget;
			}
			set
			{
				if (value != this._stackDragWidget)
				{
					this._stackDragWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "StackDragWidget");
				}
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00021F67 File Offset: 0x00020167
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00021F6F File Offset: 0x0002016F
		[Editor(false)]
		public ImageIdentifierWidget StackThumbnailWidget
		{
			get
			{
				return this._stackThumbnailWidget;
			}
			set
			{
				if (value != this._stackThumbnailWidget)
				{
					this._stackThumbnailWidget = value;
					base.OnPropertyChanged<ImageIdentifierWidget>(value, "StackThumbnailWidget");
				}
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00021F8D File Offset: 0x0002018D
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x00021F95 File Offset: 0x00020195
		[Editor(false)]
		public string InnerBrushName
		{
			get
			{
				return this._innerBrushName;
			}
			set
			{
				if (value != this._innerBrushName)
				{
					this._innerBrushName = value;
					base.OnPropertyChanged<string>(value, "InnerBrushName");
				}
			}
		}

		// Token: 0x04000591 RID: 1425
		private bool _isDirty;

		// Token: 0x04000592 RID: 1426
		private int _stackCount;

		// Token: 0x04000593 RID: 1427
		private BrushWidget _stackDragWidget;

		// Token: 0x04000594 RID: 1428
		private ImageIdentifierWidget _stackThumbnailWidget;

		// Token: 0x04000595 RID: 1429
		private string _innerBrushName;
	}
}
