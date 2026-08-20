using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Barter
{
	// Token: 0x02000190 RID: 400
	public class BarterTupleItemButtonWidget : ButtonWidget
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000387D8 File Offset: 0x000369D8
		// (set) Token: 0x060014B1 RID: 5297 RVA: 0x000387E0 File Offset: 0x000369E0
		public ListPanel SliderParentList { get; set; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x000387E9 File Offset: 0x000369E9
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x000387F1 File Offset: 0x000369F1
		public TextWidget CountText { get; set; }

		// Token: 0x060014B4 RID: 5300 RVA: 0x000387FA File Offset: 0x000369FA
		public BarterTupleItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x00038803 File Offset: 0x00036A03
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.Refresh();
				this._initialized = true;
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x00038824 File Offset: 0x00036A24
		private void Refresh()
		{
			this.SliderParentList.IsVisible = (this.IsMultiple && this.IsOffered);
			this.CountText.IsHidden = (this.IsMultiple && this.IsOffered);
			base.IsSelected = this.IsOffered;
			base.DoNotAcceptEvents = this.IsOffered;
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x00038881 File Offset: 0x00036A81
		// (set) Token: 0x060014B8 RID: 5304 RVA: 0x00038889 File Offset: 0x00036A89
		[Editor(false)]
		public bool IsMultiple
		{
			get
			{
				return this._isMultiple;
			}
			set
			{
				if (this._isMultiple != value)
				{
					this._isMultiple = value;
					base.OnPropertyChanged(value, "IsMultiple");
					this.Refresh();
				}
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x000388AD File Offset: 0x00036AAD
		// (set) Token: 0x060014BA RID: 5306 RVA: 0x000388B5 File Offset: 0x00036AB5
		[Editor(false)]
		public bool IsOffered
		{
			get
			{
				return this._isOffered;
			}
			set
			{
				if (this._isOffered != value)
				{
					this._isOffered = value;
					base.OnPropertyChanged(value, "IsOffered");
					this.Refresh();
				}
			}
		}

		// Token: 0x04000964 RID: 2404
		private bool _initialized;

		// Token: 0x04000965 RID: 2405
		private bool _isMultiple;

		// Token: 0x04000966 RID: 2406
		private bool _isOffered;
	}
}
