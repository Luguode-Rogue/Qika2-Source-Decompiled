using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x0200013A RID: 314
	public class InventoryEquippedItemControlsBrushWidget : BrushWidget
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600105A RID: 4186 RVA: 0x0002CC98 File Offset: 0x0002AE98
		// (remove) Token: 0x0600105B RID: 4187 RVA: 0x0002CCD0 File Offset: 0x0002AED0
		public event Action OnHidePanel;

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x0002CD05 File Offset: 0x0002AF05
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x0002CD0D File Offset: 0x0002AF0D
		public NavigationForcedScopeCollectionTargeter ForcedScopeCollection { get; set; }

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0002CD16 File Offset: 0x0002AF16
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x0002CD1E File Offset: 0x0002AF1E
		public NavigationScopeTargeter NavigationScope { get; set; }

		// Token: 0x06001060 RID: 4192 RVA: 0x0002CD27 File Offset: 0x0002AF27
		public InventoryEquippedItemControlsBrushWidget(UIContext context) : base(context)
		{
			base.AddState("LeftHidden");
			base.AddState("LeftVisible");
			base.AddState("RightHidden");
			base.AddState("RightVisible");
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0002CD5C File Offset: 0x0002AF5C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isScopeDirty && base.EventManager.Time - this._lastTransitionStartTime > base.VisualDefinition.TransitionDuration)
			{
				this.ForcedScopeCollection.IsCollectionDisabled = (base.CurrentState == "RightHidden" || base.CurrentState == "LeftHidden");
				this.NavigationScope.IsScopeDisabled = this.ForcedScopeCollection.IsCollectionDisabled;
				this._isScopeDirty = false;
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0002CDE4 File Offset: 0x0002AFE4
		public void ShowPanel()
		{
			if (this._panelVisible)
			{
				return;
			}
			if (this.ItemWidget.IsRightSide)
			{
				base.HorizontalAlignment = HorizontalAlignment.Right;
				base.Brush.HorizontalFlip = false;
				this.SetState("RightHidden");
				base.PositionXOffset = base.VisualDefinition.VisualStates["RightHidden"].PositionXOffset;
				this.SetState("RightVisible");
			}
			else
			{
				base.HorizontalAlignment = HorizontalAlignment.Left;
				base.Brush.HorizontalFlip = true;
				this.SetState("LeftHidden");
				base.PositionXOffset = base.VisualDefinition.VisualStates["LeftHidden"].PositionXOffset;
				this.SetState("LeftVisible");
			}
			base.IsVisible = true;
			this._panelVisible = true;
			this._isScopeDirty = true;
			this._lastTransitionStartTime = base.Context.EventManager.Time;
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		public void HidePanel()
		{
			if (!this._panelVisible)
			{
				return;
			}
			if (this.ItemWidget.IsRightSide)
			{
				this.SetState("RightHidden");
			}
			else
			{
				this.SetState("LeftHidden");
			}
			Action onHidePanel = this.OnHidePanel;
			if (onHidePanel != null)
			{
				onHidePanel();
			}
			this._panelVisible = false;
			this._isScopeDirty = true;
			this._lastTransitionStartTime = base.Context.EventManager.Time;
		}

		// Token: 0x06001064 RID: 4196 RVA: 0x0002CF38 File Offset: 0x0002B138
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (!this._panelVisible && this.ItemWidget.IsSelected)
			{
				this.ShowPanel();
				return;
			}
			if (this._panelVisible && !this.ItemWidget.IsSelected)
			{
				this.HidePanel();
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0002CF78 File Offset: 0x0002B178
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x0002CF80 File Offset: 0x0002B180
		[Editor(false)]
		public InventoryItemButtonWidget ItemWidget
		{
			get
			{
				return this._itemWidget;
			}
			set
			{
				if (this._itemWidget != value)
				{
					this._itemWidget = value;
					base.OnPropertyChanged<InventoryItemButtonWidget>(value, "ItemWidget");
				}
			}
		}

		// Token: 0x04000765 RID: 1893
		private float _lastTransitionStartTime;

		// Token: 0x04000766 RID: 1894
		private bool _isScopeDirty;

		// Token: 0x04000767 RID: 1895
		private bool _panelVisible;

		// Token: 0x0400076A RID: 1898
		private InventoryItemButtonWidget _itemWidget;

		// Token: 0x020001CB RID: 459
		// (Invoke) Token: 0x06001567 RID: 5479
		public delegate void ButtonClickEventHandler(Widget itemWidget);
	}
}
