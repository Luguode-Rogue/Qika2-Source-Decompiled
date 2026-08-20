using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Information.RundownTooltip
{
	// Token: 0x02000149 RID: 329
	public class RundownColumnDividerCollectionWidget : ListPanel
	{
		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00031104 File Offset: 0x0002F304
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x0003110C File Offset: 0x0002F30C
		public float DividerWidth { get; set; }

		// Token: 0x0600119B RID: 4507 RVA: 0x00031115 File Offset: 0x0002F315
		public RundownColumnDividerCollectionWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x00031140 File Offset: 0x0002F340
		public void Refresh(IReadOnlyList<float> columnWidths)
		{
			base.RemoveAllChildren();
			for (int i = 0; i < columnWidths.Count - 1; i++)
			{
				Widget widget = this.CreateFixedSpaceWidget(columnWidths[i] * base._inverseScaleToUse - this.DividerWidth);
				base.AddChild(widget);
				base.AddChild(this.CreateDividerWidget());
			}
			base.AddChild(this.CreateStretchedSpaceWidget());
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x000311A1 File Offset: 0x0002F3A1
		private Widget CreateFixedSpaceWidget(float width)
		{
			return new Widget(base.Context)
			{
				WidthSizePolicy = SizePolicy.Fixed,
				HeightSizePolicy = SizePolicy.StretchToParent,
				SuggestedWidth = width
			};
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x000311C3 File Offset: 0x0002F3C3
		private Widget CreateStretchedSpaceWidget()
		{
			return new Widget(base.Context)
			{
				WidthSizePolicy = SizePolicy.StretchToParent,
				HeightSizePolicy = SizePolicy.StretchToParent
			};
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x000311DE File Offset: 0x0002F3DE
		private Widget CreateDividerWidget()
		{
			return new Widget(base.Context)
			{
				WidthSizePolicy = SizePolicy.Fixed,
				HeightSizePolicy = SizePolicy.StretchToParent,
				SuggestedWidth = this.DividerWidth,
				Sprite = this.DividerSprite,
				Color = this.DividerColor
			};
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0003121D File Offset: 0x0002F41D
		// (set) Token: 0x060011A1 RID: 4513 RVA: 0x00031225 File Offset: 0x0002F425
		[Editor(false)]
		public Sprite DividerSprite
		{
			get
			{
				return this._dividerSprite;
			}
			set
			{
				if (value != this._dividerSprite)
				{
					this._dividerSprite = value;
					base.OnPropertyChanged<Sprite>(value, "DividerSprite");
				}
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00031243 File Offset: 0x0002F443
		// (set) Token: 0x060011A3 RID: 4515 RVA: 0x0003124B File Offset: 0x0002F44B
		[Editor(false)]
		public Color DividerColor
		{
			get
			{
				return this._dividerColor;
			}
			set
			{
				if (value != this._dividerColor)
				{
					this._dividerColor = value;
					base.OnPropertyChanged(value, "DividerColor");
				}
			}
		}

		// Token: 0x0400080B RID: 2059
		private Sprite _dividerSprite;

		// Token: 0x0400080C RID: 2060
		private Color _dividerColor = new Color(1f, 1f, 1f, 1f);
	}
}
