using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x02000067 RID: 103
	public class PartyManageTroopPopupWidget : Widget
	{
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x000107C5 File Offset: 0x0000E9C5
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x000107CD File Offset: 0x0000E9CD
		public Widget PrimaryInputKeyVisualParent { get; set; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x000107D6 File Offset: 0x0000E9D6
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x000107DE File Offset: 0x0000E9DE
		public Widget SecondaryInputKeyVisualParent { get; set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000107E7 File Offset: 0x0000E9E7
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x000107EF File Offset: 0x0000E9EF
		public Widget TertiaryInputKeyVisualParent { get; set; }

		// Token: 0x06000581 RID: 1409 RVA: 0x000107F8 File Offset: 0x0000E9F8
		public PartyManageTroopPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00010804 File Offset: 0x0000EA04
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible)
			{
				Widget hoveredWidget = base.EventManager.HoveredWidget;
				if (hoveredWidget != null && this.PrimaryInputKeyVisualParent != null && this.SecondaryInputKeyVisualParent != null && this.TertiaryInputKeyVisualParent != null)
				{
					PartyTroopManagementItemButtonWidget firstParentTupleOfWidget = this.GetFirstParentTupleOfWidget(hoveredWidget);
					if (firstParentTupleOfWidget != null)
					{
						Widget actionButtonAtIndex = firstParentTupleOfWidget.GetActionButtonAtIndex(0);
						if (this.IsPrimaryActionAvailable && actionButtonAtIndex != null)
						{
							this.PrimaryInputKeyVisualParent.IsVisible = true;
							this.PrimaryInputKeyVisualParent.ScaledPositionXOffset = actionButtonAtIndex.GlobalPosition.X;
							this.PrimaryInputKeyVisualParent.ScaledPositionYOffset = actionButtonAtIndex.GlobalPosition.Y - 10f;
						}
						else
						{
							this.PrimaryInputKeyVisualParent.IsVisible = false;
						}
						Widget actionButtonAtIndex2 = firstParentTupleOfWidget.GetActionButtonAtIndex(1);
						if (this.IsSecondaryActionAvailable && actionButtonAtIndex2 != null)
						{
							this.SecondaryInputKeyVisualParent.IsVisible = true;
							this.SecondaryInputKeyVisualParent.ScaledPositionXOffset = actionButtonAtIndex2.GlobalPosition.X;
							this.SecondaryInputKeyVisualParent.ScaledPositionYOffset = actionButtonAtIndex2.GlobalPosition.Y - 10f;
						}
						else
						{
							this.SecondaryInputKeyVisualParent.IsVisible = false;
						}
						Widget actionButtonAtIndex3 = firstParentTupleOfWidget.GetActionButtonAtIndex(2);
						if (this.IsTertiaryActionAvailable && actionButtonAtIndex3 != null)
						{
							this.TertiaryInputKeyVisualParent.IsVisible = true;
							this.TertiaryInputKeyVisualParent.ScaledPositionXOffset = actionButtonAtIndex3.GlobalPosition.X;
							this.TertiaryInputKeyVisualParent.ScaledPositionYOffset = actionButtonAtIndex3.GlobalPosition.Y - 10f;
							return;
						}
						this.TertiaryInputKeyVisualParent.IsVisible = false;
						return;
					}
					else
					{
						this.PrimaryInputKeyVisualParent.IsVisible = false;
						this.SecondaryInputKeyVisualParent.IsVisible = false;
						this.TertiaryInputKeyVisualParent.IsVisible = false;
					}
				}
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000109AC File Offset: 0x0000EBAC
		private PartyTroopManagementItemButtonWidget GetFirstParentTupleOfWidget(Widget widget)
		{
			for (Widget widget2 = widget; widget2 != null; widget2 = widget2.ParentWidget)
			{
				PartyTroopManagementItemButtonWidget result;
				if ((result = (widget2 as PartyTroopManagementItemButtonWidget)) != null)
				{
					return result;
				}
			}
			return null;
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x000109D4 File Offset: 0x0000EBD4
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x000109DC File Offset: 0x0000EBDC
		public bool IsPrimaryActionAvailable
		{
			get
			{
				return this._isPrimaryActionAvailable;
			}
			set
			{
				if (value != this._isPrimaryActionAvailable)
				{
					this._isPrimaryActionAvailable = value;
					base.OnPropertyChanged(value, "IsPrimaryActionAvailable");
				}
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x000109FA File Offset: 0x0000EBFA
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x00010A02 File Offset: 0x0000EC02
		public bool IsSecondaryActionAvailable
		{
			get
			{
				return this._isSecondaryActionAvailable;
			}
			set
			{
				if (value != this._isSecondaryActionAvailable)
				{
					this._isSecondaryActionAvailable = value;
					base.OnPropertyChanged(value, "IsSecondaryActionAvailable");
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x00010A20 File Offset: 0x0000EC20
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x00010A28 File Offset: 0x0000EC28
		public bool IsTertiaryActionAvailable
		{
			get
			{
				return this._isTertiaryActionAvailable;
			}
			set
			{
				if (value != this._isTertiaryActionAvailable)
				{
					this._isTertiaryActionAvailable = value;
					base.OnPropertyChanged(value, "IsTertiaryActionAvailable");
				}
			}
		}

		// Token: 0x0400025C RID: 604
		private bool _isPrimaryActionAvailable;

		// Token: 0x0400025D RID: 605
		private bool _isSecondaryActionAvailable;

		// Token: 0x0400025E RID: 606
		private bool _isTertiaryActionAvailable;
	}
}
