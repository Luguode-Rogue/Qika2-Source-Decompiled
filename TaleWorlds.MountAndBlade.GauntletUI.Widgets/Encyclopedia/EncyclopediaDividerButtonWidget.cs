using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x02000157 RID: 343
	public class EncyclopediaDividerButtonWidget : ButtonWidget
	{
		// Token: 0x0600124C RID: 4684 RVA: 0x00032928 File Offset: 0x00030B28
		public EncyclopediaDividerButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600124D RID: 4685 RVA: 0x00032931 File Offset: 0x00030B31
		protected override void HandleClick()
		{
			base.HandleClick();
			this.UpdateItemListVisibility();
			this.UpdateCollapseIndicator();
		}

		// Token: 0x0600124E RID: 4686 RVA: 0x00032945 File Offset: 0x00030B45
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			base.IsVisible = (this.ItemListWidget.ChildCount > 0);
			this.UpdateCollapseIndicator();
		}

		// Token: 0x0600124F RID: 4687 RVA: 0x00032968 File Offset: 0x00030B68
		private void UpdateItemListVisibility()
		{
			if (this.ItemListWidget != null && this.ItemListWidget != null)
			{
				this.ItemListWidget.IsVisible = !this.ItemListWidget.IsVisible;
			}
		}

		// Token: 0x06001250 RID: 4688 RVA: 0x00032994 File Offset: 0x00030B94
		private void UpdateCollapseIndicator()
		{
			if (this.ItemListWidget != null && this.ItemListWidget != null && this.CollapseIndicator != null)
			{
				if (this.ItemListWidget.IsVisible)
				{
					this.CollapseIndicator.SetState("Expanded");
					return;
				}
				this.CollapseIndicator.SetState("Collapsed");
			}
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x000329E7 File Offset: 0x00030BE7
		private void CollapseIndicatorUpdated()
		{
			this.CollapseIndicator.AddState("Collapsed");
			this.CollapseIndicator.AddState("Expanded");
			this.UpdateCollapseIndicator();
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x00032A0F File Offset: 0x00030C0F
		// (set) Token: 0x06001253 RID: 4691 RVA: 0x00032A17 File Offset: 0x00030C17
		public Widget ItemListWidget
		{
			get
			{
				return this._itemListWidget;
			}
			set
			{
				if (value != this._itemListWidget)
				{
					this._itemListWidget = value;
					base.OnPropertyChanged<Widget>(value, "ItemListWidget");
				}
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x00032A35 File Offset: 0x00030C35
		// (set) Token: 0x06001255 RID: 4693 RVA: 0x00032A3D File Offset: 0x00030C3D
		public Widget CollapseIndicator
		{
			get
			{
				return this._collapseIndicator;
			}
			set
			{
				if (value != this._collapseIndicator)
				{
					this._collapseIndicator = value;
					base.OnPropertyChanged<Widget>(value, "CollapseIndicator");
					this.CollapseIndicatorUpdated();
				}
			}
		}

		// Token: 0x04000853 RID: 2131
		private Widget _itemListWidget;

		// Token: 0x04000854 RID: 2132
		private Widget _collapseIndicator;
	}
}
