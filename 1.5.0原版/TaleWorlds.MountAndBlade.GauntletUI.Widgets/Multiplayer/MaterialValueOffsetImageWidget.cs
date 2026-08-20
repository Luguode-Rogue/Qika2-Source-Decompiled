using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x02000085 RID: 133
	public class MaterialValueOffsetImageWidget : ImageWidget
	{
		// Token: 0x0600078C RID: 1932 RVA: 0x00016370 File Offset: 0x00014570
		public MaterialValueOffsetImageWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0001637C File Offset: 0x0001457C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._visualDirty)
			{
				foreach (Style style in base.Brush.Styles)
				{
					foreach (StyleLayer styleLayer in style.GetLayers())
					{
						styleLayer.ValueFactor += this.ValueOffset;
						styleLayer.SaturationFactor += this.SaturationOffset;
						styleLayer.HueFactor += this.HueOffset;
					}
				}
				this._visualDirty = false;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00016434 File Offset: 0x00014634
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x0001643C File Offset: 0x0001463C
		public float ValueOffset
		{
			get
			{
				return this._valueOffset;
			}
			set
			{
				this._valueOffset = value;
				this._visualDirty = true;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0001644C File Offset: 0x0001464C
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00016454 File Offset: 0x00014654
		public float SaturationOffset
		{
			get
			{
				return this._saturationOffset;
			}
			set
			{
				this._saturationOffset = value;
				this._visualDirty = true;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00016464 File Offset: 0x00014664
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x0001646C File Offset: 0x0001466C
		public float HueOffset
		{
			get
			{
				return this._hueOffset;
			}
			set
			{
				this._hueOffset = value;
				this._visualDirty = true;
			}
		}

		// Token: 0x0400034A RID: 842
		private bool _visualDirty;

		// Token: 0x0400034B RID: 843
		private float _valueOffset;

		// Token: 0x0400034C RID: 844
		private float _saturationOffset;

		// Token: 0x0400034D RID: 845
		private float _hueOffset;
	}
}
