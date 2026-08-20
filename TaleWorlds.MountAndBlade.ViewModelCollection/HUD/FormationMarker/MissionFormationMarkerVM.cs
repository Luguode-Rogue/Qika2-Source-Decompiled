using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker
{
	// Token: 0x02000062 RID: 98
	public class MissionFormationMarkerVM : ViewModel
	{
		// Token: 0x060007C1 RID: 1985 RVA: 0x0001AF67 File Offset: 0x00019167
		public MissionFormationMarkerVM(Mission mission) : this(mission, false)
		{
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001AF71 File Offset: 0x00019171
		public MissionFormationMarkerVM(Mission mission, bool isMultiplayer)
		{
			this._mission = mission;
			this._isMultiplayer = isMultiplayer;
			this._comparer = new MissionFormationMarkerVM.FormationMarkerDistanceComparer();
			this.Targets = new MBBindingList<MissionFormationMarkerTargetVM>();
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0001AFA0 File Offset: 0x000191A0
		public void RefreshFormationMarkers()
		{
			IEnumerable<Formation> formationList = this._mission.Teams.SelectMany((Team t) => t.FormationsIncludingEmpty.WhereQ((Formation f) => f.CountOfUnits > 0));
			using (IEnumerator<Formation> enumerator = formationList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Formation formation = enumerator.Current;
					if (this.Targets.All((MissionFormationMarkerTargetVM t) => t.Formation != formation))
					{
						MissionFormationMarkerTargetVM missionFormationMarkerTargetVM = new MissionFormationMarkerTargetVM(formation);
						this.Targets.Add(missionFormationMarkerTargetVM);
						missionFormationMarkerTargetVM.IsEnabled = this.IsEnabled;
						missionFormationMarkerTargetVM.IsFormationTargetRelevant = this.IsFormationTargetRelevant;
						missionFormationMarkerTargetVM.ShowDistanceTexts = this.ShowDistanceTexts;
						missionFormationMarkerTargetVM.FarAlphaTarget = (this._isMultiplayer ? 0.35f : 0.7f);
						missionFormationMarkerTargetVM.FarDistanceCutoff = (this._isMultiplayer ? 350f : 500f);
						missionFormationMarkerTargetVM.CloseDistanceCutoff = (this._isMultiplayer ? 5f : 10f);
						missionFormationMarkerTargetVM.ClosestFadeoutRange = (this._isMultiplayer ? 1f : 5f);
					}
				}
			}
			if (formationList.CountQ<Formation>() < this.Targets.Count)
			{
				foreach (MissionFormationMarkerTargetVM item in this.Targets.WhereQ((MissionFormationMarkerTargetVM t) => !formationList.Contains(t.Formation)).ToList<MissionFormationMarkerTargetVM>())
				{
					this.Targets.Remove(item);
				}
			}
			this.Targets.Sort(this._comparer);
			foreach (MissionFormationMarkerTargetVM missionFormationMarkerTargetVM2 in this.Targets)
			{
				missionFormationMarkerTargetVM2.Refresh();
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0001B1BC File Offset: 0x000193BC
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x0001B1C4 File Offset: 0x000193C4
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
					for (int i = 0; i < this.Targets.Count; i++)
					{
						this.Targets[i].IsEnabled = value;
					}
				}
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0001B215 File Offset: 0x00019415
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x0001B220 File Offset: 0x00019420
		[DataSourceProperty]
		public bool IsFormationTargetRelevant
		{
			get
			{
				return this._isFormationTargetRelevant;
			}
			set
			{
				if (value != this._isFormationTargetRelevant)
				{
					this._isFormationTargetRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsFormationTargetRelevant");
					for (int i = 0; i < this.Targets.Count; i++)
					{
						this.Targets[i].IsFormationTargetRelevant = value;
					}
				}
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x0001B271 File Offset: 0x00019471
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x0001B27C File Offset: 0x0001947C
		[DataSourceProperty]
		public bool ShowDistanceTexts
		{
			get
			{
				return this._showDistanceTexts;
			}
			set
			{
				if (this._showDistanceTexts != value)
				{
					this._showDistanceTexts = value;
					base.OnPropertyChangedWithValue(value, "ShowDistanceTexts");
					for (int i = 0; i < this.Targets.Count; i++)
					{
						this.Targets[i].ShowDistanceTexts = value;
					}
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x0001B2CD File Offset: 0x000194CD
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x0001B2D5 File Offset: 0x000194D5
		[DataSourceProperty]
		public MBBindingList<MissionFormationMarkerTargetVM> Targets
		{
			get
			{
				return this._targets;
			}
			set
			{
				if (value != this._targets)
				{
					this._targets = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionFormationMarkerTargetVM>>(value, "Targets");
				}
			}
		}

		// Token: 0x04000375 RID: 885
		private readonly Mission _mission;

		// Token: 0x04000376 RID: 886
		private readonly MissionFormationMarkerVM.FormationMarkerDistanceComparer _comparer;

		// Token: 0x04000377 RID: 887
		private readonly bool _isMultiplayer;

		// Token: 0x04000378 RID: 888
		private const float MultiplayerFarAlphaTarget = 0.35f;

		// Token: 0x04000379 RID: 889
		private const float MultiplayerFarDistanceCutoff = 350f;

		// Token: 0x0400037A RID: 890
		private const float MultiplayerCloseDistanceCutoff = 5f;

		// Token: 0x0400037B RID: 891
		private const float MultiplayerClosestFadeoutRange = 1f;

		// Token: 0x0400037C RID: 892
		private const float SingleplayerFarAlphaTarget = 0.7f;

		// Token: 0x0400037D RID: 893
		private const float SingleplayerFarDistanceCutoff = 500f;

		// Token: 0x0400037E RID: 894
		private const float SingleplayerCloseDistanceCutoff = 10f;

		// Token: 0x0400037F RID: 895
		private const float SingleplayerClosestFadeoutRange = 5f;

		// Token: 0x04000380 RID: 896
		private bool _isEnabled;

		// Token: 0x04000381 RID: 897
		private bool _isFormationTargetRelevant;

		// Token: 0x04000382 RID: 898
		private bool _showDistanceTexts;

		// Token: 0x04000383 RID: 899
		private MBBindingList<MissionFormationMarkerTargetVM> _targets;

		// Token: 0x020000F2 RID: 242
		public class FormationMarkerDistanceComparer : IComparer<MissionFormationMarkerTargetVM>
		{
			// Token: 0x06000D0D RID: 3341 RVA: 0x00029C78 File Offset: 0x00027E78
			public int Compare(MissionFormationMarkerTargetVM x, MissionFormationMarkerTargetVM y)
			{
				return y.Distance.CompareTo(x.Distance);
			}
		}
	}
}
