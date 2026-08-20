using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000CF RID: 207
	public class MultiplayerClassLoadoutTroopSubclassButtonWidget : ButtonWidget
	{
		// Token: 0x06000AC1 RID: 2753 RVA: 0x0001E369 File Offset: 0x0001C569
		public MultiplayerClassLoadoutTroopSubclassButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0001E374 File Offset: 0x0001C574
		private void UpdateIcon()
		{
			if (string.IsNullOrEmpty(this.TroopType) || this._iconWidget == null)
			{
				return;
			}
			Brush iconBrush = this.IconBrush;
			Sprite sprite;
			if (iconBrush == null)
			{
				sprite = null;
			}
			else
			{
				BrushLayer layer = iconBrush.GetLayer(this.TroopType);
				sprite = ((layer != null) ? layer.Sprite : null);
			}
			Sprite sprite2 = sprite;
			foreach (Style style in this.IconWidget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Sprite = sprite2;
				}
			}
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0001E424 File Offset: 0x0001C624
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			Widget parentWidget = base.ParentWidget;
			if (parentWidget == null)
			{
				return;
			}
			parentWidget.SetState(base.CurrentState);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0001E443 File Offset: 0x0001C643
		public override void SetState(string stateName)
		{
			base.SetState(stateName);
			if (this.PerksNavigationScopeTargeter != null)
			{
				this.PerksNavigationScopeTargeter.IsScopeEnabled = (stateName == "Selected");
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x0001E46A File Offset: 0x0001C66A
		// (set) Token: 0x06000AC6 RID: 2758 RVA: 0x0001E472 File Offset: 0x0001C672
		[DataSourceProperty]
		public string TroopType
		{
			get
			{
				return this._troopType;
			}
			set
			{
				if (value != this._troopType)
				{
					this._troopType = value;
					base.OnPropertyChanged<string>(value, "TroopType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x0001E49B File Offset: 0x0001C69B
		// (set) Token: 0x06000AC8 RID: 2760 RVA: 0x0001E4A3 File Offset: 0x0001C6A3
		[DataSourceProperty]
		public Brush IconBrush
		{
			get
			{
				return this._iconBrush;
			}
			set
			{
				if (value != this._iconBrush)
				{
					this._iconBrush = value;
					base.OnPropertyChanged<Brush>(value, "IconBrush");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x0001E4C7 File Offset: 0x0001C6C7
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x0001E4CF File Offset: 0x0001C6CF
		[DataSourceProperty]
		public BrushWidget IconWidget
		{
			get
			{
				return this._iconWidget;
			}
			set
			{
				if (value != this._iconWidget)
				{
					this._iconWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "IconWidget");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x0001E4F3 File Offset: 0x0001C6F3
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x0001E4FB File Offset: 0x0001C6FB
		public NavigationScopeTargeter PerksNavigationScopeTargeter
		{
			get
			{
				return this._perksNavigationScopeTargeter;
			}
			set
			{
				if (value != this._perksNavigationScopeTargeter)
				{
					this._perksNavigationScopeTargeter = value;
					base.OnPropertyChanged<NavigationScopeTargeter>(value, "PerksNavigationScopeTargeter");
					if (this._perksNavigationScopeTargeter != null)
					{
						this._perksNavigationScopeTargeter.IsScopeEnabled = false;
					}
				}
			}
		}

		// Token: 0x040004E4 RID: 1252
		private string _troopType;

		// Token: 0x040004E5 RID: 1253
		private Brush _iconBrush;

		// Token: 0x040004E6 RID: 1254
		private BrushWidget _iconWidget;

		// Token: 0x040004E7 RID: 1255
		private NavigationScopeTargeter _perksNavigationScopeTargeter;
	}
}
