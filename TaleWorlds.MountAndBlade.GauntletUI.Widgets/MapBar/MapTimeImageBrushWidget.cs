using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.MapBar
{
	// Token: 0x02000116 RID: 278
	public class MapTimeImageBrushWidget : BrushWidget
	{
		// Token: 0x06000ED2 RID: 3794 RVA: 0x00028E27 File Offset: 0x00027027
		public MapTimeImageBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00028E30 File Offset: 0x00027030
		protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
		{
			StyleLayer layer = base.Brush.DefaultStyle.GetLayer("Default");
			StyleLayer layer2 = base.Brush.DefaultStyle.GetLayer("Part2");
			if (!this._initialized)
			{
				this._offset = layer2.XOffset;
				this._initialized = true;
			}
			float overridenWidth = layer.OverridenWidth;
			float num = -overridenWidth * ((float)this.DayTime / 24f) + this._offset;
			float xoffset;
			if (this.DayTime > 12.0)
			{
				xoffset = num + overridenWidth;
			}
			else
			{
				xoffset = num - overridenWidth;
			}
			layer.XOffset = num;
			layer2.XOffset = xoffset;
			base.OnRender(twoDimensionContext, drawContext);
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x00028ED8 File Offset: 0x000270D8
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x00028EE0 File Offset: 0x000270E0
		[Editor(false)]
		public double DayTime
		{
			get
			{
				return this._dayTime;
			}
			set
			{
				if (this._dayTime != value)
				{
					this._dayTime = value;
					base.OnPropertyChanged(value, "DayTime");
				}
			}
		}

		// Token: 0x040006BD RID: 1725
		private float _offset;

		// Token: 0x040006BE RID: 1726
		private bool _initialized;

		// Token: 0x040006BF RID: 1727
		private double _dayTime;
	}
}
