using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x02000180 RID: 384
	public class PerkItemButtonWidget : ButtonWidget
	{
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x00036888 File Offset: 0x00034A88
		// (set) Token: 0x060013F5 RID: 5109 RVA: 0x00036890 File Offset: 0x00034A90
		public Brush NotEarnedPerkBrush { get; set; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00036899 File Offset: 0x00034A99
		// (set) Token: 0x060013F7 RID: 5111 RVA: 0x000368A1 File Offset: 0x00034AA1
		public Brush EarnedNotSelectedPerkBrush { get; set; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x000368AA File Offset: 0x00034AAA
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x000368B2 File Offset: 0x00034AB2
		public Brush EarnedActivePerkBrush { get; set; }

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x000368BB File Offset: 0x00034ABB
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x000368C3 File Offset: 0x00034AC3
		public Brush EarnedNotActivePerkBrush { get; set; }

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x000368CC File Offset: 0x00034ACC
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x000368D4 File Offset: 0x00034AD4
		public Brush EarnedPreviousPerkNotSelectedPerkBrush { get; set; }

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060013FE RID: 5118 RVA: 0x000368DD File Offset: 0x00034ADD
		// (set) Token: 0x060013FF RID: 5119 RVA: 0x000368E5 File Offset: 0x00034AE5
		public BrushWidget PerkVisualWidgetParent { get; set; }

		// Token: 0x06001400 RID: 5120 RVA: 0x000368EE File Offset: 0x00034AEE
		public PerkItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x00036900 File Offset: 0x00034B00
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.PerkVisualWidget != null && ((this.PerkVisualWidget.Sprite != null && base.Context.SpriteData.GetSprite(this.PerkVisualWidget.Sprite.Name) == null) || this.PerkVisualWidget.Sprite == null))
			{
				this.PerkVisualWidget.Sprite = base.Context.SpriteData.GetSprite("SPPerks\\locked_fallback");
			}
			if (this._animState == PerkItemButtonWidget.AnimState.Start)
			{
				this._tickCount++;
				if (this._tickCount > 20)
				{
					this._animState = PerkItemButtonWidget.AnimState.Starting;
					return;
				}
			}
			else if (this._animState == PerkItemButtonWidget.AnimState.Starting)
			{
				BrushWidget perkVisualWidgetParent = this.PerkVisualWidgetParent;
				if (perkVisualWidgetParent != null)
				{
					perkVisualWidgetParent.BrushRenderer.RestartAnimation();
				}
				this._animState = PerkItemButtonWidget.AnimState.Playing;
			}
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x000369C8 File Offset: 0x00034BC8
		private void SetColorState(bool isActive)
		{
			if (this.PerkVisualWidget != null)
			{
				float alphaFactor = isActive ? 1f : 1f;
				float colorFactor = isActive ? 1.3f : 0.75f;
				List<BrushWidget> list = base.FindChildrenWithType<BrushWidget>(false);
				for (int i = 0; i < list.Count; i++)
				{
					foreach (Style style in list[i].Brush.Styles)
					{
						for (int j = 0; j < style.LayerCount; j++)
						{
							StyleLayer layer = style.GetLayer(j);
							layer.AlphaFactor = alphaFactor;
							layer.ColorFactor = colorFactor;
						}
					}
				}
			}
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00036A94 File Offset: 0x00034C94
		protected override void HandleClick()
		{
			base.HandleClick();
			if (this._isSelectable)
			{
				base.Context.TwoDimensionContext.PlaySound("popup");
			}
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x00036ABC File Offset: 0x00034CBC
		private void UpdatePerkStateVisual(int perkState)
		{
			if (this.PerkVisualWidgetParent == null)
			{
				return;
			}
			switch (perkState)
			{
			case 0:
				this.PerkVisualWidgetParent.Brush = this.NotEarnedPerkBrush;
				this._isSelectable = false;
				return;
			case 1:
			{
				this.PerkVisualWidgetParent.Brush = this.EarnedNotSelectedPerkBrush;
				this._animState = PerkItemButtonWidget.AnimState.Start;
				this._isSelectable = true;
				float transitionDuration = this.PerkVisualWidgetParent.Brush.TransitionDuration;
				return;
			}
			case 2:
				this.PerkVisualWidgetParent.Brush = this.EarnedActivePerkBrush;
				this._isSelectable = false;
				return;
			case 3:
				this.PerkVisualWidgetParent.Brush = this.EarnedNotActivePerkBrush;
				this._isSelectable = false;
				return;
			case 4:
				this.PerkVisualWidgetParent.Brush = this.EarnedPreviousPerkNotSelectedPerkBrush;
				this._isSelectable = false;
				return;
			default:
				Debug.FailedAssert("Perk visual state is not defined", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\CharacterDeveloper\\PerkItemButtonWidget.cs", "UpdatePerkStateVisual", 132);
				return;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x00036B9F File Offset: 0x00034D9F
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x00036BA7 File Offset: 0x00034DA7
		public int Level
		{
			get
			{
				return this._level;
			}
			set
			{
				if (this._level != value)
				{
					this._level = value;
					base.OnPropertyChanged(value, "Level");
				}
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x00036BC5 File Offset: 0x00034DC5
		// (set) Token: 0x06001408 RID: 5128 RVA: 0x00036BCD File Offset: 0x00034DCD
		public Widget PerkVisualWidget
		{
			get
			{
				return this._perkVisualWidget;
			}
			set
			{
				if (this._perkVisualWidget != value)
				{
					this._perkVisualWidget = value;
					base.OnPropertyChanged<Widget>(value, "PerkVisualWidget");
				}
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x00036BEB File Offset: 0x00034DEB
		// (set) Token: 0x0600140A RID: 5130 RVA: 0x00036BF3 File Offset: 0x00034DF3
		public int PerkState
		{
			get
			{
				return this._perkState;
			}
			set
			{
				if (this._perkState != value)
				{
					this._perkState = value;
					base.OnPropertyChanged(value, "PerkState");
					this.UpdatePerkStateVisual(this.PerkState);
				}
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x00036C1D File Offset: 0x00034E1D
		// (set) Token: 0x0600140C RID: 5132 RVA: 0x00036C25 File Offset: 0x00034E25
		public int AlternativeType
		{
			get
			{
				return this._alternativeType;
			}
			set
			{
				if (this._alternativeType != value)
				{
					this._alternativeType = value;
					base.OnPropertyChanged(value, "AlternativeType");
				}
			}
		}

		// Token: 0x04000912 RID: 2322
		private PerkItemButtonWidget.AnimState _animState;

		// Token: 0x04000913 RID: 2323
		private int _tickCount;

		// Token: 0x04000914 RID: 2324
		private bool _isSelectable;

		// Token: 0x04000915 RID: 2325
		private int _level;

		// Token: 0x04000916 RID: 2326
		private int _alternativeType;

		// Token: 0x04000917 RID: 2327
		private int _perkState = -1;

		// Token: 0x04000918 RID: 2328
		private Widget _perkVisualWidget;

		// Token: 0x020001D5 RID: 469
		public enum AnimState
		{
			// Token: 0x04000A5D RID: 2653
			Idle,
			// Token: 0x04000A5E RID: 2654
			Start,
			// Token: 0x04000A5F RID: 2655
			Starting,
			// Token: 0x04000A60 RID: 2656
			Playing
		}
	}
}
