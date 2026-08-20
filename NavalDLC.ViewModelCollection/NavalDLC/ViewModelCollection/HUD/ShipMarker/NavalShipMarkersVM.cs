using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.ViewModelCollection.HUD.ShipMarker
{
	// Token: 0x02000039 RID: 57
	public class NavalShipMarkersVM : ViewModel
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x00014ED3 File Offset: 0x000130D3
		public NavalShipMarkersVM(Mission mission)
		{
			this._mission = mission;
			this._comparer = new NavalShipMarkersVM.ShipMarkerDistanceComparer();
			this.ShipMarkers = new MBBindingList<NavalShipMarkerItemVM>();
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00014EF8 File Offset: 0x000130F8
		public void RefreshShipMarkers()
		{
			if (this._navalShipsLogic == null)
			{
				this._navalShipsLogic = this._mission.GetMissionBehavior<NavalShipsLogic>();
			}
			if (this._navalShipsLogic == null)
			{
				this.ShipMarkers.Clear();
				return;
			}
			List<Formation> allFormations = this._mission.Teams.SelectMany((Team x) => x.FormationsIncludingSpecialAndEmpty).ToList<Formation>();
			MBList<NavalShipMarkerItemVM> mblist;
			MBList<NavalShipMarkerItemVM> mblist2;
			this.GetShipChanges(allFormations, this.ShipMarkers, out mblist, out mblist2);
			for (int i = 0; i < mblist.Count; i++)
			{
				NavalShipMarkerItemVM item = mblist[i];
				this.ShipMarkers.Remove(item);
			}
			for (int j = 0; j < mblist2.Count; j++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = mblist2[j];
				this.ShipMarkers.Add(navalShipMarkerItemVM);
				navalShipMarkerItemVM.IsEnabled = this.IsEnabled;
				navalShipMarkerItemVM.IsShipTargetRelevant = this.IsShipTargetingRelevant;
				navalShipMarkerItemVM.ShowDistanceTexts = this.ShowDistanceTexts;
			}
			this.ShipMarkers.Sort(this._comparer);
			for (int k = 0; k < this.ShipMarkers.Count; k++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM2 = this.ShipMarkers[k];
				navalShipMarkerItemVM2.Refresh();
				navalShipMarkerItemVM2.IsEnabled = (this.IsEnabled && (navalShipMarkerItemVM2.Ship == null || navalShipMarkerItemVM2.Ship != this._navalShipsLogic.PlayerControlledShip));
			}
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001506C File Offset: 0x0001326C
		private void GetShipChanges(List<Formation> allFormations, MBBindingList<NavalShipMarkerItemVM> activeMarkers, out MBList<NavalShipMarkerItemVM> markersToRemove, out MBList<NavalShipMarkerItemVM> markersToAdd)
		{
			markersToAdd = new MBList<NavalShipMarkerItemVM>();
			markersToRemove = new MBList<NavalShipMarkerItemVM>();
			List<ValueTuple<Formation, MissionShip>> list = new List<ValueTuple<Formation, MissionShip>>();
			for (int i = 0; i < allFormations.Count; i++)
			{
				Formation formation = allFormations[i];
				MissionShip missionShip;
				this._navalShipsLogic.GetShip(formation, out missionShip);
				if ((missionShip != null || formation.CountOfUnits > 0) && (missionShip == null || (!missionShip.IsDisabled && !missionShip.IsRemoved)))
				{
					list.Add(new ValueTuple<Formation, MissionShip>(formation, missionShip));
				}
			}
			for (int j = 0; j < activeMarkers.Count; j++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = activeMarkers[j];
				bool flag = false;
				for (int k = 0; k < list.Count; k++)
				{
					Formation item = list[k].Item1;
					MissionShip item2 = list[k].Item2;
					if (item == navalShipMarkerItemVM.Formation && item2 == navalShipMarkerItemVM.Ship)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					markersToRemove.Add(navalShipMarkerItemVM);
				}
			}
			for (int l = 0; l < list.Count; l++)
			{
				Formation item3 = list[l].Item1;
				MissionShip item4 = list[l].Item2;
				bool flag2 = false;
				for (int m = 0; m < activeMarkers.Count; m++)
				{
					NavalShipMarkerItemVM navalShipMarkerItemVM2 = activeMarkers[m];
					if (navalShipMarkerItemVM2.Formation == item3 && navalShipMarkerItemVM2.Ship == item4)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					markersToAdd.Add(new NavalShipMarkerItemVM(item3, item4));
				}
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000151E0 File Offset: 0x000133E0
		public void UpdateCrewCounts()
		{
			for (int i = 0; i < this.ShipMarkers.Count; i++)
			{
				NavalShipMarkerItemVM navalShipMarkerItemVM = this.ShipMarkers[i];
				navalShipMarkerItemVM.CrewCount = navalShipMarkerItemVM.Formation.CountOfUnits;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0001521F File Offset: 0x0001341F
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x00015228 File Offset: 0x00013428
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
					for (int i = 0; i < this.ShipMarkers.Count; i++)
					{
						this.ShipMarkers[i].IsEnabled = value;
					}
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00015279 File Offset: 0x00013479
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x00015284 File Offset: 0x00013484
		[DataSourceProperty]
		public bool IsShipTargetingRelevant
		{
			get
			{
				return this._isShipTargetingRelevant;
			}
			set
			{
				if (value != this._isShipTargetingRelevant)
				{
					this._isShipTargetingRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsShipTargetingRelevant");
					for (int i = 0; i < this.ShipMarkers.Count; i++)
					{
						this.ShipMarkers[i].IsShipTargetRelevant = value;
					}
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000152D5 File Offset: 0x000134D5
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x000152E0 File Offset: 0x000134E0
		[DataSourceProperty]
		public bool ShowDistanceTexts
		{
			get
			{
				return this._showDistanceTexts;
			}
			set
			{
				if (value != this._showDistanceTexts)
				{
					this._showDistanceTexts = value;
					base.OnPropertyChangedWithValue(value, "ShowDistanceTexts");
					for (int i = 0; i < this.ShipMarkers.Count; i++)
					{
						this.ShipMarkers[i].ShowDistanceTexts = value;
					}
				}
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00015331 File Offset: 0x00013531
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00015339 File Offset: 0x00013539
		[DataSourceProperty]
		public MBBindingList<NavalShipMarkerItemVM> ShipMarkers
		{
			get
			{
				return this._shipMarkers;
			}
			set
			{
				if (value != this._shipMarkers)
				{
					this._shipMarkers = value;
					base.OnPropertyChangedWithValue<MBBindingList<NavalShipMarkerItemVM>>(value, "ShipMarkers");
				}
			}
		}

		// Token: 0x040001CC RID: 460
		private readonly Mission _mission;

		// Token: 0x040001CD RID: 461
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040001CE RID: 462
		private readonly NavalShipMarkersVM.ShipMarkerDistanceComparer _comparer;

		// Token: 0x040001CF RID: 463
		private bool _isEnabled;

		// Token: 0x040001D0 RID: 464
		private bool _isShipTargetingRelevant;

		// Token: 0x040001D1 RID: 465
		private bool _showDistanceTexts;

		// Token: 0x040001D2 RID: 466
		private MBBindingList<NavalShipMarkerItemVM> _shipMarkers;

		// Token: 0x0200007F RID: 127
		public class ShipMarkerDistanceComparer : IComparer<NavalShipMarkerItemVM>
		{
			// Token: 0x060005B1 RID: 1457 RVA: 0x00016E30 File Offset: 0x00015030
			public int Compare(NavalShipMarkerItemVM x, NavalShipMarkerItemVM y)
			{
				return y.Distance.CompareTo(x.Distance);
			}
		}
	}
}
