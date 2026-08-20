using System;

namespace TaleWorlds.Library.Graph
{
	// Token: 0x020000B5 RID: 181
	public class GraphLinePointVM : ViewModel
	{
		// Token: 0x060006C5 RID: 1733 RVA: 0x00017109 File Offset: 0x00015309
		public GraphLinePointVM(float horizontalValue, float verticalValue)
		{
			this.HorizontalValue = horizontalValue;
			this.VerticalValue = verticalValue;
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0001711F File Offset: 0x0001531F
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x00017127 File Offset: 0x00015327
		[DataSourceProperty]
		public float HorizontalValue
		{
			get
			{
				return this._horizontalValue;
			}
			set
			{
				if (value != this._horizontalValue)
				{
					this._horizontalValue = value;
					base.OnPropertyChangedWithValue(value, "HorizontalValue");
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00017145 File Offset: 0x00015345
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0001714D File Offset: 0x0001534D
		[DataSourceProperty]
		public float VerticalValue
		{
			get
			{
				return this._verticalValue;
			}
			set
			{
				if (value != this._verticalValue)
				{
					this._verticalValue = value;
					base.OnPropertyChangedWithValue(value, "VerticalValue");
				}
			}
		}

		// Token: 0x04000213 RID: 531
		private float _horizontalValue;

		// Token: 0x04000214 RID: 532
		private float _verticalValue;
	}
}
