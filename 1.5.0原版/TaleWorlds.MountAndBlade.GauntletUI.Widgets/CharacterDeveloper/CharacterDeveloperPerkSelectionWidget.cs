using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x0200017E RID: 382
	public class CharacterDeveloperPerkSelectionWidget : Widget
	{
		// Token: 0x060013EA RID: 5098 RVA: 0x000365F4 File Offset: 0x000347F4
		public CharacterDeveloperPerkSelectionWidget(UIContext context) : base(context)
		{
			base.IsVisible = false;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00036610 File Offset: 0x00034810
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.IsVisible && this._latestMouseUpWidgetWhenActivated != base.EventManager.LatestMouseUpWidget && !base.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget))
			{
				this.Deactivate();
			}
			this.UpdatePosition();
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00036660 File Offset: 0x00034860
		private void UpdatePosition()
		{
			if (base.IsVisible && this._latestMouseUpWidgetWhenActivated != null)
			{
				float value = this._latestMouseUpWidgetWhenActivated.GlobalPosition.X + this._latestMouseUpWidgetWhenActivated.Size.X + this._distBetweenPerkItemsMultiplier * 2f * base._scaleToUse;
				float value2 = 0f;
				if (base.GetChild(0).ChildCount > 1)
				{
					PerkItemButtonWidget perkItemButtonWidget;
					if ((perkItemButtonWidget = (this._latestMouseUpWidgetWhenActivated as PerkItemButtonWidget)) != null)
					{
						if (perkItemButtonWidget.AlternativeType == 1)
						{
							value2 = this._latestMouseUpWidgetWhenActivated.GlobalPosition.Y + (this._latestMouseUpWidgetWhenActivated.Size.Y - 4f * base._scaleToUse) - base.Size.Y / 2f;
						}
						else if (perkItemButtonWidget.AlternativeType == 2)
						{
							value2 = this._latestMouseUpWidgetWhenActivated.GlobalPosition.Y - base.Size.Y / 2f;
						}
					}
				}
				else
				{
					value2 = this._latestMouseUpWidgetWhenActivated.GlobalPosition.Y + this._latestMouseUpWidgetWhenActivated.Size.Y / 2f - base.Size.Y / 2f;
				}
				base.ScaledPositionXOffset = MathF.Clamp(value, 0f, base.EventManager.PageSize.X - base.Size.X);
				base.ScaledPositionYOffset = MathF.Clamp(value2, 0f, base.EventManager.PageSize.Y - base.Size.Y);
			}
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x000367F1 File Offset: 0x000349F1
		private void Activate()
		{
			if (this._latestMouseUpWidgetWhenActivated == null)
			{
				this._latestMouseUpWidgetWhenActivated = base.EventManager.LatestMouseDownWidget;
			}
			base.IsVisible = true;
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x00036813 File Offset: 0x00034A13
		private void Deactivate()
		{
			base.EventFired("Deactivate", Array.Empty<object>());
			base.IsVisible = false;
			this._latestMouseUpWidgetWhenActivated = null;
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x00036833 File Offset: 0x00034A33
		// (set) Token: 0x060013F0 RID: 5104 RVA: 0x0003683B File Offset: 0x00034A3B
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (this._isActive != value)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
					if (this._isActive)
					{
						this.Activate();
						return;
					}
					this.Deactivate();
				}
			}
		}

		// Token: 0x04000908 RID: 2312
		private float _distBetweenPerkItemsMultiplier = 16f;

		// Token: 0x04000909 RID: 2313
		private Widget _latestMouseUpWidgetWhenActivated;

		// Token: 0x0400090A RID: 2314
		private bool _isActive;
	}
}
