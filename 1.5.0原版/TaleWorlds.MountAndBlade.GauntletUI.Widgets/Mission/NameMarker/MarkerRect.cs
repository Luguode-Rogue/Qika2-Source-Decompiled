using System;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission.NameMarker
{
	// Token: 0x020000F6 RID: 246
	public class MarkerRect
	{
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x000233E7 File Offset: 0x000215E7
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x000233EF File Offset: 0x000215EF
		public float Left { get; private set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x000233F8 File Offset: 0x000215F8
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x00023400 File Offset: 0x00021600
		public float Right { get; private set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x00023409 File Offset: 0x00021609
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x00023411 File Offset: 0x00021611
		public float Top { get; private set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x0002341A File Offset: 0x0002161A
		// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00023422 File Offset: 0x00021622
		public float Bottom { get; private set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0002342B File Offset: 0x0002162B
		public float CenterX
		{
			get
			{
				return this.Left + (this.Right - this.Left) / 2f;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x00023447 File Offset: 0x00021647
		public float CenterY
		{
			get
			{
				return this.Top + (this.Bottom - this.Top) / 2f;
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00023463 File Offset: 0x00021663
		public float Width
		{
			get
			{
				return this.Right - this.Left;
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00023472 File Offset: 0x00021672
		public float Height
		{
			get
			{
				return this.Bottom - this.Top;
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00023481 File Offset: 0x00021681
		public MarkerRect()
		{
			this.Reset();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0002348F File Offset: 0x0002168F
		public void Reset()
		{
			this.Left = 0f;
			this.Right = 0f;
			this.Top = 0f;
			this.Bottom = 0f;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x000234BD File Offset: 0x000216BD
		public void UpdatePoints(float left, float right, float top, float bottom)
		{
			this.Left = left;
			this.Right = right;
			this.Top = top;
			this.Bottom = bottom;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x000234DC File Offset: 0x000216DC
		public bool IsOverlapping(MarkerRect other)
		{
			return other.Left <= this.Right && other.Right >= this.Left && other.Top <= this.Bottom && other.Bottom >= this.Top;
		}
	}
}
