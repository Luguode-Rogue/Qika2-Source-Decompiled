using System;

namespace TaleWorlds.Library.Graph
{
	// Token: 0x020000B6 RID: 182
	public class GraphLineVM : ViewModel
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x0001716B File Offset: 0x0001536B
		public GraphLineVM(string ID, string name)
		{
			this.Points = new MBBindingList<GraphLinePointVM>();
			this.Name = name;
			this.ID = ID;
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001718C File Offset: 0x0001538C
		// (set) Token: 0x060006CC RID: 1740 RVA: 0x00017194 File Offset: 0x00015394
		[DataSourceProperty]
		public MBBindingList<GraphLinePointVM> Points
		{
			get
			{
				return this._points;
			}
			set
			{
				if (value != this._points)
				{
					this._points = value;
					base.OnPropertyChangedWithValue<MBBindingList<GraphLinePointVM>>(value, "Points");
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x000171B2 File Offset: 0x000153B2
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x000171BA File Offset: 0x000153BA
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x000171DD File Offset: 0x000153DD
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x000171E5 File Offset: 0x000153E5
		[DataSourceProperty]
		public string ID
		{
			get
			{
				return this._ID;
			}
			set
			{
				if (value != this._ID)
				{
					this._ID = value;
					base.OnPropertyChangedWithValue<string>(value, "ID");
				}
			}
		}

		// Token: 0x04000215 RID: 533
		private MBBindingList<GraphLinePointVM> _points;

		// Token: 0x04000216 RID: 534
		private string _name;

		// Token: 0x04000217 RID: 535
		private string _ID;
	}
}
