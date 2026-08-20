using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Order
{
	// Token: 0x02000073 RID: 115
	public class OrderSiegeDeploymentScreenWidget : Widget
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x000125E5 File Offset: 0x000107E5
		public OrderSiegeDeploymentScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000125EE File Offset: 0x000107EE
		public void SetSelectedDeploymentItem(OrderSiegeDeploymentItemButtonWidget deploymentItem)
		{
			this._selectedDeploymentItem = deploymentItem;
			this.DeploymentListPanel.ParentWidget.IsVisible = (this._selectedDeploymentItem != null);
			this.UpdatePosition();
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00012616 File Offset: 0x00010816
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.UpdatePosition();
			this.HandleClickOutside();
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001262C File Offset: 0x0001082C
		private void HandleClickOutside()
		{
			if (this._selectedDeploymentItem == null)
			{
				return;
			}
			if (this._selectedDeploymentItem.IsPointInsideMeasuredArea(base.EventManager.MousePosition) || this.DeploymentListPanel.ParentWidget.IsPointInsideMeasuredArea(base.EventManager.MousePosition))
			{
				return;
			}
			InputKey[] clickKeys = base.Context.InputContext.GetClickKeys();
			for (int i = 0; i < clickKeys.Length; i++)
			{
				if (Input.IsKeyPressed(clickKeys[i]))
				{
					base.EventFired("SelectNone", Array.Empty<object>());
					return;
				}
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x000126B2 File Offset: 0x000108B2
		private void UpdateEnabledState(bool isEnabled)
		{
			this.SetGlobalAlphaRecursively(isEnabled ? 1f : 0.5f);
			base.DoNotPassEventsToChildren = !isEnabled;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x000126D4 File Offset: 0x000108D4
		private void UpdatePosition()
		{
			if (this._selectedDeploymentItem == null)
			{
				return;
			}
			this.DeploymentListPanel.MarginLeft = (this._selectedDeploymentItem.GlobalPosition.X + this._selectedDeploymentItem.Size.Y + 20f) / base._scaleToUse;
			this.DeploymentListPanel.MarginTop = (this._selectedDeploymentItem.GlobalPosition.Y + (this._selectedDeploymentItem.Size.Y / 2f - this.DeploymentListPanel.Size.Y / 2f)) / base._scaleToUse;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00012773 File Offset: 0x00010973
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0001277B File Offset: 0x0001097B
		public bool IsSiegeDeploymentDisabled
		{
			get
			{
				return this._isSiegeDeploymentDisabled;
			}
			set
			{
				if (value != this._isSiegeDeploymentDisabled)
				{
					this._isSiegeDeploymentDisabled = value;
					base.OnPropertyChanged(value, "IsSiegeDeploymentDisabled");
					this.UpdateEnabledState(!value);
				}
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000127A3 File Offset: 0x000109A3
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x000127AB File Offset: 0x000109AB
		public Widget DeploymentTargetsParent
		{
			get
			{
				return this._deploymentTargetsParent;
			}
			set
			{
				if (this._deploymentTargetsParent != value)
				{
					this._deploymentTargetsParent = value;
					base.OnPropertyChanged<Widget>(value, "DeploymentTargetsParent");
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x000127C9 File Offset: 0x000109C9
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x000127D1 File Offset: 0x000109D1
		public ListPanel DeploymentListPanel
		{
			get
			{
				return this._deploymentListPanel;
			}
			set
			{
				if (this._deploymentListPanel != value)
				{
					this._deploymentListPanel = value;
					base.OnPropertyChanged<ListPanel>(value, "DeploymentListPanel");
				}
			}
		}

		// Token: 0x040002A8 RID: 680
		private OrderSiegeDeploymentItemButtonWidget _selectedDeploymentItem;

		// Token: 0x040002A9 RID: 681
		private bool _isSiegeDeploymentDisabled;

		// Token: 0x040002AA RID: 682
		private Widget _deploymentTargetsParent;

		// Token: 0x040002AB RID: 683
		private ListPanel _deploymentListPanel;
	}
}
