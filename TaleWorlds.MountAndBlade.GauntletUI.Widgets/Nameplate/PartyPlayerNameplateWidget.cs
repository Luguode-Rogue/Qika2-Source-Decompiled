using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate
{
	// Token: 0x0200007F RID: 127
	public class PartyPlayerNameplateWidget : PartyNameplateWidget
	{
		// Token: 0x06000723 RID: 1827 RVA: 0x00014B84 File Offset: 0x00012D84
		public PartyPlayerNameplateWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00014B90 File Offset: 0x00012D90
		protected override void UpdateNameplatesVisibility(float dt)
		{
			bool flag = base.IsPositionOutsideScreen() || base.IsBehind || base.IsHigh;
			bool flag2 = flag || base.IsInArmy || this.IsPrisoner || base.IsInSettlement;
			base.NameplateTextWidget.IsVisible = !flag2;
			base.NameplateFullNameTextWidget.IsVisible = !flag2;
			base.SpeedTextWidget.IsVisible = !flag2;
			base.SpeedIconWidget.IsVisible = !flag2;
			base.PartyBannerWidget.IsVisible = !flag2;
			base.NameplateExtraInfoTextWidget.IsVisible = !flag2;
			base.DisorganizedWidget.IsVisible = (!flag2 && base.IsDisorganized);
			float valueTo = (float)(flag2 ? 0 : 1);
			this.MainPartyArrowWidget.IsVisible = flag;
			base.TrackerFrame.IsVisible = flag;
			base.IsEnabled = flag;
			float valueTo2;
			if (this._initialDelayAmount <= 0f)
			{
				valueTo2 = (float)(base.ShouldShowFullName ? 1 : 0);
			}
			else
			{
				this._initialDelayAmount -= dt;
				valueTo2 = 1f;
			}
			base.NameplateTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(base.NameplateTextWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo, dt * base._animSpeedModifier, 1E-05f);
			base.NameplateFullNameTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(base.NameplateFullNameTextWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo2, dt * base._animSpeedModifier, 1E-05f);
			base.SpeedTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(base.SpeedTextWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo2, dt * base._animSpeedModifier, 1E-05f);
			float alphaFactor = MathF.Lerp(base.SpeedIconWidget.AlphaFactor, valueTo2, dt * base._animSpeedModifier, 1E-05f);
			base.SpeedIconWidget.SetGlobalAlphaRecursively(alphaFactor);
			base.NameplateExtraInfoTextWidget.Brush.GlobalAlphaFactor = MathF.Lerp(base.NameplateExtraInfoTextWidget.ReadOnlyBrush.GlobalAlphaFactor, (float)(base.ShouldShowFullName ? 1 : 0), dt * base._animSpeedModifier, 1E-05f);
			base.PartyBannerWidget.Brush.GlobalAlphaFactor = MathF.Lerp(base.PartyBannerWidget.ReadOnlyBrush.GlobalAlphaFactor, valueTo, dt * base._animSpeedModifier, 1E-05f);
			base.ParleyIconWidget.AlphaFactor = MathF.Lerp(base.ParleyIconWidget.AlphaFactor, (float)(base.CanParley ? 1 : 0), dt * base._animSpeedModifier, 1E-05f);
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00014E18 File Offset: 0x00013018
		protected override void UpdateNameplatesScreenPosition()
		{
			this._screenWidth = base.Context.EventManager.PageSize.X;
			this._screenHeight = base.Context.EventManager.PageSize.Y;
			bool flag = base.IsBehind || base.IsPositionOutsideScreen();
			bool flag2 = base.IsHigh || base.IsBehind || base.IsPositionOutsideScreen();
			if (flag)
			{
				Vec2 vec = new Vec2(this._screenWidth / 2f, this._screenHeight / 2f);
				Vec2 vec2 = base.HeadPosition;
				vec2 -= vec;
				if (base.IsBehind)
				{
					vec2 *= -1f;
				}
				float radian = Mathf.Atan2(vec2.y, vec2.x) - 1.5707964f;
				float num = Mathf.Cos(radian);
				float num2 = Mathf.Sin(radian);
				float num3 = num / num2;
				Vec2 vec3 = vec * 1f;
				vec2 = ((num > 0f) ? new Vec2(-vec3.y / num3, vec.y) : new Vec2(vec3.y / num3, -vec.y));
				if (vec2.x > vec3.x)
				{
					vec2 = new Vec2(vec3.x, -vec3.x * num3);
				}
				else if (vec2.x < -vec3.x)
				{
					vec2 = new Vec2(-vec3.x, vec3.x * num3);
				}
				vec2 += vec;
				base.ScaledPositionXOffset = vec2.x - base.Size.X / 2f;
				base.ScaledPositionYOffset = vec2.y - base.Size.Y / 2f;
			}
			else
			{
				Widget headGroupWidget = base.HeadGroupWidget;
				float num4 = (headGroupWidget != null) ? headGroupWidget.Size.Y : 0f;
				base.NameplateLayoutListPanel.ScaledPositionXOffset = base.Size.X / 2f - base.PartyBannerWidget.Size.X;
				base.NameplateLayoutListPanel.ScaledPositionYOffset = base.Position.y - base.HeadPosition.y + num4;
				base.ScaledPositionXOffset = base.HeadPosition.x - base.Size.X / 2f;
				base.ScaledPositionYOffset = base.HeadPosition.y - num4;
			}
			if (flag2)
			{
				base.ScaledPositionXOffset = MathF.Clamp(base.ScaledPositionXOffset, 0f, this._screenWidth - base.Size.X);
				base.ScaledPositionYOffset = MathF.Clamp(base.ScaledPositionYOffset, 0f, this._screenHeight - base.Size.Y);
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x000150D1 File Offset: 0x000132D1
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x000150D9 File Offset: 0x000132D9
		public bool IsPrisoner
		{
			get
			{
				return this._isPrisoner;
			}
			set
			{
				if (this._isPrisoner != value)
				{
					this._isPrisoner = value;
					base.OnPropertyChanged(value, "IsPrisoner");
				}
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x000150F7 File Offset: 0x000132F7
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x000150FF File Offset: 0x000132FF
		public Widget MainPartyArrowWidget
		{
			get
			{
				return this._mainPartyArrowWidget;
			}
			set
			{
				if (this._mainPartyArrowWidget != value)
				{
					this._mainPartyArrowWidget = value;
					base.OnPropertyChanged<Widget>(value, "MainPartyArrowWidget");
				}
			}
		}

		// Token: 0x04000318 RID: 792
		private bool _isPrisoner;

		// Token: 0x04000319 RID: 793
		private Widget _mainPartyArrowWidget;
	}
}
