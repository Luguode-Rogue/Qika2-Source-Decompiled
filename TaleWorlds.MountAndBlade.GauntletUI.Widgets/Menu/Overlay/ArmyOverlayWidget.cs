using System;
using System.Linq;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.Overlay
{
	// Token: 0x0200010F RID: 271
	public class ArmyOverlayWidget : OverlayBaseWidget
	{
		// Token: 0x06000E6C RID: 3692 RVA: 0x00027DE7 File Offset: 0x00025FE7
		public ArmyOverlayWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00027DF8 File Offset: 0x00025FF8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			int num = this._armyListGridWidget.Children.Count((Widget c) => c.IsVisible);
			if (num != this._armyItemCount)
			{
				this.Overlay.SetState("Reset");
				this._armyItemCount = num;
			}
			this.RefreshOverlayExtendState(!this._initialized);
			this.UpdateExtendButtonVisual();
			this._initialized = true;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00027E78 File Offset: 0x00026078
		private void RefreshOverlayExtendState(bool forceSetPosition)
		{
			string str = this._isInfoBarExtended ? "MapExtended" : "MapNormal";
			string str2 = this._isOverlayExtended ? "OverlayExtended" : "OverlayNormal";
			if (str + str2 != this.Overlay.CurrentState)
			{
				if (!this._isOverlayExtended)
				{
					if (forceSetPosition)
					{
						VisualState visualState;
						this.Overlay.VisualDefinition.VisualStates.TryGetValue(str + str2, out visualState);
						this.Overlay.PositionYOffset = visualState.PositionYOffset;
					}
				}
				else
				{
					float y = this.ArmyListGridWidget.Size.Y;
					float positionYOffset;
					if (this._isInfoBarExtended)
					{
						VisualState visualState2;
						this.Overlay.VisualDefinition.VisualStates.TryGetValue("MapExtendedOverlayNormal", out visualState2);
						positionYOffset = visualState2.PositionYOffset - y * base._inverseScaleToUse;
					}
					else
					{
						VisualState visualState3;
						this.Overlay.VisualDefinition.VisualStates.TryGetValue("MapNormalOverlayNormal", out visualState3);
						positionYOffset = visualState3.PositionYOffset - y * base._inverseScaleToUse;
					}
					if (forceSetPosition)
					{
						this.Overlay.PositionYOffset = positionYOffset;
					}
					VisualState visualState4;
					this.Overlay.VisualDefinition.VisualStates.TryGetValue(str + str2, out visualState4);
					visualState4.PositionYOffset = positionYOffset;
				}
				this.Overlay.SetState(str + str2);
			}
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00027FD4 File Offset: 0x000261D4
		private void UpdateExtendButtonVisual()
		{
			foreach (Style style in this.ExtendButton.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].VerticalFlip = this._isOverlayExtended;
				}
			}
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0002804C File Offset: 0x0002624C
		private void OnExtendButtonClick(Widget button)
		{
			this._isOverlayExtended = !this._isOverlayExtended;
			this.UpdateExtendButtonVisual();
			this.RefreshOverlayExtendState(false);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0002806C File Offset: 0x0002626C
		private void OnArmyListPageCountChanged()
		{
			if (this.PageControlWidget.PageCount == 1)
			{
				this.Overlay.PositionXOffset = 40f;
				this.ExtendButton.PositionXOffset = -40f;
				return;
			}
			this.Overlay.PositionXOffset = 0f;
			this.ExtendButton.PositionXOffset = 0f;
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x000280C8 File Offset: 0x000262C8
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x000280D0 File Offset: 0x000262D0
		[Editor(false)]
		public Widget Overlay
		{
			get
			{
				return this._overlay;
			}
			set
			{
				if (this._overlay != value)
				{
					this._overlay = value;
					base.OnPropertyChanged<Widget>(value, "Overlay");
				}
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x000280EE File Offset: 0x000262EE
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x000280F6 File Offset: 0x000262F6
		[Editor(false)]
		public GridWidget ArmyListGridWidget
		{
			get
			{
				return this._armyListGridWidget;
			}
			set
			{
				if (this._armyListGridWidget != value)
				{
					this._armyListGridWidget = value;
					base.OnPropertyChanged<GridWidget>(value, "ArmyListGridWidget");
				}
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00028114 File Offset: 0x00026314
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x0002811C File Offset: 0x0002631C
		[Editor(false)]
		public ButtonWidget ExtendButton
		{
			get
			{
				return this._extendButton;
			}
			set
			{
				if (this._extendButton != value)
				{
					this._extendButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ExtendButton");
					if (this._extendButton != null)
					{
						this._extendButton.ClickEventHandlers.Add(new Action<Widget>(this.OnExtendButtonClick));
					}
				}
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00028169 File Offset: 0x00026369
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00028171 File Offset: 0x00026371
		[Editor(false)]
		public bool IsInfoBarExtended
		{
			get
			{
				return this._isInfoBarExtended;
			}
			set
			{
				if (this._isInfoBarExtended != value)
				{
					this._isInfoBarExtended = value;
					base.OnPropertyChanged(value, "IsInfoBarExtended");
				}
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x0002818F File Offset: 0x0002638F
		// (set) Token: 0x06000E7B RID: 3707 RVA: 0x00028198 File Offset: 0x00026398
		[Editor(false)]
		public ContainerPageControlWidget PageControlWidget
		{
			get
			{
				return this._pageControlWidget;
			}
			set
			{
				if (value != this._pageControlWidget)
				{
					if (this._pageControlWidget != null)
					{
						this._pageControlWidget.OnPageCountChanged -= this.OnArmyListPageCountChanged;
					}
					this._pageControlWidget = value;
					this._pageControlWidget.OnPageCountChanged += this.OnArmyListPageCountChanged;
					base.OnPropertyChanged<ContainerPageControlWidget>(value, "PageControlWidget");
				}
			}
		}

		// Token: 0x04000688 RID: 1672
		private bool _isOverlayExtended = true;

		// Token: 0x04000689 RID: 1673
		private int _armyItemCount;

		// Token: 0x0400068A RID: 1674
		private bool _initialized;

		// Token: 0x0400068B RID: 1675
		private Widget _overlay;

		// Token: 0x0400068C RID: 1676
		private bool _isInfoBarExtended;

		// Token: 0x0400068D RID: 1677
		private ButtonWidget _extendButton;

		// Token: 0x0400068E RID: 1678
		private GridWidget _armyListGridWidget;

		// Token: 0x0400068F RID: 1679
		private ContainerPageControlWidget _pageControlWidget;
	}
}
