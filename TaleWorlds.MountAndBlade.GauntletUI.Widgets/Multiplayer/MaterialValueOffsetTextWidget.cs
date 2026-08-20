using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x02000086 RID: 134
	public class MaterialValueOffsetTextWidget : TextWidget
	{
		// Token: 0x06000794 RID: 1940 RVA: 0x0001647C File Offset: 0x0001467C
		public MaterialValueOffsetTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00016488 File Offset: 0x00014688
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._visualDirty)
			{
				base.Brush.TextValueFactor += this.ValueOffset;
				base.Brush.TextSaturationFactor += this.SaturationOffset;
				base.Brush.TextHueFactor += this.HueOffset;
				foreach (Style style in base.Brush.Styles)
				{
					style.TextValueFactor += this.ValueOffset;
					style.TextSaturationFactor += this.SaturationOffset;
					style.TextHueFactor += this.HueOffset;
				}
				this._visualDirty = false;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00016574 File Offset: 0x00014774
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0001657C File Offset: 0x0001477C
		public float ValueOffset
		{
			get
			{
				return this._valueOffset;
			}
			set
			{
				if (this._valueOffset != value)
				{
					this._valueOffset = value;
					this._visualDirty = true;
				}
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00016595 File Offset: 0x00014795
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x0001659D File Offset: 0x0001479D
		public float SaturationOffset
		{
			get
			{
				return this._saturationOffset;
			}
			set
			{
				if (this._saturationOffset != value)
				{
					this._saturationOffset = value;
					this._visualDirty = true;
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x000165B6 File Offset: 0x000147B6
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x000165BE File Offset: 0x000147BE
		public float HueOffset
		{
			get
			{
				return this._hueOffset;
			}
			set
			{
				if (this._hueOffset != value)
				{
					this._hueOffset = value;
					this._visualDirty = true;
				}
			}
		}

		// Token: 0x0400034E RID: 846
		private bool _visualDirty;

		// Token: 0x0400034F RID: 847
		private float _valueOffset;

		// Token: 0x04000350 RID: 848
		private float _saturationOffset;

		// Token: 0x04000351 RID: 849
		private float _hueOffset;
	}
}
