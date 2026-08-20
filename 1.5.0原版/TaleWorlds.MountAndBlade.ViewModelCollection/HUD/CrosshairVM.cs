using System;
using System.Collections.ObjectModel;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD
{
	// Token: 0x0200004D RID: 77
	public class CrosshairVM : ViewModel
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x0001752D File Offset: 0x0001572D
		public CrosshairVM()
		{
			this.ReloadPhases = new MBBindingList<ReloadPhaseItemVM>();
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00017540 File Offset: 0x00015740
		public void SetProperties(double accuracy, double scale)
		{
			this.CrosshairAccuracy = accuracy;
			this.CrosshairScale = scale;
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00017550 File Offset: 0x00015750
		public void SetArrowProperties(double topArrowOpacity, double rightArrowOpacity, double bottomArrowOpacity, double leftArrowOpacity)
		{
			this.TopArrowOpacity = topArrowOpacity;
			this.BottomArrowOpacity = bottomArrowOpacity;
			this.RightArrowOpacity = rightArrowOpacity;
			this.LeftArrowOpacity = leftArrowOpacity;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00017570 File Offset: 0x00015770
		public void SetReloadProperties(in StackArray.StackArray10FloatFloatTuple reloadPhases, int reloadPhaseCount)
		{
			if (reloadPhaseCount == 0)
			{
				this.IsReloadPhasesVisible = false;
			}
			else
			{
				for (int i = 0; i < reloadPhaseCount; i++)
				{
					StackArray.StackArray10FloatFloatTuple stackArray10FloatFloatTuple = reloadPhases;
					if (stackArray10FloatFloatTuple[i].Item1 < 1f)
					{
						this.IsReloadPhasesVisible = true;
						break;
					}
				}
			}
			this.PopulateReloadPhases(reloadPhases, reloadPhaseCount);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x000175C4 File Offset: 0x000157C4
		private void PopulateReloadPhases(in StackArray.StackArray10FloatFloatTuple reloadPhases, int reloadPhaseCount)
		{
			if (reloadPhaseCount != this.ReloadPhases.Count)
			{
				this.ReloadPhases.Clear();
				for (int i = 0; i < reloadPhaseCount; i++)
				{
					Collection<ReloadPhaseItemVM> reloadPhases2 = this.ReloadPhases;
					StackArray.StackArray10FloatFloatTuple stackArray10FloatFloatTuple = reloadPhases;
					float item = stackArray10FloatFloatTuple[i].Item1;
					stackArray10FloatFloatTuple = reloadPhases;
					reloadPhases2.Add(new ReloadPhaseItemVM(item, stackArray10FloatFloatTuple[i].Item2));
				}
				return;
			}
			for (int j = 0; j < reloadPhaseCount; j++)
			{
				ReloadPhaseItemVM reloadPhaseItemVM = this.ReloadPhases[j];
				StackArray.StackArray10FloatFloatTuple stackArray10FloatFloatTuple = reloadPhases;
				float item2 = stackArray10FloatFloatTuple[j].Item1;
				stackArray10FloatFloatTuple = reloadPhases;
				reloadPhaseItemVM.Update(item2, stackArray10FloatFloatTuple[j].Item2);
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00017674 File Offset: 0x00015874
		public void ShowHitMarker(bool isVictimDead, bool isHumanoidHeadShot)
		{
			this.IsVictimDead = isVictimDead;
			this.IsHitMarkerVisible = false;
			this.IsHitMarkerVisible = true;
			this.IsHumanoidHeadshot = false;
			this.IsHumanoidHeadshot = isHumanoidHeadShot;
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00017699 File Offset: 0x00015899
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x000176A1 File Offset: 0x000158A1
		[DataSourceProperty]
		public bool IsVisible
		{
			get
			{
				return this._isVisible;
			}
			set
			{
				if (value != this._isVisible)
				{
					this._isVisible = value;
					base.OnPropertyChangedWithValue(value, "IsVisible");
				}
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x000176BF File Offset: 0x000158BF
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x000176C7 File Offset: 0x000158C7
		[DataSourceProperty]
		public bool IsReloadPhasesVisible
		{
			get
			{
				return this._isReloadPhasesVisible;
			}
			set
			{
				if (value != this._isReloadPhasesVisible)
				{
					this._isReloadPhasesVisible = value;
					base.OnPropertyChangedWithValue(value, "IsReloadPhasesVisible");
				}
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x000176E5 File Offset: 0x000158E5
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x000176ED File Offset: 0x000158ED
		[DataSourceProperty]
		public bool IsHitMarkerVisible
		{
			get
			{
				return this._isHitMarkerVisible;
			}
			set
			{
				if (value != this._isHitMarkerVisible)
				{
					this._isHitMarkerVisible = value;
					base.OnPropertyChangedWithValue(value, "IsHitMarkerVisible");
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001770B File Offset: 0x0001590B
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00017713 File Offset: 0x00015913
		[DataSourceProperty]
		public bool IsVictimDead
		{
			get
			{
				return this._isVictimDead;
			}
			set
			{
				if (value != this._isVictimDead)
				{
					this._isVictimDead = value;
					base.OnPropertyChangedWithValue(value, "IsVictimDead");
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00017731 File Offset: 0x00015931
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00017739 File Offset: 0x00015939
		[DataSourceProperty]
		public bool IsHumanoidHeadshot
		{
			get
			{
				return this._isHumanoidHeadshot;
			}
			set
			{
				if (value != this._isHumanoidHeadshot)
				{
					this._isHumanoidHeadshot = value;
					base.OnPropertyChangedWithValue(value, "IsHumanoidHeadshot");
				}
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00017757 File Offset: 0x00015957
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0001775F File Offset: 0x0001595F
		[DataSourceProperty]
		public double TopArrowOpacity
		{
			get
			{
				return this._topArrowOpacity;
			}
			set
			{
				if (value != this._topArrowOpacity)
				{
					this._topArrowOpacity = value;
					base.OnPropertyChangedWithValue(value, "TopArrowOpacity");
				}
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0001777D File Offset: 0x0001597D
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x00017785 File Offset: 0x00015985
		[DataSourceProperty]
		public MBBindingList<ReloadPhaseItemVM> ReloadPhases
		{
			get
			{
				return this._reloadPhases;
			}
			set
			{
				if (value != this._reloadPhases)
				{
					this._reloadPhases = value;
					base.OnPropertyChangedWithValue<MBBindingList<ReloadPhaseItemVM>>(value, "ReloadPhases");
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x000177A3 File Offset: 0x000159A3
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x000177AB File Offset: 0x000159AB
		[DataSourceProperty]
		public double BottomArrowOpacity
		{
			get
			{
				return this._bottomArrowOpacity;
			}
			set
			{
				if (value != this._bottomArrowOpacity)
				{
					this._bottomArrowOpacity = value;
					base.OnPropertyChangedWithValue(value, "BottomArrowOpacity");
				}
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x000177C9 File Offset: 0x000159C9
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x000177D1 File Offset: 0x000159D1
		[DataSourceProperty]
		public double RightArrowOpacity
		{
			get
			{
				return this._rightArrowOpacity;
			}
			set
			{
				if (value != this._rightArrowOpacity)
				{
					this._rightArrowOpacity = value;
					base.OnPropertyChangedWithValue(value, "RightArrowOpacity");
				}
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x000177EF File Offset: 0x000159EF
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x000177F7 File Offset: 0x000159F7
		[DataSourceProperty]
		public double LeftArrowOpacity
		{
			get
			{
				return this._leftArrowOpacity;
			}
			set
			{
				if (value != this._leftArrowOpacity)
				{
					this._leftArrowOpacity = value;
					base.OnPropertyChangedWithValue(value, "LeftArrowOpacity");
				}
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x00017815 File Offset: 0x00015A15
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0001781D File Offset: 0x00015A1D
		[DataSourceProperty]
		public bool IsTargetInvalid
		{
			get
			{
				return this._isTargetInvalid;
			}
			set
			{
				if (value != this._isTargetInvalid)
				{
					this._isTargetInvalid = value;
					base.OnPropertyChangedWithValue(value, "IsTargetInvalid");
				}
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001783B File Offset: 0x00015A3B
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00017843 File Offset: 0x00015A43
		[DataSourceProperty]
		public double CrosshairAccuracy
		{
			get
			{
				return this._crosshairAccuracy;
			}
			set
			{
				if (value != this._crosshairAccuracy)
				{
					this._crosshairAccuracy = value;
					base.OnPropertyChangedWithValue(value, "CrosshairAccuracy");
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00017861 File Offset: 0x00015A61
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00017869 File Offset: 0x00015A69
		[DataSourceProperty]
		public double CrosshairScale
		{
			get
			{
				return this._crosshairScale;
			}
			set
			{
				if (value != this._crosshairScale)
				{
					this._crosshairScale = value;
					base.OnPropertyChangedWithValue(value, "CrosshairScale");
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00017887 File Offset: 0x00015A87
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0001788F File Offset: 0x00015A8F
		[DataSourceProperty]
		public int CrosshairType
		{
			get
			{
				return this._crosshairType;
			}
			set
			{
				if (value != this._crosshairType)
				{
					this._crosshairType = value;
					base.OnPropertyChangedWithValue(value, "CrosshairType");
				}
			}
		}

		// Token: 0x040002D6 RID: 726
		private bool _isVisible;

		// Token: 0x040002D7 RID: 727
		private bool _isReloadPhasesVisible;

		// Token: 0x040002D8 RID: 728
		private bool _isHitMarkerVisible;

		// Token: 0x040002D9 RID: 729
		private bool _isVictimDead;

		// Token: 0x040002DA RID: 730
		private bool _isHumanoidHeadshot;

		// Token: 0x040002DB RID: 731
		private bool _isTargetInvalid;

		// Token: 0x040002DC RID: 732
		private MBBindingList<ReloadPhaseItemVM> _reloadPhases;

		// Token: 0x040002DD RID: 733
		private double _crosshairAccuracy;

		// Token: 0x040002DE RID: 734
		private double _crosshairScale;

		// Token: 0x040002DF RID: 735
		private double _topArrowOpacity;

		// Token: 0x040002E0 RID: 736
		private double _bottomArrowOpacity;

		// Token: 0x040002E1 RID: 737
		private double _rightArrowOpacity;

		// Token: 0x040002E2 RID: 738
		private double _leftArrowOpacity;

		// Token: 0x040002E3 RID: 739
		private int _crosshairType;
	}
}
