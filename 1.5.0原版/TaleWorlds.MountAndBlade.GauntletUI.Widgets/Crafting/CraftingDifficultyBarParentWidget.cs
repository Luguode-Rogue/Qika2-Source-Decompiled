using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Crafting
{
	// Token: 0x0200016B RID: 363
	public class CraftingDifficultyBarParentWidget : Widget
	{
		// Token: 0x0600132C RID: 4908 RVA: 0x0003459D File Offset: 0x0003279D
		public CraftingDifficultyBarParentWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x000345B1 File Offset: 0x000327B1
		private void OnWidgetPositionUpdated(PropertyOwnerObject ownerObject, string propertyName, object value)
		{
			if (propertyName == "Text")
			{
				this._areOffsetsDirty = true;
			}
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x000345C8 File Offset: 0x000327C8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.SmithingLevelTextWidget != null && this.OrderDifficultyTextWidget != null)
			{
				if (this._updatePositions)
				{
					TextWidget textWidget = (this.OrderDifficulty < this.SmithingLevel) ? this.SmithingLevelTextWidget : this.OrderDifficultyTextWidget;
					TextWidget textWidget2 = (textWidget == this.SmithingLevelTextWidget) ? this.OrderDifficultyTextWidget : this.SmithingLevelTextWidget;
					if (textWidget.GlobalPosition.Y + (textWidget.Size.Y + this._offsetIntolerance) >= textWidget2.GlobalPosition.Y)
					{
						textWidget.PositionYOffset = -textWidget.Size.Y;
						textWidget2.PositionYOffset = 0f;
					}
					else
					{
						textWidget.PositionYOffset = 0f;
						textWidget2.PositionYOffset = 0f;
					}
					this._updatePositions = false;
				}
				if (this._areOffsetsDirty)
				{
					this.SmithingLevelTextWidget.PositionYOffset = 0f;
					this.OrderDifficultyTextWidget.PositionYOffset = 0f;
					this._updatePositions = true;
					this._areOffsetsDirty = false;
				}
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x000346CF File Offset: 0x000328CF
		// (set) Token: 0x06001330 RID: 4912 RVA: 0x000346D7 File Offset: 0x000328D7
		public int OrderDifficulty { get; set; }

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x000346E0 File Offset: 0x000328E0
		// (set) Token: 0x06001332 RID: 4914 RVA: 0x000346E8 File Offset: 0x000328E8
		public int SmithingLevel { get; set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x000346F1 File Offset: 0x000328F1
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x000346F9 File Offset: 0x000328F9
		public TextWidget SmithingLevelTextWidget
		{
			get
			{
				return this._smithingLevelTextWidget;
			}
			set
			{
				if (value != this._smithingLevelTextWidget)
				{
					this._smithingLevelTextWidget = value;
					this._smithingLevelTextWidget.PropertyChanged += this.OnWidgetPositionUpdated;
				}
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x00034722 File Offset: 0x00032922
		// (set) Token: 0x06001336 RID: 4918 RVA: 0x0003472A File Offset: 0x0003292A
		public TextWidget OrderDifficultyTextWidget
		{
			get
			{
				return this._orderDifficultyTextWidget;
			}
			set
			{
				if (value != this._orderDifficultyTextWidget)
				{
					this._orderDifficultyTextWidget = value;
					this._orderDifficultyTextWidget.PropertyChanged += this.OnWidgetPositionUpdated;
				}
			}
		}

		// Token: 0x040008B0 RID: 2224
		private float _offsetIntolerance = 3f;

		// Token: 0x040008B1 RID: 2225
		private bool _areOffsetsDirty;

		// Token: 0x040008B2 RID: 2226
		private bool _updatePositions;

		// Token: 0x040008B5 RID: 2229
		private TextWidget _smithingLevelTextWidget;

		// Token: 0x040008B6 RID: 2230
		private TextWidget _orderDifficultyTextWidget;
	}
}
